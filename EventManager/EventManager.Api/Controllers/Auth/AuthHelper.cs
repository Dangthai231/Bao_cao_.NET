using EventManager.Api.Data;
using EventManager.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EventManager.Api.Controllers.Auth
{
    /// <summary>
    /// Các hàm dùng chung cho xác thực / phân quyền.
    /// </summary>
    public static class AuthHelper
    {
        public const string Admin = "Admin";
        public const string CanBo = "CanBo";
        public const string SinhVien = "SinhVien";

        /// <summary>
        /// Đưa tên vai trò về 3 giá trị chuẩn: Admin, CanBo, SinhVien.
        /// Vẫn nhận các tên cũ: ADMIN, CAN_BO, HocSinh, HOC_SINH...
        /// </summary>
        public static string NormalizeRole(string? role)
        {
            string r = (role ?? "").Trim().Replace("_", "").ToUpperInvariant();
            return r switch
            {
                "ADMIN" => Admin,
                "CANBO" => CanBo,
                "SINHVIEN" or "HOCSINH" => SinhVien,
                _ => role ?? ""
            };
        }

        internal static IQueryable<Event> ManagedEvents(AppDbContext context, ClaimsPrincipal user)
        {
            if (user.IsInRole(Admin)) return context.Events;
            int userId = GetUserId(user);
            return context.Events.Where(e => e.ManagerId == userId);
        }

        internal static IQueryable<CongViec> ManagedTasks(AppDbContext context, ClaimsPrincipal user)
        {
            // Xem được: công việc thuộc sự kiện mình phụ trách hoặc được phân công cho mình.
            // Công việc chưa gắn sự kiện chỉ người được phân công (và Admin) thấy.
            if (user.IsInRole(Admin)) return context.CongViecs;
            int userId = GetUserId(user);
            var events = ManagedEvents(context, user);
            return context.CongViecs.Where(t => t.NhanSuId == userId ||
                (t.SuKienId != null && events.Any(e => e.Id == t.SuKienId)));
        }

        /// <summary>Sửa/xóa/phân công lại: chỉ Admin hoặc cán bộ phụ trách sự kiện của công việc.</summary>
        internal static IQueryable<CongViec> EditableTasks(AppDbContext context, ClaimsPrincipal user)
        {
            if (user.IsInRole(Admin)) return context.CongViecs;
            var events = ManagedEvents(context, user);
            return context.CongViecs.Where(t => t.SuKienId != null && events.Any(e => e.Id == t.SuKienId));
        }

        /// <summary>Quyền chi tiết của tài khoản: null = chưa phân quyền riêng (dùng toàn bộ chức năng)</summary>
        internal static async Task<List<string>?> GrantedPermissionsAsync(AppDbContext context, ClaimsPrincipal user)
        {
            int userId = GetUserId(user);
            var granted = await context.AdminPermissions.AsNoTracking()
                .Where(p => p.UserId == userId).Select(p => p.Permission).ToListAsync();
            return granted.Count == 0 ? null : granted;
        }

        /// <summary>
        /// Kiểm tra quyền chi tiết. Cán bộ/Sinh viên: cần ít nhất một quyền trong anyOf (danh sách rỗng = không yêu cầu).
        /// Admin bị giới hạn quyền (có phân quyền riêng và còn Admin khác hoạt động): cần quyền Admin tương ứng,
        /// cùng quy tắc với AdminControllerBase, để không vượt quyền qua API Cán bộ.
        /// </summary>
        internal static async Task<bool> HasAnyPermissionAsync(AppDbContext context, ClaimsPrincipal user, string adminPermission, params string[] anyOf)
        {
            var granted = await GrantedPermissionsAsync(context, user);
            if (granted == null) return true;
            if (user.IsInRole(Admin))
            {
                if (granted.Contains(adminPermission)) return true;
                int id = GetUserId(user);
                return !await context.Users.AnyAsync(u => u.Id != id && u.IsActive && u.Role == Admin);
            }
            return anyOf.Length == 0 || anyOf.Any(granted.Contains);
        }

        public static bool IsStudent(string? role) => NormalizeRole(role) == SinhVien;

        /// <summary>Id tài khoản đang đăng nhập, lấy từ JWT (0 nếu chưa đăng nhập).</summary>
        public static int GetUserId(ClaimsPrincipal user)
        {
            int.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier) ?? user.FindFirstValue("sub"), out int id);
            return id;
        }
    }

    /// <summary>
    /// Bộ lọc chạy trước mọi API: nếu request có JWT thì tài khoản phải còn tồn tại và đang hoạt động.
    /// Nhờ vậy Admin khóa tài khoản là tài khoản đó bị chặn ngay, không phải chờ token hết hạn.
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
                int userId = AuthHelper.GetUserId(principal);
                var user = await _context.Users.AsNoTracking()
                    .Where(u => u.Id == userId)
                    .Select(u => new { u.IsActive, u.Role })
                    .FirstOrDefaultAsync();
                if (user == null || !user.IsActive)
                {
                    context.Result = new ObjectResult(new { message = "Tài khoản đã bị khóa hoặc không còn tồn tại. Vui lòng đăng nhập lại." }) { StatusCode = 401 };
                    return;
                }

                // Admin vừa đổi vai trò: JWT cũ vẫn mang vai trò cũ -> buộc đăng nhập lại để lấy quyền mới
                string tokenRole = principal.FindFirstValue(ClaimTypes.Role) ?? "";
                if (tokenRole != AuthHelper.NormalizeRole(user.Role))
                {
                    context.Result = new ObjectResult(new { message = "Vai trò tài khoản đã thay đổi. Vui lòng đăng nhập lại." }) { StatusCode = 401 };
                    return;
                }
            }
            await next();
        }
    }

    /// <summary>
    /// Lớp cha cho các controller Sinh viên: chỉ cho sinh viên thao tác trên dữ liệu của chính mình.
    /// Các API cũ nhận tham số userId (hoặc request.UserId) — nếu khác Id trong JWT thì trả 403.
    /// </summary>
    public abstract class SinhVienControllerBase : ControllerBase, IActionFilter
    {
        protected int CurrentUserId => AuthHelper.GetUserId(User);

        [NonAction]
        public void OnActionExecuting(ActionExecutingContext context)
        {
            int me = CurrentUserId;
            foreach (var arg in context.ActionArguments)
            {
                int? requested = null;
                if (arg.Key.Equals("userId", StringComparison.OrdinalIgnoreCase) && arg.Value is int id)
                    requested = id;
                else if (arg.Value != null && arg.Value.GetType().GetProperty("UserId")?.GetValue(arg.Value) is int bodyId)
                    requested = bodyId;

                if (requested.HasValue && requested.Value != me)
                {
                    context.Result = new ObjectResult(new { message = "Bạn không có quyền thao tác trên dữ liệu của tài khoản khác." }) { StatusCode = 403 };
                    return;
                }
            }
        }

        [NonAction]
        public void OnActionExecuted(ActionExecutedContext context)
        {
        }
    }
}
