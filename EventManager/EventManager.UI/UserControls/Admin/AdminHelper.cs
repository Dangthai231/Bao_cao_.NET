using EventManager.UI.Forms.Admin;
using System.ComponentModel;

namespace EventManager.UI.UserControls.Admin
{
    /// <summary>
    /// Các hàm dùng chung cho giao diện Admin: hộp thoại xác nhận, hiển thị kết quả, đổi tên trạng thái
    /// </summary>
    public static class AdminHelper
    {
        public const string StatusPending = "Chờ duyệt";
        public const string RoleSinhVien = "SinhVien";
        public const int MinPasswordLength = 6;

        /// <summary>true khi đang mở trong Visual Studio Designer (không gọi API)</summary>
        public static bool IsDesignMode => LicenseManager.UsageMode == LicenseUsageMode.Designtime;

        public static bool Confirm(string message)
            => MessageBox.Show(message, "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

        /// <summary>
        /// Hộp chọn đối tượng nhận khi đăng thông báo. Không chọn sẵn mục nào; phải chọn mới bấm Tiếp tục được.
        /// Trả về (tên hiển thị, giá trị gửi API) hoặc null nếu hủy.
        /// </summary>
        public static (string Label, string Value)? ChooseAudience(IWin32Window? owner)
        {
            var options = new[] { ("Tất cả", "Tất cả"), ("Cán bộ phụ trách sự kiện", "Cán bộ"), ("Sinh viên", "Sinh viên") };
            using var form = new Form
            {
                Text = "Chọn đối tượng nhận",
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
            layout.Controls.Add(new Label { Text = "Thông báo này sẽ gửi đến:", AutoSize = true, Margin = new Padding(0, 0, 0, 8) });
            var radios = options.Select(o => new RadioButton { Text = o.Item1, AutoSize = true, Margin = new Padding(8, 2, 0, 2) }).ToList();
            layout.Controls.AddRange(radios.ToArray());

            var ok = new Button { Text = "Tiếp tục", DialogResult = DialogResult.OK, Enabled = false, AutoSize = true };
            var cancel = new Button { Text = "Hủy", DialogResult = DialogResult.Cancel, AutoSize = true };
            var buttons = new FlowLayoutPanel { AutoSize = true, Margin = new Padding(0, 12, 0, 0) };
            buttons.Controls.AddRange(new Control[] { ok, cancel });
            layout.Controls.Add(buttons);
            foreach (var r in radios) r.CheckedChanged += (_, _) => ok.Enabled = radios.Any(x => x.Checked);

            form.Controls.Add(layout);
            form.AcceptButton = ok;
            form.CancelButton = cancel;
            // Focus ban đầu ở nút Hủy: nếu nút radio đầu nhận focus, WinForms sẽ tự tích "Tất cả"
            form.ActiveControl = cancel;
            if (form.ShowDialog(owner) != DialogResult.OK) return null;
            int index = radios.FindIndex(r => r.Checked);
            return index < 0 ? null : options[index];
        }

        /// <summary>
        /// Hiện kết quả trả về từ API, trả về true nếu thành công.
        /// Khi lỗi, Message là câu thông báo do API gửi về (VD: "Tên đăng nhập đã tồn tại.").
        /// </summary>
        public static bool ShowResult((bool Success, string Message) result)
        {
            if (result.Success)
                MessageBox.Show(result.Message, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show(result.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return result.Success;
        }

        /// <summary>
        /// Mở form nhập liệu rồi gửi lên API. Nếu API báo lỗi (VD: "Tên đăng nhập đã tồn tại.")
        /// thì hiện lỗi và mở lại đúng form đó với dữ liệu đã nhập, người dùng sửa rồi lưu lại.
        /// (Form đóng bằng DialogResult chỉ bị ẩn chứ chưa hủy nên dữ liệu vẫn còn.)
        /// Trả về true khi đã lưu thành công.
        /// </summary>
        public static async Task<bool> SubmitFormAsync(IWin32Window owner, Form form,
            Func<Task<(bool Success, string Message)>> send)
        {
            while (form.ShowDialog(owner) == DialogResult.OK)
            {
                if (ShowResult(await send())) return true;
            }
            return false;
        }

        /// <summary>Cảnh báo dữ liệu nhập chưa hợp lệ</summary>
        public static void ShowWarning(IWin32Window? owner, string message, string title = "Thiếu thông tin")
            => MessageBox.Show(owner, message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);

        /// <summary>
        /// Duyệt: hỏi xác nhận. Từ chối: bắt buộc nhập lý do.
        /// Trả về false nếu người dùng hủy thao tác.
        /// </summary>
        public static bool AskReview(IWin32Window owner, bool approved, string confirmMessage, string rejectTitle, out string? reason)
        {
            reason = null;
            if (approved)
                return Confirm(confirmMessage);

            reason = NhapLyDoForm.Ask(owner, rejectTitle);
            return reason != null;
        }

        /// <summary>Gợi ý cho 2 nút lọc và nhấn Enter trong ô tìm kiếm = bấm nút Tìm</summary>
        public static void SetupFilter(UserControl owner, TextBox keywordBox, Button searchButton, Button clearButton, string searchTip,
            bool searchOnEnter = true)
        {
            var toolTip = new ToolTip();
            toolTip.SetToolTip(searchButton, searchTip);
            toolTip.SetToolTip(clearButton, "Xóa bộ lọc");
            owner.Disposed += (_, _) => toolTip.Dispose();
            if (!searchOnEnter) return;
            keywordBox.KeyDown += (_, e) =>
            {
                if (e.KeyCode != Keys.Enter) return;
                e.SuppressKeyPress = true;
                searchButton.PerformClick();
            };
        }

        /// <summary>
        /// Bộ lọc dạng bảng 6 cột: đủ rộng thì nút Tìm/Xóa nằm cuối hàng 1 (căn giữa theo ô alignBox),
        /// không đủ rộng thì xuống hàng 2.
        /// </summary>
        public static void ArrangeFilterButtons(TableLayoutPanel filter, FlowLayoutPanel buttons, Button search, Button clear,
            Control alignBox, int oneRowMinWidth, int oneRowHeight, int twoRowHeight)
        {
            int Dpi(int value) => filter.LogicalToDeviceUnits(value);

            void AlignButtons()
            {
                if (filter.GetRow(buttons) != 0) return;
                int boxCenter = alignBox.Parent!.Top + alignBox.Top + alignBox.Height / 2;
                var padding = new Padding(Dpi(10), Math.Max(0, boxCenter - buttons.Top - search.Height / 2), 0, 0);
                if (buttons.Padding != padding)
                    buttons.Padding = padding;
            }

            void Arrange()
            {
                bool oneRow = filter.ClientSize.Width >= Dpi(oneRowMinWidth);
                if ((filter.GetRow(buttons) == 0) == oneRow) return;

                filter.SuspendLayout();
                filter.SetColumnSpan(buttons, 1);
                filter.SetCellPosition(buttons, new TableLayoutPanelCellPosition(oneRow ? 5 : 0, oneRow ? 0 : 1));
                filter.SetColumnSpan(buttons, oneRow ? 1 : 6);
                filter.ColumnStyles[5].Width = oneRow ? search.Width + clear.Width + clear.Margin.Horizontal + Dpi(10) : 0;
                if (!oneRow)
                    buttons.Padding = new Padding(0, Dpi(8), 0, 0);
                filter.Height = Dpi(oneRow ? oneRowHeight : twoRowHeight);
                filter.ResumeLayout();
                AlignButtons();
            }

            filter.SizeChanged += (_, _) => Arrange();
            alignBox.LocationChanged += (_, _) => AlignButtons();
            alignBox.SizeChanged += (_, _) => AlignButtons();
            alignBox.Parent!.LocationChanged += (_, _) => AlignButtons();
            buttons.LocationChanged += (_, _) => AlignButtons();
            search.SizeChanged += (_, _) => AlignButtons();
            Arrange();
            AlignButtons();
        }

        public static string RoleName(string role) => role switch
        {
            "Admin" => "Quản trị viên",
            "CanBo" => "Cán bộ",
            "SinhVien" => "Sinh viên",
            _ => role
        };

        public static void ConfigureOptionalDate(DateTimePicker picker)
        {
            void UpdateDisplay() => picker.CustomFormat = picker.Checked ? "dd/MM/yyyy" : "'Chưa chọn'";
            picker.ValueChanged += (_, _) => UpdateDisplay();
            picker.DropDown += (_, _) => { picker.CustomFormat = "dd/MM/yyyy"; };
            picker.CloseUp += (_, _) => UpdateDisplay();
            UpdateDisplay();
        }

        /// <summary>Đọc khoảng ngày của bộ lọc; nếu "từ ngày" sau "đến ngày" thì báo ở thanh trạng thái</summary>
        public static bool ReadDateFilter(DateTimePicker start, DateTimePicker end, Label status,
            out DateTime? from, out DateTime? through)
        {
            if (TryReadDateRange(start, end, out from, out through)) return true;
            status.Text = "Từ ngày phải trước hoặc bằng đến ngày.";
            end.Focus();
            return false;
        }

        public static bool TryReadDateRange(DateTimePicker start, DateTimePicker end,
            out DateTime? from, out DateTime? through)
        {
            from = start.Checked ? start.Value.Date : null;
            through = end.Checked ? end.Value.Date : null;
            return from == null || through == null || from <= through;
        }

        // ── Trạng thái sự kiện: CSDL lưu tiếng Anh, giao diện hiện tiếng Việt ──
        public static string EventStatusText(string status) => status switch
        {
            "Ongoing" => "Đang diễn ra",
            "Completed" => "Hoàn thành",
            "Cancelled" => "Đã hủy",
            _ => status
        };

        public static string EventStatusCode(string text) => text switch
        {
            "Đang diễn ra" => "Ongoing",
            "Hoàn thành" => "Completed",
            "Đã hủy" => "Cancelled",
            _ => text
        };

    }

    /// <summary>
    /// Mẫu tải dữ liệu dùng chung cho các màn hình Admin: hiện "đang tải", gọi API rồi hiển thị.
    /// Bỏ qua kết quả của lần tải cũ (khi tải lại liên tục) hoặc khi màn hình đã đóng.
    /// </summary>
    public sealed class AdminDataLoader
    {
        private int _version;

        public async Task LoadAsync<T>(Control owner, Label status, string? loadingText, Func<Task<T>> fetch, Action<T> show)
        {
            int version = ++_version;
            bool IsStale() => owner.IsDisposed || version != _version;
            try
            {
                if (loadingText != null) status.Text = loadingText;
                var data = await fetch();
                if (IsStale()) return;
                show(data);
            }
            catch (Exception ex)
            {
                if (IsStale()) return;
                status.Text = "Không tải được dữ liệu";
                UiHelper.ShowError(ex);
            }
        }
    }
}
