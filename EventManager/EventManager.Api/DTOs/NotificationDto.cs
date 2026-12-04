using System;
using System.Linq;
using System.Threading.Tasks;
using EventManager.Api.Data;
using EventManager.Api.Models;
using Microsoft.EntityFrameworkCore;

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

        /// <summary>Sinh mã TBxxx tiếp theo (dùng chung cho Admin và Cán bộ)</summary>
        internal static async Task<string> NextCodeAsync(AppDbContext context)
        {
            var codes = await context.Notifications.AsNoTracking()
                .Where(n => n.NotificationCode != null && n.NotificationCode.StartsWith("TB"))
                .Select(n => n.NotificationCode!)
                .ToListAsync();
            int max = 0;
            foreach (var code in codes)
                if (code.Length > 2 && int.TryParse(code.Substring(2), out int number) && number > max) max = number;
            int maxId = await context.Notifications.AnyAsync() ? await context.Notifications.MaxAsync(n => n.Id) : 0;
            return $"TB{Math.Max(max, maxId) + 1:D3}";
        }

        /// <summary>
        /// Lưu thông báo mới với mã tự sinh. Mã có unique index: nếu hai người tạo cùng lúc
        /// được sinh lần lượt dưới khóa GET_LOCK; nếu vẫn trùng thì sinh lại (tối đa 5 lần).
        /// </summary>
        internal static async Task AddWithNewCodeAsync(AppDbContext context, Notification notification)
        {
            context.Notifications.Add(notification);
            await DbLocks.RunAsync(context, "eventmanager_notification_code", async () =>
            {
                for (int attempt = 1; ; attempt++)
                {
                    notification.NotificationCode = await NextCodeAsync(context);
                    try
                    {
                        await context.SaveChangesAsync();
                        return true;
                    }
                    catch (DbUpdateException) when (attempt < 5)
                    {
                    }
                }
            });
        }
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
