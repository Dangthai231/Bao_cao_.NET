using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace EventManager.UI.UserControls.SinhVien
{
    /// <summary>
    /// Thẻ thống kê giống phân hệ Admin: icon bên trái, dòng 1 là tiêu đề, dòng 2 là con số.
    /// Đặt Text dạng "Tiêu đề\nGiá trị" (sửa được trong cửa sổ Properties của Designer),
    /// Glyph là ký tự icon của font Segoe MDL2 Assets, ForeColor là màu của số và icon.
    /// </summary>
    public sealed class SinhVienMetricLabel : Label
    {
        [DefaultValue("")]
        [Description("Ký tự icon (font Segoe MDL2 Assets), ví dụ \\uE787 là lịch.")]
        public string Glyph { get; set; } = "";

        protected override void OnPaint(PaintEventArgs e)
        {
            var lines = (Text ?? "").Split('\n', 2);
            var title = lines[0].TrimEnd('\r');
            var value = lines.Length > 1 ? lines[1] : "";
            int inset = LogicalToDeviceUnits(12);
            int glyphWidth = LogicalToDeviceUnits(32);
            int left = Width >= LogicalToDeviceUnits(160) ? inset + glyphWidth : inset;
            var flags = TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis;

            using var titleFont = new Font(Font.FontFamily, 9.5F);
            using var valueFont = new Font(Font.FontFamily, 17F, FontStyle.Bold);
            var titleBox = new Rectangle(left, inset, Math.Max(1, Width - left - inset), LogicalToDeviceUnits(24));
            var valueBox = new Rectangle(left, titleBox.Bottom, titleBox.Width, LogicalToDeviceUnits(32));
            TextRenderer.DrawText(e.Graphics, title, titleFont, titleBox, SinhVienTheme.SubText, flags);
            TextRenderer.DrawText(e.Graphics, value, valueFont, valueBox, ForeColor, flags);

            if (left > inset && !string.IsNullOrEmpty(Glyph))
            {
                var iconBox = new Rectangle(inset, 0, glyphWidth, Height);
                using var iconFont = new Font("Segoe MDL2 Assets", 15F);
                TextRenderer.DrawText(e.Graphics, Glyph, iconFont, iconBox, ForeColor, flags);
            }
        }

        /// <summary>Đổi con số, giữ nguyên tiêu đề.</summary>
        public void SetValue(string value)
        {
            var title = (Text ?? "").Split('\n', 2)[0].TrimEnd('\r');
            Text = title + "\n" + value;
        }
    }
}
