using System;

namespace EventManager.Api.DTOs
{
    internal static class NotificationRules
    {
        internal static string DisplayStatus(string? status) => status?.Trim() switch
        {
            "Đã đăng" => "Đã đăng",
            "Từ chối" => "Từ chối",
            "Đã gỡ" or "Đã hủy" => "Đã gỡ",
            _ => "Chờ duyệt"
        };

        internal static string Audience(string? audience) => audience?.Trim() switch
        {
            null or "" or "Toàn trường" or "Tất cả người tham gia" => "Tất cả",
            "CanBo" or "Cán bộ phụ trách sự kiện" or "Cán bộ sự kiện" or "Ban tổ chức" => "Cán bộ",
            "SinhVien" => "Sinh viên",
            _ => audience.Trim()
        };
    }

    public class NotificationDto
    {
        public int Id { get; set; }
        public string? NotificationCode { get; set; } = string.Empty; // Mã (VD: TB001)
        public string Title { get; set; } = string.Empty;             // Tiêu đề
        public string? Content { get; set; } = string.Empty;          // Nội dung
        public string? TargetAudience { get; set; } = string.Empty;   // Đối tượng
        public DateTime SendDate { get; set; } = DateTime.Now;        // Ngày gửi
        public string? Status { get; set; } = string.Empty;           // Trạng thái (Chờ duyệt/Đã đăng/Từ chối/Đã gỡ)
        public string? ReviewNote { get; set; }                       // Ghi chú duyệt / từ chối từ Admin
        public int CreatedById { get; set; }                          // Id người tạo
        public string? CreatedByName { get; set; }                    // Tên người tạo
        public bool IsMine { get; set; }                              // Thuộc tài khoản đang đăng nhập
    }
}
