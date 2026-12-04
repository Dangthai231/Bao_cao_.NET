using EventManager.UI.Models;
using EventManager.UI.Services;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EventManager.UI.UserControls.SinhVien
{
    /// <summary>
    /// Sinh viên xem thông báo sự kiện. Luồng: Cán bộ soạn → Admin duyệt và đăng → hiện ở đây.
    /// </summary>
    public partial class ucThongBao : UserControl
    {
        private readonly ApiService _apiService = ApiService.Instance;
        private readonly System.Windows.Forms.Timer _refreshTimer = new() { Interval = 15_000 };

        private bool _isLoading;

        public ucThongBao()
        {
            InitializeComponent();
            _refreshTimer.Tick += async (_, _) =>
            {
                if (Visible && !IsDisposed) await LoadAsync(silent: true);
            };
            VisibleChanged += (_, _) => _refreshTimer.Enabled = Visible && !IsDisposed;
            Disposed += (_, _) => _refreshTimer.Dispose();
            _refreshTimer.Enabled = Visible;
            dgvNotifications.AutoGenerateColumns = false;
            Load += async (s, e) => await LoadAsync();
            btnRefresh.Click += async (s, e) => await LoadAsync();
            dgvNotifications.SelectionChanged += (s, e) => ShowSelected();
        }

        private async Task LoadAsync(bool silent = false)
        {
            if (_isLoading || IsDisposed) return;
            _isLoading = true;
            try
            {
                if (!silent) Cursor = Cursors.WaitCursor;
                var list = await _apiService.GetStudentNotificationsAsync();
                if (IsDisposed || Disposing) return;
                if (silent && System.Text.Json.JsonSerializer.Serialize(dgvNotifications.DataSource)
                    == System.Text.Json.JsonSerializer.Serialize(list)) return;
                var selectedId = (dgvNotifications.CurrentRow?.DataBoundItem as StudentNotificationDto)?.Id;
                dgvNotifications.DataSource = list;
                foreach (DataGridViewRow row in dgvNotifications.Rows)
                {
                    if ((row.DataBoundItem as StudentNotificationDto)?.Id == selectedId && selectedId.HasValue)
                    {
                        dgvNotifications.CurrentCell = row.Cells[0];
                        break;
                    }
                }
                lblCount.Text = $"Có {list.Count} thông báo";
                ShowSelected();
            }
            catch (Exception ex)
            {
                if (!silent && !IsDisposed) MessageBox.Show("Không tải được thông báo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isLoading = false;
                if (!IsDisposed && !silent) Cursor = Cursors.Default;
            }
        }

        private void ShowSelected()
        {
            if (dgvNotifications.CurrentRow?.DataBoundItem is not StudentNotificationDto n)
            {
                lblDetailTitle.Text = "Chọn một thông báo để xem nội dung";
                lblMeta.Text = "";
                txtContent.Text = "";
                return;
            }
            lblDetailTitle.Text = n.Title;
            lblMeta.Text = $"{n.Code}  •  {n.SendDate:dd/MM/yyyy HH:mm}  •  {n.TargetAudience}";
            txtContent.Text = n.Content;
        }
    }
}
