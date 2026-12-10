using System;
using System.Collections.Generic;

namespace EventManager.UI.Models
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

    /// <summary>
    /// Tương ứng với DashboardSummaryDto ở BE
    /// </summary>
    public class DashboardSummaryDto
    {
        public int TotalAccounts { get; set; }
        public int TotalEvents { get; set; }
        public int UpcomingCount { get; set; }
        public int PublishedNotifications { get; set; }
        public int UnmarkedParticipantsCount { get; set; }
        public List<CanBoDashboardEventDto> UpcomingEvents { get; set; } = new();
    }

    /// <summary>Kế hoạch sự kiện do Cán bộ lập, gửi Admin duyệt (api/canbo/plans)</summary>
    public class CanBoPlanDto
    {
        public int Id { get; set; }
        public string PlanName { get; set; } = string.Empty;
        public string Objective { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public DateTime StartDate { get; set; } = DateTime.Today;
        public DateTime EndDate { get; set; } = DateTime.Today;
        public decimal Budget { get; set; }
        public int MaxParticipants { get; set; } // 0 = không giới hạn
        public string Status { get; set; } = string.Empty;
        public string ReviewNote { get; set; }
        public int? EventId { get; set; }
        public string EventTitle { get; set; } = string.Empty;
    }

    /// <summary>Sự kiện Admin giao cho cán bộ, còn lập kế hoạch được.</summary>
    public class AssignedEventDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public override string ToString() => $"{Title} ({StartDate:dd/MM/yyyy})";
    }
}
