using EventManager.UI.Forms.Canbo;
using EventManager.UI.Services;
using EventManager.UI.UserControls.Admin;
using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EventManager.UI.UserControls
{
    public partial class ucCanBoHome : UserControl
    {
        private readonly ApiService _apiService = ApiService.Instance;
        private readonly AdminDataLoader _loader = new();

        public ucCanBoHome()
        {
            InitializeComponent();
            if (AdminHelper.IsDesignMode) return;

            AdminGridHelper.Setup(dgvSapDienRa);
            AdminGridHelper.AddEventColumns(dgvSapDienRa);

            dgvSapDienRa.Columns["colStartDate"]!.MinimumWidth = 118;
            dgvSapDienRa.Columns["colStartDate"]!.FillWeight = 115;
            dgvSapDienRa.Columns["colStatus"]!.MinimumWidth = 96;
            dgvSapDienRa.Columns["colStatus"]!.FillWeight = 96;

            btnXemSuKien.Click += async (s, e) => await ShowAllEventsDialogAsync();
            btnDiemDanhCho.Click += (s, e) => Dashboard?.OpenParticipants();

            Load += async (s, e) => await LoadDataAsync();
        }

        private CanBoDashboard? Dashboard => FindForm() as CanBoDashboard;

        private Task LoadDataAsync() => _loader.LoadAsync(this, lblTrangThai, "Đang tải...",
            () => _apiService.GetDashboardSummaryAsync(),
            data =>
            {
                lblTongTaiKhoan.Text = "Tổng tài khoản\r\n" + data.TotalAccounts;
                lblTongSuKien.Text = "Tổng sự kiện\r\n" + data.TotalEvents;
                lblSapDienRa.Text = "Sắp diễn ra\r\n" + data.UpcomingCount;
                lblDaDang.Text = "Thông báo đã đăng\r\n" + data.PublishedNotifications;

                // Việc đang chờ = số sinh viên chưa điểm danh
                lblSoViec.Text = $"{data.UnmarkedParticipantsCount} việc đang chờ";
                btnDiemDanhCho.Text = $"Sinh viên chưa điểm danh ({data.UnmarkedParticipantsCount})";

                dgvSapDienRa.DataSource = data.UpcomingEvents;
                lblTrangThai.Text = "Đã tải dữ liệu";
            });

        private async Task ShowAllEventsDialogAsync()
        {
            btnXemSuKien.Enabled = false;
            try
            {
                var events = await _apiService.GetCanBoAllEventsAsync();
                if (IsDisposed || Disposing) return;

                UiHelper.ShowGridDialog(FindForm()!, "Danh sách tất cả sự kiện",
                    $"Tổng số {events.Count} sự kiện trong hệ thống", new Size(780, 460),
                    AdminGridHelper.AddEventColumns, events);
            }
            catch (Exception ex)
            {
                if (!IsDisposed && !Disposing)
                    AdminHelper.ShowError(ex);
            }
            finally
            {
                if (!IsDisposed && !Disposing)
                    btnXemSuKien.Enabled = true;
            }
        }
    }
}
