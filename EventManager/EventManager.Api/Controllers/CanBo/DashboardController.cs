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

            var upcoming = await _context.Events.AsNoTracking()
                .Where(e => e.StartDate >= now && e.Status == "Ongoing")
                .OrderBy(e => e.StartDate)
                .Take(10)
                .ToListAsync();

            // Công việc chưa xong (bảng cong_viec của Cán bộ)
            int pendingTasksCount = await _context.CongViecs.CountAsync(t => t.TrangThai != "Hoàn thành");
            // Thông báo Cán bộ đã gửi nhưng Admin chưa duyệt / chưa đăng
            int pendingNotificationsCount = await _context.Notifications.CountAsync(n => n.Status == "Nháp" || n.Status == "Chờ duyệt" || n.Status == "Đã gửi");
            // Sinh viên đã đăng ký (chưa hủy) nhưng chưa được điểm danh — lấy từ bảng Participants dùng chung
            int unmarkedParticipantsCount = await _context.Participants.CountAsync(p =>
                p.ConfirmationStatus != "Đã hủy" && (p.AttendanceStatus == null || p.AttendanceStatus == "" || p.AttendanceStatus == "Chưa điểm danh"));
            // Chỉ thông báo Admin đã đăng mới là "đã đăng" (sinh viên nhìn thấy)
            int publishedNotifications = await _context.Notifications.CountAsync(n => n.Status == "Đã đăng");

            var summary = new DashboardSummaryDto
            {
                ActiveEvents = await _context.Events.CountAsync(e => e.Status == "Ongoing"),
                PendingTasks = pendingTasksCount,
                TotalParticipants = await _context.Participants.CountAsync(p => p.ConfirmationStatus != "Đã hủy"),
                EventDocuments = await _context.Documents.CountAsync(),
                SentNotifications = publishedNotifications,
                CompletedReports = await _context.Reports.CountAsync(r => r.IsCompleted),

                TotalAccounts = await _context.Users.CountAsync(),
                TotalEvents = await _context.Events.CountAsync(),
                UpcomingCount = await _context.Events.CountAsync(e => e.StartDate >= now && e.Status == "Ongoing"),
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
            var events = await _context.Events.AsNoTracking()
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
