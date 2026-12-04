using EventManager.Api.Controllers.Auth;
using EventManager.Api.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Mật khẩu MySQL và JWT key KHÔNG để trong Git: đặt trong appsettings.Local.json (đã .gitignore).
// Mẫu xem ở appsettings.example.json. Có thể thay bằng biến môi trường (ConnectionStrings__DefaultConnection, Jwt__Key).
builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true);
builder.Configuration.AddEnvironmentVariables();

// ── 1. Database ──────────────────────────────────────────────────────
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(connectionString))
    throw new InvalidOperationException("Chưa cấu hình ConnectionStrings:DefaultConnection. Hãy copy appsettings.example.json thành appsettings.Local.json và điền mật khẩu MySQL.");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString))
);

// ── 2. JWT Authentication ────────────────────────────────────────────
var jwtSection = builder.Configuration.GetSection("Jwt");
var jwtKey     = jwtSection["Key"];
if (string.IsNullOrWhiteSpace(jwtKey) || jwtKey.Length < 32)
    throw new InvalidOperationException("Chưa cấu hình Jwt:Key (tối thiểu 32 ký tự) trong appsettings.Local.json.");
var keyBytes   = Encoding.UTF8.GetBytes(jwtKey);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer           = true,
            ValidateAudience         = true,
            ValidateLifetime         = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer              = jwtSection["Issuer"],
            ValidAudience            = jwtSection["Audience"],
            IssuerSigningKey         = new SymmetricSecurityKey(keyBytes),
            ClockSkew                = TimeSpan.Zero, // Token hết hạn đúng giờ, không có grace period
        };
    });

builder.Services.AddAuthorization();

// ── 3. Controllers + OpenAPI ─────────────────────────────────────────
// ActiveUserFilter: chặn ngay tài khoản đã bị khóa dù token còn hạn
builder.Services.AddControllers(options =>
{
    options.Filters.Add<ActiveUserFilter>();
    options.Filters.Add<EventManager.Api.Data.DbLockExceptionFilter>();
});
builder.Services.AddOpenApi();

var app = builder.Build();

// ── 4. Middleware pipeline ───────────────────────────────────────────
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Authentication phải đứng TRƯỚC Authorization
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
