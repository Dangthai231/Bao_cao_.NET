namespace EventManager.UI.UserControls.SinhVien
{
    partial class ucThongTinCaNhan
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

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblSubtitle = new Label();
            tlpCards = new TableLayoutPanel();
            lblCardAccount = new SinhVienMetricLabel();
            lblCardCode = new SinhVienMetricLabel();
            lblCardClass = new SinhVienMetricLabel();
            lblCardRole = new SinhVienMetricLabel();
            tlpBody = new TableLayoutPanel();
            grpInfo = new Panel();
            tlpInfo = new TableLayoutPanel();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblStudentCode = new Label();
            txtStudentCode = new TextBox();
            lblFullName = new Label();
            txtFullName = new TextBox();
            lblClassName = new Label();
            txtClassName = new TextBox();
            lblDateOfBirth = new Label();
            dtpDateOfBirth = new DateTimePicker();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblPhone = new Label();
            txtPhone = new TextBox();
            pnlInfoHeader = new Panel();
            pnlInfoHeaderGap1 = new Panel();
            pnlInfoHeaderGap2 = new Panel();
            lblInfoTitle = new Label();
            btnEdit = new Button();
            btnSave = new Button();
            btnCancelEdit = new Button();
            grpPassword = new Panel();
            lblPasswordHint = new Label();
            tlpPassword = new TableLayoutPanel();
            lblCurrentPassword = new Label();
            txtCurrentPassword = new TextBox();
            lblNewPassword = new Label();
            txtNewPassword = new TextBox();
            lblConfirmPassword = new Label();
            txtConfirmPassword = new TextBox();
            lblPasswordTitle = new Label();
            tlpCards.SuspendLayout();
            tlpBody.SuspendLayout();
            grpInfo.SuspendLayout();
            tlpInfo.SuspendLayout();
            pnlInfoHeader.SuspendLayout();
            grpPassword.SuspendLayout();
            tlpPassword.SuspendLayout();
            SuspendLayout();
            //
            // lblTitle
            //
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Font = new Font("Segoe UI", 23F, FontStyle.Bold);
            lblTitle.Location = new Point(24, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(1002, 44);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Thông tin cá nhân";
            //
            // lblSubtitle
            //
            lblSubtitle.Dock = DockStyle.Top;
            lblSubtitle.ForeColor = Color.FromArgb(75, 94, 119);
            lblSubtitle.Location = new Point(24, 64);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(1002, 26);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Xem và cập nhật thông tin cá nhân, đổi mật khẩu đăng nhập";
            //
            // tlpCards
            //
            tlpCards.ColumnCount = 4;
            tlpCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpCards.Controls.Add(lblCardAccount, 0, 0);
            tlpCards.Controls.Add(lblCardCode, 1, 0);
            tlpCards.Controls.Add(lblCardClass, 2, 0);
            tlpCards.Controls.Add(lblCardRole, 3, 0);
            tlpCards.Dock = DockStyle.Top;
            tlpCards.Location = new Point(24, 90);
            tlpCards.Name = "tlpCards";
            tlpCards.RowCount = 1;
            tlpCards.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpCards.Size = new Size(1002, 96);
            tlpCards.TabIndex = 2;
            //
            // lblCardAccount
            //
            lblCardAccount.BackColor = Color.White;
            lblCardAccount.Dock = DockStyle.Fill;
            lblCardAccount.ForeColor = Color.FromArgb(22, 99, 192);
            lblCardAccount.Glyph = "";
            lblCardAccount.Margin = new Padding(0, 4, 10, 10);
            lblCardAccount.Name = "lblCardAccount";
            lblCardAccount.TabIndex = 0;
            lblCardAccount.Text = "Tài khoản\n---";
            //
            // lblCardCode
            //
            lblCardCode.BackColor = Color.White;
            lblCardCode.Dock = DockStyle.Fill;
            lblCardCode.ForeColor = Color.FromArgb(116, 76, 173);
            lblCardCode.Glyph = "";
            lblCardCode.Margin = new Padding(0, 4, 10, 10);
            lblCardCode.Name = "lblCardCode";
            lblCardCode.TabIndex = 1;
            lblCardCode.Text = "Mã sinh viên\n---";
            //
            // lblCardClass
            //
            lblCardClass.BackColor = Color.White;
            lblCardClass.Dock = DockStyle.Fill;
            lblCardClass.ForeColor = Color.FromArgb(10, 130, 89);
            lblCardClass.Glyph = "";
            lblCardClass.Margin = new Padding(0, 4, 10, 10);
            lblCardClass.Name = "lblCardClass";
            lblCardClass.TabIndex = 2;
            lblCardClass.Text = "Lớp\n---";
            //
            // lblCardRole
            //
            lblCardRole.BackColor = Color.White;
            lblCardRole.Dock = DockStyle.Fill;
            lblCardRole.ForeColor = Color.FromArgb(156, 93, 0);
            lblCardRole.Glyph = "";
            lblCardRole.Margin = new Padding(0, 4, 0, 10);
            lblCardRole.Name = "lblCardRole";
            lblCardRole.TabIndex = 3;
            lblCardRole.Text = "Vai trò\nSinh viên";
            //
            // tlpBody
            //
            tlpBody.ColumnCount = 2;
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
            tlpBody.Controls.Add(grpInfo, 0, 0);
            tlpBody.Controls.Add(grpPassword, 1, 0);
            tlpBody.Dock = DockStyle.Fill;
            tlpBody.Location = new Point(24, 186);
            tlpBody.Name = "tlpBody";
            tlpBody.RowCount = 1;
            tlpBody.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpBody.Size = new Size(1002, 452);
            tlpBody.TabIndex = 3;
            //
            // grpInfo
            //
            grpInfo.BackColor = Color.White;
            grpInfo.Controls.Add(tlpInfo);
            grpInfo.Controls.Add(pnlInfoHeader);
            grpInfo.Dock = DockStyle.Fill;
            grpInfo.AutoScroll = true;
            grpInfo.Margin = new Padding(0, 0, 10, 0);
            grpInfo.Name = "grpInfo";
            grpInfo.Padding = new Padding(14);
            grpInfo.TabIndex = 0;
            //
            // tlpInfo
            //
            tlpInfo.BackColor = Color.White;
            tlpInfo.ColumnCount = 2;
            tlpInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpInfo.Controls.Add(lblUsername, 0, 0);
            tlpInfo.Controls.Add(txtUsername, 0, 1);
            tlpInfo.Controls.Add(lblStudentCode, 1, 0);
            tlpInfo.Controls.Add(txtStudentCode, 1, 1);
            tlpInfo.Controls.Add(lblFullName, 0, 2);
            tlpInfo.Controls.Add(txtFullName, 0, 3);
            tlpInfo.Controls.Add(lblClassName, 1, 2);
            tlpInfo.Controls.Add(txtClassName, 1, 3);
            tlpInfo.Controls.Add(lblDateOfBirth, 0, 4);
            tlpInfo.Controls.Add(dtpDateOfBirth, 0, 5);
            tlpInfo.Controls.Add(lblEmail, 1, 4);
            tlpInfo.Controls.Add(txtEmail, 1, 5);
            tlpInfo.Controls.Add(lblPhone, 0, 6);
            tlpInfo.Controls.Add(txtPhone, 0, 7);
            tlpInfo.Dock = DockStyle.Top;
            tlpInfo.AutoSize = true;
            tlpInfo.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpInfo.Name = "tlpInfo";
            tlpInfo.Padding = new Padding(0, 4, 0, 0);
            tlpInfo.RowCount = 9;
            tlpInfo.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tlpInfo.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tlpInfo.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tlpInfo.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tlpInfo.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tlpInfo.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tlpInfo.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tlpInfo.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tlpInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpInfo.TabIndex = 1;
            //
            // lblUsername
            //
            lblUsername.Dock = DockStyle.Fill;
            lblUsername.ForeColor = Color.FromArgb(65, 88, 116);
            lblUsername.Name = "lblUsername";
            lblUsername.TabIndex = 0;
            lblUsername.Text = "Tài khoản";
            lblUsername.TextAlign = ContentAlignment.BottomLeft;
            //
            // txtUsername
            //
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.Dock = DockStyle.Top;
            txtUsername.Margin = new Padding(0, 4, 16, 0);
            txtUsername.Name = "txtUsername";
            txtUsername.ReadOnly = true;
            txtUsername.TabIndex = 1;
            //
            // lblStudentCode
            //
            lblStudentCode.Dock = DockStyle.Fill;
            lblStudentCode.ForeColor = Color.FromArgb(65, 88, 116);
            lblStudentCode.Name = "lblStudentCode";
            lblStudentCode.TabIndex = 2;
            lblStudentCode.Text = "Mã sinh viên";
            lblStudentCode.TextAlign = ContentAlignment.BottomLeft;
            //
            // txtStudentCode
            //
            txtStudentCode.BorderStyle = BorderStyle.FixedSingle;
            txtStudentCode.Dock = DockStyle.Top;
            txtStudentCode.Margin = new Padding(0, 4, 0, 0);
            txtStudentCode.Name = "txtStudentCode";
            txtStudentCode.ReadOnly = true;
            txtStudentCode.TabIndex = 3;
            //
            // lblFullName
            //
            lblFullName.Dock = DockStyle.Fill;
            lblFullName.ForeColor = Color.FromArgb(65, 88, 116);
            lblFullName.Name = "lblFullName";
            lblFullName.TabIndex = 4;
            lblFullName.Text = "Họ và tên (*)";
            lblFullName.TextAlign = ContentAlignment.BottomLeft;
            //
            // txtFullName
            //
            txtFullName.BorderStyle = BorderStyle.FixedSingle;
            txtFullName.Dock = DockStyle.Top;
            txtFullName.Margin = new Padding(0, 4, 16, 0);
            txtFullName.MaxLength = 100;
            txtFullName.Name = "txtFullName";
            txtFullName.TabIndex = 5;
            //
            // lblClassName
            //
            lblClassName.Dock = DockStyle.Fill;
            lblClassName.ForeColor = Color.FromArgb(65, 88, 116);
            lblClassName.Name = "lblClassName";
            lblClassName.TabIndex = 6;
            lblClassName.Text = "Lớp";
            lblClassName.TextAlign = ContentAlignment.BottomLeft;
            //
            // txtClassName
            //
            txtClassName.BorderStyle = BorderStyle.FixedSingle;
            txtClassName.Dock = DockStyle.Top;
            txtClassName.Margin = new Padding(0, 4, 0, 0);
            txtClassName.MaxLength = 50;
            txtClassName.Name = "txtClassName";
            txtClassName.TabIndex = 7;
            //
            // lblDateOfBirth
            //
            lblDateOfBirth.Dock = DockStyle.Fill;
            lblDateOfBirth.ForeColor = Color.FromArgb(65, 88, 116);
            lblDateOfBirth.Name = "lblDateOfBirth";
            lblDateOfBirth.TabIndex = 8;
            lblDateOfBirth.Text = "Ngày sinh";
            lblDateOfBirth.TextAlign = ContentAlignment.BottomLeft;
            //
            // dtpDateOfBirth
            //
            dtpDateOfBirth.CustomFormat = "dd/MM/yyyy";
            dtpDateOfBirth.Dock = DockStyle.Top;
            dtpDateOfBirth.Format = DateTimePickerFormat.Custom;
            dtpDateOfBirth.Margin = new Padding(0, 4, 16, 0);
            dtpDateOfBirth.Name = "dtpDateOfBirth";
            dtpDateOfBirth.ShowCheckBox = true;
            dtpDateOfBirth.TabIndex = 9;
            //
            // lblEmail
            //
            lblEmail.Dock = DockStyle.Fill;
            lblEmail.ForeColor = Color.FromArgb(65, 88, 116);
            lblEmail.Name = "lblEmail";
            lblEmail.TabIndex = 10;
            lblEmail.Text = "Email";
            lblEmail.TextAlign = ContentAlignment.BottomLeft;
            //
            // txtEmail
            //
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Dock = DockStyle.Top;
            txtEmail.Margin = new Padding(0, 4, 0, 0);
            txtEmail.MaxLength = 100;
            txtEmail.Name = "txtEmail";
            txtEmail.TabIndex = 11;
            //
            // lblPhone
            //
            lblPhone.Dock = DockStyle.Fill;
            lblPhone.ForeColor = Color.FromArgb(65, 88, 116);
            lblPhone.Name = "lblPhone";
            lblPhone.TabIndex = 12;
            lblPhone.Text = "Số điện thoại";
            lblPhone.TextAlign = ContentAlignment.BottomLeft;
            //
            // txtPhone
            //
            txtPhone.BorderStyle = BorderStyle.FixedSingle;
            txtPhone.Dock = DockStyle.Top;
            txtPhone.Margin = new Padding(0, 4, 16, 0);
            txtPhone.MaxLength = 11;
            txtPhone.Name = "txtPhone";
            txtPhone.TabIndex = 13;
            //
            // pnlInfoHeader
            //
            pnlInfoHeader.Controls.Add(lblInfoTitle);
            pnlInfoHeader.Controls.Add(btnCancelEdit);
            pnlInfoHeader.Controls.Add(pnlInfoHeaderGap1);
            pnlInfoHeader.Controls.Add(btnSave);
            pnlInfoHeader.Controls.Add(pnlInfoHeaderGap2);
            pnlInfoHeader.Controls.Add(btnEdit);
            pnlInfoHeader.Dock = DockStyle.Top;
            pnlInfoHeader.Name = "pnlInfoHeader";
            pnlInfoHeader.Padding = new Padding(0, 0, 0, 10);
            pnlInfoHeader.Size = new Size(600, 48);
            pnlInfoHeader.TabIndex = 0;
            //
            // pnlInfoHeaderGap1
            //
            pnlInfoHeaderGap1.Dock = DockStyle.Right;
            pnlInfoHeaderGap1.Name = "pnlInfoHeaderGap1";
            pnlInfoHeaderGap1.Size = new Size(10, 38);
            pnlInfoHeaderGap1.TabIndex = 9;
            //
            // pnlInfoHeaderGap2
            //
            pnlInfoHeaderGap2.Dock = DockStyle.Right;
            pnlInfoHeaderGap2.Name = "pnlInfoHeaderGap2";
            pnlInfoHeaderGap2.Size = new Size(10, 38);
            pnlInfoHeaderGap2.TabIndex = 9;
            //
            // lblInfoTitle
            //
            lblInfoTitle.Dock = DockStyle.Fill;
            lblInfoTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblInfoTitle.Name = "lblInfoTitle";
            lblInfoTitle.TabIndex = 0;
            lblInfoTitle.Text = "Hồ sơ sinh viên";
            lblInfoTitle.TextAlign = ContentAlignment.MiddleLeft;
            //
            // btnEdit
            //
            btnEdit.BackColor = Color.FromArgb(24, 98, 184);
            btnEdit.Cursor = Cursors.Hand;
            btnEdit.FlatAppearance.BorderSize = 0;
            btnEdit.FlatAppearance.MouseOverBackColor = Color.FromArgb(43, 75, 119);
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnEdit.ForeColor = Color.White;
            btnEdit.Dock = DockStyle.Right;
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(160, 36);
            btnEdit.TabIndex = 0;
            btnEdit.Text = "Cập nhật thông tin";
            btnEdit.UseVisualStyleBackColor = false;
            //
            // btnSave
            //
            btnSave.BackColor = Color.FromArgb(24, 98, 184);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatAppearance.MouseOverBackColor = Color.FromArgb(43, 75, 119);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Dock = DockStyle.Right;
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(140, 36);
            btnSave.TabIndex = 1;
            btnSave.Text = "Lưu thay đổi";
            btnSave.UseVisualStyleBackColor = false;
            //
            // btnCancelEdit
            //
            btnCancelEdit.BackColor = Color.White;
            btnCancelEdit.Cursor = Cursors.Hand;
            btnCancelEdit.FlatAppearance.BorderColor = Color.FromArgb(219, 228, 239);
            btnCancelEdit.FlatStyle = FlatStyle.Flat;
            btnCancelEdit.Dock = DockStyle.Right;
            btnCancelEdit.Name = "btnCancelEdit";
            btnCancelEdit.Size = new Size(90, 36);
            btnCancelEdit.TabIndex = 2;
            btnCancelEdit.Text = "Hủy";
            btnCancelEdit.UseVisualStyleBackColor = false;
            //
            // grpPassword
            //
            grpPassword.BackColor = Color.White;
            grpPassword.Controls.Add(lblPasswordHint);
            grpPassword.Controls.Add(tlpPassword);
            grpPassword.Controls.Add(lblPasswordTitle);
            grpPassword.Dock = DockStyle.Fill;
            grpPassword.Margin = new Padding(0);
            grpPassword.Name = "grpPassword";
            grpPassword.Padding = new Padding(14);
            grpPassword.TabIndex = 1;
            //
            // lblPasswordHint
            //
            lblPasswordHint.Dock = DockStyle.Top;
            lblPasswordHint.ForeColor = Color.FromArgb(75, 94, 119);
            lblPasswordHint.Name = "lblPasswordHint";
            lblPasswordHint.Padding = new Padding(0, 8, 0, 0);
            lblPasswordHint.Size = new Size(360, 52);
            lblPasswordHint.TabIndex = 2;
            lblPasswordHint.Text = "Không bắt buộc - để trống nếu không muốn đổi. Bấm \"Cập nhật thông tin\" để nhập.";
            //
            // tlpPassword
            //
            tlpPassword.ColumnCount = 1;
            tlpPassword.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpPassword.Controls.Add(lblCurrentPassword, 0, 0);
            tlpPassword.Controls.Add(txtCurrentPassword, 0, 1);
            tlpPassword.Controls.Add(lblNewPassword, 0, 2);
            tlpPassword.Controls.Add(txtNewPassword, 0, 3);
            tlpPassword.Controls.Add(lblConfirmPassword, 0, 4);
            tlpPassword.Controls.Add(txtConfirmPassword, 0, 5);
            tlpPassword.Dock = DockStyle.Top;
            tlpPassword.Name = "tlpPassword";
            tlpPassword.Padding = new Padding(0, 4, 0, 0);
            tlpPassword.RowCount = 6;
            tlpPassword.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tlpPassword.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tlpPassword.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tlpPassword.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tlpPassword.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tlpPassword.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tlpPassword.Size = new Size(360, 202);
            tlpPassword.TabIndex = 1;
            //
            // lblCurrentPassword
            //
            lblCurrentPassword.Dock = DockStyle.Fill;
            lblCurrentPassword.ForeColor = Color.FromArgb(65, 88, 116);
            lblCurrentPassword.Name = "lblCurrentPassword";
            lblCurrentPassword.TabIndex = 0;
            lblCurrentPassword.Text = "Mật khẩu hiện tại";
            lblCurrentPassword.TextAlign = ContentAlignment.BottomLeft;
            //
            // txtCurrentPassword
            //
            txtCurrentPassword.BorderStyle = BorderStyle.FixedSingle;
            txtCurrentPassword.Dock = DockStyle.Top;
            txtCurrentPassword.Margin = new Padding(0, 4, 0, 0);
            txtCurrentPassword.Name = "txtCurrentPassword";
            txtCurrentPassword.TabIndex = 1;
            txtCurrentPassword.UseSystemPasswordChar = true;
            //
            // lblNewPassword
            //
            lblNewPassword.Dock = DockStyle.Fill;
            lblNewPassword.ForeColor = Color.FromArgb(65, 88, 116);
            lblNewPassword.Name = "lblNewPassword";
            lblNewPassword.TabIndex = 2;
            lblNewPassword.Text = "Mật khẩu mới";
            lblNewPassword.TextAlign = ContentAlignment.BottomLeft;
            //
            // txtNewPassword
            //
            txtNewPassword.BorderStyle = BorderStyle.FixedSingle;
            txtNewPassword.Dock = DockStyle.Top;
            txtNewPassword.Margin = new Padding(0, 4, 0, 0);
            txtNewPassword.Name = "txtNewPassword";
            txtNewPassword.TabIndex = 3;
            txtNewPassword.UseSystemPasswordChar = true;
            //
            // lblConfirmPassword
            //
            lblConfirmPassword.Dock = DockStyle.Fill;
            lblConfirmPassword.ForeColor = Color.FromArgb(65, 88, 116);
            lblConfirmPassword.Name = "lblConfirmPassword";
            lblConfirmPassword.TabIndex = 4;
            lblConfirmPassword.Text = "Nhập lại mật khẩu mới";
            lblConfirmPassword.TextAlign = ContentAlignment.BottomLeft;
            //
            // txtConfirmPassword
            //
            txtConfirmPassword.BorderStyle = BorderStyle.FixedSingle;
            txtConfirmPassword.Dock = DockStyle.Top;
            txtConfirmPassword.Margin = new Padding(0, 4, 0, 0);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.TabIndex = 5;
            txtConfirmPassword.UseSystemPasswordChar = true;
            //
            // lblPasswordTitle
            //
            lblPasswordTitle.Dock = DockStyle.Top;
            lblPasswordTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblPasswordTitle.Name = "lblPasswordTitle";
            lblPasswordTitle.Size = new Size(360, 38);
            lblPasswordTitle.TabIndex = 0;
            lblPasswordTitle.Text = "Đổi mật khẩu";
            lblPasswordTitle.TextAlign = ContentAlignment.MiddleLeft;
            //
            // ucThongTinCaNhan
            //
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(242, 246, 250);
            Controls.Add(tlpBody);
            Controls.Add(tlpCards);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(28, 46, 70);
            Name = "ucThongTinCaNhan";
            Padding = new Padding(24, 20, 24, 12);
            Size = new Size(1050, 650);
            tlpCards.ResumeLayout(false);
            tlpBody.ResumeLayout(false);
            grpInfo.ResumeLayout(false);
            tlpInfo.ResumeLayout(false);
            tlpInfo.PerformLayout();
            pnlInfoHeader.ResumeLayout(false);
            pnlInfoHeader.PerformLayout();
            grpPassword.ResumeLayout(false);
            tlpPassword.ResumeLayout(false);
            tlpPassword.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitle;
        private Label lblSubtitle;
        private TableLayoutPanel tlpCards;
        private SinhVienMetricLabel lblCardAccount;
        private SinhVienMetricLabel lblCardCode;
        private SinhVienMetricLabel lblCardClass;
        private SinhVienMetricLabel lblCardRole;
        private TableLayoutPanel tlpBody;
        private Panel grpInfo;
        private TableLayoutPanel tlpInfo;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblStudentCode;
        private TextBox txtStudentCode;
        private Label lblFullName;
        private TextBox txtFullName;
        private Label lblClassName;
        private TextBox txtClassName;
        private Label lblDateOfBirth;
        private DateTimePicker dtpDateOfBirth;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblPhone;
        private TextBox txtPhone;
        private Panel pnlInfoHeader;
        private Label lblInfoTitle;
        private Panel pnlInfoHeaderGap1;
        private Panel pnlInfoHeaderGap2;
        private Button btnEdit;
        private Button btnSave;
        private Button btnCancelEdit;
        private Panel grpPassword;
        private Label lblPasswordHint;
        private TableLayoutPanel tlpPassword;
        private Label lblCurrentPassword;
        private TextBox txtCurrentPassword;
        private Label lblNewPassword;
        private TextBox txtNewPassword;
        private Label lblConfirmPassword;
        private TextBox txtConfirmPassword;
        private Label lblPasswordTitle;
    }
}
