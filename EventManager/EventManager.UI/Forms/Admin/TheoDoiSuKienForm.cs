using EventManager.UI.Models;

namespace EventManager.UI.Forms.Admin
{
    /// <summary>
    /// Theo dõi sự kiện: số đăng ký, điểm danh và danh sách sinh viên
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
            Text = "Theo dõi sự kiện";
            lblTenSuKien.Text = progress.EventTitle;
            string capacity = progress.MaxParticipants is int max and > 0 ? $"/{max}" : "";
            lblTienDo.Text = $"Đăng ký {progress.Registered}{capacity}  ·  Có mặt {progress.Attended}  ·  Vắng {progress.Absent}"
                + $"  ·  Chưa điểm danh {progress.NotMarked}  ·  Đã hủy {progress.Cancelled}  ·  Tỉ lệ tham gia {progress.Progress}%";

            colCongViec.HeaderText = "Họ tên";
            colTrangThai.Visible = false; // Mã đăng ký nội bộ, không cần hiển thị
            colPhuTrach.HeaderText = "Email";
            colTienDo.HeaderText = "Đăng ký";
            colHanChot.HeaderText = "Điểm danh";

            if (progress.Participants.Count == 0)
            {
                dgvCongViec.Visible = false;
                lblChuaCoCongViec.Text = "Sự kiện chưa có sinh viên đăng ký.";
                lblChuaCoCongViec.Visible = true;
                return;
            }

            foreach (var p in progress.Participants)
                dgvCongViec.Rows.Add(p.FullName, p.Code, p.Email, p.Confirmation, p.Attendance);
        }
    }
}
