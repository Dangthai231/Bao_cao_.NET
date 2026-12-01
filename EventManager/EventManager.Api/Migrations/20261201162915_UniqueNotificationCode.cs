using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EventManager.Api.Migrations
{
    /// <inheritdoc />
    public partial class UniqueNotificationCode : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Chuẩn hóa dữ liệu cũ trước khi tạo unique index (không xóa dòng nào):
            // mã rỗng -> NULL (giao diện tự hiện TBxxx theo Id), mã quá 50 ký tự -> rút gọn kèm Id,
            // mã trùng -> giữ nguyên dòng Id nhỏ nhất, các dòng còn lại thêm hậu tố "-Id".
            migrationBuilder.Sql("UPDATE Notifications SET NotificationCode = NULL WHERE NotificationCode IS NOT NULL AND TRIM(NotificationCode) = '';");
            migrationBuilder.Sql("UPDATE Notifications SET NotificationCode = CONCAT(LEFT(NotificationCode, 40), '-', Id) WHERE CHAR_LENGTH(NotificationCode) > 50;");
            migrationBuilder.Sql(@"UPDATE Notifications n
JOIN (SELECT NotificationCode AS Code, MIN(Id) AS KeepId FROM Notifications
      WHERE NotificationCode IS NOT NULL GROUP BY NotificationCode HAVING COUNT(*) > 1) d
  ON n.NotificationCode = d.Code AND n.Id <> d.KeepId
SET n.NotificationCode = CONCAT(LEFT(n.NotificationCode, 38), '-', n.Id);");

            migrationBuilder.AlterColumn<string>(
                name: "NotificationCode",
                table: "Notifications",
                type: "varchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "longtext",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_NotificationCode",
                table: "Notifications",
                column: "NotificationCode",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Notifications_NotificationCode",
                table: "Notifications");

            migrationBuilder.AlterColumn<string>(
                name: "NotificationCode",
                table: "Notifications",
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
