using EventManager.UI.Models;
using EventManager.UI.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EventManager.UI.UserControls.CanBo
{
    /// <summary>
    /// Cán bộ lập kế hoạch cho sự kiện Admin đã phân công mình phụ trách và gửi Admin duyệt;
    /// xem kết quả duyệt (trạng thái + ghi chú của Admin). Cán bộ không tạo sự kiện mới.
    /// Kế hoạch bị từ chối có thể sửa rồi gửi lại.
    /// </summary>
    public partial class ucKeHoachSuKien : UserControl
    {
        private readonly ApiService _apiService = ApiService.Instance;
        private int _editingId; // 0 = đang lập kế hoạch mới
        private bool _loaded;

        public ucKeHoachSuKien()
        {
            InitializeComponent();
            dgvPlans.AutoGenerateColumns = false;
            cboEvent.DisplayMember = "Title";
            cboEvent.ValueMember = "Id";
            ClearForm();

            Load += async (s, e) => { _loaded = true; await LoadEventsAsync(); await LoadPlansAsync(); };
            // Trang này được giữ lại khi chuyển menu (KeepPage) nên Load chỉ chạy 1 lần:
            // mỗi lần mở lại trang hoặc bấm "Làm mới" thì tải lại cả sự kiện được phân công lẫn kế hoạch.
            ParentChanged += async (s, e) => { if (_loaded && Parent != null) { await LoadEventsAsync(); await LoadPlansAsync(); } };
            btnRefresh.Click += async (s, e) => { await LoadEventsAsync(); await LoadPlansAsync(); };
            btnNew.Click += (s, e) => ClearForm();
            btnSave.Click += async (s, e) => await SaveAsync();
            btnDelete.Click += async (s, e) => await DeleteAsync();
            dgvPlans.CellClick += (s, e) => { if (e.RowIndex >= 0) EditSelected(); };
            dgvPlans.CellFormatting += DgvPlans_CellFormatting;
        }

        // Sự kiện Admin đã phân công cho cán bộ này (dùng chung API "sự kiện mình phụ trách" của trang Tài liệu)
        private async Task LoadEventsAsync()
        {
            try
            {
                var selected = cboEvent.SelectedValue; // giữ lựa chọn đang có nếu sự kiện vẫn còn được phân công
                cboEvent.DataSource = await _apiService.GetDocumentEventsAsync();
                cboEvent.SelectedIndex = -1;
                if (selected is int id) cboEvent.SelectedValue = id;
                if (cboEvent.SelectedValue is not int) cboEvent.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex, "Không tải được danh sách sự kiện phụ trách.");
            }
        }

        private async Task LoadPlansAsync()
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                dgvPlans.DataSource = await _apiService.GetMyPlansAsync();
                dgvPlans.ClearSelection();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex, "Không tải được danh sách kế hoạch.");
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void ClearForm()
        {
            _editingId = 0;
            cboEvent.SelectedIndex = -1;
            txtPlanName.Clear();
            txtObjective.Clear();
            txtDescription.Clear();
            nudBudget.Value = 0;
            nudBudget.Text = ""; // không điền sẵn kinh phí, cán bộ tự nhập
            lblFormTitle.Text = "Lập kế hoạch mới";
            btnSave.Text = "Gửi duyệt";
            SetEditable(true);
            btnDelete.Visible = false;
        }

        private void SetEditable(bool editable)
        {
            foreach (Control c in new Control[] { cboEvent, txtPlanName, txtObjective, txtDescription, nudBudget })
                c.Enabled = editable;
            btnSave.Enabled = editable;
        }

        // Chọn 1 dòng: đưa lên form. Chỉ kế hoạch Chờ duyệt / Từ chối mới sửa, xóa được.
        private void EditSelected()
        {
            if (dgvPlans.CurrentRow?.DataBoundItem is not CanBoPlanDto p) return;
            _editingId = p.Id;
            // Kế hoạch cũ chưa gắn sự kiện (hoặc sự kiện không còn do mình phụ trách) thì để trống để chọn lại
            if (p.EventId.HasValue) cboEvent.SelectedValue = p.EventId.Value;
            if (!p.EventId.HasValue || cboEvent.SelectedValue is not int) cboEvent.SelectedIndex = -1;
            txtPlanName.Text = p.PlanName;
            txtObjective.Text = p.Objective;
            txtDescription.Text = p.Description;
            nudBudget.Value = Math.Min(nudBudget.Maximum, Math.Max(0, p.Budget));

            bool editable = p.Status == "Chờ duyệt" || p.Status == "Từ chối";
            lblFormTitle.Text = editable ? $"Sửa kế hoạch #{p.Id}" : $"Kế hoạch #{p.Id} ({p.Status})";
            btnSave.Text = "Gửi lại";
            SetEditable(editable);
            btnDelete.Visible = editable;
        }

        private async Task SaveAsync()
        {
            if (cboEvent.SelectedValue is not int eventId)
            {
                MessageBox.Show("Vui lòng chọn sự kiện bạn phụ trách!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboEvent.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtPlanName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên kế hoạch!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPlanName.Focus();
                return;
            }
            // Kinh phí bắt buộc tự nhập (xét ô trống trước khi đọc Value, vì Value sẽ tự về 0)
            if (string.IsNullOrWhiteSpace(nudBudget.Text))
            {
                MessageBox.Show("Vui lòng nhập kinh phí dự kiến (VNĐ)!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudBudget.Focus();
                return;
            }

            var plan = new CanBoPlanDto
            {
                Id = _editingId,
                EventId = eventId,
                PlanName = txtPlanName.Text.Trim(),
                Objective = txtObjective.Text.Trim(),
                Description = txtDescription.Text.Trim(),
                Budget = nudBudget.Value
            };

            btnSave.Enabled = false;
            var (success, message) = await _apiService.SavePlanAsync(plan);
            btnSave.Enabled = true;
            MessageBox.Show(message, success ? "Thành công" : "Không lưu được", MessageBoxButtons.OK,
                success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            if (success)
            {
                ClearForm();
                await LoadPlansAsync();
            }
        }

        private async Task DeleteAsync()
        {
            if (_editingId == 0) return;
            if (MessageBox.Show("Xóa kế hoạch này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            var (success, message) = await _apiService.DeletePlanAsync(_editingId);
            MessageBox.Show(message, success ? "Thành công" : "Không xóa được", MessageBoxButtons.OK,
                success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            if (success)
            {
                ClearForm();
                await LoadPlansAsync();
            }
        }

        private static readonly Font BoldFont = new Font("Segoe UI", 10F, FontStyle.Bold);

        // Tô màu cột Trạng thái giống các màn hình Admin
        private void DgvPlans_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || dgvPlans.Columns[e.ColumnIndex] != colStatus || e.Value is not string status) return;
            e.CellStyle.Font = BoldFont;
            e.CellStyle.ForeColor = status switch
            {
                "Đã duyệt" => Color.SeaGreen,
                "Từ chối" => Color.Firebrick,
                _ => Color.FromArgb(133, 80, 18)
            };
        }
    }
}
