using EventManager.Api.Controllers.SinhVien;
using EventManager.Api.Data;
using EventManager.Api.DTOs;
using EventManager.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventManager.Api.Controllers.Admin
{
    /// <summary>
    /// Báo cáo tổng hợp cho Admin
    /// </summary>
    [Route("api/admin/reports")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminReportsController : AdminControllerBase
    {
        public AdminReportsController(AppDbContext context) : base(context)
        {
        }

        protected override string? RequiredPermission => AdminHelper.PermReports;

        // GET: api/admin/reports
        [HttpGet]
        public async Task<IActionResult> GetReport()
        {
            // Chỉ lấy các cột cần dùng (đủ để SinhVienHelper.GetAttendanceStatus tính trạng thái điểm danh)
            var participants = await _context.Participants.AsNoTracking()
                .Where(p => p.ConfirmationStatus != AdminHelper.RegistrationCancelled)
                .Select(p => new Participant { EventId = p.EventId, Attended = p.Attended, AttendanceStatus = p.AttendanceStatus })
                .ToListAsync();
            var events = await _context.Events.AsNoTracking()
                .Select(e => new { e.Id, e.Title, e.MaxParticipants, e.StartDate })
                .ToListAsync();
            var registrationsByEvent = participants.GroupBy(p => p.EventId).ToDictionary(g => g.Key, g => g.Count());
            var ratings = await _context.EventFeedbacks.AsNoTracking().Select(f => f.Rating).ToListAsync();

            var report = new AdminReportDto
            {
                Registered = participants.Count,
                Attended = participants.Count(p => SinhVienHelper.GetAttendanceStatus(p) == SinhVienHelper.AttendancePresent),
                Absent = participants.Count(p => SinhVienHelper.GetAttendanceStatus(p) == SinhVienHelper.AttendanceAbsent),
                AverageRating = ratings.Count == 0 ? 0 : Math.Round(ratings.Average(), 1)
            };

            // Số sự kiện trong 6 tháng gần nhất
            var firstMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-5);
            for (int i = 0; i < 6; i++)
            {
                var from = firstMonth.AddMonths(i);
                var to = from.AddMonths(1);
                report.Months.Add(new AdminMonthDto
                {
                    Month = from.ToString("MM/yyyy"),
                    Count = events.Count(e => e.StartDate >= from && e.StartDate < to)
                });
            }

            // Top 5 sự kiện có nhiều lượt đăng ký nhất
            report.TopEvents = events
                .Select(e => new AdminTopEventDto
                {
                    Title = e.Title,
                    MaxParticipants = e.MaxParticipants,
                    Count = registrationsByEvent.GetValueOrDefault(e.Id)
                })
                .OrderByDescending(x => x.Count)
                .Take(5)
                .ToList();

            // Số tài khoản theo vai trò
            report.Roles = await _context.Users
                .GroupBy(u => u.Role)
                .Select(g => new AdminRoleCountDto { Role = g.Key, Count = g.Count() })
                .ToListAsync();

            return Ok(report);
        }
    }
}
