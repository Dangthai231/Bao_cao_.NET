using EventManager.Api.Common;
using EventManager.Api.DTOs;
using EventManager.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventManager.Api.Controllers.CanBo
{
    /// <summary>API tài khoản của Cán bộ: tự đổi mật khẩu. Nghiệp vụ nằm trong ProfileService.</summary>
    [Route("api/canbo/account")]
    [ApiController]
    [Authorize(Roles = Roles.CanBo)]
    public class AccountController : ControllerBase
    {
        private readonly ProfileService _profiles;

        public AccountController(ProfileService profiles)
        {
            _profiles = profiles;
        }

        // PUT: api/canbo/account/password  (đổi mật khẩu của chính tài khoản đang đăng nhập)
        [HttpPut("password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
        {
            await _profiles.ChangeOwnPasswordAsync(User.GetUserId(), request);
            return Ok(new { message = "Đổi mật khẩu thành công!" });
        }
    }
}
