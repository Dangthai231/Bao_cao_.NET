using EventManager.Api.Data;
using EventManager.Api.DTOs;
using EventManager.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System.Security.Claims;

namespace EventManager.Api.Controllers.Admin
{
    /// <summary>
    /// Các quy tắc nghiệp vụ dùng chung cho phân hệ Admin
    /// </summary>
    public static class AdminHelper
    {
        // Vai trò
        public const string RoleAdmin = "Admin";
        public const string RoleCanBo = "CanBo";
        public const string RoleSinhVien = "SinhVien";

        // Trạng thái duyệt (thông báo, kế hoạch, yêu cầu đổi thông tin)
        public const string StatusPending = "Chờ duyệt";
        public const string StatusApproved = "Đã duyệt";
        public const string StatusRejected = "Từ chối";

        // Trạng thái riêng của thông báo
        public const string NotifPublished = "Đã đăng";
        public const string NotifRemoved = "Đã gỡ";
        public const string NotifDraft = "Nháp";
        public const string NotifSentByCanBo = "Đã gửi"; // Cán bộ gửi lên, Admin cần duyệt

        // Trạng thái sự kiện (CSDL lưu tiếng Anh)
        public const string EventOngoing = "Ongoing";
        public const string EventCompleted = "Completed";
        public const string EventCancelled = "Cancelled";
        public static readonly string[] EventStatuses = { EventOngoing, EventCompleted, EventCancelled };

        // Trạng thái phiếu đăng ký bị hủy (không tính vào số lượt đăng ký)
        public const string RegistrationCancelled = "Đã hủy";

        // Tên quyền (dùng cho Phân quyền)
        public const string PermAccounts = "Quản lý tài khoản";
        public const string PermPermissions = "Phân quyền";
        public const string PermEvents = "Quản lý sự kiện";
        public const string PermNotifications = "Quản lý thông báo";
        public const string PermReports = "Báo cáo";

        public const int MinPasswordLength = 6;
        public static readonly string PasswordError = $"Mật khẩu phải có ít nhất {MinPasswordLength} ký tự.";
        public const string PhoneError = "Số điện thoại phải gồm 10-11 chữ số và bắt đầu bằng 0.";

        /// <summary>
        /// Danh mục quyền riêng có thể cấp. Quyền riêng chỉ áp dụng cho tài khoản Admin
        /// (được kiểm tra trong AdminControllerBase), nên chỉ gồm các chức năng của phân hệ Admin.
        /// </summary>
        public static readonly List<string> PermissionCatalog = new List<string>
        {
            PermAccounts, PermPermissions, PermEvents, PermNotifications, PermReports
        };

        /// <summary>Các trạng thái thông báo được coi là "đang chờ Admin duyệt"</summary>
        public static readonly List<string> PendingNotificationStatuses = new List<string>
        {
            StatusPending, NotifDraft, NotifSentByCanBo
        };

        public static bool IsValidRole(string? role)
            => role == RoleAdmin || role == RoleCanBo || role == RoleSinhVien;

        public static bool IsValidPassword(string? password)
        {
            // BCrypt chỉ dùng tối đa 72 byte
            return password != null
                && password.Length >= MinPasswordLength
                && System.Text.Encoding.UTF8.GetByteCount(password) <= 72;
        }

        public static bool IsValidEmail(string? email)
        {
            if (string.IsNullOrWhiteSpace(email)) return true; // email không bắt buộc
            return new System.ComponentModel.DataAnnotations.EmailAddressAttribute().IsValid(email);
        }

        public static bool IsValidPhone(string? phone)
        {
            if (string.IsNullOrWhiteSpace(phone)) return true; // điện thoại không bắt buộc
            return System.Text.RegularExpressions.Regex.IsMatch(phone.Trim(), @"^0\d{9,10}$");
        }

        /// <summary>Cắt khoảng trắng; chuỗi rỗng => null (để không lưu "" vào CSDL)</summary>
        public static string? Clean(string? value)
            => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

        public static string ReviewStatus(bool approved)
            => approved ? StatusApproved : StatusRejected;

        /// <summary>Từ chối thì bắt buộc phải có lý do</summary>
        public static bool MissingRejectReason(AdminReviewRequest request)
            => !request.Approved && string.IsNullOrWhiteSpace(request.Reason);
    }

    /// <summary>
    /// Lớp cha của các controller Admin.
    /// Trước mỗi request: kiểm tra tài khoản còn là Admin đang hoạt động trong CSDL
    /// và có quyền dùng chức năng của controller (nếu đã được phân quyền riêng).
    /// </summary>
    public abstract class AdminControllerBase : ControllerBase, IAsyncActionFilter
    {
        protected readonly AppDbContext _context;

        protected AdminControllerBase(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>Quyền cần có để dùng controller này. null = Admin nào cũng dùng được.</summary>
        protected virtual string? RequiredPermission => null;

        protected virtual bool AllowsPermission(ActionExecutingContext context, IReadOnlyCollection<string> granted)
            => RequiredPermission != null && granted.Contains(RequiredPermission);

        /// <summary>Id tài khoản đang đăng nhập (lấy từ JWT)</summary>
        protected int CurrentUserId
        {
            get
            {
                int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int id);
                return id;
            }
        }

        /// <summary>Quyền Admin của một tài khoản, đọc từ CSDL</summary>
        protected sealed record AdminAccess(bool IsActiveAdmin, List<string> Granted, bool IsOnlyActiveAdmin)
        {
            /// <summary>
            /// Admin toàn quyền = Admin chưa bị phân quyền riêng,
            /// hoặc là Admin hoạt động duy nhất (tránh tự khóa hệ thống).
            /// </summary>
            public bool IsFullAdmin => IsActiveAdmin && (Granted.Count == 0 || IsOnlyActiveAdmin);
        }

        protected async Task<AdminAccess> LoadAccessAsync(int userId)
        {
            bool isActiveAdmin = await _context.Users.AnyAsync(u => u.Id == userId && u.IsActive && u.Role == AdminHelper.RoleAdmin);
            if (!isActiveAdmin) return new AdminAccess(false, new List<string>(), false);

            var granted = await _context.AdminPermissions.Where(p => p.UserId == userId).Select(p => p.Permission).ToListAsync();
            // Chỉ cần biết "Admin duy nhất" khi tài khoản đã bị phân quyền riêng
            bool isOnly = granted.Count > 0 && !await _context.Users.AnyAsync(
                u => u.Id != userId && u.IsActive && u.Role == AdminHelper.RoleAdmin);
            return new AdminAccess(true, granted, isOnly);
        }

        protected async Task<bool> IsFullAdminAsync() => (await LoadAccessAsync(CurrentUserId)).IsFullAdmin;

        /// <summary>Tài khoản Admin chỉ được quản lý bởi Admin toàn quyền</summary>
        protected async Task<bool> CanManageAsync(User user)
            => user.Role != AdminHelper.RoleAdmin || await IsFullAdminAsync();

        /// <summary>Transaction Serializable để tránh 2 Admin thao tác đồng thời trên cùng dữ liệu</summary>
        protected Task<IDbContextTransaction> BeginSerializableAsync()
            => _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);

        /// <summary>Chạy trước mọi action của controller Admin</summary>
        [NonAction]
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var access = await LoadAccessAsync(CurrentUserId);
            if (!access.IsActiveAdmin)
            {
                context.Result = Forbidden("Tài khoản không có quyền Admin hoặc đã bị khóa.");
                return;
            }

            // Admin toàn quyền dùng được mọi chức năng; Admin bị phân quyền riêng chỉ dùng chức năng đã được tích.
            if (RequiredPermission != null && !access.IsFullAdmin && !AllowsPermission(context, access.Granted))
            {
                context.Result = Forbidden($"Bạn chưa được cấp quyền \"{RequiredPermission}\".");
                return;
            }

            await next();
        }

        protected IActionResult Success(string message = "Lưu thành công!") => Ok(new { message });

        protected IActionResult Invalid(string message) => BadRequest(new { message });

        protected IActionResult Duplicate(string message) => Conflict(new { message });

        protected ObjectResult Forbidden(string message) => StatusCode(403, new { message });

        protected IActionResult Missing() => NotFound(new { message = "Không tìm thấy dữ liệu." });

        protected IActionResult WrongState(string? current)
            => Conflict(new { message = $"Trạng thái hiện tại ({current}) không cho phép thao tác này." });
    }
}
