using EventManager.Api.Models;

namespace EventManager.Api.Common
{
    /// <summary>Quy tắc về thời gian và trạng thái của sự kiện (dùng chung cho cả 3 vai trò).</summary>
    public static class EventRules
    {
        /// <summary>Thời điểm kết thúc. Không có EndDate thì coi như kết thúc cuối ngày bắt đầu.</summary>
        public static DateTime GetEndTime(Event e)
            => e.EndDate ?? e.StartDate.Date.AddDays(1).AddTicks(-1);

        /// <summary>Trạng thái hiển thị: Đã hủy / Đã kết thúc / Sắp diễn ra / Đang diễn ra.</summary>
        public static string GetDisplayStatus(Event e, DateTime now)
        {
            if (e.Status == EventStatus.Cancelled) return EventDisplayStatus.Cancelled;
            if (e.Status == EventStatus.Completed || GetEndTime(e) < now) return EventDisplayStatus.Finished;
            if (e.StartDate > now) return EventDisplayStatus.Upcoming;
            return EventDisplayStatus.Happening;
        }

        /// <summary>Sinh viên chỉ được đăng ký khi sự kiện sắp diễn ra (chưa bắt đầu, chưa bị hủy).</summary>
        public static bool IsOpenForRegistration(Event e, DateTime now)
            => GetDisplayStatus(e, now) == EventDisplayStatus.Upcoming;
    }

    /// <summary>Quy tắc về một lượt đăng ký (bảng Participants).</summary>
    public static class ParticipantRules
    {
        /// <summary>Chỉ được hủy đăng ký trước khi sự kiện bắt đầu.</summary>
        public static bool CanCancel(Participant p, Event e, DateTime now)
            => p.ConfirmationStatus != RegistrationStatus.Cancelled
               && e.Status != EventStatus.Cancelled
               && e.StartDate > now;

        public static bool IsCancelled(Participant p) => p.ConfirmationStatus == RegistrationStatus.Cancelled;

        /// <summary>Đọc trạng thái điểm danh. Dữ liệu cũ có thể ghi "Có mặt" / "Vắng mặt" hoặc chỉ có cờ Attended.</summary>
        public static string GetAttendance(Participant p) => p.AttendanceStatus switch
        {
            "Có mặt" or AttendanceStatus.Present => AttendanceStatus.Present,
            "Vắng mặt" or AttendanceStatus.Absent => AttendanceStatus.Absent,
            null or "" => p.Attended ? AttendanceStatus.Present : AttendanceStatus.NotYet,
            _ => p.AttendanceStatus
        };

        public static string GetConfirmation(Participant p)
            => string.IsNullOrWhiteSpace(p.ConfirmationStatus) ? RegistrationStatus.Registered : p.ConfirmationStatus;

        public static string GetCode(Participant p)
            => string.IsNullOrWhiteSpace(p.ParticipantCode) ? $"TG{p.Id:D3}" : p.ParticipantCode;
    }

    /// <summary>Quy tắc hiển thị thông báo.</summary>
    public static class NotificationRules
    {
        /// <summary>
        /// 3 trạng thái: Chưa đăng → Đã đăng → Đã gỡ.
        /// Giá trị cũ khác (từ bước duyệt đã bỏ) coi như đã gỡ.
        /// </summary>
        public static string DisplayStatus(string? status) => status?.Trim() switch
        {
            NotificationStatus.Draft => NotificationStatus.Draft,
            NotificationStatus.Published => NotificationStatus.Published,
            _ => NotificationStatus.Removed
        };

        /// <summary>Đưa đối tượng nhận về 3 giá trị: Tất cả / Cán bộ / Sinh viên (vẫn nhận tên cũ trong CSDL).</summary>
        public static string Audience(string? audience) => audience?.Trim() switch
        {
            null or "" or "Toàn trường" or "Tất cả người tham gia" => "Tất cả",
            "CanBo" or "Cán bộ phụ trách sự kiện" or "Cán bộ sự kiện" or "Ban tổ chức" => "Cán bộ",
            "SinhVien" => "Sinh viên",
            _ => audience.Trim()
        };

        public static bool IsForStaff(string? audience) => Audience(audience) is "Tất cả" or "Cán bộ";

        public static bool IsForStudents(string? audience) => Audience(audience) is "Tất cả" or "Sinh viên";
    }

    /// <summary>Kiểm tra dữ liệu nhập vào (dùng chung cho Admin và Sinh viên).</summary>
    public static class InputRules
    {
        public const int MinPasswordLength = 6;
        public static readonly string PasswordError = $"Mật khẩu phải có ít nhất {MinPasswordLength} ký tự.";
        public const string PhoneError = "Số điện thoại phải gồm 10-11 chữ số và bắt đầu bằng 0.";

        /// <summary>Ít nhất 6 ký tự và không quá 72 byte (giới hạn của BCrypt).</summary>
        public static bool IsValidPassword(string? password)
            => password != null
               && password.Length >= MinPasswordLength
               && System.Text.Encoding.UTF8.GetByteCount(password) <= 72;

        /// <summary>Email không bắt buộc; nếu có thì phải đúng định dạng.</summary>
        public static bool IsValidEmail(string? email)
            => string.IsNullOrWhiteSpace(email)
               || new System.ComponentModel.DataAnnotations.EmailAddressAttribute().IsValid(email);

        /// <summary>Điện thoại không bắt buộc; nếu có thì 10-11 chữ số, bắt đầu bằng 0.</summary>
        public static bool IsValidPhone(string? phone)
            => string.IsNullOrWhiteSpace(phone)
               || System.Text.RegularExpressions.Regex.IsMatch(phone.Trim(), @"^0\d{9,10}$");

        /// <summary>Cắt khoảng trắng; chuỗi rỗng thành null (không lưu "" vào CSDL).</summary>
        public static string? Clean(string? value)
            => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
