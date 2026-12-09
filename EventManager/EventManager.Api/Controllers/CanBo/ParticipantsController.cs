using EventManager.Api.Common;
using EventManager.Api.DTOs;
using EventManager.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventManager.Api.Controllers.CanBo
{
    /// <summary>API "Quản lý người tham gia" (điểm danh) của Cán bộ. Nghiệp vụ nằm trong AttendanceService.</summary>
    [Route("api/canbo/participants")]
    [ApiController]
    [Authorize(Roles = Roles.CanBoOrAdmin)]
    public class ParticipantsController : ControllerBase
    {
        private readonly AttendanceService _attendance;

        public ParticipantsController(AttendanceService attendance)
        {
            _attendance = attendance;
        }

        // GET: api/canbo/participants/events - Sự kiện kèm số lượng người tham gia
        [HttpGet("events")]
        public async Task<IActionResult> GetEventsWithParticipantCounts()
            => Ok(await _attendance.GetEventsWithCountsAsync(User.ToCurrentUser()));

        // GET: api/canbo/participants/by-event?suKienId=1&search=&diemDanh=
        [HttpGet("by-event")]
        public async Task<IActionResult> GetParticipantsByEvent([FromQuery] long? suKienId, [FromQuery] string? search, [FromQuery] string? diemDanh)
            => Ok(await _attendance.GetParticipantsAsync(User.ToCurrentUser(), suKienId, search, diemDanh));

        // PUT: api/canbo/participants/attendance/batch - Lưu điểm danh hàng loạt
        [HttpPut("attendance/batch")]
        public async Task<IActionResult> UpdateAttendanceBatch([FromBody] List<UpdateAttendanceItemDto> requests)
        {
            int updatedCount = await _attendance.SaveAttendanceAsync(User.ToCurrentUser(), requests);
            return Ok(new { message = $"Đã lưu điểm danh cho {updatedCount} sinh viên!", updatedCount });
        }
    }
}
