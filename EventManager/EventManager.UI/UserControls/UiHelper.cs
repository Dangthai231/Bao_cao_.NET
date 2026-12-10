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
        /// Cột nội dung ngắn (ngày giờ, trạng thái, số tiền, số chỗ...) không bị cắt thành "..." khi bảng hẹp
        /// (màn hình nhỏ, Windows phóng to 125%/150%): mỗi lần bảng nạp dữ liệu hoặc đổi kích thước, chia lại
        /// tỉ lệ (FillWeight) các cột co giãn để cột ngắn đủ rộng cho nội dung, phần còn lại chia cho cột chữ dài
        /// (tên, địa điểm) theo tỉ lệ cũ — cột chữ dài vẫn hiện "..." như cũ. Không làm bảng phải cuộn ngang.
        /// </summary>
        public static void KeepShortColumnsReadable(Control root)
        {
            foreach (var grid in Descendants(root).OfType<DataGridView>())
            {
                var originalWeight = new Dictionary<DataGridViewColumn, float>();
                bool pending = false;
                void FitLater()
                {
                    if (pending || !grid.IsHandleCreated) return;
                    pending = true;
                    grid.BeginInvoke(() => { pending = false; FitShortColumns(grid, originalWeight); });
                }
                grid.DataBindingComplete += (_, _) => FitLater();
                grid.RowsAdded += (_, _) => FitLater();
                grid.HandleCreated += (_, _) => FitLater();
                grid.SizeChanged += (_, _) => FitLater();
            }
        }

        private static void FitShortColumns(DataGridView grid, Dictionary<DataGridViewColumn, float> originalWeight)
        {
            if (grid.IsDisposed || grid.Rows.Count == 0) return;
            int maxShort = grid.LogicalToDeviceUnits(170); // rộng hơn mức này là cột chữ dài → để co giãn
            int padding = grid.LogicalToDeviceUnits(16);   // lề ô + viền nhãn trạng thái
            var headerFont = grid.ColumnHeadersDefaultCellStyle.Font ?? grid.Font;

            // Độ rộng dành cho các cột co giãn = vùng hiển thị (đã trừ thanh cuộn) - các cột cố định
            int fillSpace = grid.DisplayRectangle.Width - (grid.RowHeadersVisible ? grid.RowHeadersWidth : 0);
            var fillColumns = new List<DataGridViewColumn>();
            var need = new Dictionary<DataGridViewColumn, int>(); // cột ngắn → độ rộng nội dung
            foreach (DataGridViewColumn column in grid.Columns)
            {
                if (!column.Visible) continue;
                if (column.InheritedAutoSizeMode != DataGridViewAutoSizeColumnMode.Fill) { fillSpace -= column.Width; continue; }
                fillColumns.Add(column);
                if (!originalWeight.ContainsKey(column)) originalWeight[column] = column.FillWeight;
                if (column is not DataGridViewTextBoxColumn) continue;

                int width = column.GetPreferredWidth(DataGridViewAutoSizeColumnMode.AllCellsExceptHeader, true) + padding;
                // Tiêu đề cột được xuống dòng thì chỉ cần đủ chỗ cho từ dài nhất
                bool headerWraps = column.HeaderCell.InheritedStyle.WrapMode == DataGridViewTriState.True;
                var headerParts = headerWraps ? column.HeaderText.Split(' ') : new[] { column.HeaderText };
                width = Math.Max(width, headerParts.Max(part => TextRenderer.MeasureText(part, headerFont).Width) + padding);
                if (width <= maxShort) need[column] = Math.Max(width, column.MinimumWidth);
            }
            if (fillColumns.Count == 0 || fillSpace <= 0) return;

            // Cột ngắn lấy đủ độ rộng nội dung (thiếu chỗ thì giảm đều), cột dài chia phần còn lại theo tỉ lệ ban đầu
            var longColumns = fillColumns.Where(c => !need.ContainsKey(c)).ToList();
            int longMinimum = longColumns.Sum(c => c.MinimumWidth);
            int shortMinimum = need.Keys.Sum(c => c.MinimumWidth);
            int shortExtra = need.Sum(p => p.Value - p.Key.MinimumWidth);
            double ratio = shortExtra <= 0 ? 0 : Math.Clamp((double)(fillSpace - longMinimum - shortMinimum) / shortExtra, 0, 1);
            var target = need.ToDictionary(p => p.Key, p => p.Key.MinimumWidth + (p.Value - p.Key.MinimumWidth) * ratio);
            double rest = fillSpace - target.Values.Sum();
            float longWeights = longColumns.Sum(c => originalWeight[c]);
            foreach (var column in longColumns)
                target[column] = Math.Max(column.MinimumWidth, rest * originalWeight[column] / longWeights);

            foreach (var (column, width) in target)
            {
                float weight = (float)Math.Max(1, width);
                if (Math.Abs(column.FillWeight - weight) > 0.5f) column.FillWeight = weight;
            }
        }

        private static IEnumerable<Control> Descendants(Control root)
        {
            foreach (Control child in root.Controls)
            {
                yield return child;
                foreach (var grandChild in Descendants(child)) yield return grandChild;
            }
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
        /// <summary>
        /// Bấm vào tên tài khoản trên thanh trên cùng để tự đổi mật khẩu
        /// (Admin, Cán bộ; Sinh viên đổi trong trang Thông tin cá nhân).
        /// </summary>
        public static void EnableChangePassword(Label accountLabel)
        {
            accountLabel.Cursor = Cursors.Hand;
            new ToolTip().SetToolTip(accountLabel, "Bấm để đổi mật khẩu");
            accountLabel.Click += (_, _) => ShowChangePasswordDialog(accountLabel.FindForm());
        }

        private static void ShowChangePasswordDialog(IWin32Window? owner)
        {
            using var form = new Form
            {
                Text = "Đổi mật khẩu",
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false,
                ShowInTaskbar = false,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Font = new Font("Segoe UI", 10F)
            };
            var layout = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown, AutoSize = true, WrapContents = false, Padding = new Padding(16) };
            TextBox AddField(string caption)
            {
                layout.Controls.Add(new Label { Text = caption, AutoSize = true, Margin = new Padding(0, 6, 0, 2) });
                var box = new TextBox { Width = 300, UseSystemPasswordChar = true, MaxLength = 100 };
                layout.Controls.Add(box);
                return box;
            }
            var txtCurrent = AddField("Mật khẩu hiện tại");
            var txtNew = AddField("Mật khẩu mới (ít nhất 6 ký tự)");
            var txtConfirm = AddField("Xác nhận mật khẩu mới");

            var ok = new Button { Text = "Đổi mật khẩu", AutoSize = true };
            var cancel = new Button { Text = "Hủy", DialogResult = DialogResult.Cancel, AutoSize = true };
            var buttons = new FlowLayoutPanel { AutoSize = true, Margin = new Padding(0, 14, 0, 0) };
            buttons.Controls.AddRange(new Control[] { ok, cancel });
            layout.Controls.Add(buttons);
            form.Controls.Add(layout);
            form.AcceptButton = ok;
            form.CancelButton = cancel;

            ok.Click += async (_, _) =>
            {
                string? error =
                    txtCurrent.Text.Length == 0 ? "Vui lòng nhập mật khẩu hiện tại." :
                    txtNew.Text.Length < AdminHelper.MinPasswordLength ? $"Mật khẩu mới phải có ít nhất {AdminHelper.MinPasswordLength} ký tự." :
                    txtNew.Text != txtConfirm.Text ? "Xác nhận mật khẩu mới không khớp." :
                    txtNew.Text == txtCurrent.Text ? "Mật khẩu mới phải khác mật khẩu hiện tại." : null;
                if (error != null)
                {
                    MessageBox.Show(form, error, "Thông tin không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                ok.Enabled = false;
                var (success, message) = await ApiService.Instance.ChangeMyPasswordAsync(txtCurrent.Text, txtNew.Text);
                ok.Enabled = true;
                MessageBox.Show(form, message, success ? "Thành công" : "Không đổi được mật khẩu", MessageBoxButtons.OK,
                    success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
                if (success) form.DialogResult = DialogResult.OK;
            };

            form.ShowDialog(owner);
        }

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
