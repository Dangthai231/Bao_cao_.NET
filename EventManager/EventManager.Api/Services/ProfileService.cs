using System.Text.RegularExpressions;
using EventManager.Api.Common;
using EventManager.Api.Data;
using EventManager.Api.DTOs;
using EventManager.Api.DTOs.SinhVien;
using EventManager.Api.Errors;
using EventManager.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace EventManager.Api.Services
{
    /// <summary>Nghiệp vụ "Thông tin cá nhân" của Sinh viên (xem, tự cập nhật, lưu ngay) và Cán bộ tự đổi mật khẩu.</summary>
    public class ProfileService
    {
        private readonly AppDbContext _context;

        public ProfileService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<StudentProfileDto> GetAsync(int userId)
        {
            var user = await FindUserAsync(userId);
            return new StudentProfileDto
            {
                UserId = user.Id,
                Username = user.Username,
                FullName = user.FullName ?? string.Empty,
                StudentCode = user.StudentCode ?? string.Empty,
                ClassName = user.ClassName ?? string.Empty,
                Email = user.Email ?? string.Empty,
                PhoneNumber = user.PhoneNumber ?? string.Empty,
                DateOfBirth = user.DateOfBirth
            };
        }

        /// <summary>Cập nhật thông tin; nếu có nhập mật khẩu mới thì đổi mật khẩu luôn. Trả về câu thông báo.</summary>
        public async Task<string> UpdateAsync(int userId, UpdateProfileRequest request)
        {
            var user = await FindUserAsync(userId);
            CheckProfile(request);

            bool changePassword = !string.IsNullOrEmpty(request.NewPassword);
            if (changePassword)
                ChangePassword(user, request.CurrentPassword, request.NewPassword!);

            string? email = InputRules.Clean(request.Email);
            if (email != null && await _context.Users.AnyAsync(u => u.Id != userId && u.Email == email))
                throw AppException.BadRequest("Email này đã được dùng cho tài khoản khác!");

            user.FullName = request.FullName.Trim();
            user.ClassName = InputRules.Clean(request.ClassName);
            user.Email = email;
            user.PhoneNumber = InputRules.Clean(request.PhoneNumber);
            user.DateOfBirth = request.DateOfBirth;
            await CopyContactToRegistrationsAsync(_context, user);

            await _context.SaveChangesAsync();
            return changePassword ? "Cập nhật thông tin thành công!\nĐã đổi mật khẩu." : "Cập nhật thông tin thành công!";
        }

        /// <summary>Tự đổi mật khẩu (dùng cho Cán bộ). Cùng quy tắc với Sinh viên đổi mật khẩu.</summary>
        public async Task ChangeOwnPasswordAsync(int userId, ChangePasswordRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.NewPassword))
                throw AppException.BadRequest("Vui lòng nhập mật khẩu mới!");
            var user = await FindUserAsync(userId);
            ChangePassword(user, request.CurrentPassword, request.NewPassword);
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Chép họ tên, email, SĐT mới sang các phiếu đăng ký sự kiện của tài khoản
        /// (danh sách người tham gia và file Excel dùng thông tin này). Dùng chung với Admin sửa tài khoản.
        /// </summary>
        public static async Task CopyContactToRegistrationsAsync(AppDbContext context, User user)
        {
            var registrations = await context.Participants.Where(p => p.UserId == user.Id).ToListAsync();
            foreach (var p in registrations)
            {
                p.FullName = user.FullName ?? p.FullName;
                p.Email = user.Email;
                p.PhoneNumber = user.PhoneNumber;
            }
        }

        private async Task<User> FindUserAsync(int userId)
            => await _context.Users.FindAsync(userId) ?? throw AppException.NotFound("Không tìm thấy tài khoản!");

        private static void CheckProfile(UpdateProfileRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.FullName))
                throw AppException.BadRequest("Họ tên không được để trống!");
            if (!string.IsNullOrWhiteSpace(request.Email) && !Regex.IsMatch(request.Email.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                throw AppException.BadRequest("Email không đúng định dạng!");
            if (!string.IsNullOrWhiteSpace(request.PhoneNumber) && !Regex.IsMatch(request.PhoneNumber.Trim(), @"^0\d{9,10}$"))
                throw AppException.BadRequest("Số điện thoại phải gồm 10-11 chữ số và bắt đầu bằng 0!");
        }

        /// <summary>Đổi mật khẩu: phải nhập đúng mật khẩu hiện tại; mật khẩu mới ≥ 6 ký tự và khác mật khẩu cũ.</summary>
        private static void ChangePassword(User user, string? currentPassword, string newPassword)
        {
            if (string.IsNullOrEmpty(currentPassword) || string.IsNullOrEmpty(user.PasswordHash)
                || !BCrypt.Net.BCrypt.Verify(currentPassword, user.PasswordHash))
                throw AppException.BadRequest("Mật khẩu hiện tại không đúng!");
            if (newPassword.Length < InputRules.MinPasswordLength)
                throw AppException.BadRequest("Mật khẩu mới phải có ít nhất 6 ký tự!");
            if (newPassword == currentPassword)
                throw AppException.BadRequest("Mật khẩu mới phải khác mật khẩu hiện tại!");

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
        }
    }
}
