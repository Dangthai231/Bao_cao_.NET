using EventManager.Api.Common;
using EventManager.Api.DTOs;
using EventManager.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventManager.Api.Controllers.Auth
{
    /// <summary>API đăng nhập. Nghiệp vụ nằm trong AuthService.</summary>
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _auth;

        public AuthController(AuthService auth)
        {
            _auth = auth;
        }

        // POST: api/auth/login - Trả về JWT nếu đúng tài khoản và mật khẩu
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
            => Ok(await _auth.LoginAsync(request));

        // PUT: api/auth/password - Người dùng tự đổi mật khẩu của mình (cả 3 vai trò)
        [Authorize]
        [HttpPut("password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
        {
            await _auth.ChangePasswordAsync(User.GetUserId(), request.CurrentPassword, request.NewPassword);
            return Ok(new { message = "Đổi mật khẩu thành công!" });
        }
    }
}
