using EventManager.Api.Common;
using EventManager.Api.Data;
using EventManager.Api.DTOs;
using EventManager.Api.Errors;
using EventManager.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace EventManager.Api.Services
{
    /// <summary>
    /// Nghiệp vụ "Kế hoạch sự kiện" của Cán bộ.
    /// Luồng: Admin tạo sự kiện → giao Cán bộ phụ trách → chỉ Cán bộ được giao lập kế hoạch (Chờ duyệt)
    /// → Admin duyệt / từ chối → bị từ chối thì Cán bộ sửa và gửi lại.
    /// </summary>
    public class PlanService
    {
        private readonly AppDbContext _context;

        public PlanService(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>Kế hoạch do cán bộ này lập, kèm tên sự kiện đã tạo (nếu được duyệt).</summary>
        public async Task<List<StaffPlanDto>> GetMyPlansAsync(int staffId)
        {
            var plans = await _context.Plans.AsNoTracking()
                .Where(p => p.CreatedById == staffId)
                .OrderByDescending(p => p.Id)
                .ToListAsync();
            var eventIds = plans.Where(p => p.EventId.HasValue).Select(p => p.EventId!.Value).ToList();
            var eventTitles = await _context.Events
                .Where(e => eventIds.Contains(e.Id))
                .ToDictionaryAsync(e => e.Id, e => e.Title);

            return plans.Select(p => new StaffPlanDto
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
        /// Sự kiện Admin đã giao cho cán bộ này mà chưa có kế hoạch đang chờ duyệt / đã duyệt
        /// (kế hoạch bị từ chối của chính mình thì sửa và gửi lại, không lập mới).
        /// </summary>
        public async Task<List<AssignedEventDto>> GetAssignableEventsAsync(int staffId)
        {
            var plannedEventIds = _context.Plans
                .Where(p => p.EventId != null && (p.Status != PlanStatus.Rejected || p.CreatedById == staffId))
                .Select(p => p.EventId!.Value);
            var events = await _context.Events.AsNoTracking()
                .Where(e => e.ManagerId == staffId && e.Status != EventStatus.Cancelled && !plannedEventIds.Contains(e.Id))
                .OrderBy(e => e.StartDate)
                .ToListAsync();
            var now = DateTime.Now;
            return events
                .Where(e => EventRules.GetDisplayStatus(e, now) != EventDisplayStatus.Finished)
                .Select(e => new AssignedEventDto { Id = e.Id, Title = e.Title, StartDate = e.StartDate })
                .ToList();
        }

        /// <summary>Gửi kế hoạch mới cho Admin duyệt. Chỉ cán bộ được giao sự kiện mới lập được. Trả về Id kế hoạch.</summary>
        public async Task<int> CreateAsync(PlanRequest request, int staffId)
        {
            CheckRequest(request);
            if (request.EventId is not int eventId || eventId <= 0)
                throw AppException.BadRequest("Vui lòng chọn sự kiện được giao để lập kế hoạch!");
            await EnsureAssignedAsync(eventId, staffId);

            bool hasPlan = await _context.Plans.AnyAsync(p => p.EventId == eventId
                && (p.Status != PlanStatus.Rejected || p.CreatedById == staffId));
            if (hasPlan)
                throw AppException.Conflict("Sự kiện này đã có kế hoạch. Nếu kế hoạch bị từ chối, hãy sửa và gửi lại kế hoạch đó.");

            var plan = new Plan { Status = PlanStatus.Pending, CreatedById = staffId, EventId = eventId };
            CopyToPlan(request, plan);
            _context.Plans.Add(plan);
            await _context.SaveChangesAsync();
            return plan.Id;
        }

        /// <summary>Sửa kế hoạch đang chờ duyệt / bị từ chối; sau khi sửa kế hoạch quay về "Chờ duyệt".</summary>
        public async Task UpdateAsync(int id, PlanRequest request, int staffId)
        {
            var plan = await FindEditablePlanAsync(id, staffId, "sửa");
            CheckRequest(request);
            // Nếu Admin đã giao sự kiện cho người khác thì người lập cũ không sửa được nữa
            if (plan.EventId is int eventId)
                await EnsureAssignedAsync(eventId, staffId);

            CopyToPlan(request, plan);
            plan.Status = PlanStatus.Pending;
            plan.ReviewNote = null;
            await SaveIfStillEditableAsync(plan, "sửa");
        }

        /// <summary>Rút (xóa) kế hoạch chưa được duyệt.</summary>
        public async Task DeleteAsync(int id, int staffId)
        {
            var plan = await FindEditablePlanAsync(id, staffId, "xóa");
            _context.Plans.Remove(plan);
            await SaveIfStillEditableAsync(plan, "xóa");
        }

        /// <summary>Tìm kế hoạch của chính cán bộ và kiểm tra còn được sửa/xóa (chưa được duyệt).</summary>
        private async Task<Plan> FindEditablePlanAsync(int id, int staffId, string action)
        {
            var plan = await _context.Plans.FirstOrDefaultAsync(p => p.Id == id && p.CreatedById == staffId)
                       ?? throw AppException.NotFound("Không tìm thấy kế hoạch của bạn!");
            if (!IsEditable(plan.Status))
                throw AppException.Conflict($"Kế hoạch đã \"{plan.Status}\", không thể {action}.");
            return plan;
        }

        /// <summary>
        /// Lưu thay đổi trong transaction, đọc lại trạng thái ngay trước khi lưu:
        /// nếu Admin vừa duyệt kế hoạch này thì không ghi đè.
        /// </summary>
        private async Task SaveIfStillEditableAsync(Plan plan, string action)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            // Khóa dòng kế hoạch (FOR UPDATE) rồi mới đọc lại trạng thái
            await _context.Database.ExecuteSqlInterpolatedAsync($"SELECT Id FROM Plans WHERE Id = {plan.Id} FOR UPDATE");
            string? currentStatus = await _context.Plans.AsNoTracking()
                .Where(p => p.Id == plan.Id)
                .Select(p => p.Status)
                .FirstOrDefaultAsync();
            if (!IsEditable(currentStatus))
                throw AppException.Conflict($"Kế hoạch vừa được Admin xử lý, không thể {action}. Vui lòng tải lại.");

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
        }

        /// <summary>Kiểm tra quyền thực tế: sự kiện phải được Admin giao cho đúng cán bộ này và còn diễn ra.</summary>
        private async Task EnsureAssignedAsync(int eventId, int staffId)
        {
            var ev = await _context.Events.AsNoTracking().FirstOrDefaultAsync(e => e.Id == eventId)
                     ?? throw AppException.NotFound("Không tìm thấy sự kiện!");
            if (ev.ManagerId != staffId)
                throw AppException.Forbidden("Bạn không được giao phụ trách sự kiện này nên không thể lập kế hoạch.");
            if (ev.Status == EventStatus.Cancelled)
                throw AppException.BadRequest("Sự kiện đã hủy, không thể lập kế hoạch.");
            if (EventRules.GetDisplayStatus(ev, DateTime.Now) == EventDisplayStatus.Finished)
                throw AppException.BadRequest("Sự kiện đã kết thúc, không thể lập kế hoạch.");
        }

        private static bool IsEditable(string? status) => status is PlanStatus.Pending or PlanStatus.Rejected;

        private const decimal MaxBudget = 100_000_000_000m;

        private static void CheckRequest(PlanRequest r)
        {
            if (string.IsNullOrWhiteSpace(r.PlanName)) throw AppException.BadRequest("Tên kế hoạch không được để trống!");
            if (r.StartDate == default) throw AppException.BadRequest("Vui lòng chọn thời gian bắt đầu!");
            if (r.EndDate != default && r.EndDate < r.StartDate) throw AppException.BadRequest("Thời gian kết thúc phải sau thời gian bắt đầu!");
            if (r.Budget < 0) throw AppException.BadRequest("Kinh phí không được âm!");
            if (r.Budget > MaxBudget) throw AppException.BadRequest("Kinh phí quá lớn (tối đa 100 tỷ đồng)!");
            if (decimal.Round(r.Budget, 0) != r.Budget) throw AppException.BadRequest("Kinh phí phải là số nguyên (VNĐ)!");
            if (r.MaxParticipants < 0) throw AppException.BadRequest("Số chỗ không được âm!");
        }

        private static void CopyToPlan(PlanRequest r, Plan p)
        {
            p.PlanName = r.PlanName.Trim();
            p.Objective = r.Objective?.Trim() ?? "";
            p.Description = r.Description?.Trim() ?? "";
            p.Location = r.Location?.Trim() ?? "";
            p.StartDate = r.StartDate;
            p.EndDate = r.EndDate == default ? r.StartDate : r.EndDate;
            p.Budget = r.Budget;
            p.MaxParticipants = r.MaxParticipants;
        }
    }
}
