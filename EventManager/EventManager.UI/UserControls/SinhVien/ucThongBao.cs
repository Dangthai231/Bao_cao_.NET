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

        public ucThongBao()
        {
            InitializeComponent();
            dgvNotifications.AutoGenerateColumns = false;
            Load += async (s, e) => await LoadAsync();
            btnRefresh.Click += async (s, e) => await LoadAsync();
            dgvNotifications.SelectionChanged += (s, e) => ShowSelected();
        }

        private async Task LoadAsync()
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                var list = await _apiService.GetStudentNotificationsAsync();
                dgvNotifications.DataSource = list;
                lblCount.Text = $"Có {list.Count} thông báo";
                ShowSelected();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được thông báo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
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
