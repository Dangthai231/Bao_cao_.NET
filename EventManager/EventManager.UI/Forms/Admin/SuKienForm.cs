using EventManager.UI.Models;
using EventManager.UI.UserControls.Admin;

namespace EventManager.UI.Forms.Admin
{
    /// <summary>
    /// Form tạo / cập nhật sự kiện
    /// </summary>
    public partial class SuKienForm : Form
    {
        private readonly bool _requiresLocation = true;

        /// <summary>Dữ liệu người dùng nhập, đọc sau khi form trả về OK</summary>
        public AdminEventRequest Result { get; private set; } = new();

        // Khởi tạo form (dùng chung cho Designer và chế độ cập nhật)
        public SuKienForm()
        {
            InitializeComponent();
            // Mặc định là tạo mới: sự kiện mới luôn "Đang diễn ra", không chọn trạng thái khác
            Text = "Tạo sự kiện";
            cboTrangThai.Enabled = false;
            dtpBatDau.Value = DateTime.Today.AddDays(1).AddHours(8);
            dtpKetThuc.Value = dtpBatDau.Value.AddHours(2);
            chkCoKetThuc.CheckedChanged += (_, _) =>
            {
                dtpKetThuc.Enabled = chkCoKetThuc.Checked;
                dtpKetThuc.CustomFormat = chkCoKetThuc.Checked ? "dd/MM/yyyy HH:mm" : "'Chưa đặt'";
            };
            btnLuu.Click += btnLuu_Click;
        }

        // Cập nhật sự kiện có sẵn
        public SuKienForm(AdminEventDto ev) : this()
        {
            Text = "Cập nhật sự kiện";
            cboTrangThai.Enabled = true;
            _requiresLocation = !string.IsNullOrWhiteSpace(ev.Location);
            lblDiaDiem.Text = _requiresLocation ? "Địa điểm *" : "Địa điểm";
            txtTenSuKien.Text = ev.Title;
            txtMoTa.Text = ev.Description;
            txtDiaDiem.Text = ev.Location;
            dtpBatDau.Value = ev.StartDate;
            dtpKetThuc.Value = ev.EndDate ?? ev.StartDate;
            chkCoKetThuc.Checked = ev.EndDate.HasValue;
            nudSoCho.Value = Math.Min(nudSoCho.Maximum, ev.MaxParticipants);
            cboTrangThai.SelectedItem = AdminHelper.EventStatusText(ev.Status);
        }

        private void btnLuu_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenSuKien.Text))
            {
                Warn(txtTenSuKien, "Vui lòng nhập tên sự kiện.");
                return;
            }
            if (_requiresLocation && string.IsNullOrWhiteSpace(txtDiaDiem.Text))
            {
                Warn(txtDiaDiem, "Vui lòng nhập địa điểm tổ chức sự kiện.");
                return;
            }
            if (cboTrangThai.SelectedIndex < 0)
            {
                Warn(cboTrangThai, "Vui lòng chọn trạng thái sự kiện.");
                return;
            }
            if (chkCoKetThuc.Checked && dtpKetThuc.Value < dtpBatDau.Value)
            {
                AdminHelper.ShowWarning(null, "Thời gian kết thúc phải bằng hoặc sau thời gian bắt đầu.", "Thông tin không hợp lệ");
                return;
            }

            Result = new AdminEventRequest
            {
                Title = txtTenSuKien.Text.Trim(),
                Description = txtMoTa.Text.Trim(),
                Location = txtDiaDiem.Text.Trim(),
                StartDate = dtpBatDau.Value,
                EndDate = chkCoKetThuc.Checked ? dtpKetThuc.Value : null,
                MaxParticipants = (int)nudSoCho.Value,
                Status = AdminHelper.EventStatusCode(cboTrangThai.Text)
            };
            DialogResult = DialogResult.OK;
        }

        private void Warn(Control field, string message)
        {
            AdminHelper.ShowWarning(this, message);
            field.Focus();
        }
    }
}
