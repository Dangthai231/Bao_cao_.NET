using EventManager.Api.Common;
using EventManager.Api.DTOs;
using EventManager.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventManager.Api.Controllers.Admin
{
    /// <summary>API "Quản lý sự kiện" và "Duyệt kế hoạch" của Admin. Nghiệp vụ nằm trong EventService.</summary>
    [Route("api/admin/events")]
    [ApiController]
    [Authorize(Roles = Roles.Admin)]
    public class AdminEventsController : ControllerBase
    {
        private readonly EventService _events;

        public AdminEventsController(EventService events)
        {
            _events = events;
        }

        // GET: api/admin/events?q=hội thảo&status=Ongoing
        [HttpGet]
        public async Task<IActionResult> GetEvents(string? q = null, string? status = null)
            => Ok(await _events.SearchAsync(q, status));

        // GET: api/admin/events/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetEvent(int id)
            => Ok(await _events.GetAsync(id));

        // POST: api/admin/events - Tạo sự kiện (chưa có kế hoạch; giao cán bộ bằng nút Phân công)
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] AdminEventRequest request)
        {
            await _events.CreateAsync(request, User.GetUserId());
            return Ok(new { message = "Tạo sự kiện thành công! Hãy phân công cán bộ phụ trách để lập kế hoạch." });
        }

        // PUT: api/admin/events/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] AdminEventRequest request)
        {
            await _events.UpdateAsync(id, request);
            return Ok(new { message = "Cập nhật sự kiện thành công!" });
        }

        // PUT: api/admin/events/5/assign - Phân công cán bộ phụ trách
        [HttpPut("{id:int}/assign")]
        public async Task<IActionResult> Assign(int id, [FromBody] AdminAssignRequest request)
        {
            await _events.AssignManagerAsync(id, request.ManagerId);
            return Ok(new { message = "Phân công cán bộ thành công!" });
        }

        // GET: api/admin/events/5/progress - Theo dõi sự kiện
        [HttpGet("{id:int}/progress")]
        public async Task<IActionResult> GetProgress(int id)
            => Ok(await _events.GetProgressAsync(id));

        // GET: api/admin/events/plans - Danh sách kế hoạch
        [HttpGet("plans")]
        public async Task<IActionResult> GetPlans()
            => Ok(await _events.GetPlansAsync());

        // PUT: api/admin/events/plans/5 - Duyệt / từ chối kế hoạch
        [HttpPut("plans/{id:int}")]
        public async Task<IActionResult> ReviewPlan(int id, [FromBody] AdminReviewRequest request)
        {
            await _events.ReviewPlanAsync(id, request, User.GetUserId());
            return Ok(new { message = request.Approved ? "Đã duyệt kế hoạch." : "Đã từ chối kế hoạch." });
        }
    }
}
