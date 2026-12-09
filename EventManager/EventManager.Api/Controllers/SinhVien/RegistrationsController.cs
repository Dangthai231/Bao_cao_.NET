using EventManager.Api.Common;
using EventManager.Api.DTOs.SinhVien;
using EventManager.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventManager.Api.Controllers.SinhVien
{
    /// <summary>API "Đăng ký tham gia sự kiện" của Sinh viên. Nghiệp vụ nằm trong RegistrationService.</summary>
    [Route("api/sinhvien/registrations")]
    [ApiController]
    [Authorize(Roles = Roles.SinhVien)]
    public class RegistrationsController : ControllerBase
    {
        private readonly RegistrationService _registrations;

        public RegistrationsController(RegistrationService registrations)
        {
            _registrations = registrations;
        }

        // GET: api/sinhvien/registrations?userId=3 - Sự kiện mình đã đăng ký
        [HttpGet]
        public async Task<IActionResult> GetMyRegistrations(int userId)
            => Ok(await _registrations.GetMyRegistrationsAsync(User.GetStudentId(userId)));

        // GET: api/sinhvien/registrations/5?userId=3 - Xem 1 lượt đăng ký
        [HttpGet("{id}")]
        public async Task<IActionResult> GetRegistration(int id, int userId)
            => Ok(await _registrations.GetRegistrationAsync(User.GetStudentId(userId), id));

        // POST: api/sinhvien/registrations - Đăng ký sự kiện
        [HttpPost]
        public async Task<IActionResult> Register([FromBody] RegisterEventRequest request)
            => Ok(await _registrations.RegisterAsync(User.GetStudentId(request.UserId), request.EventId));

        // PUT: api/sinhvien/registrations/5/cancel?userId=3 - Hủy đăng ký
        [HttpPut("{id}/cancel")]
        public async Task<IActionResult> Cancel(int id, int userId)
        {
            await _registrations.CancelAsync(User.GetStudentId(userId), id);
            return Ok(new { message = "Hủy đăng ký thành công!" });
        }
    }
}
