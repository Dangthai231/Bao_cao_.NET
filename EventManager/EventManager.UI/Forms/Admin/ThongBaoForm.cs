using EventManager.UI.Models;
using EventManager.UI.UserControls.Admin;

namespace EventManager.UI.Forms.Admin
{
    /// <summary>
    /// Form tạo / cập nhật thông báo
    /// </summary>
    public partial class ThongBaoForm : Form
    {
        /// <summary>Dữ liệu người dùng nhập, đọc sau khi form trả về OK</summary>
        public AdminNotificationRequest Result { get; private set; } = new();

        // Tạo thông báo mới
        public ThongBaoForm()
        {
            InitializeComponent();
            Text = "Tạo thông báo";
            cboDoiTuong.SelectedIndex = -1; // không mặc định "Tất cả", Admin tự chọn
            btnLuu.Click += btnLuu_Click;
        }

        // Cập nhật thông báo có sẵn
        public ThongBaoForm(AdminNotificationDto n) : this()
        {
            Text = "Cập nhật thông báo " + n.NotificationCode;
            txtTieuDe.Text = n.Title;
            txtNoiDung.Text = n.Content;
            if (!string.IsNullOrWhiteSpace(n.TargetAudience))
                cboDoiTuong.Text = n.TargetAudience;
        }

        private void btnLuu_Click(object? sender, EventArgs e)
        {
            if (IsMissing(txtTieuDe, "Vui lòng nhập tiêu đề thông báo.")
                || IsMissing(txtNoiDung, "Vui lòng nhập nội dung thông báo.")
                || IsMissing(cboDoiTuong, "Vui lòng chọn đối tượng nhận thông báo."))
                return;

            Result = new AdminNotificationRequest
            {
                Title = txtTieuDe.Text.Trim(),
                Content = txtNoiDung.Text.Trim(),
                TargetAudience = cboDoiTuong.Text.Trim()
            };
            DialogResult = DialogResult.OK;
        }

        /// <summary>Ô bắt buộc còn trống => cảnh báo và đưa con trỏ về ô đó</summary>
        private bool IsMissing(Control field, string message)
        {
            if (!string.IsNullOrWhiteSpace(field.Text)) return false;
            AdminHelper.ShowWarning(this, message);
            field.Focus();
            return true;
        }
    }
}
