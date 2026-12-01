using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EventManager.Api.Migrations
{
    /// <inheritdoc />
    public partial class UnifyModuleData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // ── 1. Bảng cũ của phân hệ Cán bộ (su_kien, tai_khoan, sinh_vien, dang_ky_su_kien, cong_viec)
            //       trước đây chỉ có trên máy đã import file SQL riêng. Tạo nếu chưa có để migration chạy được trên mọi máy.
            migrationBuilder.Sql(@"
CREATE TABLE IF NOT EXISTS su_kien (
  id bigint NOT NULL AUTO_INCREMENT, dia_diem varchar(255) NULL, don_vi_to_chuc varchar(255) NULL,
  ma_su_kien varchar(255) NULL, mo_ta text NULL, so_luong_toi_da int NULL, ten_su_kien varchar(255) NULL,
  thoi_gian_bat_dau datetime(6) NULL, thoi_gian_ket_thuc datetime(6) NULL, trang_thai varchar(255) NULL,
  ly_do_tu_choi text NULL, nguoi_tao varchar(255) NULL, trang_thai_duyet varchar(255) NULL,
  PRIMARY KEY (id)) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;");
            migrationBuilder.Sql(@"
CREATE TABLE IF NOT EXISTS tai_khoan (
  id bigint NOT NULL AUTO_INCREMENT, mat_khau varchar(255) NOT NULL, ten_dang_nhap varchar(255) NOT NULL,
  vai_tro varchar(255) NOT NULL, email varchar(255) NULL, ho_ten varchar(255) NULL, ma_so varchar(255) NULL,
  ngay_tao datetime(6) NULL, so_dien_thoai varchar(255) NULL, trang_thai varchar(255) NULL,
  PRIMARY KEY (id)) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;");
            migrationBuilder.Sql(@"
CREATE TABLE IF NOT EXISTS sinh_vien (
  id bigint NOT NULL AUTO_INCREMENT, email varchar(255) NULL, ho_ten varchar(255) NULL, lop varchar(255) NULL,
  ma_sinh_vien varchar(255) NULL, ngay_sinh date NULL, so_dien_thoai varchar(255) NULL, ten_dang_nhap varchar(255) NOT NULL,
  PRIMARY KEY (id)) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;");
            migrationBuilder.Sql(@"
CREATE TABLE IF NOT EXISTS dang_ky_su_kien (
  id bigint NOT NULL AUTO_INCREMENT, ngay_dang_ky datetime(6) NULL, su_kien_id bigint NOT NULL,
  ten_dang_nhap varchar(255) NOT NULL, trang_thai varchar(255) NULL,
  PRIMARY KEY (id)) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;");
            migrationBuilder.Sql(@"
CREATE TABLE IF NOT EXISTS cong_viec (
  id bigint NOT NULL AUTO_INCREMENT, ma_cv varchar(255) NULL, nhan_su varchar(255) NULL, ten_cong_viec varchar(255) NULL,
  tien_do int NULL, trang_thai varchar(255) NULL, han_chot date NULL, mo_ta text NULL, muc_do_uu_tien varchar(255) NULL,
  ngay_tao datetime(6) NULL, su_kien_id bigint NULL, ten_su_kien varchar(255) NULL, nguoi_giao varchar(255) NULL,
  PRIMARY KEY (id)) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;");

            migrationBuilder.AlterColumn<string>(
                name: "ma_cv",
                table: "cong_viec",
                type: "varchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "longtext",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<int>(
                name: "nhan_su_id",
                table: "cong_viec",
                type: "int",
                nullable: true);


            // ── 2. Chép dữ liệu từ bảng cũ sang bảng chung (Users, Events, Participants). KHÔNG xóa bảng cũ.
            //       Chỉ thêm bản ghi chưa có (so theo tên đăng nhập / tên sự kiện) nên không tạo trùng.

            // 2a. Vai trò về 3 giá trị chuẩn
            migrationBuilder.Sql(@"UPDATE Users SET Role = 'SinhVien' WHERE UPPER(REPLACE(Role,'_','')) IN ('HOCSINH','SINHVIEN') AND Role <> 'SinhVien';");
            migrationBuilder.Sql(@"UPDATE Users SET Role = 'CanBo' WHERE UPPER(REPLACE(Role,'_','')) = 'CANBO' AND Role <> 'CanBo';");
            migrationBuilder.Sql(@"UPDATE Users SET Role = 'Admin' WHERE UPPER(Role) = 'ADMIN' AND Role <> 'Admin';");

            // 2b. tai_khoan + sinh_vien -> Users. Mật khẩu mặc định theo vai trò (giống tài khoản mẫu):
            //     Admin: admin123, Cán bộ: canbo123, Sinh viên: hs123 (đã băm BCrypt). Người dùng tự đổi sau khi đăng nhập.
            migrationBuilder.Sql(@"
INSERT INTO Users (Username, Password, PasswordHash, Role, FullName, StudentCode, ClassName, Email, PhoneNumber, DateOfBirth, IsActive)
SELECT t.ten_dang_nhap, '',
       CASE t.vai_tro WHEN 'ADMIN' THEN '$2a$12$06ec83a6FYa/OaSsbkp1auURuujD92STc04xOF/ruCRLjztA8C8DS'
                      WHEN 'CAN_BO' THEN '$2a$12$frcv5fg3pnUypMRVnSqu0.uHKhgzYejBLDq1AXskLyR7j7StcXgja'
                      ELSE '$2a$12$HQk0CibOZnOcu6Ph5q7EYO2a1h6yKd.IO53/jVwYORigoiPMJ.ryO' END,
       CASE t.vai_tro WHEN 'ADMIN' THEN 'Admin' WHEN 'CAN_BO' THEN 'CanBo' ELSE 'SinhVien' END,
       COALESCE(sv.ho_ten, t.ho_ten),
       CASE WHEN t.vai_tro = 'ADMIN' OR t.vai_tro = 'CAN_BO' THEN NULL ELSE COALESCE(sv.ma_sinh_vien, t.ma_so) END,
       sv.lop, COALESCE(sv.email, t.email), COALESCE(sv.so_dien_thoai, t.so_dien_thoai), sv.ngay_sinh,
       CASE WHEN t.trang_thai = 'BI_KHOA' THEN 0 ELSE 1 END
FROM tai_khoan t
LEFT JOIN sinh_vien sv ON sv.ten_dang_nhap = t.ten_dang_nhap
WHERE NOT EXISTS (SELECT 1 FROM Users u WHERE u.Username COLLATE utf8mb4_unicode_ci = t.ten_dang_nhap);");
            migrationBuilder.Sql(@"
INSERT INTO Users (Username, Password, PasswordHash, Role, FullName, StudentCode, ClassName, Email, PhoneNumber, DateOfBirth, IsActive)
SELECT sv.ten_dang_nhap, '', '$2a$12$HQk0CibOZnOcu6Ph5q7EYO2a1h6yKd.IO53/jVwYORigoiPMJ.ryO', 'SinhVien',
       sv.ho_ten, sv.ma_sinh_vien, sv.lop, sv.email, sv.so_dien_thoai, sv.ngay_sinh, 1
FROM sinh_vien sv
WHERE NOT EXISTS (SELECT 1 FROM Users u WHERE u.Username COLLATE utf8mb4_unicode_ci = sv.ten_dang_nhap);");

            // 2c. su_kien -> Events. Giờ trong su_kien lưu theo UTC, Events lưu giờ Việt Nam (+7).
            migrationBuilder.Sql(@"
INSERT INTO Events (Title, Description, Location, StartDate, EndDate, Status, MaxParticipants, CreatedById, ManagerId)
SELECT s.ten_su_kien, s.mo_ta, s.dia_diem,
       DATE_ADD(COALESCE(s.thoi_gian_bat_dau, UTC_TIMESTAMP()), INTERVAL 7 HOUR),
       CASE WHEN s.thoi_gian_ket_thuc IS NULL THEN NULL ELSE DATE_ADD(s.thoi_gian_ket_thuc, INTERVAL 7 HOUR) END,
       CASE s.trang_thai WHEN 'Đã hủy' THEN 'Cancelled' WHEN 'Đã kết thúc' THEN 'Completed' ELSE 'Ongoing' END,
       COALESCE(s.so_luong_toi_da, 0),
       COALESCE((SELECT MIN(a.Id) FROM Users a WHERE a.Role = 'Admin'), 1),
       (SELECT MIN(m.Id) FROM Users m WHERE m.Role = 'CanBo' AND m.Username COLLATE utf8mb4_unicode_ci = s.nguoi_tao)
FROM su_kien s
WHERE s.ten_su_kien IS NOT NULL
  AND NOT EXISTS (SELECT 1 FROM Events e WHERE e.Title COLLATE utf8mb4_unicode_ci = s.ten_su_kien);");

            // 2d. dang_ky_su_kien -> Participants (gắn đúng Id sinh viên và Id sự kiện)
            migrationBuilder.Sql(@"
INSERT INTO Participants (EventId, UserId, FullName, Email, PhoneNumber, Role, RegisteredAt, ConfirmationStatus, AttendanceStatus, Attended)
SELECT e.Id, u.Id, COALESCE(u.FullName, u.Username), u.Email, u.PhoneNumber, 'Sinh viên',
       DATE_ADD(COALESCE(d.ngay_dang_ky, UTC_TIMESTAMP()), INTERVAL 7 HOUR),
       CASE d.trang_thai WHEN 'Đã hủy' THEN 'Đã hủy' ELSE 'Đã đăng ký' END,
       CASE d.trang_thai WHEN 'Đã tham gia' THEN 'Đã điểm danh' WHEN 'Vắng mặt' THEN 'Vắng' ELSE 'Chưa điểm danh' END,
       CASE d.trang_thai WHEN 'Đã tham gia' THEN 1 ELSE 0 END
FROM dang_ky_su_kien d
JOIN su_kien s ON s.id = d.su_kien_id
JOIN (SELECT MIN(Id) AS Id, Title FROM Events GROUP BY Title) e ON e.Title COLLATE utf8mb4_unicode_ci = s.ten_su_kien
JOIN Users u ON u.Username COLLATE utf8mb4_unicode_ci = d.ten_dang_nhap
WHERE NOT EXISTS (SELECT 1 FROM Participants p WHERE p.EventId = e.Id AND p.UserId = u.Id);");
            migrationBuilder.Sql(@"UPDATE Participants SET ParticipantCode = CONCAT('TG', LPAD(Id, 3, '0')) WHERE ParticipantCode IS NULL OR ParticipantCode = '';");
            // Trạng thái trống ở dữ liệu mẫu cũ -> giá trị chuẩn dùng chung cho cả 3 phân hệ
            migrationBuilder.Sql(@"UPDATE Participants SET ConfirmationStatus = 'Đã đăng ký' WHERE ConfirmationStatus IS NULL OR ConfirmationStatus = '' OR ConfirmationStatus = 'Đã xác nhận';");
            migrationBuilder.Sql(@"UPDATE Participants SET AttendanceStatus = CASE WHEN Attended = 1 THEN 'Đã điểm danh' ELSE 'Chưa điểm danh' END WHERE AttendanceStatus IS NULL OR AttendanceStatus = '';");
            // Tham chiếu tới tài khoản không còn tồn tại -> để trống (chuẩn bị tạo khóa ngoại)
            migrationBuilder.Sql(@"UPDATE Participants p LEFT JOIN Users u ON u.Id = p.UserId SET p.UserId = NULL WHERE p.UserId IS NOT NULL AND u.Id IS NULL;");

            // 2e. cong_viec: su_kien_id trỏ sang Events.Id, người được phân công lưu bằng Id tài khoản
            migrationBuilder.Sql(@"
UPDATE cong_viec c
JOIN su_kien s ON s.id = c.su_kien_id
JOIN (SELECT MIN(Id) AS Id, Title FROM Events GROUP BY Title) e ON e.Title COLLATE utf8mb4_unicode_ci = s.ten_su_kien
SET c.su_kien_id = e.Id, c.ten_su_kien = e.Title;");
            migrationBuilder.Sql(@"
UPDATE cong_viec c
JOIN Users u ON u.Username COLLATE utf8mb4_unicode_ci = SUBSTRING_INDEX(SUBSTRING_INDEX(c.nhan_su, '(', -1), ')', 1)
SET c.nhan_su_id = u.Id
WHERE c.nhan_su LIKE '%(%)%';");
            migrationBuilder.Sql(@"
UPDATE cong_viec c
JOIN Users u ON u.FullName COLLATE utf8mb4_unicode_ci = c.nhan_su
SET c.nhan_su_id = u.Id
WHERE c.nhan_su_id IS NULL;");
            migrationBuilder.Sql(@"UPDATE cong_viec SET ma_cv = CONCAT('CV', LPAD(id, 3, '0')) WHERE ma_cv IS NULL OR ma_cv = '';");

            migrationBuilder.CreateIndex(
                name: "IX_Participants_EventId_UserId",
                table: "Participants",
                columns: new[] { "EventId", "UserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Participants_UserId",
                table: "Participants",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_cong_viec_ma_cv",
                table: "cong_viec",
                column: "ma_cv",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_cong_viec_nhan_su_id",
                table: "cong_viec",
                column: "nhan_su_id");

            migrationBuilder.AddForeignKey(
                name: "FK_cong_viec_Users_nhan_su_id",
                table: "cong_viec",
                column: "nhan_su_id",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Participants_Users_UserId",
                table: "Participants",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_cong_viec_Users_nhan_su_id",
                table: "cong_viec");

            migrationBuilder.DropForeignKey(
                name: "FK_Participants_Users_UserId",
                table: "Participants");

            migrationBuilder.DropIndex(
                name: "IX_Participants_EventId_UserId",
                table: "Participants");

            migrationBuilder.DropIndex(
                name: "IX_Participants_UserId",
                table: "Participants");

            migrationBuilder.DropIndex(
                name: "IX_cong_viec_ma_cv",
                table: "cong_viec");

            migrationBuilder.DropIndex(
                name: "IX_cong_viec_nhan_su_id",
                table: "cong_viec");

            migrationBuilder.DropColumn(
                name: "nhan_su_id",
                table: "cong_viec");

            migrationBuilder.AlterColumn<string>(
                name: "ma_cv",
                table: "cong_viec",
                type: "longtext",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(50)",
                oldMaxLength: 50,
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");
        }
    }
}
