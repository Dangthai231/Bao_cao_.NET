using EventManager.UI.Models;
using EventManager.UI.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EventManager.UI.UserControls.CanBo
{
    public partial class ucQuanLyNguoiThamGia : UserControl
    {
        // Trang này được chia thành 3 file (cùng một class, dùng partial):
        //   ucManageParticipants.cs       : dữ liệu, chọn sự kiện, điểm danh, lưu
        //   ucManageParticipants.Ve.cs    : tự vẽ thẻ thống kê, nút, bảng, thẻ sự kiện
        //   ucManageParticipants.Excel.cs : nút và hàm xuất Excel


        private readonly ApiService _apiService = ApiService.Instance;
        private readonly ToolTip _toolTip = new ToolTip();
        private readonly ContextMenuStrip _attendanceMenu = new ContextMenuStrip();

        private ParticipantEventDto? _globalSummary;
        private List<ParticipantEventDto> _events = new List<ParticipantEventDto>();
        private ParticipantEventDto? _selectedEvent;
        private List<ParticipantItemDto> _currentEventParticipants = new List<ParticipantItemDto>();
        private List<ParticipantItemDto> _filteredParticipants = new List<ParticipantItemDto>();
        private readonly List<EventCardControl> _eventCards = new List<EventCardControl>();

        private ParticipantItemDto? _menuTargetParticipant;
        private bool _isRefreshHovered;
        private bool _isSaveHovered;
        private bool _isSaving;
        private bool _isLayingOutCards;
        private int _hoveredRowIndex = -1;
        private int _hoveredActionBtn = 0; // 0 = none, 1 = eye, 2 = check

        public ucQuanLyNguoiThamGia()
        {
            InitializeComponent();
            components ??= new System.ComponentModel.Container();
            components.Add(_toolTip);
            components.Add(_attendanceMenu);

            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
            EnableDoubleBuffering(dgvParticipants);
            EnableDoubleBuffering(pnlEventList);

            SetupAttendanceMenu();
            SetupCustomPainting();
            HookEvents();
        }

        private static void EnableDoubleBuffering(Control control)
        {
            typeof(Control)
                .GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)
                ?.SetValue(control, true, null);
        }

        private void SetupAttendanceMenu()
        {
            _attendanceMenu.Font = new Font("Segoe UI", 9F);

            var itemPresent = new ToolStripMenuItem("Đã điểm danh")
            {
                ForeColor = Color.FromArgb(21, 128, 61)
            };
            itemPresent.Click += (s, e) => ApplyMenuAttendance("Đã điểm danh");

            var itemAbsent = new ToolStripMenuItem("Vắng")
            {
                ForeColor = Color.FromArgb(185, 28, 28)
            };
            itemAbsent.Click += (s, e) => ApplyMenuAttendance("Vắng");

            var itemPending = new ToolStripMenuItem("Chưa điểm danh")
            {
                ForeColor = Color.FromArgb(180, 83, 9)
            };
            itemPending.Click += (s, e) => ApplyMenuAttendance("Chưa điểm danh");

            _attendanceMenu.Items.AddRange(new ToolStripItem[] { itemPresent, itemAbsent, itemPending });
        }

        private void HookEvents()
        {
            this.Load += async (s, e) => await LoadInitialDataAsync();
            pnlEventList.ClientSizeChanged += (s, e) => LayoutEventCards();
            txtSearch.TextChanged += (s, e) => ApplyParticipantFilter();
            btnRefresh.Click += BtnRefresh_Click;
            btnSaveAttendance.Click += BtnSaveAttendance_Click;
            SetupExportButton();
        }

        // =========================================================================
        // TẢI DỮ LIỆU & CHỌN SỰ KIỆN
        // =========================================================================
        private async Task LoadInitialDataAsync(long? preferredEventId = null)
        {
            try
            {
                var allEventDtos = await _apiService.GetParticipantEventsAsync();
                _globalSummary = allEventDtos.FirstOrDefault(e => e.Id == 0);
                _events = allEventDtos.Where(e => e.Id > 0).ToList();

                pnlCards.Invalidate(true);
                RenderEventCards();

                ParticipantEventDto? target = null;
                if (preferredEventId.HasValue)
                {
                    target = _events.FirstOrDefault(e => e.Id == preferredEventId.Value);
                }
                target ??= _events.FirstOrDefault();

                if (target != null)
                {
                    await SelectEventAsync(target, promptUnsaved: false);
                }
                else
                {
                    _selectedEvent = null;
                    _currentEventParticipants.Clear();
                    _filteredParticipants.Clear();
                    lblSelectedEventTitle.Text = "Chưa có sự kiện nào";
                    lblEventStats.Text = "Tổng: 0  |  Đã điểm danh: 0  |  Vắng: 0  |  Chưa: 0";
                    PopulateGrid();
                    UpdatePendingHint();
                }
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex, "Lỗi tải dữ liệu người tham gia.");
            }
        }

        private void RenderEventCards()
        {
            pnlEventList.SuspendLayout();
            pnlEventList.AutoScrollPosition = Point.Empty;
            foreach (var oldCard in _eventCards)
            {
                pnlEventList.Controls.Remove(oldCard);
                oldCard.Dispose();
            }
            _eventCards.Clear();

            foreach (var ev in _events)
            {
                var card = new EventCardControl(ev);
                card.Clicked += async (s, e) =>
                {
                    if (_selectedEvent != null && _selectedEvent.Id == ev.Id)
                        return;
                    await SelectEventAsync(ev, promptUnsaved: true);
                };

                string timeText = ev.ThoiGianBatDau.HasValue
                    ? ev.ThoiGianBatDau.Value.ToLocalTime().ToString("yyyy-MM-dd HH:mm")
                    : "Chưa có lịch";
                string locationText = string.IsNullOrWhiteSpace(ev.DiaDiem) ? "Chưa cập nhật" : ev.DiaDiem;
                _toolTip.SetToolTip(card,
                    $"{ev.TenSuKien}\nThời gian: {timeText}\nĐịa điểm: {locationText}\n" +
                    $"Đăng ký: {ev.TongSoNguoi} SV (Đã điểm danh: {ev.DaDiemDanh}, Vắng: {ev.Vang}, Chưa: {ev.ChuaDiemDanh})");

                _eventCards.Add(card);
                pnlEventList.Controls.Add(card);
            }

            pnlEventList.ResumeLayout(true);
            LayoutEventCards();
        }

        private void LayoutEventCards()
        {
            if (_isLayingOutCards || _eventCards.Count == 0) return;

            _isLayingOutCards = true;
            try
            {
                int width = Math.Max(180, pnlEventList.ClientSize.Width - pnlEventList.Padding.Horizontal);
                int y = pnlEventList.Padding.Top + pnlEventList.AutoScrollPosition.Y;

                pnlEventList.SuspendLayout();
                foreach (var card in _eventCards)
                {
                    if (card.Location.X != pnlEventList.Padding.Left || card.Location.Y != y)
                        card.Location = new Point(pnlEventList.Padding.Left, y);
                    if (card.Width != width || card.Height != 76)
                        card.Size = new Size(width, 76);
                    y += 76 + 8;
                }
                pnlEventList.ResumeLayout(false);
            }
            finally
            {
                _isLayingOutCards = false;
            }
        }

        private async Task SelectEventAsync(ParticipantEventDto ev, bool promptUnsaved)
        {
            if (promptUnsaved)
            {
                var unsaved = GetModifiedParticipants();
                if (unsaved.Count > 0)
                {
                    var choice = MessageBox.Show(
                        $"Bạn có {unsaved.Count} thay đổi điểm danh chưa lưu cho sự kiện \"{_selectedEvent?.TenSuKien}\".\n\n" +
                        "Bạn có muốn lưu trước khi chuyển sự kiện không?",
                        "Thay đổi chưa lưu",
                        MessageBoxButtons.YesNoCancel,
                        MessageBoxIcon.Question);

                    if (choice == DialogResult.Cancel)
                        return;

                    if (choice == DialogResult.Yes)
                    {
                        bool saved = await SavePendingChangesAsync(reloadAfterSave: false);
                        if (!saved) return;
                    }
                }
            }

            _selectedEvent = ev;
            foreach (var card in _eventCards)
            {
                card.IsSelected = (card.EventData.Id == ev.Id);
            }

            lblSelectedEventTitle.Text = ev.TenSuKien;

            try
            {
                var participants = await _apiService.GetParticipantsByEventAsync(ev.Id);
                foreach (var p in participants)
                {
                    p.OriginalDiemDanh = p.DiemDanh;
                }

                _currentEventParticipants = participants;
                ApplyParticipantFilter();
                UpdateSelectedEventHeaderStats();
                UpdatePendingHint();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex, "Lỗi tải danh sách sinh viên của sự kiện.");
            }
        }

        private void ApplyParticipantFilter()
        {
            string kw = txtSearch.Text.Trim().ToLower();
            if (string.IsNullOrWhiteSpace(kw))
            {
                _filteredParticipants = _currentEventParticipants.ToList();
            }
            else
            {
                _filteredParticipants = _currentEventParticipants.Where(p =>
                    (p.HoTen != null && p.HoTen.ToLower().Contains(kw)) ||
                    (p.MaSinhVien != null && p.MaSinhVien.ToLower().Contains(kw)) ||
                    (p.Email != null && p.Email.ToLower().Contains(kw)) ||
                    (p.SoDienThoai != null && p.SoDienThoai.ToLower().Contains(kw)) ||
                    (p.Lop != null && p.Lop.ToLower().Contains(kw))
                ).ToList();
            }

            PopulateGrid();
        }

        private void PopulateGrid()
        {
            dgvParticipants.Rows.Clear();

            if (_filteredParticipants.Count == 0)
            {
                lblEmptyState.Text = string.IsNullOrWhiteSpace(txtSearch.Text)
                    ? "Chưa có sinh viên nào đăng ký tham gia sự kiện này."
                    : $"Không tìm thấy sinh viên phù hợp với \"{txtSearch.Text.Trim()}\".";
                lblEmptyState.Visible = true;
                return;
            }

            lblEmptyState.Visible = false;
            foreach (var p in _filteredParticipants)
            {
                int rowIndex = dgvParticipants.Rows.Add(
                    p.MaSinhVien,
                    p.HoTen,
                    p.Email,
                    p.SoDienThoai,
                    p.DiemDanh,
                    p.TrangThai,
                    ""
                );
                dgvParticipants.Rows[rowIndex].Tag = p;
            }
        }

        private void UpdateSelectedEventHeaderStats()
        {
            int total = _currentEventParticipants.Count;
            int attended = _currentEventParticipants.Count(p => p.DiemDanh == "Đã điểm danh");
            int absent = _currentEventParticipants.Count(p => p.DiemDanh == "Vắng");
            int pending = _currentEventParticipants.Count(p => p.TrangThai != "Đã hủy" && p.DiemDanh == "Chưa điểm danh");

            lblEventStats.Text = $"Tổng: {total}  |  Đã điểm danh: {attended}  |  Vắng: {absent}  |  Chưa: {pending}";
        }

        private List<ParticipantItemDto> GetModifiedParticipants()
        {
            return _currentEventParticipants
                .Where(p => p.TrangThai != "Đã hủy" && !string.Equals(p.DiemDanh, p.OriginalDiemDanh, StringComparison.Ordinal))
                .ToList();
        }

        private void UpdatePendingHint()
        {
            int changedCount = GetModifiedParticipants().Count;
            if (changedCount > 0)
            {
                lblPendingStatus.Text = $"Có {changedCount} thay đổi điểm danh chưa lưu — bấm \"Lưu điểm danh\" để cập nhật";
                lblPendingStatus.ForeColor = Color.FromArgb(37, 99, 235);
            }
            else
            {
                lblPendingStatus.Text = "Bấm vào cột Điểm danh hoặc biểu tượng ✓ để điểm danh, sau đó bấm Lưu điểm danh";
                lblPendingStatus.ForeColor = Color.FromArgb(100, 116, 139);
            }
            btnSaveAttendance.Invalidate();
        }

        // =========================================================================
        // XỬ LÝ TƯƠNG TÁC TRÊN BẢNG & NÚT BẤM
        // =========================================================================
        private void ApplyMenuAttendance(string newStatus)
        {
            if (_menuTargetParticipant == null) return;
            UpdateRowAttendance(_menuTargetParticipant, newStatus);
            _menuTargetParticipant = null;
        }

        private void UpdateRowAttendance(ParticipantItemDto item, string newStatus)
        {
            if (item.TrangThai == "Đã hủy")
            {
                MessageBox.Show("Sinh viên này đã hủy đăng ký sự kiện, không thể điểm danh!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            item.DiemDanh = newStatus;
            dgvParticipants.Invalidate();
            UpdateSelectedEventHeaderStats();
            UpdatePendingHint();
        }

        private void DgvParticipants_CellMouseClick(object? sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var item = dgvParticipants.Rows[e.RowIndex].Tag as ParticipantItemDto;
            if (item == null) return;

            if (e.ColumnIndex == colDiemDanh.Index)
            {
                if (item.TrangThai == "Đã hủy")
                {
                    MessageBox.Show("Sinh viên này đã hủy đăng ký sự kiện, không thể điểm danh!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _menuTargetParticipant = item;
                var cellRect = dgvParticipants.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, false);
                _attendanceMenu.Show(dgvParticipants, new Point(cellRect.Left + 8, cellRect.Bottom - 6));
                return;
            }

            if (e.ColumnIndex == colThaoTac.Index)
            {
                if (e.X >= 2 && e.X < 34)
                {
                    ShowParticipantDetails(item);
                }
                else if (e.X >= 34 && e.X < 66)
                {
                    string nextStatus = item.DiemDanh switch
                    {
                        "Chưa điểm danh" => "Đã điểm danh",
                        "Đã điểm danh" => "Vắng",
                        _ => "Chưa điểm danh"
                    };
                    UpdateRowAttendance(item, nextStatus);
                }
            }
        }

        private void DgvParticipants_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (e.ColumnIndex == colDiemDanh.Index || e.ColumnIndex == colThaoTac.Index) return;

            if (dgvParticipants.Rows[e.RowIndex].Tag is ParticipantItemDto item)
            {
                ShowParticipantDetails(item);
            }
        }

        private void DgvParticipants_CellMouseMove(object? sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                if (_hoveredRowIndex != -1)
                {
                    _hoveredRowIndex = -1;
                    _hoveredActionBtn = 0;
                    dgvParticipants.Cursor = Cursors.Default;
                }
                return;
            }

            if (e.ColumnIndex == colDiemDanh.Index)
            {
                var item = dgvParticipants.Rows[e.RowIndex].Tag as ParticipantItemDto;
                dgvParticipants.Cursor = item?.TrangThai == "Đã hủy" ? Cursors.Default : Cursors.Hand;
                _hoveredRowIndex = e.RowIndex;
                _hoveredActionBtn = 0;
            }
            else if (e.ColumnIndex == colThaoTac.Index)
            {
                int btn = (e.X >= 2 && e.X < 34) ? 1 : (e.X >= 34 && e.X < 66 ? 2 : 0);
                dgvParticipants.Cursor = btn > 0 ? Cursors.Hand : Cursors.Default;
                if (_hoveredRowIndex != e.RowIndex || _hoveredActionBtn != btn)
                {
                    _hoveredRowIndex = e.RowIndex;
                    _hoveredActionBtn = btn;
                    dgvParticipants.InvalidateCell(e.ColumnIndex, e.RowIndex);
                }
            }
            else
            {
                dgvParticipants.Cursor = Cursors.Default;
                if (_hoveredActionBtn != 0)
                {
                    _hoveredActionBtn = 0;
                    dgvParticipants.InvalidateRow(e.RowIndex);
                }
            }
        }

        private static void ShowParticipantDetails(ParticipantItemDto item)
        {
            string registeredDate = item.NgayDangKy.HasValue
                ? item.NgayDangKy.Value.ToLocalTime().ToString("dd/MM/yyyy HH:mm")
                : "Chưa cập nhật";

            string info =
                $"Sự kiện: {item.TenSuKien}\n" +
                $"Mã sinh viên: {item.MaSinhVien}\n" +
                $"Họ và tên: {item.HoTen}\n" +
                $"Lớp: {(string.IsNullOrWhiteSpace(item.Lop) ? "Chưa cập nhật" : item.Lop)}\n" +
                $"Email: {(string.IsNullOrWhiteSpace(item.Email) ? "Chưa cập nhật" : item.Email)}\n" +
                $"Số điện thoại: {(string.IsNullOrWhiteSpace(item.SoDienThoai) ? "Chưa cập nhật" : item.SoDienThoai)}\n" +
                $"Ngày đăng ký: {registeredDate}\n" +
                $"Trạng thái: {item.TrangThai}\n" +
                $"Điểm danh: {item.DiemDanh}";

            MessageBox.Show(info, "Chi tiết sinh viên tham gia", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private async void BtnRefresh_Click(object? sender, EventArgs e)
        {
            var unsaved = GetModifiedParticipants();
            if (unsaved.Count > 0)
            {
                var confirm = MessageBox.Show(
                    $"Bạn có {unsaved.Count} thay đổi điểm danh chưa lưu.\nLàm mới sẽ hủy các thay đổi chưa lưu. Tiếp tục?",
                    "Xác nhận làm mới",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirm != DialogResult.Yes) return;
            }

            long? keepEventId = _selectedEvent?.Id;
            await LoadInitialDataAsync(keepEventId);
        }

        private async void BtnSaveAttendance_Click(object? sender, EventArgs e)
        {
            await SavePendingChangesAsync(reloadAfterSave: true);
        }

        private async Task<bool> SavePendingChangesAsync(bool reloadAfterSave)
        {
            if (_isSaving) return false;

            var changed = GetModifiedParticipants();
            if (changed.Count == 0)
            {
                MessageBox.Show("Không có thay đổi điểm danh nào cần lưu.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return true;
            }

            _isSaving = true;
            btnSaveAttendance.Enabled = false;
            btnSaveAttendance.Invalidate();

            try
            {
                var payload = changed.Select(p => new UpdateAttendanceItemDto
                {
                    DangKyId = p.DangKyId,
                    DiemDanh = p.DiemDanh
                }).ToList();

                var (success, msg, _) = await _apiService.UpdateParticipantAttendanceBatchAsync(payload);
                if (!success)
                {
                    MessageBox.Show("Lưu điểm danh thất bại: " + msg, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                foreach (var p in changed)
                {
                    p.OriginalDiemDanh = p.DiemDanh;
                }

                if (reloadAfterSave)
                {
                    long? keepEventId = _selectedEvent?.Id;
                    await LoadInitialDataAsync(keepEventId);
                }

                MessageBox.Show(msg, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return true;
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
                return false;
            }
            finally
            {
                _isSaving = false;
                btnSaveAttendance.Enabled = true;
                UpdatePendingHint();
            }
        }
    }
}
