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
    /// Luồng: Admin tạo sự kiện và phân công → Cán bộ lập kế hoạch cho sự kiện mình phụ trách (Chờ duyệt)
    /// → Admin duyệt / từ chối (có lý do) → bị từ chối thì Cán bộ sửa và gửi lại.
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

        /// <summary>Gửi kế hoạch mới cho Admin duyệt. Trả về Id kế hoạch.</summary>
        public async Task<int> CreateAsync(PlanRequest request, int staffId)
        {
            CheckRequest(request);
            var ev = await FindManagedEventAsync(request.EventId, staffId);

            var plan = new Plan { Status = PlanStatus.Pending, CreatedById = staffId };
            CopyToPlan(request, ev, plan);
            _context.Plans.Add(plan);
            await _context.SaveChangesAsync();
            return plan.Id;
        }

        /// <summary>Sửa kế hoạch đang chờ duyệt / bị từ chối; sau khi sửa kế hoạch quay về "Chờ duyệt".</summary>
        public async Task UpdateAsync(int id, PlanRequest request, int staffId)
        {
            var plan = await FindEditablePlanAsync(id, staffId, "sửa");
            CheckRequest(request);
            var ev = await FindManagedEventAsync(request.EventId, staffId);

            CopyToPlan(request, ev, plan);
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

        private static bool IsEditable(string? status) => status is PlanStatus.Pending or PlanStatus.Rejected;

        private static void CheckRequest(PlanRequest r)
        {
            if (string.IsNullOrWhiteSpace(r.PlanName)) throw AppException.BadRequest("Tên kế hoạch không được để trống!");
            if (r.Budget < 0) throw AppException.BadRequest("Kinh phí không được âm!");
            if (r.Budget > MaxBudget) throw AppException.BadRequest("Kinh phí quá lớn (tối đa 1 tỷ đồng)!");
            if (decimal.Round(r.Budget, 0) != r.Budget) throw AppException.BadRequest("Kinh phí phải là số nguyên (VNĐ)!");
        }

        /// <summary>Bằng giới hạn ô Kinh phí trên giao diện.</summary>
        private const decimal MaxBudget = 1_000_000_000m;

        /// <summary>
        /// Kiểm tra ở backend (không tin giao diện): kế hoạch phải gắn với sự kiện chưa hủy
        /// mà chính cán bộ này đang được phân công phụ trách.
        /// </summary>
        private async Task<Event> FindManagedEventAsync(int eventId, int staffId)
        {
            return await _context.Events.AsNoTracking().FirstOrDefaultAsync(e =>
                       e.Id == eventId && e.ManagerId == staffId && e.Status != EventStatus.Cancelled)
                   ?? throw AppException.BadRequest("Vui lòng chọn sự kiện bạn đang được phân công phụ trách.");
        }

        /// <summary>Địa điểm, thời gian, số chỗ lấy từ sự kiện Admin đã tạo; cán bộ chỉ nhập phần kế hoạch.</summary>
        private static void CopyToPlan(PlanRequest r, Event ev, Plan p)
        {
            p.EventId = r.EventId;
            p.PlanName = r.PlanName.Trim();
            p.Objective = r.Objective?.Trim() ?? "";
            p.Description = r.Description?.Trim() ?? "";
            p.Budget = r.Budget;
            p.Location = ev.Location ?? "";
            p.StartDate = ev.StartDate;
            p.EndDate = ev.EndDate ?? ev.StartDate;
            p.MaxParticipants = ev.MaxParticipants;
        }
    }
}
