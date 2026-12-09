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
    /// Bên trái là danh sách, bên phải là nội dung thông báo đang chọn. Giao diện dựng bằng code.
    /// </summary>
    public class ucThongBaoCanBo : UserControl
    {
        private const string Published = "Đã đăng";

        private readonly ApiService _apiService = ApiService.Instance;
        private readonly DataGridView dgvNotifications = new();
        private readonly TextBox txtSearch = new();
        private readonly Label lblCount = new();
        private readonly Label lblDetailTitle = new();
        private readonly Label lblMeta = new();
        private readonly TextBox txtContent = new();
        private List<NotificationDto> _all = new();

        public ucThongBaoCanBo()
        {
            BackColor = Color.FromArgb(242, 246, 250);
            Font = new Font("Segoe UI", 10F);
            Padding = new Padding(24, 20, 24, 20);
            BuildLayout();
            Load += async (s, e) => await LoadAsync();
            txtSearch.TextChanged += (s, e) => BindGrid();
            dgvNotifications.SelectionChanged += (s, e) => ShowSelected();
        }

        private void BuildLayout()
        {
            var title = new Label { Text = "Thông báo", Font = new Font("Segoe UI", 23F, FontStyle.Bold), ForeColor = Color.FromArgb(28, 46, 70), Dock = DockStyle.Top, Height = 54 };
            var subtitle = new Label { Text = "Xem các thông báo Admin gửi tới cán bộ", ForeColor = Color.FromArgb(75, 94, 119), Dock = DockStyle.Top, Height = 34 };

            // Cột trái: ô tìm kiếm + danh sách
            var left = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(14), Margin = new Padding(0, 0, 12, 0) };
            var searchRow = new Panel { Dock = DockStyle.Top, Height = 40 };
            txtSearch.PlaceholderText = "Tìm theo mã, tiêu đề, nội dung";
            txtSearch.Dock = DockStyle.Fill;
            lblCount.Dock = DockStyle.Right;
            lblCount.Width = 140;
            lblCount.TextAlign = ContentAlignment.MiddleRight;
            lblCount.ForeColor = Color.FromArgb(75, 94, 119);
            searchRow.Controls.Add(txtSearch);
            searchRow.Controls.Add(lblCount);
            SetupGrid();
            left.Controls.Add(dgvNotifications);
            left.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 8 });
            left.Controls.Add(searchRow);

            // Cột phải: nội dung thông báo
            var right = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(18) };
            lblDetailTitle.Dock = DockStyle.Top;
            lblDetailTitle.Height = 60;
            lblDetailTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblDetailTitle.ForeColor = Color.FromArgb(28, 46, 70);
            lblMeta.Dock = DockStyle.Top;
            lblMeta.Height = 30;
            lblMeta.ForeColor = Color.FromArgb(75, 94, 119);
            txtContent.Dock = DockStyle.Fill;
            txtContent.Multiline = true;
            txtContent.ReadOnly = true;
            txtContent.BorderStyle = BorderStyle.None;
            txtContent.BackColor = Color.White;
            txtContent.ScrollBars = ScrollBars.Vertical;
            right.Controls.Add(txtContent);
            right.Controls.Add(lblMeta);
            right.Controls.Add(lblDetailTitle);

            var body = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            body.Controls.Add(left, 0, 0);
            body.Controls.Add(right, 1, 0);

            // Dock Top xếp ngược: thêm sau nằm trên
            Controls.Add(body);
            Controls.Add(subtitle);
            Controls.Add(title);
        }

        private void SetupGrid()
        {
            var g = dgvNotifications;
            g.Dock = DockStyle.Fill;
            g.AutoGenerateColumns = false;
            g.ReadOnly = true;
            g.AllowUserToAddRows = false;
            g.AllowUserToResizeRows = false;
            g.RowHeadersVisible = false;
            g.MultiSelect = false;
            g.BackgroundColor = Color.White;
            g.BorderStyle = BorderStyle.None;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersHeight = 38;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.RowTemplate.Height = 36;
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(237, 243, 250);
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            g.DefaultCellStyle.SelectionForeColor = Color.FromArgb(28, 46, 70);
            g.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Title", HeaderText = "Tiêu đề", FillWeight = 52 });
            g.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "SendDate", HeaderText = "Ngày gửi", FillWeight = 30, DefaultCellStyle = { Format = "dd/MM/yyyy HH:mm" } });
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
