using System;
using System.Collections.Generic;

namespace EventManager.Api.DTOs
{
    // ==========================================
    // DỮ LIỆU GỬI LÊN (REQUEST)
    // ==========================================

    public class AdminAccountRequest
    {
        public string Username { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? ClassName { get; set; }
        public string? StudentCode { get; set; }
        public string? Password { get; set; }
    }

    public class AdminLockRequest
    {
        public bool IsActive { get; set; }
    }

    /// <summary>Đối tượng nhận khi đăng thông báo: Tất cả / Cán bộ / Sinh viên (bắt buộc chọn).</summary>
    public class PublishNotificationRequest
    {
        public string? TargetAudience { get; set; }
    }


    public class AdminReviewRequest
    {
        public bool Approved { get; set; }
        public string? Reason { get; set; }
    }

    public class AdminEventRequest
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Location { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int MaxParticipants { get; set; }
        public string Status { get; set; } = "Ongoing";
    }

    public class AdminAssignRequest
    {
        public int ManagerId { get; set; }
    }

    public class AdminNotificationRequest
    {
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string? TargetAudience { get; set; }
    }

    // ==========================================
    // DỮ LIỆU TRẢ VỀ (RESPONSE)
    // ==========================================

    public class AdminAccountDto
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string? FullName { get; set; }
        public string Role { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? ClassName { get; set; }
        public string? StudentCode { get; set; }
        public bool IsActive { get; set; }
    }

    public class AdminEventDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Location { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public int MaxParticipants { get; set; }
        public int? ManagerId { get; set; }
        public string? ManagerName { get; set; }
        public int RegisteredCount { get; set; }
        /// <summary>Trạng thái theo thời gian, dùng chung 3 phân hệ: Sắp diễn ra / Đang diễn ra / Đã kết thúc / Đã hủy</summary>
        public string DisplayStatus { get; set; } = string.Empty;
    }

    public class AdminParticipantDto
    {
        public string? Code { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? Confirmation { get; set; }
        public string? Attendance { get; set; }
    }

    public class AdminProgressDto
    {
        public int EventId { get; set; }
        public string EventTitle { get; set; } = string.Empty;
        public int? MaxParticipants { get; set; }
        public int Registered { get; set; }
        public int Cancelled { get; set; }
        public int Attended { get; set; }
        public int Absent { get; set; }
        public int NotMarked { get; set; }
        /// <summary>Tỉ lệ có mặt (%) trên số đăng ký còn hiệu lực</summary>
        public int Progress { get; set; }
        public List<AdminParticipantDto> Participants { get; set; } = new List<AdminParticipantDto>();
    }

    public class AdminPlanDto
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

    public class AdminNotificationDto
    {
        public int Id { get; set; }
        public string? NotificationCode { get; set; }
        public string? Title { get; set; }
        public string? Content { get; set; }
        public string? TargetAudience { get; set; }
        public string? Status { get; set; }
        public DateTime SendDate { get; set; }
        public string? CreatorName { get; set; }
    }

    public class AdminDashboardDto
    {
        public int TotalAccounts { get; set; }
        public int TotalEvents { get; set; }
        public int UpcomingCount { get; set; }
        public int PublishedNotifications { get; set; }
        public int PendingPlans { get; set; }
        /// <summary>Bảng sự kiện ở trang Tổng quan: mọi sự kiện, xếp theo trạng thái (xem DashboardService.EventsByStatusAsync).</summary>
        public List<AdminEventDto> UpcomingEvents { get; set; } = new List<AdminEventDto>();
    }

}
