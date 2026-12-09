using System.Security.Claims;
using EventManager.Api.Common;
using EventManager.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;

namespace EventManager.Api.Filters
{
    /// <summary>
    /// Bộ lọc chạy trước mọi API: nếu request có JWT thì tài khoản phải còn tồn tại, đang hoạt động
    /// và vai trò trong CSDL phải trùng vai trò trong JWT.
    /// Nhờ vậy Admin khóa tài khoản hoặc đổi vai trò là có hiệu lực ngay, không phải chờ token hết hạn.
    /// (Kết hợp với [Authorize(Roles = ...)] trên controller là đủ để phân quyền theo vai trò.)
    /// </summary>
    public class ActiveUserFilter : IAsyncActionFilter
    {
        private readonly AppDbContext _context;

        public ActiveUserFilter(AppDbContext context)
        {
            _context = context;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var principal = context.HttpContext.User;
            if (principal.Identity?.IsAuthenticated == true)
            {
                int userId = principal.GetUserId();
                var user = await _context.Users.AsNoTracking()
                    .Where(u => u.Id == userId)
                    .Select(u => new { u.IsActive, u.Role })
                    .FirstOrDefaultAsync();

                if (user == null || !user.IsActive)
                {
                    context.Result = Unauthorized("Tài khoản đã bị khóa hoặc không còn tồn tại. Vui lòng đăng nhập lại.");
                    return;
                }

                string tokenRole = principal.FindFirstValue(ClaimTypes.Role) ?? "";
                if (tokenRole != Roles.Normalize(user.Role))
                {
                    context.Result = Unauthorized("Vai trò tài khoản đã thay đổi. Vui lòng đăng nhập lại.");
                    return;
                }
            }
            await next();
        }

        private static ObjectResult Unauthorized(string message)
            => new(new { message }) { StatusCode = 401 };
    }
}
