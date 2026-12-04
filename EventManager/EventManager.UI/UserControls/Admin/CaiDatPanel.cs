using EventManager.UI.Models;
using EventManager.UI.Services;

namespace EventManager.UI.UserControls.Admin
{
    /// <summary>
    /// Cài đặt: Admin tự đổi mật khẩu
    /// </summary>
    public partial class CaiDatPanel : UserControl
    {
        private readonly ApiService _apiService = ApiService.Instance;

        public CaiDatPanel()
        {
            InitializeComponent();
            if (AdminHelper.IsDesignMode) return;

            btnDoiMatKhau.Click += btnDoiMatKhau_Click;
        }

        public CaiDatPanel(UserSession session) : this()
        {
            lblTaiKhoan.Text = session.Username;
            lblMayChu.Text = _apiService.BaseAddress.GetLeftPart(UriPartial.Authority);
        }

        private async void btnDoiMatKhau_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMatKhauCu.Text))
            {
                AdminHelper.ShowWarning(null, "Vui lòng nhập mật khẩu hiện tại.");
                return;
            }
            string? error = txtMatKhauMoi.Text.Length < AdminHelper.MinPasswordLength ? $"Mật khẩu mới phải có ít nhất {AdminHelper.MinPasswordLength} ký tự."
                : txtMatKhauMoi.Text != txtNhapLai.Text ? "Mật khẩu nhập lại không khớp."
                : null;
            if (error != null)
            {
                AdminHelper.ShowWarning(null, error, "Thông tin không hợp lệ");
                return;
            }

            btnDoiMatKhau.Enabled = false;
            var result = await _apiService.ChangeMyPasswordAsync(txtMatKhauCu.Text, txtMatKhauMoi.Text);
            btnDoiMatKhau.Enabled = true;

            if (AdminHelper.ShowResult(result))
            {
                txtMatKhauCu.Clear();
                txtMatKhauMoi.Clear();
                txtNhapLai.Clear();
            }
        }
    }
}
