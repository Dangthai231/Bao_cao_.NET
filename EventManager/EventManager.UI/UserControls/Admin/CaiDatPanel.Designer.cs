using System.Drawing;
using System.Windows.Forms;

namespace EventManager.UI.UserControls.Admin
{
#nullable enable
    partial class CaiDatPanel
    {
        private void InitializeComponent()
        {
            SuspendLayout();
            BackColor = Color.FromArgb(243, 246, 249);
            ForeColor = Color.FromArgb(12, 42, 77);
            Font = new Font("Segoe UI", 11F);
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScroll = true;
            Name = "CaiDatPanel";
            Size = new Size(1177, 611);

            var content = new Panel
            {
                Dock = DockStyle.Top,
                Size = new Size(1177, 611),
                Padding = new Padding(26, 137, 11, 15)
            };
            Controls.Add(content);
            var cards = new TableLayoutPanel
            {
                ColumnCount = 3,
                RowCount = 1,
                Dock = DockStyle.Fill,
                Margin = Padding.Empty
            };
            cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 51.11F));
            cards.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 15));
            cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48.89F));
            cards.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            var passwordCard = CreateCard(575);
            var systemCard = CreateCard(550);
            cards.Controls.Add(passwordCard, 0, 0);
            cards.Controls.Add(systemCard, 2, 0);
            content.Controls.Add(cards);

            AddLabel(content, "Cài đặt", 26, 44, new Font("Segoe UI", 22F, FontStyle.Bold));
            AddLabel(content, "Bảo mật tài khoản và thông tin hệ thống", 26, 97)
                .ForeColor = Color.FromArgb(75, 116, 160);

            var headingFont = new Font("Segoe UI", 17F, FontStyle.Bold);
            AddLabel(passwordCard, "Đổi mật khẩu", 25, 27, headingFont);
            AddLabel(passwordCard, "Mật khẩu có ít nhất 6 ký tự", 25, 70);
            txtMatKhauCu = AddPasswordField(passwordCard, "Mật khẩu hiện tại", 102, 137, 0);
            txtMatKhauMoi = AddPasswordField(passwordCard, "Mật khẩu mới", 190, 224, 1);
            txtNhapLai = AddPasswordField(passwordCard, "Nhập lại mật khẩu mới", 278, 312, 2);

            btnDoiMatKhau = new Button
            {
                Text = "Cập nhật mật khẩu",
                Location = new Point(passwordCard.ClientSize.Width - 197, 397),
                Size = new Size(172, 37),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(21, 96, 185),
                ForeColor = Color.White,
                UseVisualStyleBackColor = false,
                Cursor = Cursors.Hand,
                TabIndex = 3
            };
            btnDoiMatKhau.FlatAppearance.BorderSize = 0;
            passwordCard.Controls.Add(btnDoiMatKhau);

            AddLabel(systemCard, "Thông tin hệ thống", 25, 39, headingFont);
            AddLabel(systemCard, "Tài khoản đăng nhập", 25, 107);
            lblTaiKhoan = AddLabel(systemCard, "", 25, 167, new Font("Segoe UI", 11F, FontStyle.Bold));
            AddLabel(systemCard, "Vai trò: Quản trị viên", 25, 226);
            AddLabel(systemCard, "Máy chủ API", 25, 285);
            lblMayChu = AddLabel(systemCard, "", 25, 344);
            AddLabel(systemCard, "BCH Liên chi đoàn CNS – ĐH Điện lực", 25, 402);

            ResumeLayout(true);
        }

        private static Panel CreateCard(int width) => new Panel
        {
            Size = new Size(width, 459),
            Dock = DockStyle.Fill,
            Margin = Padding.Empty,
            BackColor = Color.White
        };

        private static Label AddLabel(Control parent, string text, int x, int y, Font? font = null)
        {
            var label = new Label
            {
                Text = text,
                AutoSize = true,
                Location = new Point(x, y),
                Margin = Padding.Empty
            };
            if (font != null)
                label.Font = font;

            parent.Controls.Add(label);
            label.BringToFront();
            return label;
        }

        private static TextBox AddPasswordField(Panel card, string caption, int labelTop, int fieldTop, int tabIndex)
        {
            AddLabel(card, caption, 25, labelTop);
            var border = new Panel
            {
                BackColor = Color.White,
                Location = new Point(25, fieldTop),
                Size = new Size(card.ClientSize.Width - 50, 40),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                TabIndex = tabIndex
            };
            border.Paint += (_, e) => ControlPaint.DrawBorder(
                e.Graphics, border.ClientRectangle, Color.FromArgb(168, 173, 182), ButtonBorderStyle.Solid);

            var input = new TextBox
            {
                AccessibleName = caption,
                BorderStyle = BorderStyle.None,
                Font = card.Font,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                UseSystemPasswordChar = true
            };
            input.SetBounds(9, (border.Height - input.PreferredHeight) / 2, border.Width - 18, input.PreferredHeight);
            border.Click += (_, _) => input.Focus();
            border.Controls.Add(input);
            card.Controls.Add(border);
            return input;
        }

        private Label lblTaiKhoan = null!;
        private Label lblMayChu = null!;
        private TextBox txtMatKhauCu = null!;
        private TextBox txtMatKhauMoi = null!;
        private TextBox txtNhapLai = null!;
        private Button btnDoiMatKhau = null!;
    }
}
