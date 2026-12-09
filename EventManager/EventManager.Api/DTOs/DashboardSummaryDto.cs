using System;
using System.Collections.Generic;

namespace EventManager.Api.DTOs
{
    public class CanBoDashboardEventDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string Status { get; set; } = string.Empty;
        /// <summary>Trạng thái theo thời gian: Sắp diễn ra / Đang diễn ra / Đã kết thúc / Đã hủy</summary>
        public string DisplayStatus { get; set; } = string.Empty;
        public string? Location { get; set; }
        public int MaxParticipants { get; set; }
    }

    public class DashboardSummaryDto
    {
        public int TotalAccounts { get; set; }
        public int TotalEvents { get; set; }
        public int UpcomingCount { get; set; }
        public int PublishedNotifications { get; set; }
        public int UnmarkedParticipantsCount { get; set; }
        /// <summary>Bảng sự kiện ở Trang chủ: mọi sự kiện cán bộ phụ trách, xếp theo trạng thái (xem DashboardService.EventsByStatusAsync).</summary>
        public List<CanBoDashboardEventDto> UpcomingEvents { get; set; } = new();
    }
}
