namespace EventManager.Api.DTOs
{
    // ──────────────────────────────────────────
    // ĐĂNG NHẬP
    // ──────────────────────────────────────────

    /// <summary>Cán bộ tự đổi mật khẩu: phải nhập đúng mật khẩu hiện tại.</summary>
    public class ChangePasswordRequest
    {
        public string CurrentPassword { get; set; } = string.Empty;
        public string NewPassword { get; set; } = string.Empty;
    }

    /// <summary>WinForms gửi lên khi đăng nhập.</summary>
    public class LoginRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    /// <summary>API trả về cho WinForms sau khi đăng nhập thành công.</summary>
    public class LoginResponse
    {
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string? FullName { get; set; }

        /// <summary>JWT Access Token -- WinForms đính vào header Authorization: Bearer {Token}.</summary>
        public string Token { get; set; } = string.Empty;

        /// <summary>Thời điểm token hết hạn (UTC).</summary>
        public DateTime TokenExpiry { get; set; }
    }
}
