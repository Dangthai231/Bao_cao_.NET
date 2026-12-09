using EventManager.UI.Forms.Admin;
using EventManager.UI.Services;

namespace EventManager.UI.UserControls.Admin
{
    /// <summary>
    /// Dashboard Admin: số liệu tổng quan + lối tắt tới các việc đang chờ duyệt
    /// </summary>
    public partial class TongQuanPanel : UserControl
    {
        private readonly ApiService _apiService = ApiService.Instance;
        private readonly AdminDataLoader _loader = new();

        public TongQuanPanel()
        {
            InitializeComponent();
            if (AdminHelper.IsDesignMode) return;

            AdminGridHelper.Setup(dgvSapDienRa);
            AdminGridHelper.AddEventColumns(dgvSapDienRa);

            btnXemSuKien.Click += (s, e) => Dashboard?.OpenEvents(plansTab: false);
            btnKeHoachChoDuyet.Click += (s, e) => Dashboard?.OpenEvents(plansTab: true);

            Load += async (s, e) => await LoadDataAsync();
        }

        private AdminDashboard? Dashboard => FindForm() as AdminDashboard;

        private Task LoadDataAsync() => _loader.LoadAsync(this, lblTrangThai, "Đang tải...",
            () => _apiService.GetAdminDashboardAsync(),
            data =>
            {
                lblTongTaiKhoan.Text = "Tổng tài khoản\r\n" + data.TotalAccounts;
                lblTongSuKien.Text = "Tổng sự kiện\r\n" + data.TotalEvents;
                lblSapDienRa.Text = "Sắp diễn ra\r\n" + data.UpcomingCount;
                lblDaDang.Text = "Thông báo đã đăng\r\n" + data.PublishedNotifications;

                lblSoViec.Text = $"{data.PendingPlans} việc đang chờ";
                btnKeHoachChoDuyet.Text = $"Kế hoạch chờ duyệt ({data.PendingPlans})";
                dgvSapDienRa.DataSource = data.UpcomingEvents;
                lblTrangThai.Text = "Đã tải dữ liệu";
            });
    }
}
