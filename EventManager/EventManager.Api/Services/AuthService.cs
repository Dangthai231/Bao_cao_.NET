using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using EventManager.Api.Common;
using EventManager.Api.Data;
using EventManager.Api.DTOs;
using EventManager.Api.Errors;
using EventManager.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace EventManager.Api.Services
{
    /// <summary>Đăng nhập: kiểm tra mật khẩu bằng BCrypt và cấp JWT chứa Id + vai trò.</summary>
    public class AuthService
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;

        public AuthService(AppDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        /// <summary>Tự đổi mật khẩu (dùng chung quy tắc với trang Thông tin cá nhân của Sinh viên).</summary>
        public async Task ChangePasswordAsync(int userId, string? currentPassword, string? newPassword)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId && u.IsActive)
                       ?? throw AppException.NotFound("Không tìm thấy tài khoản!");
            if (string.IsNullOrEmpty(newPassword))
                throw AppException.BadRequest("Vui lòng nhập mật khẩu mới!");
            ProfileService.ChangePassword(user, currentPassword, newPassword);
            await _context.SaveChangesAsync();
        }

        public async Task<LoginResponse> LoginAsync(LoginRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
                throw AppException.BadRequest("Username và Password không được để trống.");

            // Sai tên đăng nhập hay sai mật khẩu đều báo chung một câu (không tiết lộ tài khoản có tồn tại không)
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == request.Username);
            bool passwordValid = user != null
                && !string.IsNullOrEmpty(user.PasswordHash)
                && BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);
            if (!passwordValid)
                throw new AppException(401, "Sai tài khoản hoặc mật khẩu.");
            if (!user!.IsActive)
                throw new AppException(401, "Tài khoản đã bị khóa. Vui lòng liên hệ Admin.");

            DateTime expiry = DateTime.UtcNow.AddHours(GetTokenExpiryHours());
            return new LoginResponse
            {
                UserId = user.Id,
                Username = user.Username,
                Role = Roles.Normalize(user.Role),
                FullName = user.FullName,
                Token = CreateToken(user, expiry),
                TokenExpiry = expiry,
            };
        }

        /// <summary>Tạo JWT ký bằng khóa bí mật Jwt:Key (HMAC-SHA256).</summary>
        private string CreateToken(User user, DateTime expiry)
        {
            var jwt = _config.GetSection("Jwt");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]!));

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.UniqueName, user.Username),
                new Claim(ClaimTypes.Role, Roles.Normalize(user.Role)),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            };

            var token = new JwtSecurityToken(
                issuer: jwt["Issuer"],
                audience: jwt["Audience"],
                claims: claims,
                expires: expiry,
                signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private double GetTokenExpiryHours()
            => double.TryParse(_config["Jwt:ExpiryHours"], out double hours) ? hours : 8;
    }
}
