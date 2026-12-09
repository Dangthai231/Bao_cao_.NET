using System.Drawing.Drawing2D;
using EventManager.UI.Services;
using EventManager.UI.UserControls.Admin;

namespace EventManager.UI.UserControls
{
    /// <summary>
    /// Các hàm giao diện dùng chung cho cả 3 vai trò (Admin, Cán bộ, Sinh viên):
    /// icon nút menu, hình chữ nhật bo góc, hộp thoại danh sách (kết quả tìm kiếm, tất cả sự kiện).
    /// </summary>
    public static class UiHelper
    {
        /// <summary>Vẽ icon (font Segoe MDL2 Assets) bên trái chữ của nút menu sidebar</summary>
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
        /// Hiện lỗi cho người dùng bằng câu dễ hiểu (xem ApiService.FriendlyMessage).
        /// context: việc đang làm khi lỗi, ví dụ "Không tải được danh sách sự kiện."
        /// </summary>
        public static void ShowError(Exception ex, string? context = null)
        {
            string message = ApiService.FriendlyMessage(ex);
            if (!string.IsNullOrEmpty(context))
                message = context + Environment.NewLine + Environment.NewLine + message;
            MessageBox.Show(message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        /// <summary>
        /// Nút Đăng xuất của cả 3 vai trò: hỏi xác nhận rồi khởi động lại ứng dụng.
        /// LoginForm là form chính, đóng Dashboard sẽ thoát luôn app; khởi động lại để quay về
        /// màn hình đăng nhập với phiên mới (token cũ bị bỏ).
        /// </summary>
        public static void Logout()
        {
            if (AdminHelper.Confirm("Bạn có chắc muốn đăng xuất?"))
                Application.Restart();
        }

        /// <summary>Đường viền hình chữ nhật bo 4 góc (radius = bán kính góc)</summary>
        public static GraphicsPath RoundedRect(Rectangle rect, int radius)
        {
            var path = new GraphicsPath();
            int d = Math.Max(1, radius * 2);
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        /// <summary>
        /// Hộp thoại chỉ để xem: dòng tóm tắt ở trên + bảng dữ liệu bên dưới.
        /// addColumns: hàm thêm các cột cho bảng (VD: AdminGridHelper.AddEventColumns).
        /// </summary>
        public static void ShowGridDialog(Form owner, string title, string summary, Size size,
            Action<DataGridView> addColumns, object data)
        {
            using var dialog = new Form
            {
                Text = title,
                Font = owner.Font,
                StartPosition = FormStartPosition.CenterParent,
                ClientSize = size,
                MinimumSize = new Size(size.Width - 200, size.Height - 120),
                Padding = new Padding(16),
                BackColor = Color.White,
                ShowInTaskbar = false
            };
            var lblSummary = new Label
            {
                Text = summary,
                Dock = DockStyle.Top,
                Height = 40,
                AutoEllipsis = true,
                TextAlign = ContentAlignment.MiddleLeft
            };
            var grid = new DataGridView { Dock = DockStyle.Fill };
            AdminGridHelper.Setup(grid);
            addColumns(grid);
            grid.DataSource = data;

            dialog.Controls.Add(grid);
            dialog.Controls.Add(lblSummary);
            dialog.ShowDialog(owner);
        }

        /// <summary>Một dòng kết quả của ô tìm kiếm chung trên thanh trên cùng (Admin, Cán bộ)</summary>
        public sealed record SearchResult(string Category, string Title, string Detail);

        public static void ShowSearchResults(Form owner, string keyword, List<SearchResult> results)
            => ShowGridDialog(owner, "Kết quả tìm kiếm",
                results.Count == 0 ? $"Không tìm thấy kết quả cho “{keyword}”." : $"{results.Count} kết quả cho “{keyword}”",
                new Size(700, 420),
                grid =>
                {
                    AdminGridHelper.AddColumn(grid, nameof(SearchResult.Category), "Loại");
                    AdminGridHelper.AddColumn(grid, nameof(SearchResult.Title), "Kết quả");
                    AdminGridHelper.AddColumn(grid, nameof(SearchResult.Detail), "Thông tin");
                },
                results);
    }
}
