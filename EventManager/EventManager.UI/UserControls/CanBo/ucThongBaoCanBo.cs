using EventManager.UI.Models;
using EventManager.UI.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EventManager.UI.UserControls.CanBo
{
    /// <summary>
    /// Cán bộ xem thông báo Admin đã đăng cho "Tất cả" hoặc "Cán bộ".
    /// Bên trái là danh sách, bên phải là nội dung thông báo đang chọn.
    /// Giao diện vẽ trong Designer (ucThongBaoCanBo.Designer.cs), file này chỉ xử lý dữ liệu.
    /// </summary>
    public partial class ucThongBaoCanBo : UserControl
    {
        private const string Published = "Đã đăng";

        private readonly ApiService _apiService = ApiService.Instance;
        private List<NotificationDto> _all = new();

        public ucThongBaoCanBo()
        {
            InitializeComponent();
            Load += async (s, e) => await LoadAsync();
            txtSearch.TextChanged += (s, e) => BindGrid();
            dgvNotifications.SelectionChanged += (s, e) => ShowSelected();
        }

        private async Task LoadAsync()
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                // API trả cả thông báo cũ do chính cán bộ tạo; ở đây chỉ hiện thông báo đã đăng
                _all = (await _apiService.GetNotificationsAsync()).Where(n => n.Status == Published).ToList();
                if (IsDisposed) return;
                BindGrid();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex, "Không tải được thông báo.");
            }
            finally
            {
                if (!IsDisposed) Cursor = Cursors.Default;
            }
        }

        private void BindGrid()
        {
            string keyword = txtSearch.Text.Trim();
            var rows = _all.Where(n => keyword.Length == 0
                || $"{n.NotificationCode} {n.Title} {n.Content}".Contains(keyword, StringComparison.OrdinalIgnoreCase)).ToList();
            dgvNotifications.DataSource = rows;
            lblCount.Text = $"{rows.Count} thông báo";
            ShowSelected();
        }

        private void ShowSelected()
        {
            if (dgvNotifications.CurrentRow?.DataBoundItem is not NotificationDto n)
            {
                lblDetailTitle.Text = "Chọn một thông báo để xem nội dung";
                lblMeta.Text = "";
                txtContent.Text = "";
                return;
            }
            lblDetailTitle.Text = n.Title;
            lblMeta.Text = $"{n.NotificationCode}  •  {n.SendDate:dd/MM/yyyy HH:mm}  •  {n.CreatedByName ?? "Admin"}";
            txtContent.Text = (n.Content ?? "").Replace("\r\n", "\n").Replace("\n", Environment.NewLine);
        }
    }
}
