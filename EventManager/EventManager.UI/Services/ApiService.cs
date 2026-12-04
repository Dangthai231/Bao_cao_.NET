using EventManager.UI.Models;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace EventManager.UI.Services
{
    public partial class ApiService
    {
        // ── Singleton: toàn bộ app dùng chung 1 HttpClient + 1 token ──
        private static ApiService _instance;
        public static ApiService Instance => _instance ??= new ApiService();

        private readonly HttpClient _httpClient;
        internal Uri BaseAddress => _httpClient.BaseAddress!;

        /// <summary>Thông báo lỗi của lần đăng nhập gần nhất (sai mật khẩu, tài khoản bị khóa, mất kết nối...).</summary>
        public string LastLoginMessage { get; private set; } = "";

        /// <summary>Phát ra khi API trả 401 (token hết hạn hoặc tài khoản vừa bị Admin khóa).</summary>
        public static event Action<string> SessionExpired;

        private ApiService()
        {
            // Địa chỉ API đọc từ file appsettings.json đặt cạnh file .exe (không ghi cứng trong code)
            _httpClient = new HttpClient(new SessionHandler { InnerHandler = new HttpClientHandler() })
            {
                BaseAddress = new System.Uri(ReadApiBaseUrl()),
                Timeout = TimeSpan.FromSeconds(30)
            };
        }

        private static string ReadApiBaseUrl()
        {
            string fromEnv = Environment.GetEnvironmentVariable("EVENTMANAGER_API_URL");
            if (!string.IsNullOrWhiteSpace(fromEnv)) return fromEnv.TrimEnd('/') + "/";

            string file = System.IO.Path.Combine(AppContext.BaseDirectory, "appsettings.json");
            if (System.IO.File.Exists(file))
            {
                using var doc = System.Text.Json.JsonDocument.Parse(System.IO.File.ReadAllText(file));
                if (doc.RootElement.TryGetProperty("ApiBaseUrl", out var url) && !string.IsNullOrWhiteSpace(url.GetString()))
                    return url.GetString().TrimEnd('/') + "/";
            }
            throw new InvalidOperationException("Không tìm thấy cấu hình ApiBaseUrl trong appsettings.json của EventManager.UI.");
        }

        /// <summary>Bắt mọi phản hồi 401 (trừ lúc đăng nhập) để báo phiên đăng nhập đã hết.</summary>
        private class SessionHandler : DelegatingHandler
        {
            protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, System.Threading.CancellationToken cancellationToken)
            {
                var response = await base.SendAsync(request, cancellationToken);
                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized
                    && !request.RequestUri.AbsolutePath.EndsWith("/api/auth/login", StringComparison.OrdinalIgnoreCase))
                {
                    SessionExpired?.Invoke("Phiên đăng nhập đã hết hạn hoặc tài khoản đã bị khóa. Vui lòng đăng nhập lại.");
                }
                return response;
            }
        }

        /// <summary>
        /// Gọi sau khi login thành công để đính JWT vào mọi request tiếp theo.
        /// </summary>
        public void SetToken(string token)
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        }

        public async Task<UserSession> LoginAsync(string username, string password)
        {
            var loginRequest = new { Username = username, Password = password };
            LastLoginMessage = "";
            HttpResponseMessage response;
            try
            {
                response = await _httpClient.PostAsJsonAsync("api/auth/login", loginRequest);
            }
            catch (HttpRequestException)
            {
                LastLoginMessage = $"Không kết nối được máy chủ API ({_httpClient.BaseAddress}). Hãy kiểm tra API đã chạy chưa.";
                return null;
            }
            catch (TaskCanceledException)
            {
                LastLoginMessage = "Máy chủ API không phản hồi (quá thời gian chờ).";
                return null;
            }

            if (!response.IsSuccessStatusCode)
            {
                LastLoginMessage = await ReadMessageAsync(response);
                return null;
            }

            // Đọc LoginResponse (có Token)
            var loginResp = await response.Content.ReadFromJsonAsync<LoginResponse>();
            if (loginResp == null) return null;

            // Đính token ngay vào HttpClient để mọi request sau tự có header
            SetToken(loginResp.Token);

            return new UserSession
            {
                UserId   = loginResp.UserId,
                Username = loginResp.Username,
                Role     = loginResp.Role,
                FullName = loginResp.FullName,
                Token    = loginResp.Token,
            };
        }

        // DTO nội bộ để deserialize response login
        private class LoginResponse
        {
            public int UserId { get; set; }
            public string Username { get; set; }
            public string Role { get; set; }
            public string FullName { get; set; }
            public string Token { get; set; }
        }

        /// <summary>GET dùng chung: trả JSON hoặc ném lỗi kèm thông báo của máy chủ</summary>
        public async Task<T> GetJsonAsync<T>(string url)
        {
            var response = await _httpClient.GetAsync(url);
            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<T>();
            throw new Exception(await ReadMessageAsync(response));
        }

        public async Task<DashboardSummaryDto> GetDashboardSummaryAsync()
        {
            var response = await _httpClient.GetAsync("api/canbo/dashboard/summary");
            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<DashboardSummaryDto>();
            throw new Exception(await ReadMessageAsync(response));
        }

        public async Task<List<CanBoDashboardEventDto>> GetCanBoAllEventsAsync()
        {
            var response = await _httpClient.GetAsync("api/canbo/dashboard/events");
            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<List<CanBoDashboardEventDto>>() ?? new List<CanBoDashboardEventDto>();
            throw new Exception(await ReadMessageAsync(response));
        }

        /// <summary>
        /// Lấy dữ liệu thống kê để vẽ biểu đồ.
        /// fromDate / toDate có thể null (BE mặc định năm hiện tại).
        /// </summary>
        public async Task<(ReportDataDto Data, string Error)> GetReportStatisticsAsync(DateTime? fromDate, DateTime? toDate)
        {
            var query = "api/canbo/reports/statistics";
            var parts = new List<string>();

            if (fromDate.HasValue)
                parts.Add("fromDate=" + Uri.EscapeDataString(fromDate.Value.ToString("yyyy-MM-dd")));
            if (toDate.HasValue)
                parts.Add("toDate=" + Uri.EscapeDataString(toDate.Value.ToString("yyyy-MM-dd")));

            if (parts.Count > 0)
                query += "?" + string.Join("&", parts);

            try
            {
                var response = await _httpClient.GetAsync(query);
                if (response.IsSuccessStatusCode)
                    return (await response.Content.ReadFromJsonAsync<ReportDataDto>(), null);

                var body = await response.Content.ReadAsStringAsync();
                return (null, $"HTTP {(int)response.StatusCode}: {body}");
            }
            catch (Exception ex)
            {
                return (null, $"Không kết nối được API: {ex.Message}");
            }
        }

        // ==========================================
        // CHỨC NĂNG QUẢN LÝ TÀI LIỆU SỰ KIỆN
        // ==========================================
        public async Task<List<DocumentDto>> GetDocumentsAsync()
        {
            var response = await _httpClient.GetAsync("api/canbo/documents");
            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<List<DocumentDto>>() ?? new List<DocumentDto>();
            throw new Exception(await ReadMessageAsync(response));
        }

        /// <summary>Sự kiện cán bộ phụ trách, để gắn tài liệu khi tải lên</summary>
        public Task<List<DocumentEventOption>> GetDocumentEventsAsync()
            => GetJsonAsync<List<DocumentEventOption>>("api/canbo/documents/events");

        public async Task<(bool Success, string Message)> UploadDocumentAsync(DocumentDto newDoc)
        {
            var response = await _httpClient.PostAsJsonAsync("api/canbo/documents", newDoc);
            return (response.IsSuccessStatusCode, await ReadMessageAsync(response));
        }

        /// <summary>Tải nội dung file tài liệu về. Trả (null, lỗi) nếu không có file.</summary>
        public async Task<(byte[] Data, string Message)> DownloadDocumentAsync(int id)
        {
            var response = await _httpClient.GetAsync($"api/canbo/documents/{id}/download");
            if (response.IsSuccessStatusCode)
                return (await response.Content.ReadAsByteArrayAsync(), "");
            return (null, await ReadMessageAsync(response));
        }

        public async Task<(bool Success, string Message)> DeleteDocumentAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/canbo/documents/{id}");
            return (response.IsSuccessStatusCode, await ReadMessageAsync(response));
        }

        // ==========================================
        // CHỨC NĂNG QUẢN LÝ THÔNG BÁO
        // ==========================================
        public async Task<List<NotificationDto>> GetNotificationsAsync()
        {
            using var response = await _httpClient.GetAsync("api/canbo/notifications");
            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<List<NotificationDto>>() ?? new List<NotificationDto>();
            throw new Exception(await ReadMessageAsync(response));
        }

        public async Task<(bool Success, string Message)> CreateNotificationAsync(NotificationDto notification)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("api/canbo/notifications", notification);
                string msg = await ReadMessageAsync(response);
                return (response.IsSuccessStatusCode, msg);
            }
            catch (Exception ex)
            {
                return (false, "Lỗi kết nối: " + ex.Message);
            }
        }

        public async Task<(bool Success, string Message)> UpdateNotificationAsync(NotificationDto notification)
        {
            try
            {
                var response = await _httpClient.PutAsJsonAsync($"api/canbo/notifications/{notification.NotificationCode}", notification);
                string msg = await ReadMessageAsync(response);
                return (response.IsSuccessStatusCode, msg);
            }
            catch (Exception ex)
            {
                return (false, "Lỗi kết nối: " + ex.Message);
            }
        }

        public async Task<(bool Success, string Message)> DeleteNotificationAsync(string notificationCode)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"api/canbo/notifications/{notificationCode}");
                string msg = await ReadMessageAsync(response);
                return (response.IsSuccessStatusCode, msg);
            }
            catch (Exception ex)
            {
                return (false, "Lỗi kết nối: " + ex.Message);
            }
        }

        // ==========================================
        // CHỨC NĂNG QUẢN LÝ NGƯỜI THAM GIA
        // ==========================================
        public async Task<List<ParticipantEventDto>> GetParticipantEventsAsync()
        {
            var response = await _httpClient.GetAsync("api/canbo/participants/events");
            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<List<ParticipantEventDto>>() ?? new List<ParticipantEventDto>();
            throw new Exception(await ReadMessageAsync(response));
        }

        public async Task<List<ParticipantItemDto>> GetParticipantsByEventAsync(long? suKienId, string? search = null, string? diemDanh = null)
        {
            var parts = new List<string>();
            if (suKienId.HasValue && suKienId.Value > 0)
                parts.Add($"suKienId={suKienId.Value}");
            if (!string.IsNullOrWhiteSpace(search))
                parts.Add($"search={Uri.EscapeDataString(search.Trim())}");
            if (!string.IsNullOrWhiteSpace(diemDanh) && diemDanh != "Tất cả")
                parts.Add($"diemDanh={Uri.EscapeDataString(diemDanh.Trim())}");

            string url = "api/canbo/participants/by-event" + (parts.Count > 0 ? "?" + string.Join("&", parts) : "");
            var response = await _httpClient.GetAsync(url);
            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<List<ParticipantItemDto>>() ?? new List<ParticipantItemDto>();
            throw new Exception(await ReadMessageAsync(response));
        }

        public async Task<(bool Success, string Message)> UpdateParticipantAttendanceSingleAsync(long dangKyId, string diemDanh)
        {
            try
            {
                var body = new UpdateAttendanceItemDto { DangKyId = dangKyId, DiemDanh = diemDanh };
                var response = await _httpClient.PutAsJsonAsync($"api/canbo/participants/attendance/{dangKyId}", body);
                string msg = await ReadMessageAsync(response);
                return (response.IsSuccessStatusCode, msg);
            }
            catch (Exception ex)
            {
                return (false, "Lỗi kết nối: " + ex.Message);
            }
        }

        public async Task<(bool Success, string Message, int UpdatedCount)> UpdateParticipantAttendanceBatchAsync(List<UpdateAttendanceItemDto> updates)
        {
            try
            {
                var response = await _httpClient.PutAsJsonAsync("api/canbo/participants/attendance/batch", updates);
                string msg = await ReadMessageAsync(response);
                return (response.IsSuccessStatusCode, msg, updates.Count);
            }
            catch (Exception ex)
            {
                return (false, "Lỗi kết nối: " + ex.Message, 0);
            }
        }

        public async Task<List<ParticipantDto>> GetParticipantsAsync()
        {
            var response = await _httpClient.GetAsync("api/canbo/participants");
            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<List<ParticipantDto>>();
            return new List<ParticipantDto>();
        }

        public async Task<bool> UpdateAttendanceStatusAsync(string participantCode, string attendanceStatus)
        {
            var body = new { AttendanceStatus = attendanceStatus };
            var response = await _httpClient.PutAsJsonAsync($"api/canbo/participants/{participantCode}/attendance", body);
            return response.IsSuccessStatusCode;
        }

        // ==========================================
        // PHÂN HỆ SINH VIÊN
        // Các hàm thao tác trả về (Success, Message) để hiển thị đúng thông báo lỗi từ Backend
        // ==========================================

        // --- Tra cứu sự kiện ---
        public async Task<List<StudentEventDto>> GetStudentEventsAsync(int userId, string keyword, DateTime? fromDate, DateTime? toDate)
        {
            var parts = new List<string> { "userId=" + userId };
            if (!string.IsNullOrWhiteSpace(keyword))
                parts.Add("keyword=" + Uri.EscapeDataString(keyword.Trim()));
            if (fromDate.HasValue)
                parts.Add("fromDate=" + fromDate.Value.ToString("yyyy-MM-dd"));
            if (toDate.HasValue)
                parts.Add("toDate=" + toDate.Value.ToString("yyyy-MM-dd"));

            var response = await _httpClient.GetAsync("api/sinhvien/events?" + string.Join("&", parts));
            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<List<StudentEventDto>>();
            return new List<StudentEventDto>();
        }

        public async Task<StudentEventDto> GetStudentEventDetailAsync(int eventId, int userId)
        {
            var response = await _httpClient.GetAsync($"api/sinhvien/events/{eventId}?userId={userId}");
            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<StudentEventDto>();
            return null;
        }

        // --- Đăng ký tham gia ---
        // ==========================================
        // KẾ HOẠCH SỰ KIỆN (Cán bộ gửi, Admin duyệt)
        // ==========================================
        public async Task<List<CanBoPlanDto>> GetMyPlansAsync()
        {
            var response = await _httpClient.GetAsync("api/canbo/plans");
            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<List<CanBoPlanDto>>() ?? new List<CanBoPlanDto>();
            throw new Exception(await ReadMessageAsync(response));
        }

        public async Task<(bool Success, string Message)> SavePlanAsync(CanBoPlanDto plan)
        {
            var response = plan.Id > 0
                ? await _httpClient.PutAsJsonAsync($"api/canbo/plans/{plan.Id}", plan)
                : await _httpClient.PostAsJsonAsync("api/canbo/plans", plan);
            return (response.IsSuccessStatusCode, await ReadMessageAsync(response));
        }

        public async Task<(bool Success, string Message)> DeletePlanAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/canbo/plans/{id}");
            return (response.IsSuccessStatusCode, await ReadMessageAsync(response));
        }

        // ==========================================
        // THÔNG BÁO CHO SINH VIÊN (đã được Admin đăng)
        // ==========================================
        public async Task<List<StudentNotificationDto>> GetStudentNotificationsAsync()
        {
            var response = await _httpClient.GetAsync("api/sinhvien/notifications");
            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<List<StudentNotificationDto>>() ?? new List<StudentNotificationDto>();
            throw new Exception(await ReadMessageAsync(response));
        }

        public async Task<List<RegistrationDto>> GetMyRegistrationsAsync(int userId)
        {
            var response = await _httpClient.GetAsync($"api/sinhvien/registrations?userId={userId}");
            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<List<RegistrationDto>>();
            return new List<RegistrationDto>();
        }

        public async Task<(bool Success, string Message)> RegisterEventAsync(int userId, int eventId)
        {
            var body = new { UserId = userId, EventId = eventId };
            var response = await _httpClient.PostAsJsonAsync("api/sinhvien/registrations", body);
            if (response.IsSuccessStatusCode)
                return (true, "Đăng ký tham gia sự kiện thành công!");
            return (false, await ReadMessageAsync(response));
        }

        public async Task<(bool Success, string Message)> CancelRegistrationAsync(int registrationId, int userId)
        {
            var response = await _httpClient.PutAsync($"api/sinhvien/registrations/{registrationId}/cancel?userId={userId}", null);
            return (response.IsSuccessStatusCode, await ReadMessageAsync(response));
        }

        // --- Đánh giá và phản hồi ---
        public async Task<List<StudentEventDto>> GetFeedbackEligibleEventsAsync(int userId)
        {
            var response = await _httpClient.GetAsync($"api/sinhvien/feedbacks/eligible-events?userId={userId}");
            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<List<StudentEventDto>>();
            return new List<StudentEventDto>();
        }

        public async Task<List<FeedbackDto>> GetMyFeedbacksAsync(int userId)
        {
            var response = await _httpClient.GetAsync($"api/sinhvien/feedbacks?userId={userId}");
            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<List<FeedbackDto>>();
            return new List<FeedbackDto>();
        }

        public async Task<(bool Success, string Message)> SubmitFeedbackAsync(int userId, int eventId, int rating, string comment)
        {
            var body = new { UserId = userId, EventId = eventId, Rating = rating, Comment = comment };
            var response = await _httpClient.PostAsJsonAsync("api/sinhvien/feedbacks", body);
            return (response.IsSuccessStatusCode, await ReadMessageAsync(response));
        }

        public async Task<(bool Success, string Message)> DeleteFeedbackAsync(int feedbackId, int userId)
        {
            var response = await _httpClient.DeleteAsync($"api/sinhvien/feedbacks/{feedbackId}?userId={userId}");
            return (response.IsSuccessStatusCode, await ReadMessageAsync(response));
        }

        // --- Thông tin cá nhân ---
        public async Task<StudentProfileDto> GetStudentProfileAsync(int userId)
        {
            var response = await _httpClient.GetAsync($"api/sinhvien/profile/{userId}");
            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<StudentProfileDto>();
            return null;
        }

        public async Task<(bool Success, string Message)> UpdateStudentProfileAsync(int userId, UpdateProfileRequest request)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/sinhvien/profile/{userId}", request);
            return (response.IsSuccessStatusCode, await ReadMessageAsync(response));
        }

        // ── Quản lý công việc (Tasks) ──────────────────────────────
        public async Task<List<TaskItemDto>> GetTasksAsync(string search = null, string trangThai = null, long? suKienId = null)
        {
            var queryParams = new List<string>();
            if (!string.IsNullOrWhiteSpace(search))
                queryParams.Add($"search={Uri.EscapeDataString(search)}");
            if (!string.IsNullOrWhiteSpace(trangThai))
                queryParams.Add($"trangThai={Uri.EscapeDataString(trangThai)}");
            if (suKienId.HasValue && suKienId.Value > 0)
                queryParams.Add($"suKienId={suKienId.Value}");

            string url = "api/canbo/tasks" + (queryParams.Count > 0 ? "?" + string.Join("&", queryParams) : "");
            var response = await _httpClient.GetAsync(url);
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<List<TaskItemDto>>() ?? new List<TaskItemDto>();
            }
            throw new Exception(await ReadMessageAsync(response));
        }

        public async Task<TaskSummaryDto> GetTaskSummaryAsync()
        {
            var response = await _httpClient.GetAsync("api/canbo/tasks/summary");
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<TaskSummaryDto>();
            }
            throw new Exception(await ReadMessageAsync(response));
        }

        public async Task<List<TaskEventOptionDto>> GetTaskEventsAsync()
        {
            var response = await _httpClient.GetAsync("api/canbo/tasks/events");
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<List<TaskEventOptionDto>>() ?? new List<TaskEventOptionDto>();
            }
            throw new Exception(await ReadMessageAsync(response));
        }

        public async Task<List<TaskUserOptionDto>> GetTaskUsersAsync()
        {
            var response = await _httpClient.GetAsync("api/canbo/tasks/users");
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<List<TaskUserOptionDto>>() ?? new List<TaskUserOptionDto>();
            }
            throw new Exception(await ReadMessageAsync(response));
        }

        public async Task<TaskItemDto> GetTaskByIdAsync(long id)
        {
            var response = await _httpClient.GetAsync($"api/canbo/tasks/{id}");
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<TaskItemDto>();
            }
            throw new Exception(await ReadMessageAsync(response));
        }

        public async Task<(bool Success, string Message)> CreateTaskAsync(CreateTaskDto dto)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("api/canbo/tasks", dto);
                return (response.IsSuccessStatusCode, await ReadMessageAsync(response));
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public async Task<(bool Success, string Message)> UpdateTaskAsync(long id, UpdateTaskDto dto)
        {
            try
            {
                var response = await _httpClient.PutAsJsonAsync($"api/canbo/tasks/{id}", dto);
                return (response.IsSuccessStatusCode, await ReadMessageAsync(response));
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public async Task<(bool Success, string Message)> AssignTaskAsync(long id, string nhanSu)
        {
            try
            {
                var response = await _httpClient.PutAsJsonAsync($"api/canbo/tasks/{id}/assign", new AssignTaskDto { NhanSu = nhanSu });
                return (response.IsSuccessStatusCode, await ReadMessageAsync(response));
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public async Task<(bool Success, string Message)> CompleteTaskAsync(long id)
        {
            try
            {
                var response = await _httpClient.PutAsync($"api/canbo/tasks/{id}/complete", null);
                return (response.IsSuccessStatusCode, await ReadMessageAsync(response));
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public async Task<(bool Success, string Message)> DeleteTaskAsync(long id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"api/canbo/tasks/{id}");
                return (response.IsSuccessStatusCode, await ReadMessageAsync(response));
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        /// <summary>
        /// Đọc trường "message" trong JSON Backend trả về, ví dụ: { "message": "Bạn đã đăng ký sự kiện này rồi!" }
        /// </summary>
        private static async Task<string> ReadMessageAsync(HttpResponseMessage response)
        {
            try
            {
                var body = await response.Content.ReadFromJsonAsync<ApiMessage>();
                if (!string.IsNullOrWhiteSpace(body?.Message))
                    return body.Message;
            }
            catch
            {
                // Body không phải JSON → dùng thông báo mặc định
            }
            return response.IsSuccessStatusCode ? "Thành công!" : $"Lỗi từ máy chủ ({(int)response.StatusCode})";
        }

        private class ApiMessage
        {
            public string Message { get; set; }
        }
    }
}
