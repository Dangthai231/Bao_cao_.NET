using EventManager.UI.Services;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace EventManager.UI.UserControls.CanBo
{
    /// <summary>
    /// Cán bộ tự đổi mật khẩu: nhập mật khẩu hiện tại, mật khẩu mới và xác nhận.
    /// Quy tắc (≥ 6 ký tự, khác mật khẩu cũ) kiểm tra ở API. Giao diện dựng bằng code.
    /// </summary>
    public class ucDoiMatKhau : UserControl
    {
        private readonly ApiService _apiService = ApiService.Instance;
        private readonly TextBox txtCurrent = NewPasswordBox();
        private readonly TextBox txtNew = NewPasswordBox();
        private readonly TextBox txtConfirm = NewPasswordBox();
        private readonly CheckBox chkShow = new() { Text = "Hiện mật khẩu", AutoSize = true, ForeColor = Color.FromArgb(75, 94, 119), Margin = new Padding(0, 4, 0, 12) };
        private readonly Button btnSave = new();

        public ucDoiMatKhau()
        {
            BackColor = Color.FromArgb(242, 246, 250);
            Font = new Font("Segoe UI", 10F);
            Padding = new Padding(24, 20, 24, 20);
            BuildLayout();
            chkShow.CheckedChanged += (_, _) =>
            {
                foreach (var box in new[] { txtCurrent, txtNew, txtConfirm })
                    box.UseSystemPasswordChar = !chkShow.Checked;
            };
            btnSave.Click += async (_, _) => await SaveAsync();
        }

        private static TextBox NewPasswordBox()
            => new() { UseSystemPasswordChar = true, Width = 360, Margin = new Padding(0, 2, 0, 10) };

        private void BuildLayout()
        {
            var title = new Label { Text = "Đổi mật khẩu", Font = new Font("Segoe UI", 23F, FontStyle.Bold), ForeColor = Color.FromArgb(28, 46, 70), Dock = DockStyle.Top, Height = 54 };
            var subtitle = new Label { Text = "Đổi mật khẩu đăng nhập của tài khoản đang dùng", ForeColor = Color.FromArgb(75, 94, 119), Dock = DockStyle.Top, Height = 34 };

            var card = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoSize = true,
                BackColor = Color.White,
                Padding = new Padding(24, 18, 24, 20),
                Location = new Point(24, 112)
            };

            Label Caption(string text) => new() { Text = text, AutoSize = true, ForeColor = Color.FromArgb(28, 46, 70), Font = new Font("Segoe UI", 10F, FontStyle.Bold) };

            btnSave.Text = "Đổi mật khẩu";
            btnSave.AutoSize = true;
            btnSave.MinimumSize = new Size(140, 38);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.BackColor = Color.FromArgb(37, 99, 235);
            btnSave.ForeColor = Color.White;
            btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSave.Cursor = Cursors.Hand;

            card.Controls.AddRange(new Control[]
            {
                Caption("Mật khẩu hiện tại"), txtCurrent,
                Caption("Mật khẩu mới (tối thiểu 6 ký tự)"), txtNew,
                Caption("Nhập lại mật khẩu mới"), txtConfirm,
                chkShow, btnSave
            });

            Controls.Add(card);
            Controls.Add(subtitle);
            Controls.Add(title);
        }

        private async System.Threading.Tasks.Task SaveAsync()
        {
            if (txtCurrent.Text.Length == 0 || txtNew.Text.Length == 0)
            {
                MessageBox.Show("Vui lòng nhập mật khẩu hiện tại và mật khẩu mới!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (txtNew.Text != txtConfirm.Text)
            {
                MessageBox.Show("Mật khẩu xác nhận không khớp!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtConfirm.Focus();
                return;
            }

            btnSave.Enabled = false;
            try
            {
                var (success, message) = await _apiService.ChangeCanBoPasswordAsync(txtCurrent.Text, txtNew.Text);
                if (IsDisposed) return;
                MessageBox.Show(message, success ? "Thành công" : "Lỗi", MessageBoxButtons.OK,
                    success ? MessageBoxIcon.Information : MessageBoxIcon.Error);
                if (success)
                {
                    txtCurrent.Clear();
                    txtNew.Clear();
                    txtConfirm.Clear();
                }
            }
            catch (Exception ex)
            {
                if (!IsDisposed) UiHelper.ShowError(ex);
            }
            finally
            {
                if (!IsDisposed) btnSave.Enabled = true;
            }
        }
    }
}
