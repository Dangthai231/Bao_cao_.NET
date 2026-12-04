using EventManager.Api.Controllers.SinhVien;
using EventManager.Api.Controllers.Auth;
using Microsoft.AspNetCore.Authorization;
using EventManager.Api.Data;
using EventManager.Api.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EventManager.Api.Controllers.CanBo
{
    [Route("api/canbo/participants")]
    [Authorize(Roles = AuthHelper.CanBo + "," + AuthHelper.Admin)]
    [ApiController]
    public class ParticipantsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ParticipantsController(AppDbContext context)
        {
            _context = context;
        }

        private IQueryable<Models.Event> AccessibleEvents() => AuthHelper.ManagedEvents(_context, User);

        private IQueryable<Models.Participant> AccessibleParticipants()
            => _context.Participants.Where(p => AccessibleEvents().Any(e => e.Id == p.EventId));

        // Trạng thái điểm danh dùng chung với phân hệ Sinh viên (bảng Participants)
        private const string Present = "Đã điểm danh";
        private const string Absent = "Vắng";
        private const string NotYet = "Chưa điểm danh";
        private const string Cancelled = "Đã hủy";

        private static string AttendanceOf(Models.Participant p) =>
            SinhVienHelper.GetAttendanceStatus(p);

        private static ParticipantEventDto Count(ParticipantEventDto dto, List<Models.Participant> regs)
        {
            var active = regs.Where(r => r.ConfirmationStatus != Cancelled).ToList();
            dto.TongSoNguoi = active.Count;
            dto.DaDiemDanh = active.Count(r => AttendanceOf(r) == Present);
            dto.Vang = active.Count(r => AttendanceOf(r) == Absent);
            dto.ChuaDiemDanh = active.Count(r => AttendanceOf(r) == NotYet);
            return dto;
        }

        // =========================================================================
        // 1. GET: api/canbo/participants/events - Danh sách sự kiện kèm số lượng SV
        //    Lấy từ bảng Events + Participants dùng chung (cùng nguồn với Admin và Sinh viên)
        // =========================================================================
        [HttpGet("events")]
        [Permission("Quản lý người tham gia", "Quản lý điểm danh", "Tra cứu kết quả điểm danh")]
        public async Task<IActionResult> GetEventsWithParticipantCounts()
        {
            var events = await AccessibleEvents().AsNoTracking()
                .OrderBy(e => e.StartDate).ThenBy(e => e.Id)
                .ToListAsync();
            var regs = await AccessibleParticipants().AsNoTracking().ToListAsync();

            var result = new List<ParticipantEventDto>
            {
                Count(new ParticipantEventDto { Id = 0, MaSuKien = "ALL", TenSuKien = "Tất cả sự kiện" }, regs)
            };
            foreach (var ev in events)
            {
                result.Add(Count(new ParticipantEventDto
                {
                    Id = ev.Id,
                    MaSuKien = $"SK{ev.Id:D3}",
                    TenSuKien = ev.Title,
                    DiaDiem = ev.Location,
                    ThoiGianBatDau = DateTime.SpecifyKind(ev.StartDate, DateTimeKind.Local)
                }, regs.Where(r => r.EventId == ev.Id).ToList()));
            }
            return Ok(result);
        }

        // =========================================================================
        // 2. GET: api/canbo/participants/by-event?suKienId=1&search=&diemDanh=
        // =========================================================================
        [HttpGet("by-event")]
        [Permission("Quản lý người tham gia", "Quản lý điểm danh", "Tra cứu kết quả điểm danh")]
        public async Task<IActionResult> GetParticipantsByEvent(
            [FromQuery] long? suKienId,
            [FromQuery] string? search,
            [FromQuery] string? diemDanh)
        {
            var query = AccessibleParticipants().AsNoTracking();
            if (suKienId.HasValue && suKienId.Value > 0)
                query = query.Where(p => p.EventId == suKienId.Value);
            var regs = await query.ToListAsync();

            var eventIds = regs.Select(r => r.EventId).Distinct().ToList();
            var userIds = regs.Where(r => r.UserId.HasValue).Select(r => r.UserId!.Value).Distinct().ToList();
            var events = await _context.Events.AsNoTracking().Where(e => eventIds.Contains(e.Id)).ToDictionaryAsync(e => e.Id);
            var users = await _context.Users.AsNoTracking().Where(u => userIds.Contains(u.Id)).ToDictionaryAsync(u => u.Id);

            var list = new List<ParticipantItemDto>();
            foreach (var r in regs)
            {
                events.TryGetValue(r.EventId, out var ev);
                Models.User? u = null;
                if (r.UserId.HasValue) users.TryGetValue(r.UserId.Value, out u);
                list.Add(new ParticipantItemDto
                {
                    DangKyId = r.Id,
                    SuKienId = r.EventId,
                    TenSuKien = ev?.Title ?? $"Sự kiện #{r.EventId}",
                    MaSinhVien = u?.StudentCode ?? r.ParticipantCode ?? string.Empty,
                    HoTen = u?.FullName ?? r.FullName,
                    Email = u?.Email ?? r.Email ?? string.Empty,
                    SoDienThoai = u?.PhoneNumber ?? r.PhoneNumber ?? string.Empty,
                    Lop = u?.ClassName ?? string.Empty,
                    TenDangNhap = u?.Username ?? string.Empty,
                    NgayDangKy = DateTime.SpecifyKind(r.RegisteredAt, DateTimeKind.Local),
                    DiemDanh = AttendanceOf(r),
                    TrangThai = r.ConfirmationStatus == Cancelled ? Cancelled : "Đã xác nhận"
                });
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                string kw = search.Trim().ToLower();
                list = list.Where(p =>
                    p.MaSinhVien.ToLower().Contains(kw) || p.HoTen.ToLower().Contains(kw) ||
                    p.Email.ToLower().Contains(kw) || p.SoDienThoai.ToLower().Contains(kw) ||
                    p.Lop.ToLower().Contains(kw) || p.TenSuKien.ToLower().Contains(kw)).ToList();
            }
            if (!string.IsNullOrWhiteSpace(diemDanh) && !diemDanh.Equals("Tất cả", StringComparison.OrdinalIgnoreCase))
                list = list.Where(p => p.DiemDanh.Equals(diemDanh, StringComparison.OrdinalIgnoreCase)).ToList();

            return Ok(list.OrderBy(p => p.TenSuKien).ThenBy(p => p.HoTen).ToList());
        }

        // Ghi điểm danh vào bảng Participants -> Sinh viên thấy ngay ở "Sự kiện đã đăng ký"
        private static string? ApplyAttendance(Models.Participant p, string? diemDanh, Models.Event? ev)
        {
            // Điểm danh theo đúng sự kiện: không điểm danh sự kiện đã hủy hoặc chưa đến giờ (mở trước 30 phút)
            if (ev == null || ev.Status == "Cancelled")
                return "Sự kiện đã bị hủy, không thể điểm danh!";
            if (diemDanh != NotYet && DateTime.Now < ev.StartDate.AddMinutes(-30))
                return $"Sự kiện chưa diễn ra (bắt đầu {ev.StartDate:dd/MM/yyyy HH:mm}), chưa thể điểm danh!";
            if (p.ConfirmationStatus == Cancelled)
                return "Sinh viên đã hủy đăng ký, không thể điểm danh!";
            if (diemDanh is not (Present or Absent or "Vắng mặt" or NotYet))
                return "Trạng thái điểm danh không hợp lệ!";
            string value = diemDanh == "Vắng mặt" ? Absent : diemDanh;
            p.AttendanceStatus = value;
            p.Attended = value == Present;
            return null;
        }

        // =========================================================================
        // 3. PUT: api/canbo/participants/attendance/{dangKyId} - Điểm danh 1 sinh viên
        // =========================================================================
        [HttpPut("attendance/{dangKyId}")]
        [Permission("Quản lý điểm danh")]
        public async Task<IActionResult> UpdateAttendanceSingle(long dangKyId, [FromBody] UpdateAttendanceItemDto request)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
            var p = await AccessibleParticipants().FirstOrDefaultAsync(p => p.Id == dangKyId);
            if (p == null)
                return NotFound(new { message = "Không tìm thấy thông tin đăng ký!" });

            string? error = ApplyAttendance(p, request.DiemDanh, await _context.Events.FindAsync(p.EventId));
            if (error != null) return BadRequest(new { message = error });

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            return Ok(new { message = "Cập nhật điểm danh thành công!", diemDanh = p.AttendanceStatus });
        }

        // =========================================================================
        // 4. PUT: api/canbo/participants/attendance/batch - Lưu điểm danh hàng loạt
        // =========================================================================
        [HttpPut("attendance/batch")]
        [Permission("Quản lý điểm danh")]
        public async Task<IActionResult> UpdateAttendanceBatch([FromBody] List<UpdateAttendanceItemDto> requests)
        {
            if (requests == null || requests.Count == 0)
                return BadRequest(new { message = "Danh sách cập nhật trống!" });

            await using var transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
            var ids = requests.Select(r => r.DangKyId).Distinct().ToList();
            var regs = await AccessibleParticipants().Where(p => ids.Contains(p.Id)).ToListAsync();
            if (regs.Count != ids.Count)
                return NotFound(new { message = "Có lượt đăng ký nằm ngoài phạm vi phụ trách." });
            if (ids.Count != requests.Count)
                return BadRequest(new { message = "Danh sách có lượt đăng ký trùng." });
            var eventIds = regs.Select(r => r.EventId).Distinct().ToList();
            var events = await _context.Events.Where(e => eventIds.Contains(e.Id)).ToDictionaryAsync(e => e.Id);
            int updatedCount = 0;
            foreach (var req in requests)
            {
                var p = regs.FirstOrDefault(x => x.Id == req.DangKyId);
                string? error = ApplyAttendance(p!, req.DiemDanh, events.GetValueOrDefault(p!.EventId));
                if (error != null) return BadRequest(new { message = error });
                updatedCount++;
            }
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            return Ok(new { message = $"Đã lưu điểm danh cho {updatedCount} sinh viên!", updatedCount });
        }

        // =========================================================================
        // 5. LEGACY ENDPOINTS (Giữ lại để tương thích ngược)
        // =========================================================================
        [HttpGet]
        [Permission("Quản lý người tham gia", "Quản lý điểm danh", "Tra cứu kết quả điểm danh")]
        public async Task<IActionResult> GetParticipants()
        {
            var participants = await AccessibleParticipants()
                .OrderBy(p => p.Id)
                .ToListAsync();

            var result = participants.Select(p => new ParticipantDto
            {
                ParticipantCode = string.IsNullOrWhiteSpace(p.ParticipantCode) ? $"TG{p.Id:D3}" : p.ParticipantCode,
                FullName = p.FullName,
                Email = p.Email ?? string.Empty,
                PhoneNumber = p.PhoneNumber ?? string.Empty,
                Role = string.IsNullOrWhiteSpace(p.Role) ? "Sinh viên" : p.Role,
                AttendanceStatus = string.IsNullOrWhiteSpace(p.AttendanceStatus)
                    ? (p.Attended ? "Đã điểm danh" : "Chưa điểm danh")
                    : (p.AttendanceStatus == "Có mặt" ? "Đã điểm danh" : (p.AttendanceStatus == "Vắng mặt" ? "Vắng" : p.AttendanceStatus)),
                ConfirmationStatus = string.IsNullOrWhiteSpace(p.ConfirmationStatus) ? "Đã xác nhận" : p.ConfirmationStatus
            }).ToList();

            return Ok(result);
        }

        [HttpPut("{code}/attendance")]
        [Permission("Quản lý điểm danh")]
        public async Task<IActionResult> UpdateAttendance(string code, [FromBody] UpdateAttendanceLegacyRequest request)
        {
            if (string.IsNullOrWhiteSpace(code) || request == null)
            {
                return BadRequest(new { message = "Dữ liệu không hợp lệ!" });
            }

            await using var transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
            var p = await AccessibleParticipants()
                .FirstOrDefaultAsync(x => x.ParticipantCode == code);

            if (p == null && code.StartsWith("TG") && int.TryParse(code.Substring(2), out int parsedId))
            {
                p = await AccessibleParticipants().FirstOrDefaultAsync(p => p.Id == parsedId);
            }

            if (p == null)
            {
                return NotFound(new { message = $"Không tìm thấy người tham gia có mã {code}!" });
            }

            // Dùng chung quy tắc với API mới: chỉ nhận trạng thái hợp lệ, không điểm danh người đã hủy
            string status = request.AttendanceStatus == "Có mặt" ? Present : request.AttendanceStatus;
            if (status != Present && status != Absent && status != "Vắng mặt" && status != NotYet)
                return BadRequest(new { message = "Trạng thái điểm danh không hợp lệ!" });

            string? error = ApplyAttendance(p, status, await _context.Events.FindAsync(p.EventId));
            if (error != null) return BadRequest(new { message = error });

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return Ok(new { message = "Cập nhật điểm danh thành công!", attendanceStatus = p.AttendanceStatus });
        }

        public class UpdateAttendanceLegacyRequest
        {
            public string AttendanceStatus { get; set; } = string.Empty;
        }
    }
}
