using EventManager.Api.Common;
using EventManager.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventManager.Api.Controllers.CanBo
{
    /// <summary>API "Báo cáo thống kê". Nghiệp vụ nằm trong ReportService.</summary>
    [Route("api/canbo/reports")]
    [ApiController]
    [Authorize(Roles = Roles.CanBoOrAdmin)]
    public class ReportsController : ControllerBase
    {
        private readonly ReportService _reports;

        public ReportsController(ReportService reports)
        {
            _reports = reports;
        }

        // GET: api/canbo/reports/statistics?fromDate=2026-01-01&toDate=2026-12-31
        [HttpGet("statistics")]
        public async Task<IActionResult> GetStatistics([FromQuery] DateTime? fromDate, [FromQuery] DateTime? toDate)
            => Ok(await _reports.GetStatisticsAsync(User.ToCurrentUser(), fromDate, toDate));
    }
}
