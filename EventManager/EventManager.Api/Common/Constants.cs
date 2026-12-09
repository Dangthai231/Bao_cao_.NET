namespace EventManager.Api.Common
{
    /// <summary>Ba vai trò của hệ thống (giá trị lưu trong JWT và cột Users.Role).</summary>
    public static class Roles
    {
        public const string Admin = "Admin";
        public const string CanBo = "CanBo";
        public const string SinhVien = "SinhVien";

        /// <summary>Dùng trong [Authorize(Roles = ...)] cho các API của Cán bộ (Admin cũng được dùng).</summary>
        public const string CanBoOrAdmin = CanBo + "," + Admin;

        public static bool IsValid(string? role) => role is Admin or CanBo or SinhVien;

        /// <summary>
        /// Đưa tên vai trò về 3 giá trị chuẩn. Vẫn nhận các tên cũ trong CSDL: ADMIN, CAN_BO, HocSinh, HOC_SINH...
        /// </summary>
        public static string Normalize(string? role)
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

        public static bool IsStudent(string? role) => Normalize(role) == SinhVien;
    }

    /// <summary>Trạng thái kế hoạch (bảng Plans).</summary>
    public static class PlanStatus
    {
        public const string Pending = "Chờ duyệt";
        public const string Approved = "Đã duyệt";
        public const string Rejected = "Từ chối";
    }

    /// <summary>Trạng thái sự kiện lưu trong CSDL (bảng Events, tiếng Anh).</summary>
    public static class EventStatus
    {
        public const string Ongoing = "Ongoing";
        public const string Completed = "Completed";
        public const string Cancelled = "Cancelled";
        public static readonly string[] All = { Ongoing, Completed, Cancelled };
    }

    /// <summary>Trạng thái sự kiện hiển thị cho người dùng (tính theo thời gian, xem EventRules).</summary>
    public static class EventDisplayStatus
    {
        public const string Upcoming = "Sắp diễn ra";
        public const string Happening = "Đang diễn ra";
        public const string Finished = "Đã kết thúc";
        public const string Cancelled = "Đã hủy";
    }

    /// <summary>Trạng thái đăng ký (cột Participants.ConfirmationStatus).</summary>
    public static class RegistrationStatus
    {
        public const string Registered = "Đã đăng ký";
        public const string Cancelled = "Đã hủy";
    }

    /// <summary>Trạng thái điểm danh (cột Participants.AttendanceStatus).</summary>
    public static class AttendanceStatus
    {
        public const string NotYet = "Chưa điểm danh";
        public const string Present = "Đã điểm danh";
        public const string Absent = "Vắng";
    }

    /// <summary>Trạng thái thông báo: Admin đăng là hiển thị ngay, gỡ là ẩn.</summary>
    public static class NotificationStatus
    {
        public const string Draft = "Chưa đăng";      // vừa tạo, chỉ Admin thấy
        public const string Published = "Đã đăng";
        public const string Removed = "Đã gỡ";
    }
}
