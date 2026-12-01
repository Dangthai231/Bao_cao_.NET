using EventManager.Api.Controllers.Auth;
using Microsoft.AspNetCore.Authorization;
using EventManager.Api.Data;
using EventManager.Api.DTOs;
using EventManager.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace EventManager.Api.Controllers.CanBo
{
    [Route("api/canbo/tasks")]
    [Authorize(Roles = AuthHelper.CanBo + "," + AuthHelper.Admin)]
    [ApiController]
    public class TasksController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TasksController(AppDbContext context)
        {
            _context = context;
        }

        // --- 1. LẤY DANH SÁCH CÔNG VIỆC ---
        [HttpGet]
        public async Task<IActionResult> GetTasks([FromQuery] string? search, [FromQuery] string? trangThai, [FromQuery] long? suKienId)
        {
            var query = AuthHelper.ManagedTasks(_context, User);

            if (!string.IsNullOrWhiteSpace(trangThai) && !trangThai.Equals("Tất cả", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(t => t.TrangThai == trangThai);
            }

            if (suKienId.HasValue && suKienId.Value > 0)
            {
                query = query.Where(t => t.SuKienId == suKienId.Value);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                string kw = search.Trim().ToLower();
                query = query.Where(t =>
                    (t.MaCv != null && t.MaCv.ToLower().Contains(kw)) ||
                    t.TenCongViec.ToLower().Contains(kw) ||
                    (t.NhanSu != null && t.NhanSu.ToLower().Contains(kw)) ||
                    (t.TenSuKien != null && t.TenSuKien.ToLower().Contains(kw)) ||
                    (t.MoTa != null && t.MoTa.ToLower().Contains(kw)));
            }

            // Sắp xếp theo ID giảm dần (CV008 -> CV001)
            var tasks = await query.OrderByDescending(t => t.Id).ToListAsync();

            var result = tasks.Select(t => new TaskDto
            {
                Id = t.Id,
                MaCv = t.MaCv ?? $"CV{t.Id:D3}",
                TenCongViec = t.TenCongViec,
                MoTa = t.MoTa,
                SuKienId = t.SuKienId,
                TenSuKien = t.TenSuKien,
                NhanSu = t.NhanSu,
                MucDoUuTien = t.MucDoUuTien ?? "Trung bình",
                HanChot = t.HanChot,
                TienDo = t.TienDo,
                TrangThai = t.TrangThai ?? "Chưa bắt đầu",
                NgayTao = t.NgayTao
            }).ToList();

            return Ok(result);
        }

        // --- 2. LẤY THỐNG KÊ SUMMARY ---
        [HttpGet("summary")]
        public async Task<IActionResult> GetSummary()
        {
            var allTasks = await AuthHelper.ManagedTasks(_context, User).ToListAsync();
            var today = DateTime.Today;

            int tong = allTasks.Count;
            int dangThucHien = allTasks.Count(t => t.TrangThai == "Đang thực hiện");
            int hoanThanh = allTasks.Count(t => t.TrangThai == "Hoàn thành");
            int quaHan = allTasks.Count(t => t.TrangThai != "Hoàn thành" && t.HanChot.HasValue && t.HanChot.Value.Date < today);
            int tienDoTb = tong > 0 ? (int)Math.Round(allTasks.Average(t => t.TienDo)) : 0;

            return Ok(new TaskSummaryDto
            {
                TongCongViec = tong,
                DangThucHien = dangThucHien,
                HoanThanh = hoanThanh,
                QuaHan = quaHan,
                TienDoTrungBinh = tienDoTb
            });
        }

        // --- 3. LẤY DANH SÁCH SỰ KIỆN CHO DROPDOWN ---
        [HttpGet("events")]
        public async Task<IActionResult> GetEvents()
        {
            int me = AuthHelper.GetUserId(User);
            var events = await AuthHelper.ManagedEvents(_context, User).AsNoTracking()
                .Where(e => e.Status != "Cancelled")
                .OrderByDescending(e => e.ManagerId == me)
                .ThenByDescending(e => e.StartDate)
                .Select(e => new TaskEventOptionDto
                {
                    Id = e.Id,
                    TenSuKien = e.ManagerId == me ? e.Title + " (bạn phụ trách)" : e.Title
                })
                .ToListAsync();
            return Ok(events);
        }

        // --- 4. LẤY DANH SÁCH CÁN BỘ / NHÂN SỰ CHO DROPDOWN PHÂN CÔNG ---
        [HttpGet("users")]
        public async Task<IActionResult> GetUsers()
        {
            // Cán bộ đang hoạt động trong bảng Users (Admin tạo / khóa tài khoản là danh sách đổi theo)
            var users = await _context.Users.AsNoTracking()
                .Where(u => u.IsActive && (u.Role == AuthHelper.CanBo || u.Role == AuthHelper.Admin))
                .OrderBy(u => u.FullName)
                .Select(u => new TaskUserOptionDto
                {
                    DisplayText = $"{u.FullName} ({u.Username})",
                    Username = u.Username,
                    FullName = u.FullName ?? u.Username
                })
                .ToListAsync();
            return Ok(users);
        }

        // Tìm tài khoản được phân công từ chuỗi "Họ tên (username)" hoặc username
        private async Task<Models.User?> FindStaffAsync(string? nhanSu)
        {
            if (string.IsNullOrWhiteSpace(nhanSu)) return null;
            string text = nhanSu.Trim();
            string username = text;
            int open = text.LastIndexOf('('), close = text.LastIndexOf(')');
            if (open >= 0 && close > open) username = text.Substring(open + 1, close - open - 1).Trim();
            // Chỉ nhận Cán bộ / Admin đang hoạt động (cùng danh sách với GET api/canbo/tasks/users)
            return await _context.Users.FirstOrDefaultAsync(u =>
                (u.Username == username || u.FullName == text) && u.IsActive &&
                (u.Role == AuthHelper.CanBo || u.Role == AuthHelper.Admin));
        }

        // Giữ tiến độ và trạng thái luôn khớp nhau
        private static void NormalizeProgress(CongViec t)
        {
            t.TienDo = Math.Clamp(t.TienDo, 0, 100);
            if (t.TrangThai == "Hoàn thành") t.TienDo = 100;
            else if (t.TienDo == 100) t.TrangThai = "Hoàn thành";
            else if (t.TienDo > 0 && (string.IsNullOrWhiteSpace(t.TrangThai) || t.TrangThai == "Chưa bắt đầu")) t.TrangThai = "Đang thực hiện";
            else if (string.IsNullOrWhiteSpace(t.TrangThai)) t.TrangThai = "Chưa bắt đầu";
        }

        // --- 5. LẤY CHI TIẾT 1 CÔNG VIỆC ---
        [HttpGet("{id}")]
        public async Task<IActionResult> GetTaskById(long id)
        {
            var t = await AuthHelper.ManagedTasks(_context, User).FirstOrDefaultAsync(t => t.Id == id);
            if (t == null)
                return NotFound(new { message = "Không tìm thấy công việc này!" });

            return Ok(new TaskDto
            {
                Id = t.Id,
                MaCv = t.MaCv ?? $"CV{t.Id:D3}",
                TenCongViec = t.TenCongViec,
                MoTa = t.MoTa,
                SuKienId = t.SuKienId,
                TenSuKien = t.TenSuKien,
                NhanSu = t.NhanSu,
                MucDoUuTien = t.MucDoUuTien ?? "Trung bình",
                HanChot = t.HanChot,
                TienDo = t.TienDo,
                TrangThai = t.TrangThai ?? "Chưa bắt đầu",
                NgayTao = t.NgayTao
            });
        }

        // --- 6. TẠO CÔNG VIỆC MỚI ---
        [HttpPost]
        public async Task<IActionResult> CreateTask([FromBody] CreateTaskDto request)
        {
            if (string.IsNullOrWhiteSpace(request.TenCongViec))
                return BadRequest(new { message = "Tên công việc không được để trống!" });

            // Tự sinh mã CV tiếp theo
            string nextMaCv = "CV001";
            var existingMaCvs = await _context.CongViecs
                .Where(t => t.MaCv != null && t.MaCv.StartsWith("CV"))
                .Select(t => t.MaCv)
                .ToListAsync();

            int maxNum = 0;
            foreach (var code in existingMaCvs)
            {
                if (code != null && code.Length > 2 && int.TryParse(code.Substring(2), out int num))
                {
                    if (num > maxNum) maxNum = num;
                }
            }
            nextMaCv = $"CV{maxNum + 1:D3}";

            // Lấy tên sự kiện nếu chưa có
            string? tenSuKien = request.TenSuKien;
            if (request.SuKienId.HasValue)
            {
                var ev = await AuthHelper.ManagedEvents(_context, User).FirstOrDefaultAsync(e => e.Id == request.SuKienId.Value);
                if (ev == null) return BadRequest(new { message = "Không tìm thấy sự kiện trong phạm vi quản lý!" });
                tenSuKien = ev.Title;
            }
            var staff = await FindStaffAsync(request.NhanSu);
            if (!string.IsNullOrWhiteSpace(request.NhanSu) && staff == null)
                return BadRequest(new { message = "Nhân sự phải là cán bộ đang hoạt động!" });

            var congViec = new CongViec
            {
                MaCv = nextMaCv,
                TenCongViec = request.TenCongViec.Trim(),
                MoTa = request.MoTa?.Trim(),
                SuKienId = request.SuKienId,
                TenSuKien = tenSuKien,
                NhanSu = request.NhanSu?.Trim(),
                NhanSuId = staff?.Id,
                MucDoUuTien = string.IsNullOrWhiteSpace(request.MucDoUuTien) ? "Trung bình" : request.MucDoUuTien,
                HanChot = request.HanChot,
                TienDo = Math.Clamp(request.TienDo, 0, 100),
                TrangThai = string.IsNullOrWhiteSpace(request.TrangThai) ? "Chưa bắt đầu" : request.TrangThai,
                NgayTao = DateTime.Now
            };
            NormalizeProgress(congViec);

            _context.CongViecs.Add(congViec);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Tạo công việc thành công!", id = congViec.Id, maCv = congViec.MaCv });
        }

        // --- 7. CẬP NHẬT CÔNG VIỆC ---
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTask(long id, [FromBody] UpdateTaskDto request)
        {
            var task = await AuthHelper.ManagedTasks(_context, User).FirstOrDefaultAsync(t => t.Id == id);
            if (task == null)
                return NotFound(new { message = "Không tìm thấy công việc để cập nhật!" });

            if (string.IsNullOrWhiteSpace(request.TenCongViec))
                return BadRequest(new { message = "Tên công việc không được để trống!" });

            task.TenCongViec = request.TenCongViec.Trim();
            task.MoTa = request.MoTa?.Trim();
            task.SuKienId = request.SuKienId;

            if (request.SuKienId.HasValue)
            {
                var ev = await AuthHelper.ManagedEvents(_context, User).FirstOrDefaultAsync(e => e.Id == request.SuKienId.Value);
                if (ev == null) return BadRequest(new { message = "Không tìm thấy sự kiện trong phạm vi quản lý!" });
                task.TenSuKien = ev.Title;
            }
            else task.TenSuKien = null;

            // Chỉ kiểm tra khi đổi người phụ trách (dữ liệu cũ có thể ghi tên tự do)
            if ((request.NhanSu?.Trim() ?? "") != (task.NhanSu ?? ""))
            {
                var staff = await FindStaffAsync(request.NhanSu);
                if (!string.IsNullOrWhiteSpace(request.NhanSu) && staff == null)
                    return BadRequest(new { message = "Nhân sự phải là cán bộ đang hoạt động!" });
                task.NhanSuId = staff?.Id;
            }
            task.NhanSu = request.NhanSu?.Trim();
            task.MucDoUuTien = string.IsNullOrWhiteSpace(request.MucDoUuTien) ? "Trung bình" : request.MucDoUuTien;
            task.HanChot = request.HanChot;
            task.TienDo = Math.Clamp(request.TienDo, 0, 100);
            task.TrangThai = request.TrangThai;
            NormalizeProgress(task);

            await _context.SaveChangesAsync();

            return Ok(new { message = "Cập nhật công việc thành công!" });
        }

        // --- 8. PHÂN CÔNG NHÂN SỰ ---
        [HttpPut("{id}/assign")]
        public async Task<IActionResult> AssignTask(long id, [FromBody] AssignTaskDto request)
        {
            var task = await AuthHelper.ManagedTasks(_context, User).FirstOrDefaultAsync(t => t.Id == id);
            if (task == null)
                return NotFound(new { message = "Không tìm thấy công việc!" });

            var staff = await FindStaffAsync(request.NhanSu);
            if (!string.IsNullOrWhiteSpace(request.NhanSu) && staff == null)
                return BadRequest(new { message = "Nhân sự không tồn tại hoặc đã bị khóa!" });

            task.NhanSu = request.NhanSu?.Trim();
            task.NhanSuId = staff?.Id;
            await _context.SaveChangesAsync();

            return Ok(new { message = "Phân công nhân sự thành công!" });
        }

        // --- 9. ĐÁNH DẤU HOÀN THÀNH ---
        [HttpPut("{id}/complete")]
        public async Task<IActionResult> CompleteTask(long id)
        {
            var task = await AuthHelper.ManagedTasks(_context, User).FirstOrDefaultAsync(t => t.Id == id);
            if (task == null)
                return NotFound(new { message = "Không tìm thấy công việc!" });

            task.TienDo = 100;
            task.TrangThai = "Hoàn thành";
            await _context.SaveChangesAsync();

            return Ok(new { message = "Đã đánh dấu hoàn thành công việc!" });
        }

        // --- 10. XÓA CÔNG VIỆC ---
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(long id)
        {
            var task = await AuthHelper.ManagedTasks(_context, User).FirstOrDefaultAsync(t => t.Id == id);
            if (task == null)
                return NotFound(new { message = "Không tìm thấy công việc để xóa!" });

            _context.CongViecs.Remove(task);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Xóa công việc thành công!" });
        }
    }
}
