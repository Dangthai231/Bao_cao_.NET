namespace EventManager.UI.Forms.Auth
{
    partial class LoginForm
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
            pnlBrand = new Panel();
            lblSystem = new Label();
            pnlDivider = new Panel();
            lblSchool = new Label();
            lblBrand = new Label();
            picLogo = new PictureBox();
            pnlCard = new Panel();
            lblFooter = new Label();
            chkShowPassword = new CheckBox();
            btnLogin = new Button();
            txtPassword = new TextBox();
            lblPassword = new Label();
            txtUsername = new TextBox();
            lblUsername = new Label();
            lblSubtitle = new Label();
            lblTitle = new Label();
            pnlBrand.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            pnlCard.SuspendLayout();
            SuspendLayout();
            //
            // pnlBrand (nền gradient xanh được vẽ trong LoginForm.cs)
            //
            pnlBrand.BackColor = Color.FromArgb(21, 58, 135);
            pnlBrand.Controls.Add(lblSystem);
            pnlBrand.Controls.Add(pnlDivider);
            pnlBrand.Controls.Add(lblSchool);
            pnlBrand.Controls.Add(lblBrand);
            pnlBrand.Controls.Add(picLogo);
            pnlBrand.Dock = DockStyle.Left;
            pnlBrand.Location = new Point(0, 0);
            pnlBrand.Name = "pnlBrand";
            pnlBrand.Size = new Size(320, 500);
            pnlBrand.TabIndex = 1;
            //
            // picLogo
            //
            picLogo.BackColor = Color.Transparent;
            picLogo.Location = new Point(97, 105);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(126, 126);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 0;
            picLogo.TabStop = false;
            //
            // lblBrand
            //
            lblBrand.BackColor = Color.Transparent;
            lblBrand.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
            lblBrand.ForeColor = Color.White;
            lblBrand.Location = new Point(0, 252);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new Size(320, 30);
            lblBrand.TabIndex = 1;
            lblBrand.Text = "BCH LIÊN CHI ĐOÀN CNS";
            lblBrand.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblSchool
            //
            lblSchool.BackColor = Color.Transparent;
            lblSchool.Font = new Font("Segoe UI", 9.5F);
            lblSchool.ForeColor = Color.FromArgb(191, 219, 254);
            lblSchool.Location = new Point(0, 282);
            lblSchool.Name = "lblSchool";
            lblSchool.Size = new Size(320, 22);
            lblSchool.TabIndex = 2;
            lblSchool.Text = "Trường Đại học Điện lực";
            lblSchool.TextAlign = ContentAlignment.MiddleCenter;
            //
            // pnlDivider
            //
            pnlDivider.BackColor = Color.White;
            pnlDivider.Location = new Point(125, 326);
            pnlDivider.Name = "pnlDivider";
            pnlDivider.Size = new Size(70, 2);
            pnlDivider.TabIndex = 3;
            //
            // lblSystem
            //
            lblSystem.BackColor = Color.Transparent;
            lblSystem.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblSystem.ForeColor = Color.White;
            lblSystem.Location = new Point(0, 346);
            lblSystem.Name = "lblSystem";
            lblSystem.Size = new Size(320, 26);
            lblSystem.TabIndex = 4;
            lblSystem.Text = "HỆ THỐNG QUẢN LÝ SỰ KIỆN";
            lblSystem.TextAlign = ContentAlignment.MiddleCenter;
            //
            // pnlCard
            //
            pnlCard.BackColor = Color.White;
            pnlCard.Controls.Add(lblFooter);
            pnlCard.Controls.Add(chkShowPassword);
            pnlCard.Controls.Add(btnLogin);
            pnlCard.Controls.Add(txtPassword);
            pnlCard.Controls.Add(lblPassword);
            pnlCard.Controls.Add(txtUsername);
            pnlCard.Controls.Add(lblUsername);
            pnlCard.Controls.Add(lblSubtitle);
            pnlCard.Controls.Add(lblTitle);
            pnlCard.Dock = DockStyle.Fill;
            pnlCard.Location = new Point(320, 0);
            pnlCard.Name = "pnlCard";
            pnlCard.Size = new Size(480, 500);
            pnlCard.TabIndex = 0;
            //
            // lblTitle
            //
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(15, 32, 59);
            lblTitle.Location = new Point(0, 62);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(480, 40);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "ĐĂNG NHẬP";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblSubtitle
            //
            lblSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new Point(0, 104);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(480, 22);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Vui lòng đăng nhập để tiếp tục";
            lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblUsername
            //
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblUsername.ForeColor = Color.FromArgb(28, 46, 70);
            lblUsername.Location = new Point(45, 160);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(63, 15);
            lblUsername.TabIndex = 2;
            lblUsername.Text = "Tài khoản:";
            //
            // txtUsername
            //
            txtUsername.Font = new Font("Segoe UI", 11.5F);
            txtUsername.Location = new Point(45, 182);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(390, 28);
            txtUsername.TabIndex = 3;
            //
            // lblPassword
            //
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPassword.ForeColor = Color.FromArgb(28, 46, 70);
            lblPassword.Location = new Point(45, 230);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(62, 15);
            lblPassword.TabIndex = 4;
            lblPassword.Text = "Mật khẩu:";
            //
            // txtPassword
            //
            txtPassword.Font = new Font("Segoe UI", 11.5F);
            txtPassword.Location = new Point(45, 252);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '●';
            txtPassword.Size = new Size(390, 28);
            txtPassword.TabIndex = 5;
            //
            // chkShowPassword
            //
            chkShowPassword.AutoSize = true;
            chkShowPassword.Cursor = Cursors.Hand;
            chkShowPassword.Font = new Font("Segoe UI", 9F);
            chkShowPassword.ForeColor = Color.FromArgb(75, 94, 119);
            chkShowPassword.Location = new Point(45, 294);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new Size(121, 19);
            chkShowPassword.TabIndex = 6;
            chkShowPassword.Text = "Hiển thị mật khẩu";
            chkShowPassword.UseVisualStyleBackColor = true;
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
            //
            // btnLogin
            //
            btnLogin.BackColor = Color.FromArgb(37, 99, 235);
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(45, 336);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(390, 46);
            btnLogin.TabIndex = 7;
            btnLogin.Text = "ĐĂNG NHẬP";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click_1;
            //
            // lblFooter
            //
            lblFooter.Font = new Font("Segoe UI", 8F);
            lblFooter.ForeColor = Color.FromArgb(148, 163, 184);
            lblFooter.Location = new Point(0, 455);
            lblFooter.Name = "lblFooter";
            lblFooter.Size = new Size(480, 20);
            lblFooter.TabIndex = 8;
            lblFooter.Text = "Hệ thống Quản lý Sự kiện • Phiên bản 1.0";
            lblFooter.TextAlign = ContentAlignment.MiddleCenter;
            //
            // LoginForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(800, 500);
            Controls.Add(pnlCard);
            Controls.Add(pnlBrand);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = true;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng nhập hệ thống";
            pnlBrand.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            pnlCard.ResumeLayout(false);
            pnlCard.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlBrand;
        private PictureBox picLogo;
        private Label lblBrand;
        private Label lblSchool;
        private Panel pnlDivider;
        private Label lblSystem;
        private Panel pnlCard;
        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblPassword;
        private TextBox txtPassword;
        private CheckBox chkShowPassword;
        private Button btnLogin;
        private Label lblFooter;
    }
}
