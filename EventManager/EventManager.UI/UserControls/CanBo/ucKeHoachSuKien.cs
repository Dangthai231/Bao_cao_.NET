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
    /// Cán bộ lập kế hoạch cho sự kiện Admin đã giao và gửi Admin duyệt; xem kết quả duyệt.
    /// Kế hoạch bị từ chối có thể sửa rồi gửi lại. Kinh phí do cán bộ tự nhập (không điền sẵn).
    /// </summary>
    public partial class ucKeHoachSuKien : UserControl
    {
        private readonly ApiService _apiService = ApiService.Instance;
        private int _editingId; // 0 = đang lập kế hoạch mới
        private int? _editingEventId;

        // Ô chọn "Sự kiện được giao" tạo bằng code, đặt ngay dưới tiêu đề form
        private readonly Panel pnlEvent = new Panel();
        private readonly Label lblEvent = new Label();
        private readonly ComboBox cboEvent = new ComboBox();
        private const string EventCaption = "Sự kiện được giao (*)";

        // Ô "Số chỗ" tạo bằng code (không sửa file Designer), đặt cạnh ô Kinh phí
        private readonly Label lblMaxParticipants = new Label();
        private readonly NumericUpDown nudMaxParticipants = new NumericUpDown();

        public ucKeHoachSuKien()
        {
            InitializeComponent();
            AddMaxParticipantsInput();
            AddEventInput();
            nudBudget.Maximum = 100_000_000_000m;
            colEvent.HeaderText = "Sự kiện";
            dgvPlans.AutoGenerateColumns = false;
            ClearForm();

            Load += async (s, e) => await LoadAllAsync();
            btnRefresh.Click += async (s, e) => await LoadAllAsync();
            btnNew.Click += (s, e) => ClearForm();
            btnSave.Click += async (s, e) => await SaveAsync();
            btnDelete.Click += async (s, e) => await DeleteAsync();
            dgvPlans.CellClick += (s, e) => { if (e.RowIndex >= 0) EditSelected(); };
            dgvPlans.CellFormatting += DgvPlans_CellFormatting;
        }

        private void AddMaxParticipantsInput()
        {
            tlpForm.SetColumnSpan(lblBudget, 1);
            lblBudget.Text = "Kinh phí VNĐ (*)"; // rút gọn vì nhãn chỉ còn nửa dòng
            lblMaxParticipants.Text = "Số chỗ";
            new ToolTip().SetToolTip(nudMaxParticipants, "0 = không giới hạn số người đăng ký");
            lblMaxParticipants.Dock = DockStyle.Fill;
            lblMaxParticipants.ForeColor = lblBudget.ForeColor;
            lblMaxParticipants.Font = lblBudget.Font;
            lblMaxParticipants.TextAlign = ContentAlignment.BottomLeft;
            nudMaxParticipants.Dock = DockStyle.Top;
            nudMaxParticipants.Margin = nudBudget.Margin;
            nudMaxParticipants.Font = nudBudget.Font;
            nudMaxParticipants.Maximum = 100000;
            nudMaxParticipants.Increment = 10;
            tlpForm.Controls.Add(lblMaxParticipants, 1, 8);
            tlpForm.Controls.Add(nudMaxParticipants, 1, 9);
        }

        private void AddEventInput()
        {
            lblEvent.Text = EventCaption;
            lblEvent.Dock = DockStyle.Top;
            lblEvent.Height = 24;
            lblEvent.ForeColor = lblBudget.ForeColor;
            lblEvent.Font = lblBudget.Font;
            lblEvent.TextAlign = ContentAlignment.BottomLeft;
            cboEvent.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEvent.Dock = DockStyle.Top;
            cboEvent.Font = txtPlanName.Font;
            pnlEvent.Dock = DockStyle.Top;
            pnlEvent.Height = 64;
            pnlEvent.Controls.Add(cboEvent);
            pnlEvent.Controls.Add(lblEvent);
            // Thứ tự dock: tiêu đề form → ô sự kiện → các ô nhập
            pnlForm.Controls.Add(pnlEvent);
            pnlForm.Controls.SetChildIndex(pnlEvent, 1);
        }

        private async Task LoadAllAsync()
        {
            await LoadPlansAsync();
            await LoadAssignedEventsAsync();
        }

        // Chỉ sự kiện Admin đã giao cho mình (API kiểm tra lại quyền khi lưu)
        private async Task LoadAssignedEventsAsync()
        {
            try
            {
                var events = await _apiService.GetAssignableEventsAsync();
                cboEvent.Items.Clear();
                cboEvent.Items.AddRange(events.ToArray());
                cboEvent.SelectedIndex = -1;
                if (_editingId == 0)
                    lblEvent.Text = events.Count == 0 ? "Sự kiện được giao (*) — chưa có sự kiện nào cần lập kế hoạch" : EventCaption;
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex, "Không tải được danh sách sự kiện được giao.");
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
            _editingEventId = null;
            cboEvent.Visible = true;
            cboEvent.SelectedIndex = -1;
            lblEvent.Text = cboEvent.Items.Count == 0 ? "Sự kiện được giao (*) — chưa có sự kiện nào cần lập kế hoạch" : EventCaption;
            txtPlanName.Clear();
            txtObjective.Clear();
            txtLocation.Clear();
            txtDescription.Clear();
            nudBudget.Value = 0;
            nudBudget.Text = ""; // không điền sẵn kinh phí, cán bộ tự nhập
            nudMaxParticipants.Value = 0;
            dtpStart.Value = DateTime.Today.AddDays(7).AddHours(8);
            dtpEnd.Value = DateTime.Today.AddDays(7).AddHours(11);
            lblFormTitle.Text = "Lập kế hoạch mới";
            btnSave.Text = "Gửi duyệt";
            SetEditable(true);
            btnDelete.Visible = false;
        }

        private void SetEditable(bool editable)
        {
            foreach (Control c in new Control[] { cboEvent, txtPlanName, txtObjective, txtLocation, txtDescription, nudBudget, nudMaxParticipants, dtpStart, dtpEnd })
                c.Enabled = editable;
            btnSave.Enabled = editable;
        }

        // Chọn 1 dòng: đưa lên form. Chỉ kế hoạch Chờ duyệt / Từ chối mới sửa, xóa được.
        private void EditSelected()
        {
            if (dgvPlans.CurrentRow?.DataBoundItem is not CanBoPlanDto p) return;
            _editingId = p.Id;
            _editingEventId = p.EventId;
            // Kế hoạch đã gắn sự kiện: chỉ hiện tên, không đổi sự kiện
            cboEvent.Visible = false;
            lblEvent.Text = "Sự kiện: " + (string.IsNullOrWhiteSpace(p.EventTitle) ? "(chưa gắn sự kiện)" : p.EventTitle);
            txtPlanName.Text = p.PlanName;
            txtObjective.Text = p.Objective;
            txtLocation.Text = p.Location;
            txtDescription.Text = p.Description;
            nudBudget.Value = Math.Min(nudBudget.Maximum, Math.Max(0, p.Budget));
            nudMaxParticipants.Value = Math.Min(nudMaxParticipants.Maximum, Math.Max(0, p.MaxParticipants));
            dtpStart.Value = p.StartDate < dtpStart.MinDate ? DateTime.Today : p.StartDate;
            dtpEnd.Value = p.EndDate < dtpEnd.MinDate ? dtpStart.Value : p.EndDate;

            bool editable = p.Status == "Chờ duyệt" || p.Status == "Từ chối";
            lblFormTitle.Text = editable ? $"Sửa kế hoạch #{p.Id}" : $"Kế hoạch #{p.Id} ({p.Status})";
            btnSave.Text = "Gửi lại";
            SetEditable(editable);
            btnDelete.Visible = editable;
        }

        private async Task SaveAsync()
        {
            int? eventId = _editingId == 0 ? (cboEvent.SelectedItem as AssignedEventDto)?.Id : _editingEventId;
            if (_editingId == 0 && eventId == null)
            {
                MessageBox.Show(cboEvent.Items.Count == 0
                        ? "Chưa có sự kiện nào được Admin giao cho bạn để lập kế hoạch."
                        : "Vui lòng chọn sự kiện được giao!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtPlanName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên kế hoạch!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPlanName.Focus();
                return;
            }
            // Kinh phí bắt buộc tự nhập (kiểm tra ô trống trước khi đọc Value, vì Value sẽ tự về 0)
            if (string.IsNullOrWhiteSpace(nudBudget.Text))
            {
                MessageBox.Show("Vui lòng nhập kinh phí dự kiến (VNĐ)!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudBudget.Focus();
                return;
            }
            if (dtpEnd.Value < dtpStart.Value)
            {
                MessageBox.Show("Thời gian kết thúc phải sau thời gian bắt đầu!", "Sai thời gian", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var plan = new CanBoPlanDto
            {
                Id = _editingId,
                PlanName = txtPlanName.Text.Trim(),
                Objective = txtObjective.Text.Trim(),
                Location = txtLocation.Text.Trim(),
                Description = txtDescription.Text.Trim(),
                StartDate = dtpStart.Value,
                EndDate = dtpEnd.Value,
                Budget = nudBudget.Value,
                MaxParticipants = (int)nudMaxParticipants.Value,
                EventId = eventId
            };

            btnSave.Enabled = false;
            var (success, message) = await _apiService.SavePlanAsync(plan);
            btnSave.Enabled = true;
            MessageBox.Show(message, success ? "Thành công" : "Không lưu được", MessageBoxButtons.OK,
                success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            if (success)
            {
                ClearForm();
                await LoadAllAsync();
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
                await LoadAllAsync();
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
