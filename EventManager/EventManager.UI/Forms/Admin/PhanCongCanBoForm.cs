using EventManager.UI.Models;

namespace EventManager.UI.Forms.Admin
{
    /// <summary>
    /// Chọn cán bộ phụ trách cho một sự kiện
    /// </summary>
    public partial class PhanCongCanBoForm : Form
    {
        public int SelectedManagerId { get; private set; }

        public PhanCongCanBoForm()
        {
            InitializeComponent();
            btnLuu.Click += btnLuu_Click;
        }

        public PhanCongCanBoForm(AdminEventDto ev, List<AdminAccountDto> staff) : this()
        {
            Text = "Phân công cán bộ - " + ev.Title;

            // Hiện "Họ tên (tên đăng nhập)" để phân biệt cán bộ trùng tên
            cboCanBo.DisplayMember = "Text";
            cboCanBo.ValueMember = "Id";
            cboCanBo.DataSource = staff.Select(s => new { s.Id, Text = $"{s.FullName} ({s.Username})" }).ToList();

            if (ev.ManagerId.HasValue)
                cboCanBo.SelectedValue = ev.ManagerId.Value;
        }

        private void btnLuu_Click(object? sender, EventArgs e)
        {
            if (cboCanBo.SelectedValue is int id)
            {
                SelectedManagerId = id;
                DialogResult = DialogResult.OK;
            }
            else
            {
                MessageBox.Show("Vui lòng chọn cán bộ phụ trách.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
