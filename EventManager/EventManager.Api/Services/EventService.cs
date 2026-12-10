using EventManager.Api.Common;
using EventManager.Api.Data;
using EventManager.Api.DTOs;
using EventManager.Api.Errors;
using EventManager.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace EventManager.Api.Services
{
    /// <summary>
    /// Nghiệp vụ "Quản lý sự kiện" của Admin: tra cứu, tạo, cập nhật, phân công cán bộ,
    /// theo dõi tiến độ và duyệt kế hoạch của cán bộ (kế hoạch gắn với sự kiện có sẵn).
    /// </summary>
    public class EventService
    {
        private readonly AppDbContext _context;

        public EventService(AppDbContext context)
        {
            _context = context;
        }

        // ───────────── Sự kiện ─────────────

        public async Task<List<AdminEventDto>> SearchAsync(string? keyword, string? status)
        {
            var query = _context.Events.AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(keyword))
                query = query.Where(e => e.Title.Contains(keyword));
            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(e => e.Status == status);

            var events = await query.OrderByDescending(e => e.StartDate).ToListAsync();
            return await ToDtoListAsync(events);
        }

        public async Task<AdminEventDto> GetAsync(int id)
        {
            var ev = await _context.Events.FindAsync(id) ?? throw AppException.NotFound();
            return (await ToDtoListAsync(new List<Event> { ev }))[0];
        }

        /// <summary>
        /// Admin tạo sự kiện mới. Sự kiện mới luôn ở trạng thái "Đang diễn ra" và chưa có cán bộ phụ trách
        /// (phân công sau bằng nút "Phân công").
        /// </summary>
        public async Task<int> CreateAsync(AdminEventRequest request, int adminId)
        {
            request.Status = EventStatus.Ongoing;
            string? error = FindError(request, requiresLocation: true);
            if (error != null)
                throw AppException.BadRequest(error);
            if (request.StartDate <= DateTime.Now)
                throw AppException.BadRequest("Thời gian bắt đầu phải sau thời điểm hiện tại.");

            var ev = new Event { CreatedById = adminId };
            CopyToEvent(request, ev);
            _context.Events.Add(ev);
            await _context.SaveChangesAsync();
            return ev.Id;
        }

        public async Task UpdateAsync(int id, AdminEventRequest request)
        {
            // Khóa dòng sự kiện (FOR UPDATE) để không có sinh viên đăng ký chen vào
            // giữa lúc đếm số đăng ký và lúc lưu số chỗ mới.
            await using var transaction = await _context.Database.BeginTransactionAsync();
            await _context.Database.ExecuteSqlInterpolatedAsync($"SELECT Id FROM Events WHERE Id = {id} FOR UPDATE");
            var ev = await _context.Events.FindAsync(id) ?? throw AppException.NotFound();

            string? error = FindError(request, requiresLocation: !string.IsNullOrWhiteSpace(ev.Location));
            if (error != null)
                throw AppException.BadRequest(error);

            // Sự kiện đã hủy thì không mở lại; chỉ được "Hoàn thành" khi sự kiện đã bắt đầu
            if (ev.Status == EventStatus.Cancelled && request.Status != EventStatus.Cancelled)
                throw AppException.BadRequest("Sự kiện đã hủy, không thể mở lại.");
            if (request.Status == EventStatus.Completed && request.StartDate > DateTime.Now)
                throw AppException.BadRequest("Sự kiện chưa diễn ra, chưa thể đánh dấu Hoàn thành.");

            // Không cho giảm số chỗ xuống dưới số lượt đăng ký còn hiệu lực
            if (request.MaxParticipants > 0)
            {
                int registered = await CountActiveRegistrationsAsync(id);
                if (request.MaxParticipants < registered)
                    throw AppException.BadRequest($"Sự kiện đã có {registered} lượt đăng ký, số chỗ không được nhỏ hơn con số này.");
            }

            CopyToEvent(request, ev);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
        }

        public async Task AssignManagerAsync(int id, int managerId)
        {
            var ev = await _context.Events.FindAsync(id) ?? throw AppException.NotFound();

            bool validStaff = await _context.Users.AnyAsync(u => u.Id == managerId && u.Role == Roles.CanBo && u.IsActive);
            if (!validStaff)
                throw AppException.BadRequest("Cán bộ được chọn không hợp lệ hoặc đã bị khóa.");

            ev.ManagerId = managerId;
            await _context.SaveChangesAsync();
        }

        /// <summary>Theo dõi sự kiện: số đăng ký, hủy, có mặt, vắng, chưa điểm danh và tỉ lệ tham gia.</summary>
        public async Task<AdminProgressDto> GetProgressAsync(int id)
        {
            var ev = await _context.Events.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id)
                     ?? throw AppException.NotFound();

            var participants = await _context.Participants.AsNoTracking()
                .Where(p => p.EventId == id)
                .OrderBy(p => p.FullName)
                .ToListAsync();
            var active = participants.Where(p => ParticipantRules.GetConfirmation(p) != RegistrationStatus.Cancelled).ToList();
            int attended = active.Count(p => ParticipantRules.GetAttendance(p) == AttendanceStatus.Present);
            int absent = active.Count(p => ParticipantRules.GetAttendance(p) == AttendanceStatus.Absent);

            return new AdminProgressDto
            {
                EventId = ev.Id,
                EventTitle = ev.Title,
                MaxParticipants = ev.MaxParticipants,
                Registered = active.Count,
                Cancelled = participants.Count - active.Count,
                Attended = attended,
                Absent = absent,
                NotMarked = active.Count - attended - absent,
                Progress = active.Count == 0 ? 0 : (int)Math.Round(attended * 100.0 / active.Count),
                Participants = participants.Select(p => new AdminParticipantDto
                {
                    Code = ParticipantRules.GetCode(p),
                    FullName = p.FullName,
                    Email = p.Email,
                    Confirmation = ParticipantRules.GetConfirmation(p),
                    Attendance = ParticipantRules.GetAttendance(p)
                }).ToList()
            };
        }

        // ───────────── Kế hoạch ─────────────

        public async Task<List<AdminPlanDto>> GetPlansAsync()
        {
            var plans = await _context.Plans.AsNoTracking().OrderByDescending(p => p.Id).ToListAsync();
            var eventIds = plans.Where(p => p.EventId.HasValue).Select(p => p.EventId!.Value).ToList();
            var eventTitles = await _context.Events.AsNoTracking()
                .Where(e => eventIds.Contains(e.Id))
                .ToDictionaryAsync(e => e.Id, e => e.Title);

            return plans.Select(p => new AdminPlanDto
            {
                Id = p.Id,
                PlanName = p.PlanName,
                Objective = p.Objective,
                Description = p.Description,
                Location = p.Location,
                StartDate = p.StartDate,
                EndDate = p.EndDate,
                Budget = p.Budget,
                MaxParticipants = p.MaxParticipants,
                Status = p.Status,
                ReviewNote = p.ReviewNote,
                EventId = p.EventId,
                EventTitle = p.EventId.HasValue ? eventTitles.GetValueOrDefault(p.EventId.Value, "") : ""
            }).ToList();
        }

        /// <summary>
        /// Duyệt hoặc từ chối kế hoạch: chỉ đổi trạng thái kế hoạch, KHÔNG tạo sự kiện.
        /// Sự kiện do Admin tạo trước; kế hoạch gắn với sự kiện đó qua EventId.
        /// </summary>
        public async Task ReviewPlanAsync(int planId, AdminReviewRequest request)
        {
            // Khóa dòng kế hoạch (FOR UPDATE) để cán bộ không sửa/xóa chen vào lúc Admin đang duyệt
            await using var transaction = await _context.Database.BeginTransactionAsync();
            await _context.Database.ExecuteSqlInterpolatedAsync($"SELECT Id FROM Plans WHERE Id = {planId} FOR UPDATE");
            var plan = await _context.Plans.FindAsync(planId) ?? throw AppException.NotFound();
            if (plan.Status != PlanStatus.Pending)
                throw AppException.WrongState(plan.Status);
            if (!request.Approved && string.IsNullOrWhiteSpace(request.Reason))
                throw AppException.BadRequest("Vui lòng nhập lý do từ chối.");
            if (request.Approved && plan.EventId == null)
                throw AppException.BadRequest("Kế hoạch chưa gắn với sự kiện nào nên không thể duyệt. Hãy từ chối để cán bộ chọn sự kiện và gửi lại.");
            if (request.Approved)
            {
                // Chỉ duyệt khi sự kiện chưa hủy và người lập kế hoạch vẫn đang phụ trách sự kiện đó
                var ev = await _context.Events.AsNoTracking().FirstOrDefaultAsync(e => e.Id == plan.EventId);
                if (ev == null || ev.Status == EventStatus.Cancelled)
                    throw AppException.BadRequest("Sự kiện của kế hoạch này đã bị hủy, không thể duyệt. Hãy từ chối kế hoạch.");
                if (ev.ManagerId != plan.CreatedById)
                    throw AppException.BadRequest("Người lập kế hoạch không còn phụ trách sự kiện này, không thể duyệt. Hãy từ chối kế hoạch.");
            }

            plan.Status = request.Approved ? PlanStatus.Approved : PlanStatus.Rejected;
            plan.ReviewNote = InputRules.Clean(request.Reason);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
        }

        // ───────────── Hàm phụ ─────────────

        /// <summary>Trả về câu báo lỗi đầu tiên, hoặc null nếu dữ liệu sự kiện hợp lệ.</summary>
        private static string? FindError(AdminEventRequest request, bool requiresLocation)
        {
            if (string.IsNullOrWhiteSpace(request.Title)) return "Tên sự kiện không được để trống.";
            if (requiresLocation && string.IsNullOrWhiteSpace(request.Location)) return "Vui lòng nhập địa điểm tổ chức sự kiện.";
            if (request.StartDate == default) return "Vui lòng chọn thời gian bắt đầu.";
            if (request.EndDate.HasValue && request.EndDate < request.StartDate) return "Thời gian kết thúc phải sau thời gian bắt đầu.";
            if (request.MaxParticipants < 0) return "Số chỗ không được âm.";
            if (!EventStatus.All.Contains(request.Status)) return "Trạng thái sự kiện không hợp lệ.";
            return null;
        }

        private static void CopyToEvent(AdminEventRequest request, Event ev)
        {
            ev.Title = request.Title.Trim();
            ev.Description = InputRules.Clean(request.Description);
            ev.Location = InputRules.Clean(request.Location);
            ev.StartDate = request.StartDate;
            ev.EndDate = request.EndDate;
            ev.MaxParticipants = request.MaxParticipants;
            ev.Status = request.Status;
        }

        private Task<int> CountActiveRegistrationsAsync(int eventId)
            => _context.Participants.CountAsync(p => p.EventId == eventId && p.ConfirmationStatus != RegistrationStatus.Cancelled);

        /// <summary>Đổi danh sách sự kiện sang DTO, kèm tên cán bộ phụ trách và số lượt đăng ký.</summary>
        private async Task<List<AdminEventDto>> ToDtoListAsync(List<Event> events)
        {
            var managerIds = events.Where(e => e.ManagerId != null).Select(e => e.ManagerId!.Value).Distinct().ToList();
            var managerNames = await _context.Users.AsNoTracking()
                .Where(u => managerIds.Contains(u.Id))
                .ToDictionaryAsync(u => u.Id, u => u.FullName ?? u.Username);

            var eventIds = events.Select(e => e.Id).ToList();
            var registeredCounts = await _context.Participants.AsNoTracking()
                .Where(p => eventIds.Contains(p.EventId) && p.ConfirmationStatus != RegistrationStatus.Cancelled)
                .GroupBy(p => p.EventId)
                .Select(g => new { EventId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.EventId, x => x.Count);

            var now = DateTime.Now;
            return events.Select(e => new AdminEventDto
            {
                Id = e.Id,
                Title = e.Title,
                Description = e.Description,
                Location = e.Location,
                StartDate = e.StartDate,
                EndDate = e.EndDate,
                Status = e.Status,
                MaxParticipants = e.MaxParticipants,
                ManagerId = e.ManagerId,
                ManagerName = e.ManagerId != null ? managerNames.GetValueOrDefault(e.ManagerId.Value) : null,
                RegisteredCount = registeredCounts.GetValueOrDefault(e.Id),
                DisplayStatus = EventRules.GetDisplayStatus(e, now)
            }).ToList();
        }
    }
}
