using EventManager.Api.Common;
using EventManager.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventManager.Api.Controllers.SinhVien
{
    /// <summary>API "Tra cứu sự kiện" của Sinh viên. Nghiệp vụ nằm trong RegistrationService.</summary>
    [Route("api/sinhvien/events")]
    [ApiController]
    [Authorize(Roles = Roles.SinhVien)]
    public class EventsController : ControllerBase
    {
        private readonly RegistrationService _registrations;

        public EventsController(RegistrationService registrations)
        {
            _registrations = registrations;
        }

        // GET: api/sinhvien/events?userId=3&keyword=hội thảo&fromDate=2026-11-01&toDate=2026-12-31
        [HttpGet]
        public async Task<IActionResult> GetEvents(int userId, string? keyword, DateTime? fromDate, DateTime? toDate)
            => Ok(await _registrations.SearchEventsAsync(User.GetStudentId(userId), keyword, fromDate, toDate));

        // GET: api/sinhvien/events/13?userId=3
        [HttpGet("{id}")]
        public async Task<IActionResult> GetEventDetail(int id, int userId)
            => Ok(await _registrations.GetEventAsync(User.GetStudentId(userId), id));
    }
}
