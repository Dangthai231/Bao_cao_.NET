using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EventManager.Api.Migrations
{
    /// <summary>
    /// GĐ5 – Thêm khóa ngoại còn thiếu và làm mới dữ liệu mẫu.
    ///   Bước 1: dọn các dòng "mồ côi" (trỏ tới sự kiện / tài khoản không còn tồn tại),
    ///           nếu không MySQL sẽ từ chối tạo khóa ngoại.
    ///   Bước 2: dữ liệu mẫu: ngày tính theo ngày chạy migration (CURDATE()),
    ///           chỉ sửa / xóa dòng mẫu còn NGUYÊN GỐC (đúng Id + tên + ngày ban đầu),
    ///           dòng người dùng đã sửa thì giữ nguyên.
    ///   Bước 3: tạo index + khóa ngoại (EF sinh tự động từ AppDbContext).
    /// </summary>
    public partial class ThemKhoaNgoaiVaDuLieuMau : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            DonDongMoCoi(migrationBuilder);
            LamMoiDuLieuMau(migrationBuilder);

            // ── Bước 3: index + khóa ngoại ──────────────────────────
            migrationBuilder.CreateIndex(
                name: "IX_Tasks_EventId",
                table: "Tasks",
                column: "EventId");

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_CreatedById",
                table: "Notifications",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Events_CreatedById",
                table: "Events",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_EventFeedbacks_EventId",
                table: "EventFeedbacks",
                column: "EventId");

            migrationBuilder.CreateIndex(
                name: "IX_EventFeedbacks_UserId",
                table: "EventFeedbacks",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_EventFeedbacks_Events_EventId",
                table: "EventFeedbacks",
                column: "EventId",
                principalTable: "Events",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EventFeedbacks_Users_UserId",
                table: "EventFeedbacks",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Events_Users_CreatedById",
                table: "Events",
                column: "CreatedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Notifications_Users_CreatedById",
                table: "Notifications",
                column: "CreatedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Participants_Events_EventId",
                table: "Participants",
                column: "EventId",
                principalTable: "Events",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Tasks_Events_EventId",
                table: "Tasks",
                column: "EventId",
                principalTable: "Events",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <summary>Bước 1: dọn dòng mồ côi trước khi tạo khóa ngoại</summary>
        private static void DonDongMoCoi(MigrationBuilder mb)
        {
            // Công việc, đăng ký, đánh giá của sự kiện đã bị xóa: không còn hiển thị được ở đâu => xóa
            mb.Sql("DELETE FROM `Tasks` WHERE `EventId` NOT IN (SELECT `Id` FROM `Events`);");
            mb.Sql("DELETE FROM `Participants` WHERE `EventId` NOT IN (SELECT `Id` FROM `Events`);");
            mb.Sql("DELETE FROM `EventFeedbacks` WHERE `EventId` NOT IN (SELECT `Id` FROM `Events`) " +
                   "OR `UserId` NOT IN (SELECT `Id` FROM `Users`);");

            // Sự kiện / thông báo có người tạo không còn tồn tại => giữ lại, chuyển cho Admin đầu tiên
            const string admin = "(SELECT MIN(`Id`) FROM `Users` WHERE `Role` = 'Admin')";
            mb.Sql($"UPDATE `Events` SET `CreatedById` = {admin} WHERE `CreatedById` NOT IN (SELECT `Id` FROM `Users`);");
            mb.Sql($"UPDATE `Notifications` SET `CreatedById` = {admin} WHERE `CreatedById` NOT IN (SELECT `Id` FROM `Users`);");
        }

        /// <summary>Bước 2: dữ liệu mẫu cho các chức năng còn dùng, ngày tính theo hôm nay</summary>
        private static void LamMoiDuLieuMau(MigrationBuilder mb)
        {
            // 2a. Xóa dữ liệu mẫu của chức năng đã ẩn (công việc, báo cáo) và dòng mẫu thiếu thông tin
            mb.Sql("DELETE FROM `Tasks` WHERE (`Id` = 1 AND `Title` = 'Chuẩn bị tài liệu') OR (`Id` = 2 AND `Title` = 'Gửi thư mời');");
            mb.Sql("DELETE FROM `Reports` WHERE `Id` IN (1, 2, 3) AND `Title` IN ('Báo cáo Q1', 'Báo cáo Q2', 'Báo cáo Q3');");
            mb.Sql("DELETE FROM `Notifications` WHERE `Id` = 1 AND `Message` = 'Nhắc nhở sự kiện T10';");
            mb.Sql("DELETE FROM `Documents` WHERE `Id` = 1 AND `FileName` = 'chuong_trinh.pdf' AND `FileData` IS NULL;");

            // 2b. 19 sự kiện mẫu: đổi tên cho dễ hiểu và dời ngày theo hôm nay.
            //     Id = null: sự kiện do migration AddSinhVienSampleData thêm, nhận ra bằng tên + ngày cũ.
            //     (Id, tên cũ, ngày bắt đầu cũ, tên mới, cách hôm nay mấy ngày, giờ bắt đầu, kéo dài mấy phút)
            const int Gio = 60, Ngay = 24 * 60;
            var events = new (int? Id, string OldTitle, string OldStart, string Title, int Day, int Hour, int Minutes)[]
            {
                // Đã diễn ra
                (1,  "Hội thảo T1",  "2026-01-15 00:00:00", "Hội thảo Kỹ năng mềm cho sinh viên", -270, 8, 3 * Gio),
                (2,  "Sự kiện T2",   "2026-02-10 00:00:00", "Ngày hội Chào tân sinh viên",        -240, 8, 4 * Gio),
                (3,  "Hội nghị T3",  "2026-03-20 00:00:00", "Hội nghị Đại biểu Liên Chi đoàn",    -210, 8, 3 * Gio),
                (4,  "Workshop T4",  "2026-04-05 00:00:00", "Workshop Thiết kế giao diện",         -180, 14, 3 * Gio),
                (5,  "Triển lãm T5", "2026-05-18 00:00:00", "Triển lãm Sản phẩm sáng tạo CNTT",   -150, 8, 8 * Gio),
                (6,  "Tập huấn T6",  "2026-06-22 00:00:00", "Tập huấn Kỹ năng tình nguyện",       -120, 8, 4 * Gio),
                (7,  "Hội thi T7",   "2026-07-12 00:00:00", "Hội thi Lập trình sinh viên",         -90, 8, 5 * Gio),
                (8,  "Giao lưu T8",  "2026-08-08 00:00:00", "Giao lưu Cựu sinh viên CNTT",         -60, 14, 3 * Gio),
                (9,  "Hội thảo T9",  "2026-09-25 00:00:00", "Hội thảo An toàn thông tin",          -30, 8, 3 * Gio),
                (13, "Hội thảo AI & Chuyển đổi số", "2026-11-20 08:00:00", "Hội thảo AI & Chuyển đổi số", -10, 8, 3 * Gio + 30),
                // Đang diễn ra
                (10, "Sự kiện T10",  "2026-10-01 00:00:00", "Chiến dịch Sinh viên 5 tốt",           -7, 8, 14 * Ngay),
                (11, "Sự kiện T10b", "2026-10-15 00:00:00", "Cuộc thi Ảnh đẹp đoàn viên",           -3, 8, 7 * Ngay),
                (12, "Sự kiện T10c", "2026-10-16 00:00:00", "Tuần lễ Hiến máu tình nguyện",         -1, 7, 5 * Ngay),
                // Sắp diễn ra (sinh viên đăng ký được)
                (null, "Cuộc thi Lập trình Sinh viên EPU 2026", "2026-12-02 08:00:00", "Cuộc thi Lập trình Sinh viên EPU", 3, 8, 9 * Gio),
                (null, "Hội thảo Kỹ năng phỏng vấn IT", "2026-12-10 14:00:00", "Hội thảo Kỹ năng phỏng vấn IT", 7, 14, 2 * Gio + 30),
                (14, "Giải bóng đá Liên Chi đoàn CNTT", "2026-12-05 14:00:00", "Giải bóng đá Liên Chi đoàn CNTT", 10, 14, 7 * Ngay + 3 * Gio),
                (15, "Ngày hội Tình nguyện mùa đông", "2026-12-20 07:00:00", "Ngày hội Tình nguyện mùa đông", 20, 7, 10 * Gio),
                (null, "Đêm nhạc Chào năm mới 2027", "2026-12-28 19:00:00", "Đêm nhạc Chào năm mới", 22, 19, 3 * Gio),
                (null, "Chiến dịch Xuân tình nguyện 2027", "2027-01-15 07:00:00", "Chiến dịch Xuân tình nguyện", 40, 7, 3 * Ngay + 10 * Gio),
            };
            foreach (var e in events)
            {
                // Chỉ sửa sự kiện mẫu còn nguyên gốc (đúng tên + ngày cũ)
                string where = (e.Id.HasValue ? $"e.`Id` = {e.Id} AND " : "") +
                               $"e.`Title` = '{e.OldTitle}' AND e.`StartDate` = '{e.OldStart}'";
                string start = $"CURDATE() + INTERVAL {e.Day} DAY + INTERVAL {e.Hour} HOUR";
                // Sự kiện dời bao nhiêu ngày thì ngày đăng ký và ngày đánh giá của nó cũng dời bấy nhiêu
                string shift = $"INTERVAL DATEDIFF(CURDATE() + INTERVAL {e.Day} DAY, DATE(e.`StartDate`)) DAY";

                mb.Sql($"UPDATE `Participants` p JOIN `Events` e ON e.`Id` = p.`EventId` " +
                       $"SET p.`RegisteredAt` = p.`RegisteredAt` + {shift} WHERE {where};");
                mb.Sql($"UPDATE `EventFeedbacks` f JOIN `Events` e ON e.`Id` = f.`EventId` " +
                       $"SET f.`CreatedAt` = f.`CreatedAt` + {shift} WHERE {where};");
                mb.Sql($"UPDATE `Events` e SET e.`Title` = '{e.Title}', e.`StartDate` = {start}, " +
                       $"e.`EndDate` = {start} + INTERVAL {e.Minutes} MINUTE WHERE {where};");
            }
            // Hội thảo AI (Id 13) nay đã diễn ra (sinh viên mẫu đã điểm danh) => Hoàn thành
            mb.Sql("UPDATE `Events` SET `Status` = 'Completed' WHERE `Id` = 13 AND `Title` = 'Hội thảo AI & Chuyển đổi số' " +
                   "AND `Status` = 'Ongoing' AND `EndDate` < NOW();");
            // Cán bộ chỉ thấy sự kiện mình phụ trách => giao 4 sự kiện mẫu (chưa có người phụ trách) cho canbo01
            mb.Sql("UPDATE `Events` SET `ManagerId` = 2 WHERE `ManagerId` IS NULL AND `Title` IN " +
                   "('Chiến dịch Sinh viên 5 tốt', 'Hội thảo AI & Chuyển đổi số', 'Giải bóng đá Liên Chi đoàn CNTT', 'Cuộc thi Lập trình Sinh viên EPU') " +
                   "AND EXISTS (SELECT 1 FROM `Users` WHERE `Id` = 2 AND `Username` = 'canbo01');");

            // 2c. Thông báo mẫu Admin đã đăng: 1 cho Cán bộ, 1 cho Sinh viên (chưa có tiêu đề này thì mới thêm)
            ThemThongBao(mb, "Lịch họp BCH Liên Chi đoàn",
                "Mời các đồng chí cán bộ dự họp BCH Liên Chi đoàn lúc 14h thứ Sáu tuần này tại văn phòng Khoa.", "Cán bộ", -2);
            ThemThongBao(mb, "Mở đăng ký Giải bóng đá Liên Chi đoàn CNTT",
                "Các bạn sinh viên đăng ký tham gia giải bóng đá trên phần mềm trước ngày thi đấu.", "Sinh viên", -1);
            // Mã thông báo TBxxx theo Id, giống cách hệ thống tự sinh mã
            mb.Sql("UPDATE `Notifications` n LEFT JOIN `Notifications` d ON d.`NotificationCode` = CONCAT('TB', LPAD(n.`Id`, 3, '0')) " +
                   "SET n.`NotificationCode` = CONCAT('TB', LPAD(n.`Id`, 3, '0')) " +
                   "WHERE n.`NotificationCode` LIKE 'MAU-%' AND d.`Id` IS NULL;");

            // 2d. Kế hoạch mẫu cán bộ canbo01 gửi, đang chờ Admin duyệt
            mb.Sql("INSERT INTO `Plans` (`PlanName`, `Objective`, `Description`, `StartDate`, `EndDate`, `Location`, `Budget`, `Status`, `CreatedById`) " +
                   "SELECT 'Ngày hội Việc làm CNTT', 'Kết nối sinh viên với doanh nghiệp', " +
                   "'Mời 10 doanh nghiệp tham gia tuyển dụng và tư vấn nghề nghiệp cho sinh viên năm cuối.', " +
                   "CURDATE() + INTERVAL 30 DAY + INTERVAL 8 HOUR, CURDATE() + INTERVAL 30 DAY + INTERVAL 17 HOUR, " +
                   "'Hội trường A - ĐH Điện lực', 5000000, 'Chờ duyệt', u.`Id` FROM `Users` u " +
                   "WHERE u.`Id` = 2 AND u.`Username` = 'canbo01' " +
                   "AND NOT EXISTS (SELECT 1 FROM `Plans` WHERE `PlanName` = 'Ngày hội Việc làm CNTT');");
        }

        /// <summary>Thêm 1 thông báo mẫu đã đăng (mã tạm MAU-..., đổi thành TBxxx ở bước sau)</summary>
        private static void ThemThongBao(MigrationBuilder mb, string title, string content, string audience, int day)
        {
            mb.Sql("INSERT INTO `Notifications` (`NotificationCode`, `Title`, `Content`, `Message`, `TargetAudience`, " +
                   "`SendDate`, `SentAt`, `Status`, `CreatedById`) " +
                   $"SELECT CONCAT('MAU-', UUID()), '{title}', '{content}', '{content}', '{audience}', " +
                   $"CURDATE() + INTERVAL {day} DAY + INTERVAL 9 HOUR, CURDATE() + INTERVAL {day} DAY + INTERVAL 9 HOUR, " +
                   "'Đã đăng', u.`Id` FROM `Users` u WHERE u.`Id` = 1 AND u.`Role` = 'Admin' " +
                   $"AND NOT EXISTS (SELECT 1 FROM `Notifications` WHERE `Title` = '{title}');");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Chỉ gỡ khóa ngoại + index. Dữ liệu mẫu đã đổi / dòng mồ côi đã dọn thì không khôi phục.
            migrationBuilder.DropForeignKey(
                name: "FK_EventFeedbacks_Events_EventId",
                table: "EventFeedbacks");

            migrationBuilder.DropForeignKey(
                name: "FK_EventFeedbacks_Users_UserId",
                table: "EventFeedbacks");

            migrationBuilder.DropForeignKey(
                name: "FK_Events_Users_CreatedById",
                table: "Events");

            migrationBuilder.DropForeignKey(
                name: "FK_Notifications_Users_CreatedById",
                table: "Notifications");

            migrationBuilder.DropForeignKey(
                name: "FK_Participants_Events_EventId",
                table: "Participants");

            migrationBuilder.DropForeignKey(
                name: "FK_Tasks_Events_EventId",
                table: "Tasks");

            migrationBuilder.DropIndex(
                name: "IX_Tasks_EventId",
                table: "Tasks");

            migrationBuilder.DropIndex(
                name: "IX_Notifications_CreatedById",
                table: "Notifications");

            migrationBuilder.DropIndex(
                name: "IX_Events_CreatedById",
                table: "Events");

            migrationBuilder.DropIndex(
                name: "IX_EventFeedbacks_EventId",
                table: "EventFeedbacks");

            migrationBuilder.DropIndex(
                name: "IX_EventFeedbacks_UserId",
                table: "EventFeedbacks");
        }
    }
}
