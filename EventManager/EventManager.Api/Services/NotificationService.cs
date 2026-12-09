using EventManager.Api.Common;
using EventManager.Api.Data;
using EventManager.Api.DTOs;
using EventManager.Api.Errors;
using EventManager.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace EventManager.Api.Services
{
    /// <summary>
    /// Nghiệp vụ "Thông báo": Admin đăng (hiển thị ngay), sửa, gỡ;
    /// Cán bộ và Sinh viên xem các thông báo đã đăng dành cho mình.
    /// </summary>
    public class NotificationService
    {
        private readonly AppDbContext _context;

        public NotificationService(AppDbContext context)
        {
            _context = context;
        }

        // ───────────── Admin ─────────────

        public async Task<List<AdminNotificationDto>> SearchForAdminAsync(string? keyword, string? status)
        {
            var query = _context.Notifications.AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(keyword))
                query = query.Where(n => (n.Title != null && n.Title.Contains(keyword))
                                      || (n.NotificationCode != null && n.NotificationCode.Contains(keyword)));

            var notifications = await query.OrderByDescending(n => n.SendDate).ToListAsync();
            var userNames = await GetUserNamesAsync();

            return notifications
                .Where(n => string.IsNullOrWhiteSpace(status) || NotificationRules.DisplayStatus(n.Status) == status)
                .Select(n => new AdminNotificationDto
                {
                    Id = n.Id,
                    NotificationCode = GetCode(n),
                    Title = string.IsNullOrWhiteSpace(n.Title) ? n.Message : n.Title,
                    Content = n.Content,
                    TargetAudience = NotificationRules.Audience(n.TargetAudience),
                    Status = NotificationRules.DisplayStatus(n.Status),
                    SendDate = n.SendDate,
                    CreatorName = userNames.GetValueOrDefault(n.CreatedById)
                }).ToList();
        }

        /// <summary>Tạo thông báo và đăng ngay. Trả về mã thông báo (TBxxx).</summary>
        public async Task<string> CreateAsync(AdminNotificationRequest request, int adminId)
        {
            CheckRequest(request);

            var notification = new Notification
            {
                NotificationCode = null, // có mã sau khi lưu (cần Id); null không vi phạm chỉ mục UNIQUE
                Status = NotificationStatus.Published,
                CreatedById = adminId,
                SendDate = DateTime.Now,
                SentAt = DateTime.Now
            };
            CopyToNotification(request, notification);
            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();

            // Mã sinh theo Id vừa tạo nên không bao giờ trùng (cách làm giống mã người tham gia TGxxx)
            notification.NotificationCode = $"TB{notification.Id:D3}";
            await _context.SaveChangesAsync();
            return notification.NotificationCode;
        }

        public async Task UpdateAsync(int id, AdminNotificationRequest request)
        {
            var notification = await _context.Notifications.FindAsync(id) ?? throw AppException.NotFound();
            if (NotificationRules.DisplayStatus(notification.Status) == NotificationStatus.Removed)
                throw AppException.WrongState(notification.Status);
            CheckRequest(request);

            CopyToNotification(request, notification);
            await _context.SaveChangesAsync();
        }

        /// <summary>Gỡ thông báo đã đăng (Cán bộ và Sinh viên không còn thấy).</summary>
        public async Task WithdrawAsync(int id)
        {
            var notification = await _context.Notifications.FindAsync(id) ?? throw AppException.NotFound();
            if (notification.Status != NotificationStatus.Published)
                throw AppException.WrongState(notification.Status);

            notification.Status = NotificationStatus.Removed;
            await _context.SaveChangesAsync();
        }

        // ───────────── Cán bộ ─────────────

        /// <summary>Thông báo cán bộ được xem: của chính mình, hoặc đã đăng cho "Tất cả"/"Cán bộ". Admin xem hết.</summary>
        public async Task<List<NotificationDto>> GetForStaffAsync(CurrentUser user)
        {
            var notifications = await _context.Notifications.AsNoTracking()
                .OrderByDescending(n => n.SendDate)
                .ThenByDescending(n => n.Id)
                .ToListAsync();
            var userNames = await GetUserNamesAsync();

            return notifications
                .Where(n => user.IsAdmin
                         || n.CreatedById == user.Id
                         || (n.Status == NotificationStatus.Published && NotificationRules.IsForStaff(n.TargetAudience)))
                .Select(n => new NotificationDto
                {
                    Id = n.Id,
                    NotificationCode = GetCode(n),
                    Title = n.Title ?? n.Message ?? string.Empty,
                    Content = n.Content ?? n.Message ?? string.Empty,
                    TargetAudience = NotificationRules.Audience(n.TargetAudience),
                    SendDate = n.SendDate != default ? n.SendDate : n.SentAt,
                    Status = NotificationRules.DisplayStatus(n.Status),
                    CreatedById = n.CreatedById,
                    CreatedByName = userNames.GetValueOrDefault(n.CreatedById),
                    IsMine = n.CreatedById == user.Id
                }).ToList();
        }

        // ───────────── Sinh viên ─────────────

        /// <summary>Thông báo đã đăng dành cho "Tất cả" hoặc "Sinh viên".</summary>
        public async Task<List<StudentNotificationDto>> GetForStudentsAsync()
        {
            var published = await _context.Notifications.AsNoTracking()
                .Where(n => n.Status == NotificationStatus.Published)
                .OrderByDescending(n => n.SendDate)
                .ToListAsync();

            return published
                .Where(n => NotificationRules.IsForStudents(n.TargetAudience))
                .Select(n => new StudentNotificationDto
                {
                    Id = n.Id,
                    Code = n.NotificationCode,
                    Title = n.Title ?? n.Message,
                    Content = string.IsNullOrEmpty(n.Content) ? n.Message : n.Content,
                    TargetAudience = NotificationRules.Audience(n.TargetAudience),
                    SendDate = n.SendDate
                }).ToList();
        }

        // ───────────── Hàm phụ ─────────────

        private static void CheckRequest(AdminNotificationRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Title) || string.IsNullOrWhiteSpace(request.Content))
                throw AppException.BadRequest("Vui lòng nhập tiêu đề và nội dung thông báo.");
        }

        private static void CopyToNotification(AdminNotificationRequest request, Notification notification)
        {
            notification.Title = request.Title.Trim();
            notification.Content = request.Content.Trim();
            notification.Message = notification.Content;
            notification.TargetAudience = NotificationRules.Audience(request.TargetAudience);
        }

        private static string GetCode(Notification n)
            => string.IsNullOrWhiteSpace(n.NotificationCode) ? $"TB{n.Id:D3}" : n.NotificationCode;

        private Task<Dictionary<int, string>> GetUserNamesAsync()
            => _context.Users.AsNoTracking().ToDictionaryAsync(u => u.Id, u => u.FullName ?? u.Username);
    }
}
