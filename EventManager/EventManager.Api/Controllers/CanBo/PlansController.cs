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
        [Permission("Lập kế hoạch sự kiện", "Chỉnh sửa kế hoạch", "Gửi kế hoạch xét duyệt")]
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
        [Permission("Lập kế hoạch sự kiện", "Gửi kế hoạch xét duyệt")]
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
        [Permission("Chỉnh sửa kế hoạch")]
        public async Task<IActionResult> Update(int id, [FromBody] PlanRequest request)
        {
            var plan = await _context.Plans.FirstOrDefaultAsync(p => p.Id == id && p.CreatedById == AuthHelper.GetUserId(User));
            if (plan == null) return NotFound(new { message = "Không tìm thấy kế hoạch của bạn!" });
            if (plan.Status != Pending && plan.Status != Rejected)
                return Conflict(new { message = $"Kế hoạch đã \"{plan.Status}\", không thể sửa." });

            string? error = Validate(request);
            if (error != null) return BadRequest(new { message = error });

            // Cập nhật có điều kiện trạng thái trong cùng 1 câu lệnh: nếu Admin vừa duyệt/từ chối
            // thì không ghi đè (tránh kế hoạch đã duyệt bị đưa về "Chờ duyệt").
            var data = new Plan();
            Copy(request, data);
            int updated = await _context.Plans
                .Where(p => p.Id == id && (p.Status == Pending || p.Status == Rejected))
                .ExecuteUpdateAsync(s => s
                    .SetProperty(p => p.PlanName, data.PlanName)
                    .SetProperty(p => p.Objective, data.Objective)
                    .SetProperty(p => p.Description, data.Description)
                    .SetProperty(p => p.Location, data.Location)
                    .SetProperty(p => p.StartDate, data.StartDate)
                    .SetProperty(p => p.EndDate, data.EndDate)
                    .SetProperty(p => p.Budget, data.Budget)
                    .SetProperty(p => p.Status, Pending)
                    .SetProperty(p => p.ReviewNote, (string?)null));
            if (updated == 0)
                return Conflict(new { message = "Kế hoạch vừa được Admin xử lý, không thể sửa. Vui lòng tải lại." });
            return Ok(new { message = "Đã cập nhật và gửi lại kế hoạch cho Admin duyệt!" });
        }

        // DELETE: api/canbo/plans/5 - Rút kế hoạch chưa được duyệt
        [HttpDelete("{id:int}")]
        [Permission("Chỉnh sửa kế hoạch")]
        public async Task<IActionResult> Delete(int id)
        {
            var plan = await _context.Plans.FirstOrDefaultAsync(p => p.Id == id && p.CreatedById == AuthHelper.GetUserId(User));
            if (plan == null) return NotFound(new { message = "Không tìm thấy kế hoạch của bạn!" });
            if (plan.Status != Pending && plan.Status != Rejected)
                return Conflict(new { message = $"Kế hoạch đã \"{plan.Status}\", không thể xóa." });

            int deleted = await _context.Plans
                .Where(p => p.Id == id && (p.Status == Pending || p.Status == Rejected))
                .ExecuteDeleteAsync();
            if (deleted == 0)
                return Conflict(new { message = "Kế hoạch vừa được Admin xử lý, không thể xóa. Vui lòng tải lại." });
            return Ok(new { message = "Đã xóa kế hoạch!" });
        }
    }
}
