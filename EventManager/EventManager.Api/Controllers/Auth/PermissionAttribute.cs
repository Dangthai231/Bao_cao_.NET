using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using EventManager.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace EventManager.Api.Controllers.Auth
{
    /// <summary>
    /// Quyền chi tiết của Cán bộ / Sinh viên do Admin cấp (bảng AdminPermissions).
    /// Cùng quy tắc với Admin: tài khoản chưa được phân quyền riêng => dùng toàn bộ chức năng của vai trò;
    /// đã phân quyền riêng => chỉ dùng được chức năng có ít nhất một quyền trong danh sách.
    /// Admin bị giới hạn quyền phải có quyền Admin tương ứng (mặc định "Quản lý sự kiện").
    /// Kiểm tra mỗi request nên cấp / thu hồi quyền có hiệu lực ngay, không cần đăng nhập lại.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public sealed class PermissionAttribute : Attribute, IAsyncActionFilter
    {
        public string[] AnyOf { get; }

        /// <summary>Quyền Admin cần có nếu tài khoản Admin bị giới hạn quyền</summary>
        public string Admin { get; set; } = "Quản lý sự kiện";

        public PermissionAttribute(params string[] anyOf) => AnyOf = anyOf;

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var user = context.HttpContext.User;
            var db = context.HttpContext.RequestServices.GetRequiredService<AppDbContext>();
            if (!await AuthHelper.HasAnyPermissionAsync(db, user, Admin, AnyOf))
            {
                string name = user.IsInRole(AuthHelper.Admin) || AnyOf.Length == 0 ? Admin : AnyOf[0];
                context.Result = new ObjectResult(new { message = $"Bạn chưa được cấp quyền \"{name}\"." }) { StatusCode = 403 };
                return;
            }
            await next();
        }
    }
}
