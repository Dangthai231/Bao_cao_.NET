using EventManager.Api.Common;
using EventManager.Api.Data;
using EventManager.Api.Models;

namespace EventManager.Api.Services
{
    /// <summary>
    /// Phạm vi dữ liệu của Cán bộ: chỉ thấy sự kiện mình phụ trách (Admin thấy tất cả).
    /// Dùng chung cho điểm danh, tài liệu, thống kê, trang chủ cán bộ.
    /// </summary>
    public static class StaffScope
    {
        public static IQueryable<Event> ManagedEvents(AppDbContext context, CurrentUser user)
        {
            if (user.IsAdmin) return context.Events;
            return context.Events.Where(e => e.ManagerId == user.Id);
        }

        public static IQueryable<Participant> ManagedParticipants(AppDbContext context, CurrentUser user)
        {
            var events = ManagedEvents(context, user);
            return context.Participants.Where(p => events.Any(e => e.Id == p.EventId));
        }
    }
}
