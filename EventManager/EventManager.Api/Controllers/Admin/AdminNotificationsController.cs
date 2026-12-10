using EventManager.Api.Common;
using EventManager.Api.DTOs;
using EventManager.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventManager.Api.Controllers.Admin
{
    /// <summary>API "Quản lý thông báo" của Admin. Nghiệp vụ nằm trong NotificationService.</summary>
    [Route("api/admin/notifications")]
    [ApiController]
    [Authorize(Roles = Roles.Admin)]
    public class AdminNotificationsController : ControllerBase
    {
        private readonly NotificationService _notifications;

        public AdminNotificationsController(NotificationService notifications)
        {
            _notifications = notifications;
        }

        // GET: api/admin/notifications?q=hội thảo&status=Đã đăng
        [HttpGet]
        public async Task<IActionResult> GetNotifications(string? q = null, string? status = null)
            => Ok(await _notifications.SearchForAdminAsync(q, status));

        // POST: api/admin/notifications - Tạo thông báo ở trạng thái "Chưa đăng"
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] AdminNotificationRequest request)
        {
            string code = await _notifications.CreateAsync(request, User.GetUserId());
            return Ok(new { message = $"Đã lưu thông báo {code} ở trạng thái \"Chưa đăng\".\nBấm \"Đăng\" để Cán bộ / Sinh viên nhìn thấy." });
        }

        // PUT: api/admin/notifications/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] AdminNotificationRequest request)
        {
            await _notifications.UpdateAsync(id, request);
            return Ok(new { message = "Cập nhật thông báo thành công!" });
        }

        // PUT: api/admin/notifications/5/publish - Đăng thông báo "Chưa đăng" đến đối tượng Admin chọn
        [HttpPut("{id:int}/publish")]
        public async Task<IActionResult> Publish(int id, [FromBody] PublishNotificationRequest? request)
        {
            string audience = await _notifications.PublishAsync(id, request?.TargetAudience);
            return Ok(new { message = $"Đã đăng thông báo đến: {audience}." });
        }

        // PUT: api/admin/notifications/5/withdraw - Gỡ thông báo
        [HttpPut("{id:int}/withdraw")]
        public async Task<IActionResult> Withdraw(int id)
        {
            await _notifications.WithdrawAsync(id);
            return Ok(new { message = "Đã gỡ thông báo." });
        }

        // DELETE: api/admin/notifications/5 - Xóa thông báo "Chưa đăng"
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteDraft(int id)
        {
            await _notifications.DeleteDraftAsync(id);
            return Ok(new { message = "Đã xóa thông báo chưa đăng." });
        }
    }
}
