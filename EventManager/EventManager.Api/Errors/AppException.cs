namespace EventManager.Api.Errors
{
    /// <summary>
    /// Lỗi nghiệp vụ "đã biết trước": mang theo mã HTTP và câu thông báo cho người dùng.
    /// Service chỉ cần throw, ApiExceptionFilter sẽ đổi thành phản hồi { message } đúng mã.
    /// Ví dụ: throw AppException.Conflict("Tên đăng nhập đã tồn tại.");
    /// </summary>
    public class AppException : Exception
    {
        public int StatusCode { get; }

        public AppException(int statusCode, string message) : base(message)
        {
            StatusCode = statusCode;
        }

        /// <summary>400 - Dữ liệu gửi lên không hợp lệ.</summary>
        public static AppException BadRequest(string message) => new(400, message);

        /// <summary>403 - Không có quyền thao tác.</summary>
        public static AppException Forbidden(string message) => new(403, message);

        /// <summary>404 - Không tìm thấy dữ liệu.</summary>
        public static AppException NotFound(string message = "Không tìm thấy dữ liệu.") => new(404, message);

        /// <summary>409 - Trùng dữ liệu hoặc trạng thái hiện tại không cho phép thao tác.</summary>
        public static AppException Conflict(string message) => new(409, message);

        /// <summary>409 - Trạng thái hiện tại không cho phép thao tác này.</summary>
        public static AppException WrongState(string? current)
            => new(409, $"Trạng thái hiện tại ({current}) không cho phép thao tác này.");
    }
}
