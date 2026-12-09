using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EventManager.Api.Migrations
{
    /// <summary>
    /// Tinh gọn phạm vi báo cáo: bỏ phân quyền chi tiết (AdminPermissions), bỏ quy trình duyệt sửa
    /// thông tin cá nhân (ProfileChangeRequests), bỏ chức năng Đánh giá đã ẩn (EventFeedbacks),
    /// bỏ bước duyệt thông báo: thông báo chưa đăng (Chờ duyệt / Nháp / Đã gửi / Từ chối...) chuyển thành "Đã gỡ".
    /// Down() chỉ tạo lại bảng rỗng, không khôi phục dữ liệu đã xóa (hãy sao lưu trước).
    /// </summary>
    public partial class TinhGonChucNang : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP TABLE IF EXISTS `AdminPermissions`;");
            migrationBuilder.Sql("DROP TABLE IF EXISTS `ProfileChangeRequests`;");
            migrationBuilder.Sql("DROP TABLE IF EXISTS `EventFeedbacks`;");
            migrationBuilder.Sql("UPDATE `Notifications` SET `Status` = 'Đã gỡ' WHERE `Status` IS NULL OR `Status` NOT IN ('Đã đăng', 'Đã gỡ');");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AdminPermissions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Permission = table.Column<string>(type: "varchar(191)", maxLength: 191, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdminPermissions", x => x.Id);
                    table.ForeignKey("FK_AdminPermissions_Users_UserId", x => x.UserId, "Users", "Id", onDelete: ReferentialAction.Restrict);
                });
            migrationBuilder.CreateIndex("IX_AdminPermissions_UserId_Permission", "AdminPermissions", new[] { "UserId", "Permission" }, unique: true);

            migrationBuilder.CreateTable(
                name: "ProfileChangeRequests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    FullName = table.Column<string>(type: "longtext", nullable: true),
                    Email = table.Column<string>(type: "longtext", nullable: true),
                    PhoneNumber = table.Column<string>(type: "longtext", nullable: true),
                    ClassName = table.Column<string>(type: "longtext", nullable: true),
                    Evidence = table.Column<string>(type: "longtext", nullable: true),
                    Status = table.Column<string>(type: "longtext", nullable: false),
                    ReviewNote = table.Column<string>(type: "longtext", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProfileChangeRequests", x => x.Id);
                    table.ForeignKey("FK_ProfileChangeRequests_Users_UserId", x => x.UserId, "Users", "Id", onDelete: ReferentialAction.Restrict);
                });
            migrationBuilder.CreateIndex("IX_ProfileChangeRequests_UserId", "ProfileChangeRequests", "UserId");

            migrationBuilder.CreateTable(
                name: "EventFeedbacks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    EventId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Rating = table.Column<int>(type: "int", nullable: false),
                    Comment = table.Column<string>(type: "longtext", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventFeedbacks", x => x.Id);
                    table.ForeignKey("FK_EventFeedbacks_Events_EventId", x => x.EventId, "Events", "Id", onDelete: ReferentialAction.Restrict);
                    table.ForeignKey("FK_EventFeedbacks_Users_UserId", x => x.UserId, "Users", "Id", onDelete: ReferentialAction.Restrict);
                });
            migrationBuilder.CreateIndex("IX_EventFeedbacks_EventId", "EventFeedbacks", "EventId");
            migrationBuilder.CreateIndex("IX_EventFeedbacks_UserId", "EventFeedbacks", "UserId");
        }
    }
}
