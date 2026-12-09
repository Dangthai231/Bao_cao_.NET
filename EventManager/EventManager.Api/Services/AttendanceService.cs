using EventManager.Api.Common;
using EventManager.Api.Data;
using EventManager.Api.DTOs;
using EventManager.Api.Errors;
using EventManager.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace EventManager.Api.Services
{
    /// <summary>
    /// Nghiệp vụ "Quản lý người tham gia" của Cán bộ: xem danh sách đăng ký theo sự kiện và điểm danh.
    /// Cán bộ chỉ thấy sự kiện mình phụ trách (xem StaffScope).
    /// </summary>
    public class AttendanceService
    {
        private readonly AppDbContext _context;

        public AttendanceService(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>Danh sách sự kiện kèm số người đăng ký / đã điểm danh / vắng / chưa điểm danh.
        /// Dòng đầu tiên là tổng của tất cả sự kiện.</summary>
        public async Task<List<ParticipantEventDto>> GetEventsWithCountsAsync(CurrentUser user)
        {
            var events = await StaffScope.ManagedEvents(_context, user).AsNoTracking()
                .OrderBy(e => e.StartDate).ThenBy(e => e.Id)
                .ToListAsync();
            var registrations = await StaffScope.ManagedParticipants(_context, user).AsNoTracking().ToListAsync();

            var result = new List<ParticipantEventDto>();
            var all = new ParticipantEventDto { Id = 0, MaSuKien = "ALL", TenSuKien = "Tất cả sự kiện" };
            FillCounts(all, registrations);
            result.Add(all);

            foreach (var ev in events)
            {
                var dto = new ParticipantEventDto
                {
                    Id = ev.Id,
                    MaSuKien = $"SK{ev.Id:D3}",
                    TenSuKien = ev.Title,
                    DiaDiem = ev.Location,
                    ThoiGianBatDau = DateTime.SpecifyKind(ev.StartDate, DateTimeKind.Local)
                };
                FillCounts(dto, registrations.Where(r => r.EventId == ev.Id).ToList());
                result.Add(dto);
            }
            return result;
        }

        /// <summary>Danh sách người đăng ký (của 1 sự kiện, hoặc tất cả nếu eventId = 0), có tìm kiếm và lọc điểm danh.</summary>
        public async Task<List<ParticipantItemDto>> GetParticipantsAsync(CurrentUser user, long? eventId, string? search, string? attendance)
        {
            var query = StaffScope.ManagedParticipants(_context, user).AsNoTracking();
            if (eventId.HasValue && eventId.Value > 0)
                query = query.Where(p => p.EventId == eventId.Value);
            var registrations = await query.ToListAsync();

            // Lấy tên sự kiện và thông tin tài khoản sinh viên một lần cho cả danh sách
            var eventIds = registrations.Select(r => r.EventId).Distinct().ToList();
            var userIds = registrations.Where(r => r.UserId.HasValue).Select(r => r.UserId!.Value).Distinct().ToList();
            var events = await _context.Events.AsNoTracking().Where(e => eventIds.Contains(e.Id)).ToDictionaryAsync(e => e.Id);
            var users = await _context.Users.AsNoTracking().Where(u => userIds.Contains(u.Id)).ToDictionaryAsync(u => u.Id);

            var list = registrations.Select(r => ToItemDto(r, events.GetValueOrDefault(r.EventId),
                r.UserId.HasValue ? users.GetValueOrDefault(r.UserId.Value) : null)).ToList();

            if (!string.IsNullOrWhiteSpace(search))
                list = list.Where(p => MatchesKeyword(p, search.Trim().ToLower())).ToList();
            if (!string.IsNullOrWhiteSpace(attendance) && !attendance.Equals("Tất cả", StringComparison.OrdinalIgnoreCase))
                list = list.Where(p => p.DiemDanh.Equals(attendance, StringComparison.OrdinalIgnoreCase)).ToList();

            return list.OrderBy(p => p.TenSuKien).ThenBy(p => p.HoTen).ToList();
        }

        /// <summary>Lưu điểm danh cho nhiều sinh viên cùng lúc. Một dòng lỗi thì không lưu dòng nào.</summary>
        public async Task<int> SaveAttendanceAsync(CurrentUser user, List<UpdateAttendanceItemDto> items)
        {
            if (items == null || items.Count == 0)
                throw AppException.BadRequest("Danh sách cập nhật trống!");

            await using var transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
            var ids = items.Select(r => r.DangKyId).Distinct().ToList();
            var registrations = await StaffScope.ManagedParticipants(_context, user)
                .Where(p => ids.Contains(p.Id))
                .ToListAsync();
            if (registrations.Count != ids.Count)
                throw AppException.NotFound("Có lượt đăng ký nằm ngoài phạm vi phụ trách.");
            if (ids.Count != items.Count)
                throw AppException.BadRequest("Danh sách có lượt đăng ký trùng.");

            var eventIds = registrations.Select(r => r.EventId).Distinct().ToList();
            var events = await _context.Events.Where(e => eventIds.Contains(e.Id)).ToDictionaryAsync(e => e.Id);

            foreach (var item in items)
            {
                var registration = registrations.First(r => r.Id == item.DangKyId);
                MarkAttendance(registration, item.DiemDanh, events.GetValueOrDefault(registration.EventId));
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            return items.Count;
        }

        /// <summary>
        /// Ghi điểm danh cho 1 lượt đăng ký. Không cho điểm danh khi sự kiện đã hủy,
        /// chưa tới giờ (mở trước 30 phút), hoặc sinh viên đã hủy đăng ký.
        /// </summary>
        private static void MarkAttendance(Participant p, string? status, Event? ev)
        {
            if (ev == null || ev.Status == EventStatus.Cancelled)
                throw AppException.BadRequest("Sự kiện đã bị hủy, không thể điểm danh!");
            if (status != AttendanceStatus.NotYet && DateTime.Now < ev.StartDate.AddMinutes(-30))
                throw AppException.BadRequest($"Sự kiện chưa diễn ra (bắt đầu {ev.StartDate:dd/MM/yyyy HH:mm}), chưa thể điểm danh!");
            if (ParticipantRules.IsCancelled(p))
                throw AppException.BadRequest("Sinh viên đã hủy đăng ký, không thể điểm danh!");
            if (status is not (AttendanceStatus.Present or AttendanceStatus.Absent or "Vắng mặt" or AttendanceStatus.NotYet))
                throw AppException.BadRequest("Trạng thái điểm danh không hợp lệ!");

            string value = status == "Vắng mặt" ? AttendanceStatus.Absent : status;
            p.AttendanceStatus = value;
            p.Attended = value == AttendanceStatus.Present;
        }

        private static void FillCounts(ParticipantEventDto dto, List<Participant> registrations)
        {
            var active = registrations.Where(r => !ParticipantRules.IsCancelled(r)).ToList();
            dto.TongSoNguoi = active.Count;
            dto.DaDiemDanh = active.Count(r => ParticipantRules.GetAttendance(r) == AttendanceStatus.Present);
            dto.Vang = active.Count(r => ParticipantRules.GetAttendance(r) == AttendanceStatus.Absent);
            dto.ChuaDiemDanh = active.Count(r => ParticipantRules.GetAttendance(r) == AttendanceStatus.NotYet);
        }

        /// <summary>Ưu tiên thông tin mới nhất trong tài khoản; không có tài khoản thì lấy từ phiếu đăng ký.</summary>
        private static ParticipantItemDto ToItemDto(Participant r, Event? ev, User? u) => new()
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
            DiemDanh = ParticipantRules.GetAttendance(r),
            TrangThai = ParticipantRules.IsCancelled(r) ? RegistrationStatus.Cancelled : "Đã xác nhận"
        };

        private static bool MatchesKeyword(ParticipantItemDto p, string keyword)
            => p.MaSinhVien.ToLower().Contains(keyword) || p.HoTen.ToLower().Contains(keyword)
               || p.Email.ToLower().Contains(keyword) || p.SoDienThoai.ToLower().Contains(keyword)
               || p.Lop.ToLower().Contains(keyword) || p.TenSuKien.ToLower().Contains(keyword);
    }
}
