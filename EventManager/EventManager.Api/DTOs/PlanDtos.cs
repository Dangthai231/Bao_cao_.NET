namespace EventManager.Api.DTOs
{
    /// <summary>Dữ liệu Cán bộ gửi lên khi lập / sửa kế hoạch.</summary>
    public class PlanRequest
    {
        public string PlanName { get; set; } = string.Empty;
        public string Objective { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal Budget { get; set; }
        public int MaxParticipants { get; set; } // 0 = không giới hạn
    }

    /// <summary>Kế hoạch hiển thị cho Cán bộ, kèm kết quả duyệt.</summary>
    public class StaffPlanDto
    {
        public int Id { get; set; }
        public string PlanName { get; set; } = string.Empty;
        public string Objective { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal Budget { get; set; }
        public int MaxParticipants { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? ReviewNote { get; set; }
        public int? EventId { get; set; }
        public string EventTitle { get; set; } = string.Empty;
    }
}
