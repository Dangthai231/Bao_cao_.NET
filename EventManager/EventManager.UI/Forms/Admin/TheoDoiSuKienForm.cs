using EventManager.UI.Models;

namespace EventManager.UI.Forms.Admin
{
    /// <summary>
    /// Theo dõi tiến độ sự kiện: danh sách công việc và % hoàn thành
    /// </summary>
    public partial class TheoDoiSuKienForm : Form
    {
        public TheoDoiSuKienForm()
        {
            InitializeComponent();
            // Căn giữa tiêu đề cột Tiến độ (Designer không lưu được căn lề tiêu đề từng cột)
            colTienDo.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }

        public TheoDoiSuKienForm(AdminProgressDto progress) : this()
        {
            lblTenSuKien.Text = progress.EventTitle;
            lblTienDo.Text = $"Tiến độ chung  {progress.Progress}%   ·   {progress.Tasks.Count} công việc";

            if (progress.Tasks.Count == 0)
            {
                dgvCongViec.Visible = false;
                lblChuaCoCongViec.Visible = true;
                return;
            }

            // Cột lưới đã khai báo trong Designer; ở đây chỉ đổ dữ liệu
            foreach (var task in progress.Tasks)
            {
                dgvCongViec.Rows.Add(
                    task.Title,
                    task.Status,
                    task.Owner,
                    task.Progress + "%",
                    task.Deadline?.ToString("dd/MM/yyyy") ?? "");
            }
        }
    }
}
