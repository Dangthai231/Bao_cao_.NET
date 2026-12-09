using System.ComponentModel;

namespace EventManager.UI.UserControls
{
    /// <summary>
    /// Thẻ thống kê: icon bên trái, dòng 1 là tiêu đề, dòng 2 là con số.
    /// Đặt Text dạng "Tiêu đề\nGiá trị" (sửa được trong cửa sổ Properties của Designer),
    /// Glyph là ký tự icon của font Segoe MDL2 Assets, ForeColor là màu của số và icon.
    /// Lớp cha chung của AdminMetricLabel (Admin, Cán bộ) và SinhVienMetricLabel (Sinh viên).
    /// </summary>
    public class MetricLabel : Label
    {
        private const string ClockGlyph = "";

        [DefaultValue("")]
        [Description("Ký tự icon (font Segoe MDL2 Assets), ví dụ \\uE787 là lịch.")]
        public string Glyph { get; set; } = "";

        /// <summary>Màu chữ của dòng tiêu đề (lớp con đổi theo giao diện của từng vai trò)</summary>
        protected virtual Color TitleColor => Color.FromArgb(68, 88, 114);

        protected override void OnPaint(PaintEventArgs e)
        {
            var lines = (Text ?? "").Split('\n', 2);
            var title = lines[0].TrimEnd('\r');
            var value = lines.Length > 1 ? lines[1] : "";
            int inset = LogicalToDeviceUnits(12);
            int glyphWidth = LogicalToDeviceUnits(32);
            // Thẻ hẹp quá thì bỏ icon để đủ chỗ cho chữ
            int left = Width >= LogicalToDeviceUnits(160) ? inset + glyphWidth : inset;
            var flags = TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis;

            using var titleFont = new Font(Font.FontFamily, 9.5F);
            var titleBox = new Rectangle(left, inset, Math.Max(1, Width - left - inset), LogicalToDeviceUnits(24));
            var valueBox = new Rectangle(left, titleBox.Bottom, titleBox.Width, LogicalToDeviceUnits(32));
            // Giá trị dài (mã sinh viên, tên tài khoản) trên thẻ hẹp: thu nhỏ chữ cho vừa thay vì cắt thành "..."
            float valueSize = 17F;
            while (valueSize > 11F)
            {
                using var probe = new Font(Font.FontFamily, valueSize, FontStyle.Bold);
                if (TextRenderer.MeasureText(value, probe).Width <= valueBox.Width) break;
                valueSize -= 1F;
            }
            using var valueFont = new Font(Font.FontFamily, valueSize, FontStyle.Bold);
            TextRenderer.DrawText(e.Graphics, title, titleFont, titleBox, TitleColor, flags);
            TextRenderer.DrawText(e.Graphics, value, valueFont, valueBox, ForeColor, flags);

            if (left == inset || string.IsNullOrEmpty(Glyph)) return;
            var iconBox = new Rectangle(inset, 0, glyphWidth, Height);
            if (Glyph == ClockGlyph)
                DrawClock(e.Graphics, iconBox); // icon đồng hồ của font hiển thị lệch nên tự vẽ
            else
            {
                using var iconFont = new Font("Segoe MDL2 Assets", 15F);
                TextRenderer.DrawText(e.Graphics, Glyph, iconFont, iconBox, ForeColor, flags);
            }
        }

        private void DrawClock(Graphics g, Rectangle iconBox)
        {
            int diameter = LogicalToDeviceUnits(17);
            int x = iconBox.Left + (iconBox.Width - diameter) / 2;
            int y = (iconBox.Height - diameter) / 2;
            int centerX = x + diameter / 2;
            int centerY = y + diameter / 2;
            var state = g.Save();
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using var pen = new Pen(ForeColor, Math.Max(1, LogicalToDeviceUnits(2)));
            g.DrawEllipse(pen, x, y, diameter, diameter);
            g.DrawLine(pen, centerX, centerY, centerX, y + diameter / 4);
            g.DrawLine(pen, centerX, centerY, x + diameter * 3 / 4, centerY);
            g.Restore(state);
        }

        /// <summary>Đổi con số, giữ nguyên tiêu đề.</summary>
        public void SetValue(string value)
        {
            var title = (Text ?? "").Split('\n', 2)[0].TrimEnd('\r');
            Text = title + "\n" + value;
        }
    }
}
