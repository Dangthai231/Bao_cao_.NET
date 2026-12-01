using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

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

        // Giữ lại cho màn hình Đánh giá (không còn trên menu nhưng vẫn biên dịch)
        public static readonly Color Navy = Color.FromArgb(11, 27, 61);
        public static readonly Color NavyHover = Color.FromArgb(20, 42, 85);
        public static readonly Color Primary = Color.FromArgb(37, 99, 235);
        public static readonly Color PrimaryDark = Color.FromArgb(29, 78, 216);
        public static readonly Color SidebarText = Color.FromArgb(203, 213, 225);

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

        /// <summary>Vẽ icon (font Segoe MDL2 Assets) bên trái chữ của nút menu, giống sidebar Admin.</summary>
        public static void SetMenuIcon(Button button, string glyph)
        {
            int size = button.LogicalToDeviceUnits(22);
            var icon = new Bitmap(size, size);
            using (var graphics = Graphics.FromImage(icon))
            using (var font = new Font("Segoe MDL2 Assets", 13F))
            using (var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
                graphics.DrawString(glyph, font, Brushes.White, new RectangleF(0, 0, size, size), format);
            }
            button.Image = icon;
            button.ImageAlign = ContentAlignment.MiddleLeft;
            button.TextImageRelation = TextImageRelation.ImageBeforeText;
            button.Disposed += (_, _) => icon.Dispose();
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

                var color = StatusColor(text);
                int inset = grid.LogicalToDeviceUnits(6);
                int height = Math.Min(grid.LogicalToDeviceUnits(24), e.CellBounds.Height - inset);
                int width = Math.Min(e.CellBounds.Width - inset * 2, TextRenderer.MeasureText(text, BadgeFont).Width + inset * 2);
                if (height < 8 || width < 8) return;

                e.Paint(e.ClipBounds, DataGridViewPaintParts.All & ~DataGridViewPaintParts.ContentForeground);
                var badge = new Rectangle(e.CellBounds.Left + inset, e.CellBounds.Top + (e.CellBounds.Height - height) / 2, width, height);
                var tint = Color.FromArgb((color.R + 255 * 8) / 9, (color.G + 255 * 8) / 9, (color.B + 255 * 8) / 9);
                int diameter = Math.Min(badge.Width, badge.Height);
                using (var outline = new GraphicsPath())
                using (var brush = new SolidBrush(tint))
                {
                    outline.AddArc(badge.Left, badge.Top, diameter, diameter, 90, 180);
                    outline.AddArc(badge.Right - diameter, badge.Top, diameter, diameter, 270, 180);
                    outline.CloseFigure();
                    var state = e.Graphics.Save();
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    e.Graphics.FillPath(brush, outline);
                    e.Graphics.Restore(state);
                }
                TextRenderer.DrawText(e.Graphics, text, BadgeFont, badge, color,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
                e.Handled = true;
            };
        }

        /// <summary>Ô chọn ngày có ô tick: chưa tick thì hiện "Chưa chọn" (giống bộ lọc ngày bên Admin).</summary>
        public static void ConfigureOptionalDate(DateTimePicker picker)
        {
            void UpdateDisplay() => picker.CustomFormat = picker.Checked ? "dd/MM/yyyy" : "'Chưa chọn'";
            picker.ValueChanged += (_, _) => UpdateDisplay();
            picker.DropDown += (_, _) => { picker.CustomFormat = "dd/MM/yyyy"; };
            picker.CloseUp += (_, _) => UpdateDisplay();
            UpdateDisplay();
        }

        // ───────── Các hàm cũ (màn hình Đánh giá vẫn dùng) ─────────

        /// <summary>Vẽ viền xám nhạt bo góc cho các panel dạng "card" màu trắng.</summary>
        public static void AttachCardBorder(params Control[] cards)
        {
            foreach (var card in cards)
            {
                card.Paint += (s, e) =>
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    using var path = CreateRoundedRectangle(new Rectangle(0, 0, card.Width - 1, card.Height - 1), 8);
                    using var pen = new Pen(Border, 1);
                    e.Graphics.DrawPath(pen, path);
                };
                card.Resize += (s, e) => card.Invalidate();
            }
        }

        /// <summary>Bo tròn góc cho các nút (giữ nguyên khi nút đổi kích thước).</summary>
        public static void RoundButtons(int radius, params Button[] buttons)
        {
            foreach (var btn in buttons)
            {
                ApplyRoundedRegion(btn, radius);
                btn.SizeChanged += (s, e) => ApplyRoundedRegion(btn, radius);
            }
        }

        public static void ApplyRoundedRegion(Control ctrl, int radius)
        {
            if (ctrl.Width <= 0 || ctrl.Height <= 0) return;
            using var path = CreateRoundedRectangle(new Rectangle(0, 0, ctrl.Width, ctrl.Height), radius);
            ctrl.Region?.Dispose();
            ctrl.Region = new Region(path);
        }

        /// <summary>Làm tròn một panel nhỏ thành hình tròn (avatar).</summary>
        public static void MakeCircle(Control ctrl)
        {
            void apply()
            {
                if (ctrl.Width <= 0 || ctrl.Height <= 0) return;
                using var path = new GraphicsPath();
                path.AddEllipse(0, 0, ctrl.Width, ctrl.Height);
                ctrl.Region?.Dispose();
                ctrl.Region = new Region(path);
            }
            apply();
            ctrl.SizeChanged += (s, e) => apply();
        }

        public static GraphicsPath CreateRoundedRectangle(Rectangle rect, int radius)
        {
            var path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
