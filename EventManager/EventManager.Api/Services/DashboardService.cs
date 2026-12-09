using EventManager.Api.Common;
using EventManager.Api.Data;
using EventManager.Api.DTOs;
using EventManager.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace EventManager.Api.Services
{
    /// <summary>Số liệu cho trang Tổng quan của Admin và Trang chủ của Cán bộ.</summary>
    public class DashboardService
    {
        private readonly AppDbContext _context;

        public DashboardService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<AdminDashboardDto> GetAdminDashboardAsync()
        {
            var events = await EventsByStatusAsync(_context.Events);

            return new AdminDashboardDto
            {
                TotalAccounts = await _context.Users.CountAsync(),
                TotalEvents = events.Count,
                UpcomingCount = CountUpcoming(events),
                PublishedNotifications = await _context.Notifications.CountAsync(n => n.Status == NotificationStatus.Published),
                PendingPlans = await _context.Plans.CountAsync(p => p.Status == PlanStatus.Pending),
                UpcomingEvents = events.Select(e => new AdminEventDto
                {
                    Id = e.Id,
                    Title = e.Title,
                    StartDate = e.StartDate,
                    EndDate = e.EndDate,
                    Status = e.Status,
                    DisplayStatus = EventRules.GetDisplayStatus(e, DateTime.Now),
                    Location = e.Location
                }).ToList()
            };
        }

        /// <summary>Trang chủ Cán bộ: chỉ tính các sự kiện cán bộ phụ trách (Admin xem tất cả).</summary>
        public async Task<DashboardSummaryDto> GetStaffSummaryAsync(CurrentUser user)
        {
            var events = StaffScope.ManagedEvents(_context, user);
            var participants = StaffScope.ManagedParticipants(_context, user);
            var eventList = await EventsByStatusAsync(events);

            // Đã đăng ký (chưa hủy) nhưng chưa được điểm danh
            int notMarked = await participants.CountAsync(p =>
                p.ConfirmationStatus != RegistrationStatus.Cancelled
                && (p.AttendanceStatus == AttendanceStatus.NotYet
                    || (!p.Attended && (p.AttendanceStatus == null || p.AttendanceStatus == ""))));

            // Thông báo đã đăng cho cán bộ (lọc đối tượng trên bộ nhớ vì có tên đối tượng cũ cần chuẩn hóa)
            var audiences = await _context.Notifications.AsNoTracking()
                .Where(n => n.Status == NotificationStatus.Published)
                .Select(n => n.TargetAudience)
                .ToListAsync();

            return new DashboardSummaryDto
            {
                TotalAccounts = await _context.Users.CountAsync(),
                TotalEvents = eventList.Count,
                UpcomingCount = CountUpcoming(eventList),
                PublishedNotifications = audiences.Count(NotificationRules.IsForStaff),
                UnmarkedParticipantsCount = notMarked,
                UpcomingEvents = eventList.Select(ToStaffEventDto).ToList()
            };
        }

        public async Task<List<CanBoDashboardEventDto>> GetStaffEventsAsync(CurrentUser user)
        {
            var events = await StaffScope.ManagedEvents(_context, user).AsNoTracking()
                .OrderByDescending(e => e.StartDate)
                .ToListAsync();
            return events.Select(ToStaffEventDto).ToList();
        }

        /// <summary>
        /// Bảng "Tình hình sự kiện": đủ mọi sự kiện (khớp với trang Quản lý sự kiện), xếp theo trạng thái
        /// Đang diễn ra → Sắp diễn ra (gần nhất trước) → Đã kết thúc → Đã hủy (mới nhất trước).
        /// Trạng thái hiển thị dùng chung EventRules.GetDisplayStatus nên số liệu ở mọi trang giống nhau.
        /// </summary>
        private static async Task<List<Event>> EventsByStatusAsync(IQueryable<Event> events)
        {
            var now = DateTime.Now;
            var all = await events.AsNoTracking()
                .Select(e => new Event
                {
                    Id = e.Id, Title = e.Title, StartDate = e.StartDate, EndDate = e.EndDate,
                    Status = e.Status, Location = e.Location, MaxParticipants = e.MaxParticipants
                })
                .ToListAsync();

            List<Event> Group(string displayStatus, bool newestFirst)
            {
                var group = all.Where(e => EventRules.GetDisplayStatus(e, now) == displayStatus);
                return (newestFirst ? group.OrderByDescending(e => e.StartDate) : group.OrderBy(e => e.StartDate)).ToList();
            }

            return Group(EventDisplayStatus.Happening, newestFirst: false)
                .Concat(Group(EventDisplayStatus.Upcoming, newestFirst: false))
                .Concat(Group(EventDisplayStatus.Finished, newestFirst: true))
                .Concat(Group(EventDisplayStatus.Cancelled, newestFirst: true))
                .ToList();
        }

        /// <summary>Số sự kiện "Sắp diễn ra" — cùng quy tắc với cột Trạng thái và thẻ ở trang Quản lý sự kiện.</summary>
        private static int CountUpcoming(List<Event> events)
        {
            var now = DateTime.Now;
            return events.Count(e => EventRules.GetDisplayStatus(e, now) == EventDisplayStatus.Upcoming);
        }

        private static CanBoDashboardEventDto ToStaffEventDto(Event e) => new()
        {
            Id = e.Id,
            Title = e.Title,
            StartDate = e.StartDate,
            EndDate = e.EndDate,
            Status = e.Status,
            DisplayStatus = EventRules.GetDisplayStatus(e, DateTime.Now),
            Location = e.Location,
            MaxParticipants = e.MaxParticipants
        };
    }
}
