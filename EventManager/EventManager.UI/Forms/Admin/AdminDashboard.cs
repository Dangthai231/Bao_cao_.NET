using EventManager.UI.Models;
using EventManager.UI.Services;
using EventManager.UI.UserControls.Admin;
using static EventManager.UI.UserControls.UiHelper;

namespace EventManager.UI.Forms.Admin
{
    public partial class AdminDashboard : Form
    {
        private readonly ApiService _apiService = ApiService.Instance;
        private readonly PageHost _pages;

        public AdminDashboard()
        {
            InitializeComponent();
            _pages = new PageHost(this, pnlMenu, pnlContent, lblManHinh, pnlSidebar.BackColor);
            SetMenuIcon(btnTongQuan, "\uE80F");
            SetMenuIcon(btnSuKien, "\uE787");
            SetMenuIcon(btnThongBao, "\uEA8F");
            SetMenuIcon(btnTaiKhoan, "\uE77B");
        }

        public AdminDashboard(UserSession session) : this()
        {
            // Kiểm tra quyền ở giao diện (backend cũng kiểm tra lại ở mọi API)
            if (!string.Equals(session.Role, "Admin", StringComparison.OrdinalIgnoreCase))
                throw new UnauthorizedAccessException("Tài khoản không có quyền Admin.");

            lblTaiKhoan.Text = session.FullName ?? session.Username;

            btnTongQuan.Click += (s, e) => ShowPage(btnTongQuan, new TongQuanPanel());
            btnSuKien.Click += (s, e) => ShowPage(btnSuKien, new QuanLySuKienPanel());
            btnThongBao.Click += (s, e) => ShowPage(btnThongBao, new QuanLyThongBaoPanel());
            btnTaiKhoan.Click += (s, e) => ShowPage(btnTaiKhoan, new QuanLyTaiKhoanPanel());

            txtTimKiemChung.KeyDown += txtTimKiemChung_KeyDown;
            btnTimKiemChung.Click += async (_, _) => await TimKiemAsync();

            ShowPage(btnTongQuan, new TongQuanPanel());
        }

        // ─── Điều hướng (được gọi từ màn hình Tổng quan) ─────────────
        public void OpenEvents(bool plansTab)
        {
            ShowPage(btnSuKien, new QuanLySuKienPanel { ShowPlansTab = plansTab });
        }

        public void OpenAccounts(string keyword = "")
            => ShowPage(btnTaiKhoan, new QuanLyTaiKhoanPanel { InitialKeyword = keyword });

        private void ShowPage(Button menuButton, UserControl page) => _pages.Show(menuButton, page);

        private async void txtTimKiemChung_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            await TimKiemAsync();
        }

        private async Task TimKiemAsync()
        {
            var keyword = txtTimKiemChung.Text.Trim();
            if (keyword.Length == 0)
                return;

            btnTimKiemChung.Enabled = false;
            btnTimKiemChung.Text = "…";
            try
            {
                // 4 yêu cầu chạy song song
                var accounts = _apiService.GetAccountsAsync();
                var events = _apiService.GetAdminEventsAsync(keyword);
                var notifications = _apiService.GetAdminNotificationsAsync(keyword);
                var plans = _apiService.GetPlansAsync();
                await Task.WhenAll(accounts, events, notifications, plans);
                if (IsDisposed || Disposing)
                    return;

                bool Matches(string text) => text.Contains(keyword, StringComparison.OrdinalIgnoreCase);
                var results = (await accounts)
                    .Where(a => Matches($"{a.Username} {a.FullName} {a.Email} {a.StudentCode} {a.ClassName}"))
                    .Select(a => new SearchResult("Tài khoản", a.FullName ?? a.Username, a.Username))
                    .Concat((await events).Select(e => new SearchResult("Sự kiện", e.Title, e.Location ?? "")))
                    .Concat((await notifications).Select(n => new SearchResult("Thông báo", n.Title ?? "", n.NotificationCode ?? "")))
                    .Concat((await plans)
                        .Where(p => Matches($"{p.PlanName} {p.Objective} {p.Description} {p.Location}"))
                        .Select(p => new SearchResult("Kế hoạch", p.PlanName, p.Location)))
                    .ToList();
                ShowSearchResults(this, keyword, results);
            }
            catch (Exception ex)
            {
                if (!IsDisposed && !Disposing)
                    AdminHelper.ShowError(ex);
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

        private void btnDangXuat_Click(object sender, EventArgs e) => Logout();

        private void btnMenu_Click(object sender, EventArgs e)
        {
            pnlSidebar.Visible = !pnlSidebar.Visible;
        }
    }
}
