using EventManager.Api.Controllers.Auth;
using EventManager.Api.Data;
using EventManager.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventManager.Api.Controllers.CanBo
{
    /// <summary>
    /// Cán bộ lập kế hoạch sự kiện và gửi Admin duyệt (bảng Plans dùng chung với Admin).
    /// Luồng: Cán bộ gửi (Chờ duyệt) → Admin duyệt / từ chối → Cán bộ xem kết quả, sửa và gửi lại nếu bị từ chối.
    /// Khi Admin duyệt, hệ thống tạo sự kiện và giao cho chính cán bộ này phụ trách.
    /// </summary>
    [Route("api/canbo/plans")]
    [Authorize(Roles = AuthHelper.CanBo + "," + AuthHelper.Admin)]
    [ApiController]
    public class PlansController : ControllerBase
    {
        private const string Pending = "Chờ duyệt";
        private const string Rejected = "Từ chối";
        private readonly AppDbContext _context;

        public PlansController(AppDbContext context)
        {
            _context = context;
        }

        public class PlanRequest
        {
            public string PlanName { get; set; } = string.Empty;
            public string Objective { get; set; } = string.Empty;
            public string Description { get; set; } = string.Empty;
            public string Location { get; set; } = string.Empty;
            public DateTime StartDate { get; set; }
            public DateTime EndDate { get; set; }
            public decimal Budget { get; set; }
        }

        // GET: api/canbo/plans - Kế hoạch do cán bộ đang đăng nhập lập, kèm kết quả duyệt
        [HttpGet]
        public async Task<IActionResult> GetMyPlans()
        {
            int me = AuthHelper.GetUserId(User);
            var plans = await _context.Plans.AsNoTracking()
                .Where(p => p.CreatedById == me)
                .OrderByDescending(p => p.Id)
                .ToListAsync();
            var eventIds = plans.Where(p => p.EventId.HasValue).Select(p => p.EventId!.Value).ToList();
            var titles = await _context.Events.Where(e => eventIds.Contains(e.Id)).ToDictionaryAsync(e => e.Id, e => e.Title);

            return Ok(plans.Select(p => new
            {
                p.Id, p.PlanName, p.Objective, p.Description, p.Location, p.StartDate, p.EndDate, p.Budget,
                p.Status, p.ReviewNote, p.EventId,
                EventTitle = p.EventId.HasValue && titles.TryGetValue(p.EventId.Value, out var t) ? t : ""
            }));
        }

        private static string? Validate(PlanRequest r)
        {
            if (string.IsNullOrWhiteSpace(r.PlanName)) return "Tên kế hoạch không được để trống!";
            if (r.StartDate == default) return "Vui lòng chọn thời gian bắt đầu!";
            if (r.EndDate != default && r.EndDate < r.StartDate) return "Thời gian kết thúc phải sau thời gian bắt đầu!";
            if (r.Budget < 0) return "Kinh phí không được âm!";
            return null;
        }

        private static void Copy(PlanRequest r, Plan p)
        {
            p.PlanName = r.PlanName.Trim();
            p.Objective = r.Objective?.Trim() ?? "";
            p.Description = r.Description?.Trim() ?? "";
            p.Location = r.Location?.Trim() ?? "";
            p.StartDate = r.StartDate;
            p.EndDate = r.EndDate == default ? r.StartDate : r.EndDate;
            p.Budget = r.Budget;
        }

        // POST: api/canbo/plans - Gửi kế hoạch mới cho Admin duyệt
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] PlanRequest request)
        {
            string? error = Validate(request);
            if (error != null) return BadRequest(new { message = error });

            var plan = new Plan { Status = Pending, CreatedById = AuthHelper.GetUserId(User) };
            Copy(request, plan);
            _context.Plans.Add(plan);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Đã gửi kế hoạch cho Admin duyệt!", id = plan.Id });
        }

        // PUT: api/canbo/plans/5 - Sửa kế hoạch đang chờ duyệt / bị từ chối (gửi lại để duyệt)
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] PlanRequest request)
        {
            var plan = await _context.Plans.FirstOrDefaultAsync(p => p.Id == id && p.CreatedById == AuthHelper.GetUserId(User));
            if (plan == null) return NotFound(new { message = "Không tìm thấy kế hoạch của bạn!" });
            if (plan.Status != Pending && plan.Status != Rejected)
                return Conflict(new { message = $"Kế hoạch đã \"{plan.Status}\", không thể sửa." });

            string? error = Validate(request);
            if (error != null) return BadRequest(new { message = error });

            Copy(request, plan);
            plan.Status = Pending;
            plan.ReviewNote = null;
            await _context.SaveChangesAsync();
            return Ok(new { message = "Đã cập nhật và gửi lại kế hoạch cho Admin duyệt!" });
        }

        // DELETE: api/canbo/plans/5 - Rút kế hoạch chưa được duyệt
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var plan = await _context.Plans.FirstOrDefaultAsync(p => p.Id == id && p.CreatedById == AuthHelper.GetUserId(User));
            if (plan == null) return NotFound(new { message = "Không tìm thấy kế hoạch của bạn!" });
            if (plan.Status != Pending && plan.Status != Rejected)
                return Conflict(new { message = $"Kế hoạch đã \"{plan.Status}\", không thể xóa." });

            _context.Plans.Remove(plan);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Đã xóa kế hoạch!" });
        }
    }
}
