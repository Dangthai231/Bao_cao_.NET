using EventManager.Api.Common;
using EventManager.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventManager.Api.Controllers.CanBo
{
    /// <summary>API Trang chủ Cán bộ. Nghiệp vụ nằm trong DashboardService.</summary>
    [Route("api/canbo/dashboard")]
    [ApiController]
    [Authorize(Roles = Roles.CanBoOrAdmin)]
    public class DashboardController : ControllerBase
    {
        private readonly DashboardService _dashboard;

        public DashboardController(DashboardService dashboard)
        {
            _dashboard = dashboard;
        }

        // GET: api/canbo/dashboard/summary
        [HttpGet("summary")]
        public async Task<IActionResult> GetSummary()
            => Ok(await _dashboard.GetStaffSummaryAsync(User.ToCurrentUser()));

        // GET: api/canbo/dashboard/events
        [HttpGet("events")]
        public async Task<IActionResult> GetAllEvents()
            => Ok(await _dashboard.GetStaffEventsAsync(User.ToCurrentUser()));
    }
}
