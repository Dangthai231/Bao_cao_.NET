using EventManager.Api.Common;
using EventManager.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventManager.Api.Controllers.CanBo
{
    /// <summary>API Cán bộ xem thông báo. Nghiệp vụ nằm trong NotificationService.</summary>
    [Route("api/canbo/notifications")]
    [ApiController]
    [Authorize(Roles = Roles.CanBoOrAdmin)]
    public class NotificationsController : ControllerBase
    {
        private readonly NotificationService _notifications;

        public NotificationsController(NotificationService notifications)
        {
            _notifications = notifications;
        }

        // GET: api/canbo/notifications
        [HttpGet]
        public async Task<IActionResult> GetNotifications()
            => Ok(await _notifications.GetForStaffAsync(User.ToCurrentUser()));
    }
}
