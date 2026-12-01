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
        private int _loadVersion;

        public ucCanBoHome()
        {
            InitializeComponent();
            if (AdminHelper.IsDesignMode) return;

            AdminGridHelper.Setup(dgvSapDienRa);
            AdminGridHelper.AddColumn(dgvSapDienRa, "Title", "Sự kiện");
            AdminGridHelper.AddColumn(dgvSapDienRa, "StartDate", "Bắt đầu", "dd/MM/yyyy HH:mm");
            AdminGridHelper.AddColumn(dgvSapDienRa, "Location", "Địa điểm");
            AdminGridHelper.AddColumn(dgvSapDienRa, "Status", "Trạng thái");

            dgvSapDienRa.Columns["colStartDate"]!.MinimumWidth = 118;
            dgvSapDienRa.Columns["colStartDate"]!.FillWeight = 115;
            dgvSapDienRa.Columns["colStatus"]!.MinimumWidth = 96;
            dgvSapDienRa.Columns["colStatus"]!.FillWeight = 96;

            btnTaiLai.Click += async (s, e) => await LoadDataAsync();
            btnXemSuKien.Click += async (s, e) => await ShowAllEventsDialogAsync();
            btnCongViecCho.Click += (s, e) => Dashboard?.OpenTasks();
            btnThongBaoCho.Click += (s, e) => Dashboard?.OpenNotifications();
            btnDiemDanhCho.Click += (s, e) => Dashboard?.OpenParticipants();

            Load += async (s, e) => await LoadDataAsync();
        }

        private CanBoDashboard? Dashboard => FindForm() as CanBoDashboard;

        private async Task LoadDataAsync()
        {
            int version = ++_loadVersion;
            try
            {
                lblTrangThai.Text = "Đang tải...";
                var data = await _apiService.GetDashboardSummaryAsync();
                if (IsDisposed || version != _loadVersion) return;

                lblTongTaiKhoan.Text = "Tổng tài khoản\r\n" + data.TotalAccounts;
                lblTongSuKien.Text = "Tổng sự kiện\r\n" + data.TotalEvents;
                lblSapDienRa.Text = "Sắp diễn ra\r\n" + data.UpcomingCount;
                lblDaDang.Text = "Thông báo đã đăng\r\n" + data.PublishedNotifications;

                int totalPending = data.PendingTasksCount + data.PendingNotificationsCount + data.UnmarkedParticipantsCount;
                lblSoViec.Text = $"{totalPending} việc đang chờ";
                btnCongViecCho.Text = $"Công việc cần xử lý ({data.PendingTasksCount})";
                btnThongBaoCho.Text = $"Thông báo nháp / chờ ({data.PendingNotificationsCount})";
                btnDiemDanhCho.Text = $"Sinh viên chưa điểm danh ({data.UnmarkedParticipantsCount})";

                dgvSapDienRa.DataSource = data.UpcomingEvents;
                lblTrangThai.Text = "Đã tải dữ liệu";
            }
            catch (Exception ex)
            {
                if (IsDisposed || version != _loadVersion) return;
                lblTrangThai.Text = "Không tải được dữ liệu";
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task ShowAllEventsDialogAsync()
        {
            btnXemSuKien.Enabled = false;
            try
            {
                var events = await _apiService.GetCanBoAllEventsAsync();
                if (IsDisposed || Disposing) return;

                using var dialog = new Form
                {
                    Text = "Danh sách tất cả sự kiện",
                    Font = Font,
                    StartPosition = FormStartPosition.CenterParent,
                    ClientSize = new Size(780, 460),
                    MinimumSize = new Size(560, 340),
                    Padding = new Padding(16),
                    BackColor = Color.White,
                    ShowInTaskbar = false
                };

                var summary = new Label
                {
                    Text = $"Tổng số {events.Count} sự kiện trong hệ thống",
                    Dock = DockStyle.Top,
                    Height = 36,
                    TextAlign = ContentAlignment.MiddleLeft
                };

                var grid = new DataGridView { Dock = DockStyle.Fill };
                AdminGridHelper.Setup(grid);
                AdminGridHelper.AddColumn(grid, "Title", "Sự kiện");
                AdminGridHelper.AddColumn(grid, "StartDate", "Bắt đầu", "dd/MM/yyyy HH:mm");
                AdminGridHelper.AddColumn(grid, "Location", "Địa điểm");
                AdminGridHelper.AddColumn(grid, "Status", "Trạng thái");
                grid.DataSource = events;

                dialog.Controls.Add(grid);
                dialog.Controls.Add(summary);
                dialog.ShowDialog(FindForm());
            }
            catch (Exception ex)
            {
                if (!IsDisposed && !Disposing)
                    MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed && !Disposing)
                    btnXemSuKien.Enabled = true;
            }
        }
    }
}
