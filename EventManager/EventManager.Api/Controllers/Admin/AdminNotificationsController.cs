using EventManager.Api.Data;
using EventManager.Api.DTOs;
using EventManager.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventManager.Api.Controllers.Admin
{
    /// <summary>
    /// Use case "Quản lý thông báo": tạo, cập nhật, duyệt, đăng, gỡ và tra cứu thông báo.
    /// Luồng trạng thái: Chờ duyệt (hoặc "Đã gửi" từ Cán bộ) → Đã duyệt / Từ chối → Đã đăng → Đã gỡ
    /// </summary>
    [Route("api/admin/notifications")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminNotificationsController : AdminControllerBase
    {
        public AdminNotificationsController(AppDbContext context) : base(context)
        {
        }

        protected override string? RequiredPermission => AdminHelper.PermNotifications;

        // GET: api/admin/notifications?q=hội thảo&status=Chờ duyệt
        [HttpGet]
        public async Task<IActionResult> GetNotifications(string? q = null, string? status = null)
        {
            var query = _context.Notifications.AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(q))
                query = query.Where(n => (n.Title != null && n.Title.Contains(q)) || (n.NotificationCode != null && n.NotificationCode.Contains(q)));
            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(n => n.Status == status);

            var list = await query.OrderByDescending(n => n.SendDate).ToListAsync();
            var creatorIds = list.Select(n => n.CreatedById).Distinct().ToList();
            var names = await _context.Users.AsNoTracking().Where(u => creatorIds.Contains(u.Id))
                .ToDictionaryAsync(u => u.Id, u => u.FullName ?? u.Username);

            return Ok(list.Select(n => new AdminNotificationDto
            {
                Id = n.Id,
                NotificationCode = string.IsNullOrWhiteSpace(n.NotificationCode) ? $"TB{n.Id:D3}" : n.NotificationCode,
                Title = string.IsNullOrWhiteSpace(n.Title) ? n.Message : n.Title,
                Content = n.Content,
                TargetAudience = n.TargetAudience,
                Status = n.Status,
                SendDate = n.SendDate,
                CreatorName = names.GetValueOrDefault(n.CreatedById),
                ReviewNote = n.ReviewNote
            }).ToList());
        }

        // POST: api/admin/notifications - Tạo thông báo (trạng thái Chờ duyệt)
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] AdminNotificationRequest request)
        {
            if (IsIncomplete(request)) return Invalid(IncompleteMessage);

            var notification = new Notification
            {
                NotificationCode = await NextCodeAsync(),
                Status = AdminHelper.StatusPending,
                CreatedById = CurrentUserId,
                SendDate = DateTime.Now,
                SentAt = DateTime.Now
            };
            Apply(notification, request);

            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();
            return Success($"Tạo thông báo {notification.NotificationCode} thành công!");
        }

        // PUT: api/admin/notifications/5 - Cập nhật thông báo (sau khi sửa phải duyệt lại)
        [HttpPut("{id:int}")]
        public Task<IActionResult> Update(int id, [FromBody] AdminNotificationRequest request)
            => ChangeAsync(id,
                status => status != AdminHelper.NotifPublished && status != AdminHelper.NotifRemoved,
                IsIncomplete(request) ? IncompleteMessage : null,
                n =>
                {
                    Apply(n, request);
                    n.Status = AdminHelper.StatusPending;
                    n.ReviewNote = null;
                },
                "Cập nhật thông báo thành công, thông báo chuyển về Chờ duyệt.");

        // PUT: api/admin/notifications/5/review - Duyệt / từ chối
        [HttpPut("{id:int}/review")]
        public Task<IActionResult> Review(int id, [FromBody] AdminReviewRequest request)
            => ChangeAsync(id,
                status => AdminHelper.PendingNotificationStatuses.Contains(status ?? ""),
                AdminHelper.MissingRejectReason(request) ? "Vui lòng nhập lý do từ chối." : null,
                n =>
                {
                    n.Status = AdminHelper.ReviewStatus(request.Approved);
                    n.ReviewNote = request.Reason;
                },
                request.Approved ? "Đã duyệt thông báo." : "Đã từ chối thông báo.");

        // PUT: api/admin/notifications/5/publish - Đăng thông báo đã duyệt
        [HttpPut("{id:int}/publish")]
        public Task<IActionResult> Publish(int id)
            => ChangeAsync(id, status => status == AdminHelper.StatusApproved, null,
                n =>
                {
                    n.Status = AdminHelper.NotifPublished;
                    n.SendDate = DateTime.Now;
                    n.SentAt = DateTime.Now;
                },
                "Đăng thông báo thành công!");

        // PUT: api/admin/notifications/5/withdraw - Gỡ thông báo đã đăng
        [HttpPut("{id:int}/withdraw")]
        public Task<IActionResult> Withdraw(int id)
            => ChangeAsync(id, status => status == AdminHelper.NotifPublished, null,
                n => n.Status = AdminHelper.NotifRemoved,
                "Đã gỡ thông báo.");

        /// <summary>
        /// Khung chung cho mọi thao tác đổi thông báo:
        /// khóa transaction → tìm thông báo → kiểm tra trạng thái hiện tại (allowed)
        /// → báo lỗi dữ liệu gửi lên (inputError) → cập nhật (change) → lưu.
        /// </summary>
        private async Task<IActionResult> ChangeAsync(int id, Func<string?, bool> allowed, string? inputError,
            Action<Notification> change, string message)
        {
            await using var transaction = await BeginSerializableAsync();
            var notification = await _context.Notifications.FindAsync(id);
            if (notification == null) return Missing();
            if (!allowed(notification.Status)) return WrongState(notification.Status);
            if (inputError != null) return Invalid(inputError);

            change(notification);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            return Success(message);
        }

        private const string IncompleteMessage = "Vui lòng nhập tiêu đề và nội dung thông báo.";

        private static bool IsIncomplete(AdminNotificationRequest request)
            => string.IsNullOrWhiteSpace(request.Title) || string.IsNullOrWhiteSpace(request.Content);

        private static void Apply(Notification notification, AdminNotificationRequest request)
        {
            notification.Title = request.Title.Trim();
            notification.Content = request.Content.Trim();
            notification.Message = notification.Content;
            notification.TargetAudience = string.IsNullOrWhiteSpace(request.TargetAudience) ? "Tất cả người tham gia" : request.TargetAudience;
        }

        /// <summary>Sinh mã TBxxx tiếp theo, cùng cách đánh mã với phân hệ Cán bộ</summary>
        private async Task<string> NextCodeAsync()
        {
            var codes = await _context.Notifications
                .Where(n => n.NotificationCode != null && n.NotificationCode.StartsWith("TB"))
                .Select(n => n.NotificationCode!)
                .ToListAsync();
            int maxNumber = codes.Select(c => int.TryParse(c.Substring(2), out int n) ? n : 0).DefaultIfEmpty().Max();

            // Mã cũ có thể được hiển thị theo Id (TB + Id) nên số mới phải lớn hơn cả Id lớn nhất
            int maxId = await _context.Notifications.MaxAsync(n => (int?)n.Id) ?? 0;
            return $"TB{Math.Max(maxNumber, maxId) + 1:D3}";
        }
    }
}
