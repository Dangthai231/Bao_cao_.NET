using EventManager.UI.Models;
using EventManager.UI.Services;
using EventManager.UI.UserControls;
using EventManager.UI.UserControls.Admin;
using EventManager.UI.UserControls.CanBo;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EventManager.UI.Forms.Canbo
{
    public partial class CanBoDashboard : Form
    {
        private readonly ApiService _apiService = ApiService.Instance;
        private readonly UserSession? _session;

        public CanBoDashboard()
        {
            InitializeComponent();
            SetMenuIcon(btnHome, "\uE80F");
            SetMenuIcon(btnReports, "\uE9D9");
            SetMenuIcon(btnDocuments, "\uE8A5");
            SetMenuIcon(btnTasks, "\uE762");
            SetMenuIcon(btnParticipants, "\uE716");
            SetMenuIcon(btnNotifications, "\uEA8F");
            SetMenuIcon(btnPlans, "\uE8A1");
        }

        public CanBoDashboard(UserSession session) : this()
        {
            _session = session;

            string displayName = !string.IsNullOrWhiteSpace(_session?.FullName)
                ? _session.FullName
                : (!string.IsNullOrWhiteSpace(_session?.Username) ? _session.Username : "Cán bộ");
            lblTaiKhoan.Text = displayName;

            // Repaint avatar with actual initials
            pnlAvatar.Invalidate();

            btnHome.Click += (s, e) => OpenHome();
            btnReports.Click += (s, e) => OpenReports();
            btnDocuments.Click += (s, e) => OpenDocuments();
            btnTasks.Click += (s, e) => OpenTasks();
            btnParticipants.Click += (s, e) => OpenParticipants();
            btnNotifications.Click += (s, e) => OpenNotifications();
            btnPlans.Click += (s, e) => OpenPlans();

            btnMenu.Click += (s, e) => pnlSidebar.Visible = !pnlSidebar.Visible;
            btnLogout.Click += BtnLogout_Click;

            txtTimKiemChung.KeyDown += TxtTimKiemChung_KeyDown;
            btnTimKiemChung.Click += async (_, _) => await TimKiemAsync();

            Disposed += (_, _) => DisposeKeptPages();
            OpenHome();

            // Khóa nút menu của chức năng chưa được Admin cấp quyền (đồng bộ với kiểm tra quyền ở API)
            Shown += async (_, _) => await PermissionGate.ApplyAsync(this, new Dictionary<Button, string[]>
            {
                [btnTasks] = new[] { "Theo dõi tiến độ", "Phân công nhiệm vụ", "Cập nhật tiến độ công việc" },
                [btnPlans] = new[] { "Lập kế hoạch sự kiện", "Chỉnh sửa kế hoạch", "Gửi kế hoạch xét duyệt" },
                [btnDocuments] = new[] { "Quản lý tài liệu sự kiện" },
                [btnParticipants] = new[] { "Quản lý người tham gia", "Quản lý điểm danh", "Tra cứu kết quả điểm danh" },
                [btnReports] = new[] { "Lập báo cáo" },
            }, _permissionTip);
        }

        private readonly ToolTip _permissionTip = new();

        public void OpenHome() => ShowPage(btnHome, new ucCanBoHome());
        public void OpenReports() => ShowPage(btnReports, new ucBaoCaoThongKe());
        public void OpenDocuments() => ShowPage(btnDocuments, new ucQuanLyTaiLieu());
        public void OpenTasks() => ShowPage(btnTasks, new ucQuanLyCongViec());
        public void OpenParticipants() => ShowPage(btnParticipants, new ucQuanLyNguoiThamGia());
        public void OpenNotifications() => ShowPage(btnNotifications, KeepPage(btnNotifications, () => new ucManageNotifications()));
        public void OpenPlans() => ShowPage(btnPlans, KeepPage(btnPlans, () => new ucKeHoachSuKien()));

        // Trang có ô nhập liệu (kế hoạch, soạn thông báo, hồ sơ) được giữ lại khi chuyển trang
        // để không mất nội dung đang nhập; các trang khác tạo mới để luôn tải dữ liệu mới nhất.
        private readonly Dictionary<Button, UserControl> _keptPages = new();

        private UserControl KeepPage(Button menuButton, Func<UserControl> create)
        {
            if (!_keptPages.TryGetValue(menuButton, out var page) || page.IsDisposed)
            {
                page = create();
                _keptPages[menuButton] = page;
            }
            return page;
        }

        private void ClearContent()
        {
            while (pnlContent.Controls.Count > 0)
            {
                var old = pnlContent.Controls[0];
                if (old is UserControl uc && _keptPages.ContainsValue(uc)) pnlContent.Controls.Remove(old);
                else old.Dispose();
            }
        }

        private void DisposeKeptPages()
        {
            foreach (var page in _keptPages.Values) if (!page.IsDisposed) page.Dispose();
            _keptPages.Clear();
        }


        private void ShowPage(Button menuButton, UserControl page)
        {
            foreach (Control control in pnlMenu.Controls)
                control.BackColor = pnlSidebar.BackColor;

            menuButton.BackColor = Color.FromArgb(37, 99, 235);
            lblManHinh.Text = menuButton.Text;

            if (pnlContent.Controls.Count == 1 && pnlContent.Controls[0] == page) return;
            ClearContent();

            page.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(page);
        }

        private void SetMenuIcon(Button button, string glyph)
        {
            int size = LogicalToDeviceUnits(22);
            var icon = new Bitmap(size, size);
            using (var graphics = Graphics.FromImage(icon))
            using (var font = new Font("Segoe MDL2 Assets", 13F))
            {
                graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
                using var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                graphics.DrawString(glyph, font, Brushes.White, new RectangleF(0, 0, size, size), format);
            }
            button.Image = icon;
            button.ImageAlign = ContentAlignment.MiddleLeft;
            button.TextImageRelation = TextImageRelation.ImageBeforeText;
            button.Disposed += (_, _) => icon.Dispose();
        }

        private async void TxtTimKiemChung_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            await TimKiemAsync();
        }

        private async Task TimKiemAsync()
        {
            var keyword = txtTimKiemChung.Text.Trim();
            if (keyword.Length == 0) return;

            btnTimKiemChung.Enabled = false;
            btnTimKiemChung.Text = "…";
            try
            {
                // Mỗi nguồn tìm riêng: thiếu quyền ở một chức năng (403) không làm hỏng cả kết quả tìm kiếm
                static async Task<List<T>> OrEmpty<T>(Task<List<T>> task)
                {
                    try { return await task ?? new List<T>(); }
                    catch { return new List<T>(); }
                }
                var eventsTask = OrEmpty(_apiService.GetCanBoAllEventsAsync());
                var tasksTask = OrEmpty(_apiService.GetTasksAsync());
                var docsTask = OrEmpty(_apiService.GetDocumentsAsync());
                var notifsTask = OrEmpty(_apiService.GetNotificationsAsync());
                var participantsTask = OrEmpty(_apiService.GetParticipantsByEventAsync(null, keyword));

                await Task.WhenAll(eventsTask, tasksTask, docsTask, notifsTask, participantsTask);
                if (IsDisposed || Disposing) return;

                bool Matches(string? text) => !string.IsNullOrEmpty(text) && text.Contains(keyword, StringComparison.OrdinalIgnoreCase);

                var results = (await eventsTask)
                    .Where(e => Matches($"{e.Title} {e.Location} {AdminHelper.EventStatusText(e.Status)}"))
                    .Select(e => new SearchResult("Sự kiện", e.Title, e.Location ?? e.StartDate.ToString("dd/MM/yyyy HH:mm")))
                    .Concat((await tasksTask)
                        .Where(t => Matches($"{t.MaCv} {t.TenCongViec} {t.TenSuKien} {t.NhanSu} {t.TrangThai}"))
                        .Select(t => new SearchResult("Công việc", $"{t.MaCv} - {t.TenCongViec}", t.TenSuKien ?? t.TrangThai)))
                    .Concat((await docsTask)
                        .Where(d => Matches($"{d.FileName} {d.FileType} {d.UploadedBy}"))
                        .Select(d => new SearchResult("Tài liệu", d.FileName, $"{d.FileType} · {d.FileSize}")))
                    .Concat((await notifsTask)
                        .Where(n => Matches($"{n.NotificationCode} {n.Title} {n.Content} {n.TargetAudience}"))
                        .Select(n => new SearchResult("Thông báo", n.Title ?? "", n.NotificationCode ?? "")))
                    .Concat((await participantsTask)
                        .Select(p => new SearchResult("Người tham gia", $"{p.MaSinhVien} - {p.HoTen}", $"{p.TenSuKien} ({p.DiemDanh})")))
                    .ToList();

                HienKetQuaTimKiem(keyword, results);
            }
            catch (Exception ex)
            {
                if (!IsDisposed && !Disposing)
                    MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed && !Disposing)
                {
                    btnTimKiemChung.Text = "Tìm";
                    btnTimKiemChung.Enabled = true;
                }
            }
        }

        private sealed record SearchResult(string Category, string Title, string Detail);

        private void HienKetQuaTimKiem(string keyword, List<SearchResult> results)
        {
            using var dialog = new Form
            {
                Text = "Kết quả tìm kiếm",
                Font = Font,
                StartPosition = FormStartPosition.CenterParent,
                ClientSize = new Size(720, 430),
                MinimumSize = new Size(520, 320),
                Padding = new Padding(16),
                BackColor = Color.White,
                ShowInTaskbar = false
            };

            var summary = new Label
            {
                Text = results.Count == 0
                    ? $"Không tìm thấy kết quả cho “{keyword}”."
                    : $"{results.Count} kết quả cho “{keyword}”",
                Dock = DockStyle.Top,
                Height = 38,
                AutoEllipsis = true,
                TextAlign = ContentAlignment.MiddleLeft
            };

            var grid = new DataGridView { Dock = DockStyle.Fill };
            AdminGridHelper.Setup(grid);
            AdminGridHelper.AddColumn(grid, nameof(SearchResult.Category), "Loại");
            AdminGridHelper.AddColumn(grid, nameof(SearchResult.Title), "Kết quả");
            AdminGridHelper.AddColumn(grid, nameof(SearchResult.Detail), "Thông tin");
            grid.DataSource = results;

            dialog.Controls.Add(grid);
            dialog.Controls.Add(summary);
            dialog.ShowDialog(this);
        }

        private void BtnLogout_Click(object? sender, EventArgs e)
        {
            var result = MessageBox.Show("Bạn có chắc muốn đăng xuất?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Restart();
            }
        }

        // ── Avatar circle ──────────────────────────────────────────
        private void PnlAvatar_Paint(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

            int diameter = Math.Min(pnlAvatar.Width, pnlAvatar.Height) - 4;
            int x = (pnlAvatar.Width - diameter) / 2;
            int y = (pnlAvatar.Height - diameter) / 2;
            var rect = new Rectangle(x, y, diameter, diameter);

            // Blue circle
            using var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                rect, Color.FromArgb(37, 99, 235), Color.FromArgb(29, 78, 216),
                System.Drawing.Drawing2D.LinearGradientMode.Vertical);
            g.FillEllipse(brush, rect);

            // Initials text (first letter of username or "C")
            string initials = "C";
            string name = _session?.Username ?? _session?.FullName ?? "";
            if (!string.IsNullOrWhiteSpace(name))
                initials = name[..1].ToUpperInvariant();

            using var font = new Font("Segoe UI", diameter * 0.38f, FontStyle.Bold, GraphicsUnit.Pixel);
            using var textBrush = new SolidBrush(Color.White);
            var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString(initials, font, textBrush, rect, sf);
        }

        // ── Bell icon ──────────────────────────────────────────────
        private static void DrawBellIcon(Graphics g, int btnW, int btnH)
        {
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            int cx = btnW / 2;
            int cy = btnH / 2 - 1;
            using var pen = new Pen(Color.FromArgb(71, 85, 105), 1.6f);

            // Bell body arc
            var bodyRect = new Rectangle(cx - 7, cy - 6, 14, 10);
            g.DrawArc(pen, bodyRect, 180, 180);
            // Bell sides
            g.DrawLine(pen, cx - 7, cy + 4, cx - 7, cy + 6);
            g.DrawLine(pen, cx + 7, cy + 4, cx + 7, cy + 6);
            // Bell base
            g.DrawLine(pen, cx - 8, cy + 6, cx + 8, cy + 6);
            // Handle (top)
            g.DrawLine(pen, cx, cy - 6, cx, cy - 8);
            // Clapper
            using var clapper = new Pen(Color.FromArgb(71, 85, 105), 1.4f);
            g.DrawEllipse(clapper, cx - 2, cy + 6, 4, 3);

            // Notification dot (red)
            using var dotBrush = new SolidBrush(Color.FromArgb(220, 38, 38));
            g.FillEllipse(dotBrush, cx + 4, cy - 9, 6, 6);
        }
    }
}
