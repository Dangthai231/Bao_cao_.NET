using EventManager.Api.Common;
using EventManager.Api.Data;
using EventManager.Api.DTOs.Reports;
using EventManager.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace EventManager.Api.Services
{
    /// <summary>Nghiệp vụ "Báo cáo thống kê": số sự kiện theo trạng thái, theo tháng, số người đăng ký và tham gia.</summary>
    public class ReportService
    {
        private readonly AppDbContext _context;

        public ReportService(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>Thống kê các sự kiện bắt đầu trong khoảng ngày (mặc định: cả năm hiện tại).</summary>
        public async Task<ReportDataDto> GetStatisticsAsync(CurrentUser user, DateTime? fromDate, DateTime? toDate)
        {
            int year = DateTime.Now.Year;
            var from = fromDate ?? new DateTime(year, 1, 1);
            var to = toDate?.Date.AddDays(1).AddTicks(-1) ?? new DateTime(year, 12, 31, 23, 59, 59); // tính hết ngày cuối

            var events = await StaffScope.ManagedEvents(_context, user)
                .Where(e => e.StartDate >= from && e.StartDate <= to)
                .Select(e => new Event { Id = e.Id, Status = e.Status, StartDate = e.StartDate, EndDate = e.EndDate })
                .ToListAsync();

            // Trạng thái tính theo thời gian, cùng quy tắc với Admin và Sinh viên
            var now = DateTime.Now;
            var statuses = events.Select(e => EventRules.GetDisplayStatus(e, now)).ToList();

            // Chỉ tính lượt đăng ký chưa hủy
            var eventIds = events.Select(e => e.Id).ToList();
            var participants = await _context.Participants
                .Where(p => eventIds.Contains(p.EventId) && p.ConfirmationStatus != RegistrationStatus.Cancelled)
                .ToListAsync();

            return new ReportDataDto
            {
                TotalEvents = events.Count,
                OngoingEvents = statuses.Count(s => s is EventDisplayStatus.Upcoming or EventDisplayStatus.Happening),
                CompletedEvents = statuses.Count(s => s == EventDisplayStatus.Finished),
                CancelledEvents = statuses.Count(s => s == EventDisplayStatus.Cancelled),
                TotalParticipants = participants.Count,
                AttendedParticipants = participants.Count(p => ParticipantRules.GetAttendance(p) == AttendanceStatus.Present),
                EventsByMonth = CountByMonth(events.Select(e => e.StartDate)),
                ParticipantsByMonth = CountByMonth(participants.Select(p => p.RegisteredAt))
            };
        }

        /// <summary>Đếm số ngày rơi vào từng tháng: { "T1": 3, "T2": 0, ..., "T12": 5 }.</summary>
        private static Dictionary<string, int> CountByMonth(IEnumerable<DateTime> dates)
        {
            var list = dates.ToList();
            return Enumerable.Range(1, 12).ToDictionary(m => $"T{m}", m => list.Count(d => d.Month == m));
        }
    }
}
