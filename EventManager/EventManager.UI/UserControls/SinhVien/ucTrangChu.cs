using EventManager.UI.Models;
using EventManager.UI.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EventManager.UI.UserControls.SinhVien
{
    /// <summary>
    /// Trang chủ Sinh viên: thống kê nhanh, sự kiện sắp tham gia và thông báo mới nhất.
    /// Giao diện dựng bằng code (không có file Designer), chỉ đọc dữ liệu từ các API sẵn có.
    /// </summary>
    public class ucTrangChu : UserControl
    {
        private readonly ApiService _apiService = ApiService.Instance;
        private readonly UserSession _session;

        // Gọi khi bấm "Xem tất cả" (Dashboard truyền vào để mở đúng trang)
        public event Action? OpenMyEvents;
        public event Action? OpenNotifications;

        private readonly SinhVienMetricLabel lblUpcoming = Card("Sự kiện sắp diễn ra", "", SinhVienTheme.StatusBlue);
        private readonly SinhVienMetricLabel lblRegistered = Card("Đang đăng ký", "", SinhVienTheme.StatusGreen);
        private readonly SinhVienMetricLabel lblAttended = Card("Đã tham gia", "", SinhVienTheme.StatusAmber);
        private readonly SinhVienMetricLabel lblNotifications = Card("Thông báo", "", SinhVienTheme.PrimaryDark);
        private readonly DataGridView dgvMyEvents = Grid();
        private readonly DataGridView dgvNotifications = Grid();

        public ucTrangChu(UserSession session)
        {
            _session = session;
            BackColor = SinhVienTheme.PageBack;
            Font = new Font("Segoe UI", 10F);
            Padding = new Padding(24, 20, 24, 20);
            BuildLayout();
            Load += async (s, e) => await LoadDataAsync();
        }

        private void BuildLayout()
        {
            var title = new Label
            {
                Text = "Xin chào, " + (string.IsNullOrWhiteSpace(_session?.FullName) ? _session?.Username : _session.FullName),
                Font = new Font("Segoe UI", 23F, FontStyle.Bold),
                ForeColor = SinhVienTheme.Text,
                Dock = DockStyle.Top,
                Height = 54
            };
            var subtitle = new Label
            {
                Text = "Tổng quan hoạt động của bạn: sự kiện sắp tham gia và thông báo mới",
                ForeColor = SinhVienTheme.SubText,
                Dock = DockStyle.Top,
                Height = 30
            };

            // 4 thẻ thống kê chia đều một hàng
            var cards = new TableLayoutPanel { Dock = DockStyle.Top, Height = 104, ColumnCount = 4, Padding = new Padding(0, 6, 0, 10) };
            foreach (var card in new[] { lblUpcoming, lblRegistered, lblAttended, lblNotifications })
            {
                cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
                cards.Controls.Add(card);
            }

            // 2 danh sách: sự kiện của tôi (trái) và thông báo (phải)
            var lists = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
            lists.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            lists.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            lists.Controls.Add(ListPanel("Sự kiện sắp tham gia", dgvMyEvents, () => OpenMyEvents?.Invoke()), 0, 0);
            lists.Controls.Add(ListPanel("Thông báo mới", dgvNotifications, () => OpenNotifications?.Invoke()), 1, 0);

            dgvMyEvents.Columns.Add(Column("EventTitle", "Sự kiện", 50));
            dgvMyEvents.Columns.Add(Column("StartDate", "Bắt đầu", 25, "dd/MM/yyyy"));
            dgvMyEvents.Columns.Add(Column("Location", "Địa điểm", 25));
            dgvNotifications.Columns.Add(Column("Title", "Tiêu đề", 65));
            dgvNotifications.Columns.Add(Column("SendDate", "Ngày gửi", 35, "dd/MM/yyyy"));

            // Dock Top xếp ngược: thêm sau nằm trên
            Controls.Add(lists);
            Controls.Add(cards);
            Controls.Add(subtitle);
            Controls.Add(title);
        }

        private async Task LoadDataAsync()
        {
            try
            {
                var eventsTask = _apiService.GetStudentEventsAsync(_session.UserId, "", null, null);
                var registrationsTask = _apiService.GetMyRegistrationsAsync(_session.UserId);
                var notificationsTask = _apiService.GetStudentNotificationsAsync();
                await Task.WhenAll(eventsTask, registrationsTask, notificationsTask);
                if (IsDisposed) return;

                var now = DateTime.Now;
                var events = eventsTask.Result ?? new List<StudentEventDto>();
                var active = (registrationsTask.Result ?? new List<RegistrationDto>())
                    .Where(r => r.ConfirmationStatus != "Đã hủy").ToList();
                var notifications = (notificationsTask.Result ?? new List<StudentNotificationDto>())
                    .OrderByDescending(n => n.SendDate).ToList();

                lblUpcoming.SetValue(events.Count(e => e.StartDate > now).ToString());
                lblRegistered.SetValue(active.Count(r => (r.EndDate ?? r.StartDate) >= now).ToString());
                lblAttended.SetValue(active.Count(r => r.AttendanceStatus == "Đã điểm danh" || r.AttendanceStatus == "Có mặt").ToString());
                lblNotifications.SetValue(notifications.Count.ToString());

                dgvMyEvents.DataSource = active.Where(r => (r.EndDate ?? r.StartDate) >= now)
                    .OrderBy(r => r.StartDate).Take(5).ToList();
                dgvNotifications.DataSource = notifications.Take(5).ToList();
                dgvMyEvents.ClearSelection();
                dgvNotifications.ClearSelection();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex, "Không tải được trang chủ.");
            }
        }

        // ───── Các hàm dựng control dùng chung ─────
        private static SinhVienMetricLabel Card(string title, string glyph, Color color) => new()
        {
            Text = title + "\n...",
            Glyph = glyph,
            ForeColor = color,
            BackColor = Color.White,
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 12, 0)
        };

        private static Panel ListPanel(string title, DataGridView grid, Action viewAll)
        {
            var panel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(14), Margin = new Padding(0, 0, 12, 0) };
            var header = new Panel { Dock = DockStyle.Top, Height = 40 };
            var label = new Label { Text = title, Font = new Font("Segoe UI", 12F, FontStyle.Bold), ForeColor = SinhVienTheme.Text, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
            var link = new LinkLabel { Text = "Xem tất cả", Dock = DockStyle.Right, Width = 110, TextAlign = ContentAlignment.MiddleRight, LinkColor = SinhVienTheme.Primary };
            link.LinkClicked += (s, e) => viewAll();
            header.Controls.Add(label);
            header.Controls.Add(link);
            panel.Controls.Add(grid);
            panel.Controls.Add(header);
            SinhVienTheme.AttachCardBorder(panel);
            return panel;
        }

        private static DataGridView Grid()
        {
            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoGenerateColumns = false,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToResizeRows = false,
                RowHeadersVisible = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                EnableHeadersVisualStyles = false,
                ColumnHeadersHeight = 38,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
            };
            grid.RowTemplate.Height = 36;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(237, 243, 250);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = SinhVienTheme.Text;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            grid.DefaultCellStyle.SelectionForeColor = SinhVienTheme.Text;
            grid.AlternatingRowsDefaultCellStyle.BackColor = SinhVienTheme.PageBack;
            return grid;
        }

        private static DataGridViewTextBoxColumn Column(string property, string header, float weight, string? format = null)
        {
            var column = new DataGridViewTextBoxColumn { DataPropertyName = property, HeaderText = header, FillWeight = weight };
            if (format != null) column.DefaultCellStyle.Format = format;
            return column;
        }
    }
}
