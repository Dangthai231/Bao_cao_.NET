using System.Security.Claims;
using EventManager.Api.Errors;

namespace EventManager.Api.Common
{
    /// <summary>
    /// Thông tin tài khoản đang đăng nhập, đọc từ JWT. Controller tạo đối tượng này rồi truyền cho Service,
    /// nhờ vậy Service không phụ thuộc vào HTTP.
    /// </summary>
    public record CurrentUser(int Id, string Username, bool IsAdmin);

    public static class ClaimsPrincipalExtensions
    {
        /// <summary>Id tài khoản trong JWT (0 nếu chưa đăng nhập).</summary>
        public static int GetUserId(this ClaimsPrincipal user)
        {
            int.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier) ?? user.FindFirstValue("sub"), out int id);
            return id;
        }

        public static string GetUsername(this ClaimsPrincipal user)
            => user.FindFirstValue(ClaimTypes.Name) ?? user.FindFirstValue("unique_name") ?? string.Empty;

        public static CurrentUser ToCurrentUser(this ClaimsPrincipal user)
            => new(user.GetUserId(), user.GetUsername(), user.IsInRole(Roles.Admin));

        /// <summary>
        /// Sinh viên chỉ được xem/sửa dữ liệu của chính mình. Nếu request gửi kèm userId khác Id trong JWT
        /// thì báo lỗi 403. Trả về Id của sinh viên đang đăng nhập.
        /// </summary>
        public static int GetStudentId(this ClaimsPrincipal user, int requestedUserId)
        {
            int me = user.GetUserId();
            if (requestedUserId != 0 && requestedUserId != me)
                throw AppException.Forbidden("Bạn không có quyền thao tác trên dữ liệu của tài khoản khác.");
            return me;
        }
    }
}
