using System;

namespace EventManager.UI.Models
{
    public class NotificationDto
    {
        public int Id { get; set; }
        public string? NotificationCode { get; set; } = string.Empty; // Mã (VD: TB001)
        public string Title { get; set; } = string.Empty;             // Tiêu đề
        public string? Content { get; set; } = string.Empty;          // Nội dung
        public string? TargetAudience { get; set; } = string.Empty;   // Đối tượng
        public DateTime SendDate { get; set; } = DateTime.Now;        // Ngày gửi
        public string? Status { get; set; } = string.Empty;           // Trạng thái (Đã đăng/Đã gỡ)
        public int CreatedById { get; set; }                          // Id người tạo
        public string? CreatedByName { get; set; }                    // Tên người tạo
        public bool IsMine { get; set; }                              // Thuộc tài khoản đang đăng nhập
    }
}
