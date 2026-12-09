using EventManager.Api.Common;
using EventManager.Api.DTOs;
using EventManager.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventManager.Api.Controllers.Admin
{
    /// <summary>API "Quản lý tài khoản" của Admin. Nghiệp vụ nằm trong AccountService.</summary>
    [Route("api/admin/accounts")]
    [ApiController]
    [Authorize(Roles = Roles.Admin)]
    public class AdminAccountsController : ControllerBase
    {
        private readonly AccountService _accounts;

        public AdminAccountsController(AccountService accounts)
        {
            _accounts = accounts;
        }

        // GET: api/admin/accounts?q=an&role=CanBo&active=true
        [HttpGet]
        public async Task<IActionResult> GetAccounts(string? q = null, string? role = null, bool? active = null)
            => Ok(await _accounts.SearchAsync(q, role, active));

        // GET: api/admin/accounts/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetAccount(int id)
            => Ok(await _accounts.GetAsync(id));

        // POST: api/admin/accounts
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] AdminAccountRequest request)
        {
            await _accounts.CreateAsync(request);
            return Ok(new { message = "Tạo tài khoản thành công!" });
        }

        // PUT: api/admin/accounts/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] AdminAccountRequest request)
        {
            await _accounts.UpdateAsync(id, request);
            return Ok(new { message = "Cập nhật tài khoản thành công!" });
        }

        // PUT: api/admin/accounts/5/state - Khóa / mở khóa
        [HttpPut("{id:int}/state")]
        public async Task<IActionResult> ChangeState(int id, [FromBody] AdminLockRequest request)
        {
            await _accounts.ChangeStateAsync(id, request.IsActive, User.GetUserId());
            return Ok(new { message = request.IsActive ? "Đã mở khóa tài khoản." : "Đã khóa tài khoản." });
        }

        // PUT: api/admin/accounts/5/password - Đặt lại mật khẩu
        [HttpPut("{id:int}/password")]
        public async Task<IActionResult> ResetPassword(int id, [FromBody] AdminPasswordRequest request)
        {
            await _accounts.ResetPasswordAsync(id, request.Password);
            return Ok(new { message = "Đặt lại mật khẩu thành công!" });
        }
    }
}
