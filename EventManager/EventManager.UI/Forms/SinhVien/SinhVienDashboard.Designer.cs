namespace EventManager.UI.Forms.SinhVien
{
    partial class SinhVienDashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlSidebar = new Panel();
            pnlMenu = new FlowLayoutPanel();
            btnHome = new Button();
            btnEvents = new Button();
            btnMyRegistrations = new Button();
            btnNotifications = new Button();
            btnProfile = new Button();
            lblBrand = new Label();
            lblFooter = new Label();
            btnLogout = new Button();
            pnlHeader = new Panel();
            lblPageTitle = new Label();
            pnlSearch = new Panel();
            pnlSearchBox = new Panel();
            txtQuickSearch = new TextBox();
            btnQuickSearch = new Button();
            pnlAccount = new Panel();
            lblWelcome = new Label();
            btnHamburger = new Button();
            pnlContent = new Panel();
            pnlSidebar.SuspendLayout();
            pnlMenu.SuspendLayout();
            pnlHeader.SuspendLayout();
            pnlSearch.SuspendLayout();
            pnlSearchBox.SuspendLayout();
            pnlAccount.SuspendLayout();
            SuspendLayout();
            //
            // pnlSidebar
            //
            pnlSidebar.BackColor = Color.FromArgb(15, 32, 59);
            pnlSidebar.Controls.Add(pnlMenu);
            pnlSidebar.Controls.Add(lblBrand);
            pnlSidebar.Controls.Add(lblFooter);
            pnlSidebar.Controls.Add(btnLogout);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Padding = new Padding(12, 0, 12, 12);
            pnlSidebar.Size = new Size(256, 750);
            pnlSidebar.TabIndex = 0;
            //
            // pnlMenu
            //
            pnlMenu.AutoScroll = true;
            pnlMenu.Controls.Add(btnHome);
            pnlMenu.Controls.Add(btnEvents);
            pnlMenu.Controls.Add(btnMyRegistrations);
            pnlMenu.Controls.Add(btnNotifications);
            pnlMenu.Controls.Add(btnProfile);
            pnlMenu.Dock = DockStyle.Fill;
            pnlMenu.FlowDirection = FlowDirection.TopDown;
            pnlMenu.Location = new Point(12, 94);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Padding = new Padding(0, 6, 0, 0);
            pnlMenu.Size = new Size(232, 560);
            pnlMenu.TabIndex = 0;
            pnlMenu.WrapContents = false;
            //
            // btnHome
            //
            btnHome.BackColor = Color.FromArgb(20, 40, 72);
            btnHome.Cursor = Cursors.Hand;
            btnHome.FlatAppearance.BorderSize = 0;
            btnHome.FlatAppearance.MouseOverBackColor = Color.FromArgb(35, 60, 97);
            btnHome.FlatStyle = FlatStyle.Flat;
            btnHome.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnHome.ForeColor = Color.White;
            btnHome.Location = new Point(0, 6);
            btnHome.Margin = new Padding(0, 0, 0, 4);
            btnHome.Name = "btnHome";
            btnHome.Padding = new Padding(12, 0, 0, 0);
            btnHome.Size = new Size(216, 46);
            btnHome.TabIndex = 0;
            btnHome.Text = "Trang chủ";
            btnHome.TextAlign = ContentAlignment.MiddleLeft;
            btnHome.UseVisualStyleBackColor = false;
            btnHome.Click += btnHome_Click;
            //
            // btnEvents
            //
            btnEvents.BackColor = Color.FromArgb(20, 40, 72);
            btnEvents.Cursor = Cursors.Hand;
            btnEvents.FlatAppearance.BorderSize = 0;
            btnEvents.FlatAppearance.MouseOverBackColor = Color.FromArgb(35, 60, 97);
            btnEvents.FlatStyle = FlatStyle.Flat;
            btnEvents.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnEvents.ForeColor = Color.White;
            btnEvents.Location = new Point(0, 6);
            btnEvents.Margin = new Padding(0, 0, 0, 4);
            btnEvents.Name = "btnEvents";
            btnEvents.Padding = new Padding(12, 0, 0, 0);
            btnEvents.Size = new Size(216, 46);
            btnEvents.TabIndex = 0;
            btnEvents.Text = "Tra cứu sự kiện";
            btnEvents.TextAlign = ContentAlignment.MiddleLeft;
            btnEvents.UseVisualStyleBackColor = false;
            btnEvents.Click += btnEvents_Click;
            //
            // btnMyRegistrations
            //
            btnMyRegistrations.BackColor = Color.FromArgb(20, 40, 72);
            btnMyRegistrations.Cursor = Cursors.Hand;
            btnMyRegistrations.FlatAppearance.BorderSize = 0;
            btnMyRegistrations.FlatAppearance.MouseOverBackColor = Color.FromArgb(35, 60, 97);
            btnMyRegistrations.FlatStyle = FlatStyle.Flat;
            btnMyRegistrations.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnMyRegistrations.ForeColor = Color.White;
            btnMyRegistrations.Location = new Point(0, 56);
            btnMyRegistrations.Margin = new Padding(0, 0, 0, 4);
            btnMyRegistrations.Name = "btnMyRegistrations";
            btnMyRegistrations.Padding = new Padding(12, 0, 0, 0);
            btnMyRegistrations.Size = new Size(216, 46);
            btnMyRegistrations.TabIndex = 1;
            btnMyRegistrations.Text = "Sự kiện đã đăng ký";
            btnMyRegistrations.TextAlign = ContentAlignment.MiddleLeft;
            btnMyRegistrations.UseVisualStyleBackColor = false;
            btnMyRegistrations.Click += btnMyRegistrations_Click;
            //
            // btnNotifications
            //
            btnNotifications.BackColor = Color.FromArgb(20, 40, 72);
            btnNotifications.Cursor = Cursors.Hand;
            btnNotifications.FlatAppearance.BorderSize = 0;
            btnNotifications.FlatAppearance.MouseOverBackColor = Color.FromArgb(35, 60, 97);
            btnNotifications.FlatStyle = FlatStyle.Flat;
            btnNotifications.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnNotifications.ForeColor = Color.White;
            btnNotifications.Location = new Point(0, 106);
            btnNotifications.Margin = new Padding(0, 0, 0, 4);
            btnNotifications.Name = "btnNotifications";
            btnNotifications.Padding = new Padding(12, 0, 0, 0);
            btnNotifications.Size = new Size(216, 46);
            btnNotifications.TabIndex = 2;
            btnNotifications.Text = "Thông báo";
            btnNotifications.TextAlign = ContentAlignment.MiddleLeft;
            btnNotifications.UseVisualStyleBackColor = false;
            btnNotifications.Click += btnNotifications_Click;
            //
            // btnProfile
            //
            btnProfile.BackColor = Color.FromArgb(20, 40, 72);
            btnProfile.Cursor = Cursors.Hand;
            btnProfile.FlatAppearance.BorderSize = 0;
            btnProfile.FlatAppearance.MouseOverBackColor = Color.FromArgb(35, 60, 97);
            btnProfile.FlatStyle = FlatStyle.Flat;
            btnProfile.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnProfile.ForeColor = Color.White;
            btnProfile.Location = new Point(0, 156);
            btnProfile.Margin = new Padding(0, 0, 0, 4);
            btnProfile.Name = "btnProfile";
            btnProfile.Padding = new Padding(12, 0, 0, 0);
            btnProfile.Size = new Size(216, 46);
            btnProfile.TabIndex = 3;
            btnProfile.Text = "Thông tin cá nhân";
            btnProfile.TextAlign = ContentAlignment.MiddleLeft;
            btnProfile.UseVisualStyleBackColor = false;
            btnProfile.Click += btnProfile_Click;
            //
            // lblBrand
            //
            lblBrand.Dock = DockStyle.Top;
            lblBrand.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblBrand.ForeColor = Color.White;
            lblBrand.Location = new Point(12, 0);
            lblBrand.Name = "lblBrand";
            lblBrand.Padding = new Padding(8, 0, 0, 0);
            lblBrand.Size = new Size(232, 94);
            lblBrand.TabIndex = 1;
            lblBrand.Text = "HỆ THỐNG QUẢN LÝ SỰ KIỆN\r\nBCH LCĐ CNS · ĐH ĐIỆN LỰC";
            lblBrand.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblFooter
            //
            lblFooter.Dock = DockStyle.Bottom;
            lblFooter.ForeColor = Color.White;
            lblFooter.Location = new Point(12, 654);
            lblFooter.Name = "lblFooter";
            lblFooter.Size = new Size(232, 42);
            lblFooter.TabIndex = 2;
            lblFooter.Text = "Trường Đại học Điện lực";
            lblFooter.TextAlign = ContentAlignment.MiddleLeft;
            //
            // btnLogout
            //
            btnLogout.BackColor = Color.FromArgb(26, 60, 99);
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.Dock = DockStyle.Bottom;
            btnLogout.FlatAppearance.BorderColor = Color.FromArgb(219, 228, 239);
            btnLogout.FlatAppearance.MouseOverBackColor = Color.FromArgb(39, 76, 115);
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(12, 696);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(232, 42);
            btnLogout.TabIndex = 3;
            btnLogout.Text = "Đăng xuất";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            //
            // pnlHeader
            //
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(lblPageTitle);
            pnlHeader.Controls.Add(pnlSearch);
            pnlHeader.Controls.Add(pnlAccount);
            pnlHeader.Controls.Add(btnHamburger);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(256, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(12, 10, 16, 10);
            pnlHeader.Size = new Size(944, 68);
            pnlHeader.TabIndex = 1;
            //
            // lblPageTitle
            //
            lblPageTitle.AutoEllipsis = true;
            lblPageTitle.Dock = DockStyle.Fill;
            lblPageTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblPageTitle.Location = new Point(56, 10);
            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.Padding = new Padding(12, 0, 8, 0);
            lblPageTitle.Size = new Size(480, 48);
            lblPageTitle.TabIndex = 3;
            lblPageTitle.Text = "Tra cứu sự kiện";
            lblPageTitle.TextAlign = ContentAlignment.MiddleLeft;
            //
            // pnlSearch
            //
            pnlSearch.Controls.Add(pnlSearchBox);
            pnlSearch.Controls.Add(btnQuickSearch);
            pnlSearch.Dock = DockStyle.Right;
            pnlSearch.Location = new Point(536, 10);
            pnlSearch.Name = "pnlSearch";
            pnlSearch.Padding = new Padding(0, 6, 12, 6);
            pnlSearch.Size = new Size(260, 48);
            pnlSearch.TabIndex = 2;
            //
            // pnlSearchBox
            //
            pnlSearchBox.BackColor = Color.FromArgb(242, 246, 250);
            pnlSearchBox.Controls.Add(txtQuickSearch);
            pnlSearchBox.Dock = DockStyle.Fill;
            pnlSearchBox.Location = new Point(0, 6);
            pnlSearchBox.Name = "pnlSearchBox";
            pnlSearchBox.Padding = new Padding(12, 8, 8, 0);
            pnlSearchBox.Size = new Size(194, 36);
            pnlSearchBox.TabIndex = 0;
            //
            // txtQuickSearch
            //
            txtQuickSearch.AccessibleName = "Tìm sự kiện";
            txtQuickSearch.BackColor = Color.FromArgb(242, 246, 250);
            txtQuickSearch.BorderStyle = BorderStyle.None;
            txtQuickSearch.Dock = DockStyle.Top;
            txtQuickSearch.ForeColor = Color.FromArgb(28, 46, 70);
            txtQuickSearch.Location = new Point(12, 8);
            txtQuickSearch.Name = "txtQuickSearch";
            txtQuickSearch.PlaceholderText = "Tìm sự kiện";
            txtQuickSearch.Size = new Size(174, 18);
            txtQuickSearch.TabIndex = 0;
            //
            // btnQuickSearch
            //
            btnQuickSearch.AccessibleName = "Tìm kiếm";
            btnQuickSearch.BackColor = Color.FromArgb(37, 99, 235);
            btnQuickSearch.Cursor = Cursors.Hand;
            btnQuickSearch.Dock = DockStyle.Right;
            btnQuickSearch.FlatAppearance.BorderSize = 0;
            btnQuickSearch.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            btnQuickSearch.FlatStyle = FlatStyle.Flat;
            btnQuickSearch.ForeColor = Color.White;
            btnQuickSearch.Location = new Point(194, 6);
            btnQuickSearch.Name = "btnQuickSearch";
            btnQuickSearch.Size = new Size(54, 36);
            btnQuickSearch.TabIndex = 1;
            btnQuickSearch.Text = "Tìm";
            btnQuickSearch.UseVisualStyleBackColor = false;
            btnQuickSearch.Click += btnQuickSearch_Click;
            //
            // pnlAccount
            //
            pnlAccount.Controls.Add(lblWelcome);
            pnlAccount.Dock = DockStyle.Right;
            pnlAccount.Location = new Point(796, 10);
            pnlAccount.Name = "pnlAccount";
            pnlAccount.Padding = new Padding(0, 8, 0, 8);
            pnlAccount.Size = new Size(132, 48);
            pnlAccount.TabIndex = 1;
            //
            // lblWelcome
            //
            lblWelcome.AutoEllipsis = true;
            lblWelcome.BackColor = Color.FromArgb(232, 240, 255);
            lblWelcome.Dock = DockStyle.Fill;
            lblWelcome.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblWelcome.ForeColor = Color.FromArgb(30, 64, 175);
            lblWelcome.Location = new Point(0, 8);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Padding = new Padding(8, 0, 8, 0);
            lblWelcome.Size = new Size(132, 32);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Sinh viên";
            lblWelcome.TextAlign = ContentAlignment.MiddleCenter;
            //
            // btnHamburger
            //
            btnHamburger.AccessibleName = "Ẩn hoặc hiện menu";
            btnHamburger.BackColor = Color.FromArgb(242, 246, 250);
            btnHamburger.Cursor = Cursors.Hand;
            btnHamburger.Dock = DockStyle.Left;
            btnHamburger.FlatAppearance.BorderColor = Color.FromArgb(219, 228, 239);
            btnHamburger.FlatAppearance.MouseOverBackColor = Color.FromArgb(225, 237, 252);
            btnHamburger.FlatStyle = FlatStyle.Flat;
            btnHamburger.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnHamburger.ForeColor = Color.FromArgb(28, 46, 70);
            btnHamburger.Location = new Point(12, 10);
            btnHamburger.Name = "btnHamburger";
            btnHamburger.Size = new Size(44, 48);
            btnHamburger.TabIndex = 0;
            btnHamburger.Text = "☰";
            btnHamburger.UseVisualStyleBackColor = false;
            btnHamburger.Click += btnHamburger_Click;
            //
            // pnlContent
            //
            pnlContent.BackColor = Color.FromArgb(242, 246, 250);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(256, 68);
            pnlContent.Name = "pnlContent";
            pnlContent.Padding = new Padding(16);
            pnlContent.Size = new Size(944, 682);
            pnlContent.TabIndex = 2;
            //
            // SinhVienDashboard
            //
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(242, 246, 250);
            ClientSize = new Size(1200, 750);
            Controls.Add(pnlContent);
            Controls.Add(pnlHeader);
            Controls.Add(pnlSidebar);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(28, 46, 70);
            MinimumSize = new Size(1000, 650);
            Name = "SinhVienDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sinh viên - Hệ thống quản lý sự kiện";
            WindowState = FormWindowState.Maximized;
            pnlSidebar.ResumeLayout(false);
            pnlMenu.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            pnlSearch.ResumeLayout(false);
            pnlSearchBox.ResumeLayout(false);
            pnlSearchBox.PerformLayout();
            pnlAccount.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSidebar;
        private FlowLayoutPanel pnlMenu;
        private Button btnHome;
        private Button btnEvents;
        private Button btnMyRegistrations;
        private Button btnNotifications;
        private Button btnProfile;
        private Label lblBrand;
        private Label lblFooter;
        private Button btnLogout;
        private Panel pnlHeader;
        private Label lblPageTitle;
        private Panel pnlSearch;
        private Panel pnlSearchBox;
        private TextBox txtQuickSearch;
        private Button btnQuickSearch;
        private Panel pnlAccount;
        private Label lblWelcome;
        private Button btnHamburger;
        private Panel pnlContent;
    }
}
