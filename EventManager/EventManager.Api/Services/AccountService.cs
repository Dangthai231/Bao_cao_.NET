using EventManager.Api.Common;
using EventManager.Api.Data;
using EventManager.Api.DTOs;
using EventManager.Api.Errors;
using EventManager.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace EventManager.Api.Services
{
    /// <summary>
    /// Nghiệp vụ "Quản lý tài khoản" của Admin: tra cứu, tạo, sửa, khóa/mở khóa, đặt lại mật khẩu.
    /// </summary>
    public class AccountService
    {
        private readonly AppDbContext _context;

        public AccountService(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>Tìm tài khoản theo từ khóa (tên đăng nhập, họ tên, email, mã SV, Id), vai trò, trạng thái.</summary>
        public async Task<List<AdminAccountDto>> SearchAsync(string? keyword, string? role, bool? active)
        {
            var query = _context.Users.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                string kw = keyword.Trim();
                bool isNumber = int.TryParse(kw, out int id);
                query = query.Where(u => u.Username.Contains(kw)
                    || (u.FullName != null && u.FullName.Contains(kw))
                    || (u.Email != null && u.Email.Contains(kw))
                    || (u.StudentCode != null && u.StudentCode.Contains(kw))
                    || (isNumber && u.Id == id));
            }
            if (!string.IsNullOrWhiteSpace(role))
                query = query.Where(u => u.Role == role);
            if (active.HasValue)
                query = query.Where(u => u.IsActive == active.Value);

            var users = await query.OrderBy(u => u.Id).ToListAsync();
            return users.Select(ToDto).ToList();
        }

        public async Task<AdminAccountDto> GetAsync(int id)
        {
            var user = await _context.Users.FindAsync(id) ?? throw AppException.NotFound();
            return ToDto(user);
        }

        public async Task CreateAsync(AdminAccountRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.FullName))
                throw AppException.BadRequest("Vui lòng nhập tên đăng nhập và họ tên.");
            if (!Roles.IsValid(request.Role))
                throw AppException.BadRequest("Vai trò không hợp lệ.");
            if (!InputRules.IsValidPassword(request.Password))
                throw AppException.BadRequest(InputRules.PasswordError);
            CheckContact(request);

            string username = request.Username.Trim();
            string? email = InputRules.Clean(request.Email);
            string? studentCode = InputRules.Clean(request.StudentCode);
            string? className = InputRules.Clean(request.ClassName);
            if (request.Role == Roles.SinhVien && studentCode == null)
                throw AppException.BadRequest("Vui lòng nhập mã sinh viên.");
            if (request.Role == Roles.SinhVien && className == null)
                throw AppException.BadRequest("Vui lòng nhập lớp.");

            // Transaction Serializable: 2 Admin tạo cùng lúc không thể cùng vượt qua bước kiểm tra trùng
            await using var transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
            if (await _context.Users.AnyAsync(u => u.Username == username))
                throw AppException.Conflict("Tên đăng nhập đã tồn tại.");
            await CheckDuplicateAsync(0, email, studentCode);

            _context.Users.Add(new User
            {
                Username = username,
                FullName = request.FullName.Trim(),
                Role = request.Role,
                Email = email,
                PhoneNumber = InputRules.Clean(request.PhoneNumber),
                ClassName = className,
                StudentCode = studentCode,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                IsActive = true
            });
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
        }

        public async Task UpdateAsync(int id, AdminAccountRequest request)
        {
            var user = await _context.Users.FindAsync(id) ?? throw AppException.NotFound();

            if (string.IsNullOrWhiteSpace(request.FullName))
                throw AppException.BadRequest("Họ tên không được để trống.");
            CheckContact(request);

            string? email = InputRules.Clean(request.Email);
            string? studentCode = InputRules.Clean(request.StudentCode);
            string? className = InputRules.Clean(request.ClassName);
            // Sinh viên đã có mã SV / lớp thì không được xóa trống
            bool isStudent = user.Role == Roles.SinhVien;
            if (isStudent && !string.IsNullOrWhiteSpace(user.StudentCode) && studentCode == null)
                throw AppException.BadRequest("Vui lòng nhập mã sinh viên.");
            if (isStudent && !string.IsNullOrWhiteSpace(user.ClassName) && className == null)
                throw AppException.BadRequest("Vui lòng nhập lớp.");
            await CheckDuplicateAsync(id, email, studentCode);

            user.FullName = request.FullName.Trim();
            user.Email = email;
            user.PhoneNumber = InputRules.Clean(request.PhoneNumber);
            user.ClassName = className;
            user.StudentCode = studentCode;
            await ProfileService.CopyContactToRegistrationsAsync(_context, user);

            await _context.SaveChangesAsync();
        }

        /// <summary>Khóa / mở khóa. Không được tự khóa mình và không được khóa Admin cuối cùng.</summary>
        public async Task ChangeStateAsync(int id, bool isActive, int currentAdminId)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
            var user = await _context.Users.FindAsync(id) ?? throw AppException.NotFound();

            if (!isActive)
            {
                if (id == currentAdminId)
                    throw AppException.BadRequest("Không thể tự khóa tài khoản của chính mình.");

                bool isLastAdmin = user.Role == Roles.Admin
                    && !await _context.Users.AnyAsync(u => u.Id != id && u.Role == Roles.Admin && u.IsActive);
                if (isLastAdmin)
                    throw AppException.BadRequest("Không thể khóa tài khoản Admin cuối cùng.");
            }

            user.IsActive = isActive;
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
        }

        public async Task ResetPasswordAsync(int id, string password)
        {
            var user = await _context.Users.FindAsync(id) ?? throw AppException.NotFound();
            if (!InputRules.IsValidPassword(password))
                throw AppException.BadRequest(InputRules.PasswordError);

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(password);
            await _context.SaveChangesAsync();
        }

        private static void CheckContact(AdminAccountRequest request)
        {
            if (!InputRules.IsValidEmail(request.Email))
                throw AppException.BadRequest("Email không hợp lệ.");
            if (!InputRules.IsValidPhone(request.PhoneNumber))
                throw AppException.BadRequest(InputRules.PhoneError);
        }

        /// <summary>Email / mã SV không được trùng tài khoản khác (excludeId = tài khoản đang sửa).</summary>
        private async Task CheckDuplicateAsync(int excludeId, string? email, string? studentCode)
        {
            if (email != null && await _context.Users.AnyAsync(u => u.Id != excludeId && u.Email == email))
                throw AppException.Conflict("Email đã được dùng cho tài khoản khác.");
            if (studentCode != null && await _context.Users.AnyAsync(u => u.Id != excludeId && u.StudentCode == studentCode))
                throw AppException.Conflict("Mã sinh viên đã được dùng cho tài khoản khác.");
        }

        private static AdminAccountDto ToDto(User u) => new()
        {
            Id = u.Id,
            Username = u.Username,
            FullName = u.FullName,
            Role = u.Role,
            Email = u.Email,
            PhoneNumber = u.PhoneNumber,
            ClassName = u.ClassName,
            StudentCode = u.StudentCode,
            IsActive = u.IsActive
        };
    }
}
