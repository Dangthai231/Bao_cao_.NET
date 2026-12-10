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
            EnableChangePassword(lblTaiKhoan);

            btnTongQuan.Click += (s, e) => ShowPage(btnTongQuan, new TongQuanPanel());
            btnSuKien.Click += (s, e) => ShowPage(btnSuKien, new QuanLySuKienPanel());
            btnThongBao.Click += (s, e) => ShowPage(btnThongBao, new QuanLyThongBaoPanel());
            btnTaiKhoan.Click += (s, e) => ShowPage(btnTaiKhoan, new QuanLyTaiKhoanPanel());

            ShowPage(btnTongQuan, new TongQuanPanel());
        }

        // ─── Điều hướng (được gọi từ màn hình Tổng quan) ─────────────
        public void OpenEvents(bool plansTab)
        {
            ShowPage(btnSuKien, new QuanLySuKienPanel { ShowPlansTab = plansTab });
        }

        private void ShowPage(Button menuButton, UserControl page) => _pages.Show(menuButton, page);


        private void btnDangXuat_Click(object sender, EventArgs e) => Logout();

        private void btnMenu_Click(object sender, EventArgs e)
        {
            pnlSidebar.Visible = !pnlSidebar.Visible;
        }
    }
}
