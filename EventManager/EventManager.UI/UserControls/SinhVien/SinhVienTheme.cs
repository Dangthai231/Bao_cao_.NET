using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using EventManager.UI.UserControls.Admin;

namespace EventManager.UI.UserControls.SinhVien
{
    /// <summary>
    /// Bảng màu + hàm vẽ dùng chung cho phân hệ Sinh viên, theo giao diện mới của phân hệ Admin.
    /// Bố cục (vị trí, kích thước, màu nền...) nằm hết trong file .Designer.cs để kéo thả được;
    /// lớp này chỉ thêm phần trang trí mà Designer không làm được (icon menu, nhãn trạng thái bo tròn...).
    /// </summary>
    internal static class SinhVienTheme
    {
        // ── Màu giống phân hệ Admin ──
        public static readonly Color Sidebar = Color.FromArgb(15, 32, 59);
        public static readonly Color MenuItem = Color.FromArgb(20, 40, 72);
        public static readonly Color MenuActive = Color.FromArgb(37, 99, 235);
        public static readonly Color PageBack = Color.FromArgb(242, 246, 250);
        public static readonly Color Text = Color.FromArgb(28, 46, 70);
        public static readonly Color SubText = Color.FromArgb(75, 94, 119);
        public static readonly Color Border = Color.FromArgb(219, 228, 239);

        // Màu chữ cho nhãn trạng thái (nền được pha nhạt tự động khi vẽ)
        public static readonly Color StatusBlue = Color.FromArgb(30, 64, 175);
        public static readonly Color StatusGreen = Color.SeaGreen;
        public static readonly Color StatusRed = Color.Firebrick;
        public static readonly Color StatusAmber = Color.FromArgb(133, 80, 18);
        public static readonly Color StatusGray = Color.FromArgb(100, 116, 139);

        public static readonly Color Primary = Color.FromArgb(37, 99, 235);
        public static readonly Color PrimaryDark = Color.FromArgb(29, 78, 216);

        private static readonly Font BadgeFont = new Font("Segoe UI Semibold", 9F);

        /// <summary>Chọn màu nhãn theo nội dung trạng thái hiển thị cho sinh viên.</summary>
        public static Color StatusColor(string text)
        {
            switch (text)
            {
                case "Sắp diễn ra":
                case "Có thể đăng ký":
                    return StatusBlue;
                case "Đang diễn ra":
                case "Đã đăng ký":
                case "Đã điểm danh":
                case "Đã xác nhận":
                    return StatusGreen;
                case "Đã hủy":
                case "Vắng":
                    return StatusRed;
                case "Chưa điểm danh":
                    return StatusAmber;
                default:
                    return StatusGray;
            }
        }

        /// <summary>
        /// Vẽ các ô của những cột được chọn thành nhãn bo tròn (giống cột Trạng thái bên Admin).
        /// </summary>
        public static void UseStatusBadges(DataGridView grid, params DataGridViewColumn[] columns)
        {
            grid.CellPainting += (sender, e) =>
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Graphics == null) return;
                if (!columns.Contains(grid.Columns[e.ColumnIndex])) return;
                if (e.FormattedValue is not string text || string.IsNullOrWhiteSpace(text) || text == "—") return;

                AdminGridHelper.PaintBadge(grid, e, text, BadgeFont, StatusColor(text));
            };
        }

        /// <summary>Vẽ viền xám nhạt bo góc cho các panel dạng "card" màu trắng.</summary>
        public static void AttachCardBorder(params Control[] cards)
        {
            foreach (var card in cards)
            {
                card.Paint += (s, e) =>
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    using var path = UiHelper.RoundedRect(new Rectangle(0, 0, card.Width - 1, card.Height - 1), 8);
                    using var pen = new Pen(Border, 1);
                    e.Graphics.DrawPath(pen, path);
                };
                card.Resize += (s, e) => card.Invalidate();
            }
        }
    }
}
