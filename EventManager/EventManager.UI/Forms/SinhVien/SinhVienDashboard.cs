using EventManager.UI.Models;
using EventManager.UI.Services;
using EventManager.UI.UserControls.SinhVien;
using static EventManager.UI.UserControls.UiHelper;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace EventManager.UI.Forms.SinhVien
{
    public partial class SinhVienDashboard : Form
    {
        private readonly UserSession _session;
        private readonly PageHost _pages;

        // Nút "Trang chủ" tạo bằng code (không sửa file Designer), giống kiểu các nút menu khác
        private readonly Button btnHome = new Button();

        // Constructor nhận thông tin đăng nhập truyền sang từ LoginForm
        public SinhVienDashboard(UserSession session)
        {
            InitializeComponent();
            _session = session;
            _pages = new PageHost(this, pnlMenu, pnlContent, lblPageTitle, SinhVienTheme.MenuItem);

            // Ô tài khoản góc phải: hiện tên tài khoản (vd: hocsinh01)
            lblWelcome.Text = !string.IsNullOrWhiteSpace(_session?.Username) ? _session.Username : "Sinh viên";

            // Icon menu giống sidebar Admin (font Segoe MDL2 Assets)
            AddHomeButton();
            // Tên mục thống nhất với màn hình "Sự kiện của tôi"
            btnMyRegistrations.Text = "Sự kiện của tôi";
            SetMenuIcon(btnHome, "");          // Nhà
            SetMenuIcon(btnEvents, "");          // Tìm kiếm
            SetMenuIcon(btnMyRegistrations, ""); // Lịch
            SetMenuIcon(btnNotifications, "");  // Chuông
            SetMenuIcon(btnProfile, "");         // Người dùng

            txtQuickSearch.KeyDown += txtQuickSearch_KeyDown;

            // Mở Trang chủ mặc định
            ShowHome();
        }



        private void ShowPage(Button menuButton, UserControl page) => _pages.Show(menuButton, page);

        private void AddHomeButton()
        {
            // Chép kiểu dáng từ nút Tra cứu sự kiện rồi đặt lên đầu menu
            btnHome.Name = "btnHome";
            btnHome.Text = "Trang chủ";
            btnHome.BackColor = btnEvents.BackColor;
            btnHome.Cursor = Cursors.Hand;
            btnHome.FlatStyle = FlatStyle.Flat;
            btnHome.FlatAppearance.BorderSize = 0;
            btnHome.FlatAppearance.MouseOverBackColor = btnEvents.FlatAppearance.MouseOverBackColor;
            btnHome.Font = btnEvents.Font;
            btnHome.ForeColor = btnEvents.ForeColor;
            btnHome.Margin = btnEvents.Margin;
            btnHome.Padding = btnEvents.Padding;
            btnHome.Size = btnEvents.Size;
            btnHome.TextAlign = btnEvents.TextAlign;
            btnHome.UseVisualStyleBackColor = false;
            btnHome.Click += (s, e) => ShowHome();
            pnlMenu.Controls.Add(btnHome);
            pnlMenu.Controls.SetChildIndex(btnHome, 0);
        }

        private void ShowHome()
        {
            var home = new ucTrangChu(_session);
            home.OpenMyEvents += () => btnMyRegistrations.PerformClick();
            home.OpenNotifications += () => btnNotifications.PerformClick();
            ShowPage(btnHome, home);
        }

        private void btnEvents_Click(object sender, EventArgs e)
        {
            ShowPage(btnEvents, new ucTraCuuSuKien(_session));
        }

        private void btnMyRegistrations_Click(object sender, EventArgs e)
        {
            ShowPage(btnMyRegistrations, new ucSuKienCuaToi(_session));
        }

        private void btnNotifications_Click(object sender, EventArgs e)
        {
            ShowPage(btnNotifications, new ucThongBao());
        }

        private void btnProfile_Click(object sender, EventArgs e)
        {
            ShowPage(btnProfile, _pages.Keep(btnProfile, () => new ucThongTinCaNhan(_session)));
        }

        // Ô tìm nhanh trên thanh trên cùng: mở Tra cứu sự kiện với từ khóa đã nhập
        private void btnQuickSearch_Click(object sender, EventArgs e)
        {
            ShowPage(btnEvents, new ucTraCuuSuKien(_session, txtQuickSearch.Text.Trim()));
        }

        private void txtQuickSearch_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            btnQuickSearch.PerformClick();
        }

        // Ẩn/hiện sidebar
        private void btnHamburger_Click(object sender, EventArgs e)
        {
            pnlSidebar.Visible = !pnlSidebar.Visible;
        }

        private void btnLogout_Click(object sender, EventArgs e) => Logout();
    }
}
