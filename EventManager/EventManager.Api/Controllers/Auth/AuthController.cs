using EventManager.Api.DTOs;
using EventManager.Api.Services;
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
    }
}
