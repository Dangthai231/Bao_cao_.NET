using EventManager.Api.Common;
using EventManager.Api.Data;
using EventManager.Api.DTOs.SinhVien;
using EventManager.Api.Errors;
using EventManager.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace EventManager.Api.Services
{
    /// <summary>
    /// Nghiệp vụ của Sinh viên: tra cứu sự kiện, đăng ký, hủy đăng ký, xem các sự kiện đã đăng ký.
    /// </summary>
    public class RegistrationService
    {
        private readonly AppDbContext _context;

        public RegistrationService(AppDbContext context)
        {
            _context = context;
        }

        // ───────────── Tra cứu sự kiện ─────────────

        /// <summary>Tìm sự kiện theo tên / địa điểm / mô tả và khoảng ngày diễn ra.</summary>
        public async Task<List<StudentEventDto>> SearchEventsAsync(int studentId, string? keyword, DateTime? fromDate, DateTime? toDate)
        {
            var query = _context.Events.AsQueryable();
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                string kw = keyword.Trim();
                query = query.Where(e => e.Title.Contains(kw)
                                      || (e.Location != null && e.Location.Contains(kw))
                                      || (e.Description != null && e.Description.Contains(kw)));
            }
            if (fromDate.HasValue)
            {
                var from = fromDate.Value.Date;
                query = query.Where(e => e.StartDate >= from);
            }
            if (toDate.HasValue)
            {
                var toExclusive = toDate.Value.Date.AddDays(1);
                query = query.Where(e => e.StartDate < toExclusive);
            }

            var events = await query.OrderByDescending(e => e.StartDate).ToListAsync();
            return await ToStudentEventDtosAsync(events, studentId);
        }

        public async Task<StudentEventDto> GetEventAsync(int studentId, int eventId)
        {
            var ev = await _context.Events.FindAsync(eventId) ?? throw AppException.NotFound("Không tìm thấy sự kiện!");
            return (await ToStudentEventDtosAsync(new List<Event> { ev }, studentId))[0];
        }

        // ───────────── Đăng ký ─────────────

        public async Task<List<RegistrationDto>> GetMyRegistrationsAsync(int studentId)
        {
            var rows = await (from p in _context.Participants
                              join e in _context.Events on p.EventId equals e.Id
                              where p.UserId == studentId
                              orderby p.RegisteredAt descending
                              select new { p, e }).ToListAsync();
            var now = DateTime.Now;
            return rows.Select(r => ToRegistrationDto(r.p, r.e, now)).ToList();
        }

        public async Task<RegistrationDto> GetRegistrationAsync(int studentId, int registrationId)
        {
            var p = await _context.Participants.FirstOrDefaultAsync(x => x.Id == registrationId && x.UserId == studentId)
                    ?? throw AppException.NotFound("Không tìm thấy thông tin đăng ký!");
            var e = await _context.Events.FindAsync(p.EventId)
                    ?? throw AppException.NotFound("Sự kiện không còn tồn tại!");
            return ToRegistrationDto(p, e, DateTime.Now);
        }

        /// <summary>
        /// Đăng ký sự kiện. Kiểm tra: đúng là sinh viên, sự kiện còn mở, chưa đăng ký, còn chỗ.
        /// Nếu trước đó đã hủy thì đăng ký lại trên phiếu cũ.
        /// </summary>
        public async Task<RegistrationDto> RegisterAsync(int studentId, int eventId)
        {
            var student = await _context.Users.FindAsync(studentId);
            if (student == null || !Roles.IsStudent(student.Role))
                throw AppException.BadRequest("Tài khoản không phải sinh viên!");

            // Khóa dòng sự kiện tới hết transaction: các lượt đăng ký cùng sự kiện xếp hàng lần lượt,
            // nên đếm số chỗ luôn đúng và 2 người không thể cùng lấy chỗ cuối cùng.
            await using var transaction = await _context.Database.BeginTransactionAsync();
            await _context.Database.ExecuteSqlInterpolatedAsync($"SELECT Id FROM Events WHERE Id = {eventId} FOR UPDATE");
            var ev = await _context.Events.FindAsync(eventId) ?? throw AppException.NotFound("Không tìm thấy sự kiện!");

            var now = DateTime.Now;
            if (!EventRules.IsOpenForRegistration(ev, now))
                throw AppException.BadRequest($"Sự kiện {EventRules.GetDisplayStatus(ev, now).ToLower()}, không thể đăng ký!");

            var existing = await _context.Participants.FirstOrDefaultAsync(p => p.UserId == studentId && p.EventId == eventId);
            if (existing != null && !ParticipantRules.IsCancelled(existing))
                throw AppException.Conflict("Bạn đã đăng ký sự kiện này rồi!");

            if (await IsFullAsync(ev))
                throw AppException.BadRequest("Sự kiện đã đủ số lượng đăng ký!");

            var registration = existing ?? new Participant { UserId = studentId, EventId = eventId, Role = "Sinh viên" };
            registration.FullName = student.FullName ?? student.Username;
            registration.Email = student.Email;
            registration.PhoneNumber = student.PhoneNumber;
            registration.RegisteredAt = now;
            registration.ConfirmationStatus = RegistrationStatus.Registered;
            registration.AttendanceStatus = AttendanceStatus.NotYet;
            registration.Attended = false;

            if (existing == null)
            {
                _context.Participants.Add(registration);
                await _context.SaveChangesAsync();                       // lưu để có Id
                registration.ParticipantCode = $"TG{registration.Id:D3}"; // mã người tham gia theo Id
            }
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return ToRegistrationDto(registration, ev, now);
        }

        /// <summary>Hủy đăng ký (chỉ trước khi sự kiện bắt đầu).</summary>
        public async Task CancelAsync(int studentId, int registrationId)
        {
            var p = await _context.Participants.FirstOrDefaultAsync(x => x.Id == registrationId && x.UserId == studentId)
                    ?? throw AppException.NotFound("Không tìm thấy thông tin đăng ký!");
            var ev = await _context.Events.FindAsync(p.EventId);
            if (ev == null || !ParticipantRules.CanCancel(p, ev, DateTime.Now))
                throw AppException.BadRequest("Chỉ được hủy đăng ký trước khi sự kiện bắt đầu!");

            p.ConfirmationStatus = RegistrationStatus.Cancelled;
            await _context.SaveChangesAsync();
        }

        // ───────────── Hàm phụ ─────────────

        private async Task<bool> IsFullAsync(Event ev)
        {
            if (ev.MaxParticipants <= 0) return false; // 0 = không giới hạn
            int registered = await _context.Participants
                .CountAsync(p => p.EventId == ev.Id && p.ConfirmationStatus != RegistrationStatus.Cancelled);
            return registered >= ev.MaxParticipants;
        }

        /// <summary>Đổi sự kiện sang DTO cho sinh viên: số người đã đăng ký, mình đã đăng ký chưa, còn đăng ký được không.</summary>
        private async Task<List<StudentEventDto>> ToStudentEventDtosAsync(List<Event> events, int studentId)
        {
            var eventIds = events.Select(e => e.Id).ToList();
            var activeRegistrations = await _context.Participants
                .Where(p => eventIds.Contains(p.EventId) && p.ConfirmationStatus != RegistrationStatus.Cancelled)
                .Select(p => new { p.EventId, p.UserId })
                .ToListAsync();

            var countByEvent = activeRegistrations.GroupBy(r => r.EventId).ToDictionary(g => g.Key, g => g.Count());
            var myEventIds = activeRegistrations.Where(r => r.UserId == studentId).Select(r => r.EventId).ToHashSet();
            var now = DateTime.Now;

            return events.Select(e =>
            {
                int count = countByEvent.GetValueOrDefault(e.Id);
                bool isRegistered = myEventIds.Contains(e.Id);
                bool isFull = e.MaxParticipants > 0 && count >= e.MaxParticipants;

                return new StudentEventDto
                {
                    Id = e.Id,
                    Title = e.Title,
                    Description = e.Description ?? string.Empty,
                    Location = e.Location ?? string.Empty,
                    StartDate = e.StartDate,
                    EndDate = e.EndDate,
                    Status = EventRules.GetDisplayStatus(e, now),
                    RegisteredCount = count,
                    MaxParticipants = e.MaxParticipants,
                    IsRegistered = isRegistered,
                    CanRegister = !isRegistered && !isFull && EventRules.IsOpenForRegistration(e, now)
                };
            }).ToList();
        }

        private static RegistrationDto ToRegistrationDto(Participant p, Event e, DateTime now) => new()
        {
            RegistrationId = p.Id,
            ParticipantCode = ParticipantRules.GetCode(p),
            EventId = e.Id,
            EventTitle = e.Title,
            Location = e.Location ?? string.Empty,
            StartDate = e.StartDate,
            EndDate = e.EndDate,
            EventStatus = EventRules.GetDisplayStatus(e, now),
            RegisteredAt = p.RegisteredAt,
            ConfirmationStatus = ParticipantRules.GetConfirmation(p),
            AttendanceStatus = ParticipantRules.GetAttendance(p),
            CanCancel = ParticipantRules.CanCancel(p, e, now)
        };
    }
}
