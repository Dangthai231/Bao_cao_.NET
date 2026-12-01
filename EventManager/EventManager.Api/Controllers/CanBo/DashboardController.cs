using EventManager.Api.Controllers.Auth;
using Microsoft.AspNetCore.Authorization;
using EventManager.Api.Data;
using EventManager.Api.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace EventManager.Api.Controllers.CanBo
{
    [Route("api/canbo/dashboard")]
    [Authorize(Roles = AuthHelper.CanBo + "," + AuthHelper.Admin)]
    [ApiController]
    [Permission]
    public class DashboardController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DashboardController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("summary")]
        public async Task<IActionResult> GetSummary()
        {
            var now = DateTime.Now;
            var events = AuthHelper.ManagedEvents(_context, User);
            var participants = _context.Participants.Where(p => events.Any(e => e.Id == p.EventId));
            int userId = AuthHelper.GetUserId(User);
            var ownNotifications = _context.Notifications.Where(n => n.CreatedById == userId);

            var upcoming = await events.AsNoTracking()
                .Where(e => e.StartDate >= now && e.Status == "Ongoing")
                .OrderBy(e => e.StartDate)
                .Take(10)
                .ToListAsync();

            // Công việc chưa xong (bảng cong_viec của Cán bộ)
            int pendingTasksCount = await AuthHelper.ManagedTasks(_context, User).CountAsync(t => t.TrangThai != "Hoàn thành");
            // Thông báo Cán bộ đã gửi nhưng Admin chưa duyệt / chưa đăng
            var ownStatuses = await ownNotifications.Select(n => n.Status).ToListAsync();
            int pendingNotificationsCount = ownStatuses.Count(status => NotificationRules.DisplayStatus(status) == "Chờ duyệt");
            // Sinh viên đã đăng ký (chưa hủy) nhưng chưa được điểm danh — lấy từ bảng Participants dùng chung
            int unmarkedParticipantsCount = await participants.CountAsync(p =>
                p.ConfirmationStatus != "Đã hủy" && (p.AttendanceStatus == "Chưa điểm danh" || (!p.Attended && (p.AttendanceStatus == null || p.AttendanceStatus == ""))));
            // Chỉ thông báo Admin đã đăng mới là "đã đăng" (sinh viên nhìn thấy)
            int publishedNotifications = ownStatuses.Count(status => status == "Đã đăng");

            var summary = new DashboardSummaryDto
            {
                // Sự kiện chưa kết thúc (sắp / đang diễn ra) theo cùng quy tắc với phân hệ Sinh viên
                ActiveEvents = (await events.AsNoTracking().Where(e => e.Status == "Ongoing").ToListAsync())
                    .Count(e => SinhVien.SinhVienHelper.GetDisplayStatus(e, now) is SinhVien.SinhVienHelper.EventUpcoming or SinhVien.SinhVienHelper.EventHappening),
                PendingTasks = pendingTasksCount,
                TotalParticipants = await participants.CountAsync(p => p.ConfirmationStatus != "Đã hủy"),
                EventDocuments = await _context.Documents.CountAsync(),
                SentNotifications = publishedNotifications,
                CompletedReports = await _context.Reports.CountAsync(r => r.IsCompleted),

                TotalAccounts = await _context.Users.CountAsync(),
                TotalEvents = await events.CountAsync(),
                UpcomingCount = await events.CountAsync(e => e.StartDate >= now && e.Status == "Ongoing"),
                PublishedNotifications = publishedNotifications,
                PendingTasksCount = pendingTasksCount,
                PendingNotificationsCount = pendingNotificationsCount,
                UnmarkedParticipantsCount = unmarkedParticipantsCount,
                UpcomingEvents = upcoming.Select(e => new CanBoDashboardEventDto
                {
                    Id = e.Id,
                    Title = e.Title,
                    StartDate = e.StartDate,
                    EndDate = e.EndDate,
                    Status = e.Status,
                    Location = e.Location,
                    MaxParticipants = e.MaxParticipants
                }).ToList()
            };

            return Ok(summary);
        }

        [HttpGet("events")]
        public async Task<IActionResult> GetAllEvents()
        {
            var events = await AuthHelper.ManagedEvents(_context, User).AsNoTracking()
                .OrderByDescending(e => e.StartDate)
                .ToListAsync();

            var result = events.Select(e => new CanBoDashboardEventDto
            {
                Id = e.Id,
                Title = e.Title,
                StartDate = e.StartDate,
                EndDate = e.EndDate,
                Status = e.Status,
                Location = e.Location,
                MaxParticipants = e.MaxParticipants
            }).ToList();

            return Ok(result);
        }
    }
}
