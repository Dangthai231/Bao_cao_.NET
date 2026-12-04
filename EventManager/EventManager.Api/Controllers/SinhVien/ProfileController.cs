using EventManager.Api.Controllers.Auth;
using Microsoft.AspNetCore.Authorization;
using EventManager.Api.Data;
using EventManager.Api.DTOs.SinhVien;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace EventManager.Api.Controllers.SinhVien
{
    /// <summary>
    /// Use case "Quản lý thông tin cá nhân": xem và cập nhật thông tin
    /// </summary>
    [Route("api/sinhvien/profile")]
    [Authorize(Roles = AuthHelper.SinhVien)]
    [ApiController]
    public class ProfileController : SinhVienControllerBase
    {
        private readonly AppDbContext _context;

        public ProfileController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/sinhvien/profile/3
        [HttpGet("{userId}")]
        [Permission("Xem thông tin cá nhân", "Cập nhật thông tin cá nhân")]
        public async Task<IActionResult> GetProfile(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                return NotFound(new { message = "Không tìm thấy tài khoản!" });
            }

            return Ok(new StudentProfileDto
            {
                UserId = user.Id,
                Username = user.Username,
                FullName = user.FullName ?? string.Empty,
                StudentCode = user.StudentCode ?? string.Empty,
                ClassName = user.ClassName ?? string.Empty,
                Email = user.Email ?? string.Empty,
                PhoneNumber = user.PhoneNumber ?? string.Empty,
                DateOfBirth = user.DateOfBirth
            });
        }

        // PUT: api/sinhvien/profile/3
        [HttpPut("{userId}")]
        [Permission("Cập nhật thông tin cá nhân")]
        public async Task<IActionResult> UpdateProfile(int userId, [FromBody] UpdateProfileRequest request)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                return NotFound(new { message = "Không tìm thấy tài khoản!" });
            }

            if (request == null || string.IsNullOrWhiteSpace(request.FullName))
            {
                return BadRequest(new { message = "Họ tên không được để trống!" });
            }

            if (!string.IsNullOrWhiteSpace(request.Email) &&
                !Regex.IsMatch(request.Email.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                return BadRequest(new { message = "Email không đúng định dạng!" });
            }

            if (!string.IsNullOrWhiteSpace(request.PhoneNumber) &&
                !Regex.IsMatch(request.PhoneNumber.Trim(), @"^0\d{9,10}$"))
            {
                return BadRequest(new { message = "Số điện thoại phải gồm 10-11 chữ số và bắt đầu bằng 0!" });
            }

            // Đổi mật khẩu nếu có nhập mật khẩu mới (giống Admin đổi mật khẩu: kiểm tra và lưu bằng BCrypt)
            if (!string.IsNullOrEmpty(request.NewPassword))
            {
                if (string.IsNullOrEmpty(request.CurrentPassword) || string.IsNullOrEmpty(user.PasswordHash)
                    || !BCrypt.Net.BCrypt.Verify(request.CurrentPassword, user.PasswordHash))
                {
                    return BadRequest(new { message = "Mật khẩu hiện tại không đúng!" });
                }
                if (request.NewPassword.Length < 6)
                {
                    return BadRequest(new { message = "Mật khẩu mới phải có ít nhất 6 ký tự!" });
                }
                if (request.NewPassword == request.CurrentPassword)
                {
                    return BadRequest(new { message = "Mật khẩu mới phải khác mật khẩu hiện tại!" });
                }
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
            }

            user.FullName = request.FullName.Trim();
            user.ClassName = request.ClassName?.Trim();
            user.Email = request.Email?.Trim();
            user.PhoneNumber = request.PhoneNumber?.Trim();
            user.DateOfBirth = request.DateOfBirth;

            // Đồng bộ thông tin sang các bản đăng ký để cán bộ thấy thông tin mới nhất
            var registrations = await _context.Participants.Where(p => p.UserId == userId).ToListAsync();
            foreach (var p in registrations)
            {
                p.FullName = user.FullName;
                p.Email = user.Email;
                p.PhoneNumber = user.PhoneNumber;
            }

            await _context.SaveChangesAsync();

            return Ok(new { message = "Cập nhật thông tin thành công!" });
        }
    }
}
