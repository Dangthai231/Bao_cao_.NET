using System.Net;
using System.Text.Json;

namespace EventManager.UI.Services
{
    /// <summary>
    /// Lỗi do máy chủ API trả về (mã HTTP khác 2xx). Message là câu thông báo trong JSON { message }
    /// của API, ví dụ "Tên đăng nhập đã tồn tại." nên có thể hiện thẳng cho người dùng.
    /// </summary>
    public class ApiException : Exception
    {
        public HttpStatusCode StatusCode { get; }

        public ApiException(HttpStatusCode statusCode, string message) : base(message)
        {
            StatusCode = statusCode;
        }
    }

    public partial class ApiService
    {
        /// <summary>
        /// Đổi lỗi kỹ thuật thành câu dễ hiểu cho người dùng:
        ///   - ApiException          → câu thông báo của máy chủ
        ///   - HttpRequestException  → không kết nối được API (API chưa chạy, sai địa chỉ)
        ///   - TaskCanceledException → API không phản hồi (quá 30 giây)
        ///   - JsonException         → dữ liệu trả về sai định dạng
        /// </summary>
        public static string FriendlyMessage(Exception ex) => ex switch
        {
            ApiException => ex.Message,
            HttpRequestException => $"Không kết nối được máy chủ API ({Instance.BaseAddress}). Hãy kiểm tra API đã chạy chưa.",
            TaskCanceledException => "Máy chủ API không phản hồi (quá thời gian chờ). Vui lòng thử lại.",
            JsonException => "Dữ liệu máy chủ trả về không đúng định dạng.",
            _ => ex.Message
        };
    }
}
