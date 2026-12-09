using EventManager.Api.Common;
using EventManager.Api.DTOs.SinhVien;
using EventManager.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventManager.Api.Controllers.SinhVien
{
    /// <summary>API "Thông tin cá nhân" của Sinh viên. Nghiệp vụ nằm trong ProfileService.</summary>
    [Route("api/sinhvien/profile")]
    [ApiController]
    [Authorize(Roles = Roles.SinhVien)]
    public class ProfileController : ControllerBase
    {
        private readonly ProfileService _profiles;

        public ProfileController(ProfileService profiles)
        {
            _profiles = profiles;
        }

        // GET: api/sinhvien/profile/3
        [HttpGet("{userId}")]
        public async Task<IActionResult> GetProfile(int userId)
            => Ok(await _profiles.GetAsync(User.GetStudentId(userId)));

        // PUT: api/sinhvien/profile/3
        [HttpPut("{userId}")]
        public async Task<IActionResult> UpdateProfile(int userId, [FromBody] UpdateProfileRequest request)
        {
            string message = await _profiles.UpdateAsync(User.GetStudentId(userId), request);
            return Ok(new { message });
        }
    }
}
