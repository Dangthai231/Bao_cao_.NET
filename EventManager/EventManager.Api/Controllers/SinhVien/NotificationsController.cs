using EventManager.Api.Common;
using EventManager.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventManager.Api.Controllers.SinhVien
{
    /// <summary>API Sinh viên xem thông báo đã đăng. Nghiệp vụ nằm trong NotificationService.</summary>
    [Route("api/sinhvien/notifications")]
    [ApiController]
    [Authorize(Roles = Roles.SinhVien)]
    public class StudentNotificationsController : ControllerBase
    {
        private readonly NotificationService _notifications;

        public StudentNotificationsController(NotificationService notifications)
        {
            _notifications = notifications;
        }

        // GET: api/sinhvien/notifications
        [HttpGet]
        public async Task<IActionResult> GetPublished()
            => Ok(await _notifications.GetForStudentsAsync());
    }
}
