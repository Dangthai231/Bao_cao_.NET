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

            int pendingTasksCount = await _context.CongViecs.CountAsync(t => t.TrangThai != "Hoàn thành");
            int pendingNotificationsCount = await _context.Notifications.CountAsync(n => n.Status == "Nháp" || n.Status == "Chờ duyệt");
            int unmarkedParticipantsCount = await _context.DangKySuKiens.CountAsync(d => d.TrangThai == "Đã đăng ký");
            int publishedNotifications = await _context.Notifications.CountAsync(n => n.Status == "Đã đăng" || n.Status == "Đã gửi");

            var summary = new DashboardSummaryDto
            {
                ActiveEvents = await _context.Events.CountAsync(e => e.Status == "Ongoing"),
                PendingTasks = await _context.Events.CountAsync(e => e.Status == "Completed"),
                TotalParticipants = await _context.Participants.CountAsync(),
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
