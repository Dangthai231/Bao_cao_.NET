using EventManager.Api.Filters;
using EventManager.Api.Services;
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
// Không chấp nhận chuỗi mẫu trong appsettings.example.json (ai cũng biết => giả mạo được token)
if (string.IsNullOrWhiteSpace(jwtKey) || jwtKey.Length < 32 || jwtKey.StartsWith("DOI_THANH_CHUOI_BI_MAT"))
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

// ── 3. Service: mỗi Service chứa nghiệp vụ của một chức năng, Controller chỉ gọi sang Service ──
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<AccountService>();
builder.Services.AddScoped<EventService>();
builder.Services.AddScoped<NotificationService>();
builder.Services.AddScoped<DashboardService>();
builder.Services.AddScoped<PlanService>();
builder.Services.AddScoped<AttendanceService>();
builder.Services.AddScoped<DocumentService>();
builder.Services.AddScoped<ReportService>();
builder.Services.AddScoped<RegistrationService>();
builder.Services.AddScoped<ProfileService>();

// ── 4. Controllers + OpenAPI ─────────────────────────────────────────
// ActiveUserFilter: chặn ngay tài khoản đã bị khóa dù token còn hạn
// ApiExceptionFilter: đổi mọi lỗi chưa xử lý thành JSON { message } dễ hiểu (xem thư mục Errors)
builder.Services.AddControllers(options =>
{
    options.Filters.Add<ActiveUserFilter>();
    options.Filters.Add<EventManager.Api.Errors.ApiExceptionFilter>();
});
builder.Services.AddOpenApi();

var app = builder.Build();

// ── 5. Middleware pipeline ───────────────────────────────────────────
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
