using EventManager.Api.Controllers.Auth;
using EventManager.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventManager.Api.Controllers.SinhVien
{
    /// <summary>
    /// Sinh viên xem thông báo. Chỉ hiện thông báo Cán bộ đã gửi và Admin đã duyệt + đăng ("Đã đăng"),
    /// dành cho sinh viên / tất cả người tham gia / toàn trường.
    /// </summary>
    [Route("api/sinhvien/notifications")]
    [Authorize(Roles = AuthHelper.SinhVien)]
    [ApiController]
    public class StudentNotificationsController : SinhVienControllerBase
    {
        private static readonly string[] StudentAudiences = { "Tất cả người tham gia", "Sinh viên", "Toàn trường", "" };
        private readonly AppDbContext _context;

        public StudentNotificationsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/sinhvien/notifications
        [HttpGet]
        public async Task<IActionResult> GetPublished()
        {
            var published = await _context.Notifications.AsNoTracking()
                .Where(n => n.Status == "Đã đăng")
                .OrderByDescending(n => n.SendDate)
                .ToListAsync();
            // Lọc đối tượng nhận trên bộ nhớ (danh sách thông báo nhỏ)
            var list = published
                .Where(n => StudentAudiences.Contains(n.TargetAudience ?? ""))
                .Select(n => new
                {
                    n.Id,
                    Code = n.NotificationCode,
                    Title = n.Title ?? n.Message,
                    Content = string.IsNullOrEmpty(n.Content) ? n.Message : n.Content,
                    n.TargetAudience,
                    n.SendDate
                })
                .ToList();
            return Ok(list);
        }
    }
}
