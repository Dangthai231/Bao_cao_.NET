using EventManager.Api.Controllers.Auth;
using Microsoft.AspNetCore.Authorization;
using EventManager.Api.Data;
using EventManager.Api.DTOs;
using EventManager.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EventManager.Api.Controllers.CanBo
{
    [Route("api/canbo/notifications")]
    [Authorize(Roles = AuthHelper.CanBo + "," + AuthHelper.Admin)]
    [ApiController]
    public class NotificationsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public NotificationsController(AppDbContext context)
        {
            _context = context;
        }

        // 1. GET: api/canbo/notifications - Lấy danh sách thông báo
        [HttpGet]
        public async Task<IActionResult> GetNotifications()
        {
            int currentUserId = AuthHelper.GetUserId(User);
            var notifications = await _context.Notifications.AsNoTracking()
                .OrderByDescending(n => n.SendDate)
                .ThenByDescending(n => n.Id)
                .ToListAsync();

            var creatorNames = await _context.Users.AsNoTracking()
                .ToDictionaryAsync(u => u.Id, u => u.FullName ?? u.Username);

            var result = notifications
                .Where(n => n.CreatedById == currentUserId || User.IsInRole(AuthHelper.Admin)
                    || (n.Status == "Đã đăng" && NotificationRules.Audience(n.TargetAudience) is "Tất cả" or "Cán bộ"))
                .Select(n => new NotificationDto
            {
                Id = n.Id,
                NotificationCode = string.IsNullOrWhiteSpace(n.NotificationCode) ? $"TB{n.Id:D3}" : n.NotificationCode,
                Title = n.Title ?? n.Message ?? string.Empty,
                Content = n.Content ?? n.Message ?? string.Empty,
                TargetAudience = NotificationRules.Audience(n.TargetAudience),
                SendDate = n.SendDate != default ? n.SendDate : n.SentAt,
                Status = NotificationRules.DisplayStatus(n.Status),
                ReviewNote = n.ReviewNote,
                CreatedById = n.CreatedById,
                CreatedByName = creatorNames.TryGetValue(n.CreatedById, out var name) ? name : null,
                IsMine = n.CreatedById == currentUserId
            }).ToList();

            return Ok(result);
        }

        // 2. POST: api/canbo/notifications - Tạo mới thông báo
        // Cán bộ chỉ được đặt các trạng thái này; duyệt / đăng / gỡ là việc của Admin
        // Thông báo Admin đã duyệt hoặc đã đăng thì Cán bộ không sửa / xóa được nữa
        private static readonly string[] LockedStatuses = { "Đã đăng", "Đã gỡ", "Đã hủy" };

        // Thông báo do chính tài khoản này tạo (Admin được xử lý mọi thông báo)
        private bool IsOwner(Notification n)
            => User.IsInRole(AuthHelper.Admin) || n.CreatedById == AuthHelper.GetUserId(User);


        [HttpPost]
        public async Task<IActionResult> CreateNotification([FromBody] NotificationDto request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Title))
            {
                return BadRequest(new { message = "Tiêu đề thông báo không được để trống!" });
            }

            try
            {
                // Tự động sinh mã NotificationCode nếu chưa có (TB001, TB002, ...)
                string code = request.NotificationCode ?? string.Empty;
                if (string.IsNullOrWhiteSpace(code))
                {
                    int maxNum = 0;
                    var existingCodes = await _context.Notifications
                        .Select(n => n.NotificationCode)
                        .Where(c => c != null && c.StartsWith("TB"))
                        .ToListAsync();

                    foreach (var c in existingCodes)
                    {
                        if (c != null && c.Length > 2 && int.TryParse(c.Substring(2), out int num))
                        {
                            if (num > maxNum) maxNum = num;
                        }
                    }

                    var maxId = await _context.Notifications.AnyAsync()
                        ? await _context.Notifications.MaxAsync(n => n.Id)
                        : 0;
                    if (maxId > maxNum) maxNum = maxId;

                    code = $"TB{(maxNum + 1):D3}";
                }

                var contentText = request.Content ?? string.Empty;
                var messageText = string.IsNullOrWhiteSpace(contentText) ? request.Title : contentText;

                var newNotification = new Notification
                {
                    NotificationCode = code,
                    Title = request.Title.Trim(),
                    Content = contentText,
                    Message = messageText,
                    TargetAudience = NotificationRules.Audience(request.TargetAudience),
                    SendDate = request.SendDate != default ? request.SendDate : DateTime.Now,
                    Status = "Chờ duyệt",
                    SentAt = request.SendDate != default ? request.SendDate : DateTime.Now,
                    CreatedById = AuthHelper.GetUserId(User)
                };

                _context.Notifications.Add(newNotification);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Tạo thông báo thành công!", notificationCode = code });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi khi lưu thông báo: " + ex.Message });
            }
        }

        // 3. PUT: api/canbo/notifications/{code} - Cập nhật thông báo
        [HttpPut("{code}")]
        public async Task<IActionResult> UpdateNotification(string code, [FromBody] NotificationDto request)
        {
            if (string.IsNullOrWhiteSpace(code) || request == null)
            {
                return BadRequest(new { message = "Dữ liệu không hợp lệ!" });
            }

            try
            {
                await using var transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
                var notif = await _context.Notifications
                    .FirstOrDefaultAsync(n => n.NotificationCode == code);

                // Thử tìm theo ID nếu code có dạng TB001
                if (notif == null && code.StartsWith("TB") && int.TryParse(code.Substring(2), out int parsedId))
                {
                    notif = await _context.Notifications.FindAsync(parsedId);
                }

                if (notif == null)
                {
                    return NotFound(new { message = $"Không tìm thấy thông báo có mã {code}!" });
                }

                if (LockedStatuses.Contains(notif.Status ?? ""))
                {
                    return Conflict(new { message = $"Thông báo đang ở trạng thái \"{notif.Status}\" (Admin đã xử lý), không thể sửa." });
                }

                if (!IsOwner(notif))
                {
                    return StatusCode(403, new { message = "Bạn chỉ được sửa / xóa thông báo do chính mình tạo!" });
                }
                if (string.IsNullOrWhiteSpace(request.Title))
                {
                    return BadRequest(new { message = "Tiêu đề thông báo không được để trống!" });
                }

                var contentText = request.Content ?? string.Empty;
                var messageText = string.IsNullOrWhiteSpace(contentText) ? request.Title : contentText;

                notif.Title = request.Title;
                notif.Content = contentText;
                notif.Message = messageText;
                notif.TargetAudience = NotificationRules.Audience(request.TargetAudience);
                notif.SendDate = request.SendDate != default ? request.SendDate : DateTime.Now;
                // Sửa lại thông báo bị từ chối => gửi lại cho Admin duyệt
                notif.Status = "Chờ duyệt";
                notif.ReviewNote = null;
                notif.SentAt = notif.SendDate;

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
                return Ok(new { message = "Cập nhật thông báo thành công!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi khi cập nhật thông báo: " + ex.Message });
            }
        }

        // 4. DELETE: api/canbo/notifications/{code} - Xóa thông báo
        [HttpDelete("{code}")]
        public async Task<IActionResult> DeleteNotification(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                return BadRequest(new { message = "Mã thông báo không hợp lệ!" });
            }

            try
            {
                await using var transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
                var notif = await _context.Notifications
                    .FirstOrDefaultAsync(n => n.NotificationCode == code);

                // Thử tìm theo ID nếu code có dạng TB001
                if (notif == null && code.StartsWith("TB") && int.TryParse(code.Substring(2), out int parsedId))
                {
                    notif = await _context.Notifications.FindAsync(parsedId);
                }

                if (notif == null)
                {
                    return NotFound(new { message = $"Không tìm thấy thông báo có mã {code}!" });
                }

                if (!IsOwner(notif))
                {
                    return StatusCode(403, new { message = "Bạn chỉ được sửa / xóa thông báo do chính mình tạo!" });
                }

                if (LockedStatuses.Contains(notif.Status ?? ""))
                {
                    return Conflict(new { message = $"Thông báo đang ở trạng thái \"{notif.Status}\" (Admin đã xử lý), không thể xóa." });
                }

                notif.Status = "Đã gỡ";
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
                return Ok(new { message = $"Đã rút thông báo: {code}" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi khi xóa thông báo: " + ex.Message });
            }
        }
    }
}
