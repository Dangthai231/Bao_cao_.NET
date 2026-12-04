using EventManager.Api.Controllers.SinhVien;
using EventManager.Api.Controllers.Auth;
using Microsoft.AspNetCore.Authorization;
using EventManager.Api.Data;
using EventManager.Api.DTOs.Reports;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace EventManager.Api.Controllers.CanBo
{
    [Route("api/canbo/reports")]
    [Authorize(Roles = AuthHelper.CanBo + "," + AuthHelper.Admin)]
    [ApiController]
    public class ReportsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ReportsController(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// GET /api/canbo/reports/statistics?fromDate=2026-01-01&amp;toDate=2026-12-31
        /// Trả về dữ liệu thống kê để vẽ biểu đồ ở FE.
        /// </summary>
        [HttpGet("statistics")]
        [Permission("Lập báo cáo", Admin = "Báo cáo")]
        public async Task<IActionResult> GetStatistics(
            [FromQuery] DateTime? fromDate,
            [FromQuery] DateTime? toDate)
        {
            // Mặc định: năm hiện tại nếu không truyền filter
            var from = fromDate ?? new DateTime(DateTime.Now.Year, 1, 1);
            var to   = toDate   ?? new DateTime(DateTime.Now.Year, 12, 31, 23, 59, 59);

            // ── Sự kiện ──────────────────────────────────────────────
            var eventsQuery = AuthHelper.ManagedEvents(_context, User)
                .Where(e => e.StartDate >= from && e.StartDate <= to);

            // Chỉ SELECT các cột cần thiết để tránh lỗi khi DB chưa có cột mới
            var allEvents = await eventsQuery
                .Select(e => new { e.Id, e.Status, e.StartDate, e.EndDate })
                .ToListAsync();
            // Trạng thái tính theo thời gian, cùng quy tắc với phân hệ Sinh viên và Admin
            var now = DateTime.Now;
            var statuses = allEvents.Select(e => SinhVien.SinhVienHelper.GetDisplayStatus(
                new Models.Event { Status = e.Status, StartDate = e.StartDate, EndDate = e.EndDate }, now)).ToList();

            var total      = allEvents.Count;
            var ongoing    = statuses.Count(s => s == SinhVien.SinhVienHelper.EventUpcoming || s == SinhVien.SinhVienHelper.EventHappening);
            var completed  = statuses.Count(s => s == SinhVien.SinhVienHelper.EventFinished);
            var cancelled  = statuses.Count(s => s == SinhVien.SinhVienHelper.EventCancelled);

            // Số sự kiện theo tháng
            var eventsByMonth = Enumerable.Range(1, 12).ToDictionary(
                m => $"T{m}",
                m => allEvents.Count(e => e.StartDate.Month == m)
            );

            // ── Người tham gia ────────────────────────────────────────
            var eventIds = allEvents.Select(e => e.Id).ToList();

            var participants = await _context.Participants
                .Where(p => eventIds.Contains(p.EventId) && p.ConfirmationStatus != "Đã hủy") // bỏ lượt đã hủy
                .ToListAsync();

            var totalParticipants   = participants.Count;
            var attendedParticipants = participants.Count(p => SinhVienHelper.GetAttendanceStatus(p) == SinhVienHelper.AttendancePresent);

            // Người tham gia đăng ký theo tháng
            var participantsByMonth = Enumerable.Range(1, 12).ToDictionary(
                m => $"T{m}",
                m => participants.Count(p => p.RegisteredAt.Month == m)
            );

            var dto = new ReportDataDto
            {
                TotalEvents          = total,
                OngoingEvents        = ongoing,
                CompletedEvents      = completed,
                CancelledEvents      = cancelled,
                TotalParticipants    = totalParticipants,
                AttendedParticipants = attendedParticipants,
                EventsByMonth        = eventsByMonth,
                ParticipantsByMonth  = participantsByMonth,
            };

            return Ok(dto);
        }
    }
}
