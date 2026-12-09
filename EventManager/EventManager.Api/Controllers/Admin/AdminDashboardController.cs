using EventManager.Api.Common;
using EventManager.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventManager.Api.Controllers.Admin
{
    /// <summary>API trang Tổng quan của Admin.</summary>
    [Route("api/admin/dashboard")]
    [ApiController]
    [Authorize(Roles = Roles.Admin)]
    public class AdminDashboardController : ControllerBase
    {
        private readonly DashboardService _dashboard;

        public AdminDashboardController(DashboardService dashboard)
        {
            _dashboard = dashboard;
        }

        // GET: api/admin/dashboard
        [HttpGet]
        public async Task<IActionResult> GetDashboard()
            => Ok(await _dashboard.GetAdminDashboardAsync());
    }
}
