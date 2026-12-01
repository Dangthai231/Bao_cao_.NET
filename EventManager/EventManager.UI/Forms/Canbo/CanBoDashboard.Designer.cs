using System;
using System.Drawing;
using System.Windows.Forms;

namespace EventManager.UI.Forms.Canbo
{
    partial class CanBoDashboard
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlSidebar = new Panel();
            pnlMenu = new FlowLayoutPanel();
            btnHome = new Button();
            btnReports = new Button();
            btnDocuments = new Button();
            btnTasks = new Button();
            btnParticipants = new Button();
            btnNotifications = new Button();
            btnPlans = new Button();
            lblBrand = new Label();
            lblFooter = new Label();
            btnLogout = new Button();

            pnlHeader = new Panel();
            btnMenu = new Button();
            lblManHinh = new Label();
            pnlTimNhanh = new Panel();
            pnlONhapTimKiem = new Panel();
            txtTimKiemChung = new TextBox();
            btnTimKiemChung = new Button();
            pnlTaiKhoan = new Panel();
            btnBell = new Button();
            pnlAvatar = new Panel();
            lblTaiKhoan = new Label();

            pnlContent = new Panel();

            pnlSidebar.SuspendLayout();
            pnlMenu.SuspendLayout();
            pnlHeader.SuspendLayout();
            pnlTimNhanh.SuspendLayout();
            pnlONhapTimKiem.SuspendLayout();
            pnlTaiKhoan.SuspendLayout();
            SuspendLayout();

            // ── Sidebar ──
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Width = 256;
            pnlSidebar.BackColor = Color.FromArgb(15, 32, 59);
            pnlSidebar.Padding = new Padding(12, 0, 12, 12);

            lblBrand.Name = "lblBrand";
            lblBrand.Text = "HỆ THỐNG QUẢN LÝ SỰ KIỆN\r\nBCH LCĐ CNS · ĐH ĐIỆN LỰC";
            lblBrand.ForeColor = Color.White;
            lblBrand.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblBrand.Dock = DockStyle.Top;
            lblBrand.Height = 94;
            lblBrand.Padding = new Padding(8, 0, 0, 0);
            lblBrand.TextAlign = ContentAlignment.MiddleLeft;

            pnlMenu.Name = "pnlMenu";
            pnlMenu.Dock = DockStyle.Fill;
            pnlMenu.FlowDirection = FlowDirection.TopDown;
            pnlMenu.WrapContents = false;
            pnlMenu.AutoScroll = true;
            pnlMenu.Padding = new Padding(0, 6, 0, 0);

            void SetupSidebarButton(Button btn, string name, string text)
            {
                btn.Name = name;
                btn.Text = text;
                btn.Size = new Size(228, 46);
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.FlatAppearance.BorderColor = Color.FromArgb(219, 228, 239);
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(35, 60, 97);
                btn.BackColor = Color.FromArgb(20, 40, 72);
                btn.ForeColor = Color.White;
                btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                btn.TextAlign = ContentAlignment.MiddleLeft;
                btn.Margin = new Padding(0, 0, 0, 4);
                btn.Padding = new Padding(12, 0, 0, 0);
                btn.UseVisualStyleBackColor = false;
                btn.Cursor = Cursors.Hand;
                pnlMenu.Controls.Add(btn);
            }

            SetupSidebarButton(btnHome, "btnHome", "Trang chủ");
            SetupSidebarButton(btnPlans, "btnPlans", "Kế hoạch sự kiện");
            SetupSidebarButton(btnReports, "btnReports", "Lập báo cáo và thống kê");
            SetupSidebarButton(btnDocuments, "btnDocuments", "Quản lý tài liệu sự kiện");
            SetupSidebarButton(btnTasks, "btnTasks", "Quản lý công việc");
            SetupSidebarButton(btnPlans, "btnPlans", "Kế hoạch sự kiện");
            SetupSidebarButton(btnParticipants, "btnParticipants", "Quản lý người tham gia");
            SetupSidebarButton(btnNotifications, "btnNotifications", "Quản lý thông báo");

            lblFooter.Name = "lblFooter";
            lblFooter.Text = "Trường Đại học Điện lực";
            lblFooter.ForeColor = Color.White;
            lblFooter.Dock = DockStyle.Bottom;
            lblFooter.Height = 42;
            lblFooter.TextAlign = ContentAlignment.MiddleLeft;

            btnLogout.Name = "btnLogout";
            btnLogout.Text = "Đăng xuất";
            btnLogout.Dock = DockStyle.Bottom;
            btnLogout.Height = 42;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.FlatAppearance.BorderSize = 1;
            btnLogout.FlatAppearance.BorderColor = Color.FromArgb(219, 228, 239);
            btnLogout.FlatAppearance.MouseOverBackColor = Color.FromArgb(39, 76, 115);
            btnLogout.BackColor = Color.FromArgb(26, 60, 99);
            btnLogout.ForeColor = Color.White;
            btnLogout.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Cursor = Cursors.Hand;

            pnlSidebar.Controls.Add(pnlMenu);
            pnlSidebar.Controls.Add(lblBrand);
            pnlSidebar.Controls.Add(lblFooter);
            pnlSidebar.Controls.Add(btnLogout);

            // ── Header ──
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Height = 68;
            pnlHeader.BackColor = Color.White;
            pnlHeader.Padding = new Padding(12, 10, 16, 10);

            btnMenu.Name = "btnMenu";
            btnMenu.Text = "\u2630";
            btnMenu.AccessibleName = "Ẩn hoặc hiện menu";
            btnMenu.Dock = DockStyle.Left;
            btnMenu.Width = 44;
            btnMenu.FlatStyle = FlatStyle.Flat;
            btnMenu.FlatAppearance.BorderSize = 1;
            btnMenu.FlatAppearance.BorderColor = Color.FromArgb(219, 228, 239);
            btnMenu.FlatAppearance.MouseOverBackColor = Color.FromArgb(225, 237, 252);
            btnMenu.BackColor = Color.FromArgb(242, 246, 250);
            btnMenu.ForeColor = Color.FromArgb(28, 46, 70);
            btnMenu.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnMenu.UseVisualStyleBackColor = false;
            btnMenu.Cursor = Cursors.Hand;

            // ── Account area: bell + avatar ──
            pnlTaiKhoan.Name = "pnlTaiKhoan";
            pnlTaiKhoan.Dock = DockStyle.Right;
            pnlTaiKhoan.Width = 196;
            pnlTaiKhoan.Padding = new Padding(0, 10, 0, 10);
            pnlTaiKhoan.BackColor = Color.White;

            // Bell icon button
            btnBell.Name = "btnBell";
            btnBell.Text = string.Empty;
            btnBell.AccessibleName = "Thông báo";
            btnBell.Dock = DockStyle.Left;
            btnBell.Width = 40;
            btnBell.FlatStyle = FlatStyle.Flat;
            btnBell.FlatAppearance.BorderSize = 0;
            btnBell.FlatAppearance.MouseOverBackColor = Color.FromArgb(239, 246, 255);
            btnBell.BackColor = Color.White;
            btnBell.Cursor = Cursors.Hand;

            // Avatar circle panel
            pnlAvatar.Name = "pnlAvatar";
            pnlAvatar.Dock = DockStyle.Right;
            pnlAvatar.Width = 36;
            pnlAvatar.BackColor = Color.Transparent;

            // Username label
            lblTaiKhoan.Name = "lblTaiKhoan";
            lblTaiKhoan.Text = "canbo01";
            lblTaiKhoan.Dock = DockStyle.Fill;
            lblTaiKhoan.Padding = new Padding(4, 0, 6, 0);
            lblTaiKhoan.TextAlign = ContentAlignment.MiddleRight;
            lblTaiKhoan.AutoEllipsis = true;
            lblTaiKhoan.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTaiKhoan.ForeColor = Color.FromArgb(28, 46, 70);
            lblTaiKhoan.BackColor = Color.White;

            pnlTaiKhoan.Controls.Add(lblTaiKhoan);
            pnlTaiKhoan.Controls.Add(pnlAvatar);
            pnlTaiKhoan.Controls.Add(btnBell);

            pnlTimNhanh.Name = "pnlTimNhanh";
            pnlTimNhanh.Dock = DockStyle.Right;
            pnlTimNhanh.Width = 260;
            pnlTimNhanh.Padding = new Padding(0, 6, 12, 6);

            pnlONhapTimKiem.Name = "pnlONhapTimKiem";
            pnlONhapTimKiem.Dock = DockStyle.Fill;
            pnlONhapTimKiem.BackColor = Color.FromArgb(242, 246, 250);
            pnlONhapTimKiem.Padding = new Padding(12, 8, 8, 0);

            txtTimKiemChung.Name = "txtTimKiemChung";
            txtTimKiemChung.PlaceholderText = "Tìm kiếm sự kiện, người tham gia...";
            txtTimKiemChung.AccessibleName = "Tìm kiếm sự kiện, người tham gia...";
            txtTimKiemChung.Dock = DockStyle.Top;
            txtTimKiemChung.ForeColor = Color.FromArgb(28, 46, 70);
            txtTimKiemChung.BackColor = pnlONhapTimKiem.BackColor;
            txtTimKiemChung.BorderStyle = BorderStyle.None;
            pnlONhapTimKiem.Controls.Add(txtTimKiemChung);

            btnTimKiemChung.Name = "btnTimKiemChung";
            btnTimKiemChung.Text = "Tìm";
            btnTimKiemChung.AccessibleName = "Tìm kiếm";
            btnTimKiemChung.Dock = DockStyle.Right;
            btnTimKiemChung.Width = 54;
            btnTimKiemChung.TabIndex = 1;
            btnTimKiemChung.FlatStyle = FlatStyle.Flat;
            btnTimKiemChung.FlatAppearance.BorderSize = 0;
            btnTimKiemChung.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            btnTimKiemChung.BackColor = Color.FromArgb(37, 99, 235);
            btnTimKiemChung.ForeColor = Color.White;
            btnTimKiemChung.UseVisualStyleBackColor = false;
            btnTimKiemChung.Cursor = Cursors.Hand;

            pnlTimNhanh.Controls.Add(pnlONhapTimKiem);
            pnlTimNhanh.Controls.Add(btnTimKiemChung);

            lblManHinh.Name = "lblManHinh";
            lblManHinh.Dock = DockStyle.Fill;
            lblManHinh.Text = "Tổng quan";
            lblManHinh.AutoEllipsis = true;
            lblManHinh.Padding = new Padding(12, 0, 8, 0);
            lblManHinh.TextAlign = ContentAlignment.MiddleLeft;
            lblManHinh.Font = new Font("Segoe UI", 14F, FontStyle.Bold);

            pnlHeader.Controls.Add(lblManHinh);
            pnlHeader.Controls.Add(pnlTimNhanh);
            pnlHeader.Controls.Add(pnlTaiKhoan);
            pnlHeader.Controls.Add(btnMenu);

            // ── Content ──
            pnlContent.Name = "pnlContent";
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Padding = new Padding(16);
            pnlContent.BackColor = Color.FromArgb(242, 246, 250);

            // ── Form ──
            Name = "CanBoDashboard";
            Text = "Cán bộ - Quản lý sự kiện";
            ClientSize = new Size(1200, 750);
            MinimumSize = new Size(1000, 650);
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(28, 46, 70);
            BackColor = Color.FromArgb(242, 246, 250);
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;

            Controls.Add(pnlContent);
            Controls.Add(pnlHeader);
            Controls.Add(pnlSidebar);

            pnlMenu.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            pnlTimNhanh.ResumeLayout(false);
            pnlONhapTimKiem.ResumeLayout(false);
            pnlONhapTimKiem.PerformLayout();
            pnlTaiKhoan.ResumeLayout(false);
            pnlTaiKhoan.ResumeLayout(false);
            pnlSidebar.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        private Panel pnlSidebar;
        private FlowLayoutPanel pnlMenu;
        private Button btnHome;
        private Button btnReports;
        private Button btnDocuments;
        private Button btnTasks;
        private Button btnParticipants;
        private Button btnNotifications;
        private Button btnPlans;
        private Label lblBrand;
        private Label lblFooter;
        private Button btnLogout;

        private Panel pnlHeader;
        private Button btnMenu;
        private Label lblManHinh;
        private Panel pnlTimNhanh;
        private Panel pnlONhapTimKiem;
        private TextBox txtTimKiemChung;
        private Button btnTimKiemChung;
        private Panel pnlTaiKhoan;
        private Button btnBell;
        private Panel pnlAvatar;
        private Label lblTaiKhoan;

        private Panel pnlContent;
    }
}
