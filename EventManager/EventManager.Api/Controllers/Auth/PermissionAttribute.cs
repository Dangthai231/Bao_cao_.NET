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
    /// Tài khoản Admin không bị giới hạn ở các API này (Admin có bộ quyền riêng).
    /// Kiểm tra mỗi request nên cấp / thu hồi quyền có hiệu lực ngay, không cần đăng nhập lại.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public sealed class PermissionAttribute : Attribute, IAsyncActionFilter
    {
        public string[] AnyOf { get; }

        public PermissionAttribute(params string[] anyOf) => AnyOf = anyOf;

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var user = context.HttpContext.User;
            if (!user.IsInRole(AuthHelper.Admin))
            {
                var db = context.HttpContext.RequestServices.GetRequiredService<AppDbContext>();
                if (!await AuthHelper.HasAnyPermissionAsync(db, user, AnyOf))
                {
                    context.Result = new ObjectResult(new { message = $"Bạn chưa được cấp quyền \"{AnyOf[0]}\"." }) { StatusCode = 403 };
                    return;
                }
            }
            await next();
        }
    }
}
