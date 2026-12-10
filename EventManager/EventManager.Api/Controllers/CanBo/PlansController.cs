using EventManager.Api.Common;
using EventManager.Api.DTOs;
using EventManager.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventManager.Api.Controllers.CanBo
{
    /// <summary>API "Kế hoạch sự kiện" của Cán bộ. Nghiệp vụ nằm trong PlanService.</summary>
    [Route("api/canbo/plans")]
    [ApiController]
    [Authorize(Roles = Roles.CanBoOrAdmin)]
    public class PlansController : ControllerBase
    {
        private readonly PlanService _plans;

        public PlansController(PlanService plans)
        {
            _plans = plans;
        }

        // GET: api/canbo/plans - Kế hoạch của cán bộ đang đăng nhập
        [HttpGet]
        public async Task<IActionResult> GetMyPlans()
            => Ok(await _plans.GetMyPlansAsync(User.GetUserId()));

        // GET: api/canbo/plans/events - Sự kiện Admin giao cho cán bộ đang đăng nhập, còn lập kế hoạch được
        [HttpGet("events")]
        public async Task<IActionResult> GetAssignableEvents()
            => Ok(await _plans.GetAssignableEventsAsync(User.GetUserId()));

        // POST: api/canbo/plans - Gửi kế hoạch cho Admin duyệt
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] PlanRequest request)
        {
            int id = await _plans.CreateAsync(request, User.GetUserId());
            return Ok(new { message = "Đã gửi kế hoạch cho Admin duyệt!", id });
        }

        // PUT: api/canbo/plans/5 - Sửa và gửi lại
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] PlanRequest request)
        {
            await _plans.UpdateAsync(id, request, User.GetUserId());
            return Ok(new { message = "Đã cập nhật và gửi lại kế hoạch cho Admin duyệt!" });
        }

        // DELETE: api/canbo/plans/5 - Rút kế hoạch chưa duyệt
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _plans.DeleteAsync(id, User.GetUserId());
            return Ok(new { message = "Đã xóa kế hoạch!" });
        }
    }
}
