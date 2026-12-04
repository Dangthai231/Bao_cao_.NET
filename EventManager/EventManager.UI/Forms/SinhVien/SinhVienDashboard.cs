using EventManager.UI.Models;
using EventManager.UI.Services;
using EventManager.UI.UserControls.SinhVien;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace EventManager.UI.Forms.SinhVien
{
    public partial class SinhVienDashboard : Form
    {
        private readonly UserSession _session;

        // Constructor nhận thông tin đăng nhập truyền sang từ LoginForm
        public SinhVienDashboard(UserSession session)
        {
            InitializeComponent();
            _session = session;

            // Ô tài khoản góc phải: hiện tên tài khoản (vd: hocsinh01)
            lblWelcome.Text = !string.IsNullOrWhiteSpace(_session?.Username) ? _session.Username : "Sinh viên";

            // Icon menu giống sidebar Admin (font Segoe MDL2 Assets)
            SinhVienTheme.SetMenuIcon(btnEvents, "");          // Tìm kiếm
            SinhVienTheme.SetMenuIcon(btnMyRegistrations, ""); // Lịch
            SinhVienTheme.SetMenuIcon(btnNotifications, "");  // Chuông
            SinhVienTheme.SetMenuIcon(btnProfile, "");         // Người dùng

            txtQuickSearch.KeyDown += txtQuickSearch_KeyDown;
            Disposed += (_, _) => DisposeKeptPages();

            // Mở màn hình Tra cứu sự kiện mặc định
            ShowPage(btnEvents, new ucTraCuuSuKien(_session));

            // Khóa nút menu của chức năng chưa được Admin cấp quyền (đồng bộ với kiểm tra quyền ở API)
            Shown += async (_, _) => await PermissionGate.ApplyAsync(this, new Dictionary<Button, string[]>
            {
                [btnEvents] = new[] { "Tra cứu sự kiện", "Xem thông tin chi tiết sự kiện", "Đăng ký tham gia sự kiện" },
                [btnMyRegistrations] = new[] { "Xem thông tin đăng ký", "Xem trạng thái tham gia", "Hủy đăng ký sự kiện" },
                [btnProfile] = new[] { "Xem thông tin cá nhân", "Cập nhật thông tin cá nhân" },
            }, _permissionTip);
        }

        private readonly ToolTip _permissionTip = new();


        // Trang có ô nhập liệu (hồ sơ cá nhân) được giữ lại khi chuyển trang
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

        // --- Nhúng màn hình con vào pnlContent và tô sáng nút đang chọn ---
        private void ShowPage(Button menuButton, UserControl page)
        {
            foreach (Control control in pnlMenu.Controls)
                control.BackColor = SinhVienTheme.MenuItem;
            menuButton.BackColor = SinhVienTheme.MenuActive;
            lblPageTitle.Text = menuButton.Text;

            if (pnlContent.Controls.Count == 1 && pnlContent.Controls[0] == page) return;
            ClearContent();

            page.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(page);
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
            ShowPage(btnProfile, KeepPage(btnProfile, () => new ucThongTinCaNhan(_session)));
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

        private void btnLogout_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Bạn có muốn đăng xuất không?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                // Giống bên Admin: LoginForm là form chính, đóng Dashboard sẽ thoát luôn app.
                // Khởi động lại ứng dụng để quay về màn hình đăng nhập (phiên cũ bị bỏ).
                Application.Restart();
            }
        }
    }
}
