using EventManager.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace EventManager.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User>        Users        { get; set; }
        public DbSet<Event>       Events       { get; set; }
        public DbSet<EventTask>   Tasks        { get; set; }
        public DbSet<Participant> Participants { get; set; }
        public DbSet<Document>    Documents    { get; set; }
        public DbSet<Plan>        Plans        { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<Report>      Reports      { get; set; }
        public DbSet<CongViec>    CongViecs    { get; set; }
        public DbSet<SuKien>      SuKiens      { get; set; }
        public DbSet<TaiKhoan>    TaiKhoans    { get; set; }
        public DbSet<DangKySuKien> DangKySuKiens { get; set; }
        public DbSet<SinhVien>    SinhViens    { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().Property(u => u.IsActive).HasDefaultValue(true).HasSentinel(true);

            modelBuilder.Entity<Event>()
                .HasOne<User>().WithMany().HasForeignKey(e => e.ManagerId).OnDelete(DeleteBehavior.SetNull);
            modelBuilder.Entity<Plan>()
                .HasOne<Event>().WithMany().HasForeignKey(p => p.EventId).OnDelete(DeleteBehavior.SetNull);

            // ── Thống nhất dữ liệu 3 phân hệ ────────────────────────
            modelBuilder.Entity<Plan>()
                .HasOne<User>().WithMany().HasForeignKey(p => p.CreatedById).OnDelete(DeleteBehavior.SetNull);
            modelBuilder.Entity<Document>().Property(d => d.FileData).HasColumnType("longblob");
            // Mã thông báo (TBxxx) không được trùng, kể cả khi nhiều người tạo cùng lúc
            modelBuilder.Entity<Notification>().Property(n => n.NotificationCode).HasMaxLength(50);
            modelBuilder.Entity<Notification>().HasIndex(n => n.NotificationCode).IsUnique();
            // Mỗi sinh viên chỉ đăng ký 1 lần cho 1 sự kiện
            modelBuilder.Entity<Participant>().HasIndex(p => new { p.EventId, p.UserId }).IsUnique();
            modelBuilder.Entity<Participant>()
                .HasOne<User>().WithMany().HasForeignKey(p => p.UserId).OnDelete(DeleteBehavior.SetNull);
            // Mã công việc không trùng; người được phân công lưu bằng Id tài khoản
            modelBuilder.Entity<CongViec>(entity =>
            {
                entity.Property(c => c.MaCv).HasMaxLength(50);
                entity.HasIndex(c => c.MaCv).IsUnique();
                entity.HasOne<User>().WithMany().HasForeignKey(c => c.NhanSuId).OnDelete(DeleteBehavior.SetNull);
            });

            // ── Khóa ngoại bổ sung (GĐ5) ────────────────────────────
            // Restrict: không cho xóa sự kiện / tài khoản khi còn dữ liệu đang tham chiếu tới nó
            modelBuilder.Entity<Event>()
                .HasOne<User>().WithMany().HasForeignKey(e => e.CreatedById).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<EventTask>()
                .HasOne<Event>().WithMany().HasForeignKey(t => t.EventId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Participant>()
                .HasOne<Event>().WithMany().HasForeignKey(p => p.EventId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Notification>()
                .HasOne<User>().WithMany().HasForeignKey(n => n.CreatedById).OnDelete(DeleteBehavior.Restrict);

            // ── Users ────────────────────────────────────────────────
            // PasswordHash được tạo bằng BCrypt.Net.BCrypt.HashPassword(plainText, workFactor:12)
            // admin123   -> $2a$12$06ec83a6FYa/OaSsbkp1auURuujD92STc04xOF/ruCRLjztA8C8DS
            // canbo123   -> $2a$12$frcv5fg3pnUypMRVnSqu0.uHKhgzYejBLDq1AXskLyR7j7StcXgja
            // hs123      -> $2a$12$HQk0CibOZnOcu6Ph5q7EYO2a1h6yKd.IO53/jVwYORigoiPMJ.ryO
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1, Username = "admin", Role = "Admin",
                    Password     = string.Empty, // trường cũ, bỏ trống
                    PasswordHash = "$2a$12$06ec83a6FYa/OaSsbkp1auURuujD92STc04xOF/ruCRLjztA8C8DS",
                    FullName = "Quản trị viên"
                },
                new User
                {
                    Id = 2, Username = "canbo01", Role = "CanBo",
                    Password     = string.Empty,
                    PasswordHash = "$2a$12$frcv5fg3pnUypMRVnSqu0.uHKhgzYejBLDq1AXskLyR7j7StcXgja",
                    FullName = "Cán Bộ Nguyễn Thị Lan"
                },
                new User
                {
                    Id = 3, Username = "hocsinh01", Role = "SinhVien",
                    Password     = string.Empty,
                    PasswordHash = "$2a$12$HQk0CibOZnOcu6Ph5q7EYO2a1h6yKd.IO53/jVwYORigoiPMJ.ryO",
                    FullName = "Nguyễn Văn Sinh", StudentCode = "22810310001", ClassName = "D17CNPM1",
                    Email = "hocsinh01@epu.edu.vn", PhoneNumber = "0912345678",
                    DateOfBirth = new System.DateTime(2004, 5, 20)
                }
            );

            // Dữ liệu mẫu khác (sự kiện, người tham gia, thông báo, kế hoạch) không khai báo ở đây
            // vì ngày phải tính theo ngày chạy migration. Xem migration ThemKhoaNgoaiVaDuLieuMau.
        }
    }
}
