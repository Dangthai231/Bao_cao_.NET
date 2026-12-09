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
        private enum KpiIconKind
        {
            Calendar,
            Users,
            CheckCircle,
            Clock
        }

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

        private void SetupCustomPainting()
        {
            // 4 KPI Cards
            SetupKpiCard(cardTotalEvents, KpiIconKind.Calendar, "Tổng sự kiện",
                () => _events.Count.ToString(),
                Color.FromArgb(239, 246, 255), Color.FromArgb(37, 99, 235));

            SetupKpiCard(cardTotalParticipants, KpiIconKind.Users, "Tổng người tham gia",
                () => (_globalSummary?.TongSoNguoi ?? 0).ToString(),
                Color.FromArgb(236, 253, 245), Color.FromArgb(22, 163, 74));

            SetupKpiCard(cardAttended, KpiIconKind.CheckCircle, "Đã điểm danh",
                () => (_globalSummary?.DaDiemDanh ?? 0).ToString(),
                Color.FromArgb(240, 253, 250), Color.FromArgb(13, 148, 136));

            SetupKpiCard(cardNotCheckedIn, KpiIconKind.Clock, "Chưa điểm danh",
                () => (_globalSummary?.ChuaDiemDanh ?? 0).ToString(),
                Color.FromArgb(254, 249, 195), Color.FromArgb(217, 119, 6));

            // Master-Detail Outer Cards
            pnlEventsCard.Paint += (s, e) => DrawRoundedCard(pnlEventsCard, e, 10);
            pnlParticipantsCard.Paint += (s, e) => DrawRoundedCard(pnlParticipantsCard, e, 10);

            // Divider lines in Right Card
            pnlRightHeader.Paint += (s, e) =>
            {
                using var pen = new Pen(Color.FromArgb(241, 245, 249), 1);
                e.Graphics.DrawLine(pen, 0, pnlRightHeader.Height - 1, pnlRightHeader.Width, pnlRightHeader.Height - 1);
            };

            pnlRightFooter.Paint += (s, e) =>
            {
                using var pen = new Pen(Color.FromArgb(241, 245, 249), 1);
                e.Graphics.DrawLine(pen, 0, 0, pnlRightFooter.Width, 0);
            };

            // Search box with rounded border & magnifying glass
            pnlSearchBox.Paint += PnlSearchBox_Paint;
            pnlSearchBox.Click += (s, e) => txtSearch.Focus();
            txtSearch.GotFocus += (s, e) => pnlSearchBox.Invalidate();
            txtSearch.LostFocus += (s, e) => pnlSearchBox.Invalidate();

            // Custom-painted Refresh & Save buttons for crisp vector icons
            btnRefresh.Paint += BtnRefresh_Paint;
            btnRefresh.MouseEnter += (s, e) => { _isRefreshHovered = true; btnRefresh.Invalidate(); };
            btnRefresh.MouseLeave += (s, e) => { _isRefreshHovered = false; btnRefresh.Invalidate(); };

            btnSaveAttendance.Paint += BtnSaveAttendance_Paint;
            btnSaveAttendance.MouseEnter += (s, e) => { _isSaveHovered = true; btnSaveAttendance.Invalidate(); };
            btnSaveAttendance.MouseLeave += (s, e) => { _isSaveHovered = false; btnSaveAttendance.Invalidate(); };

            // Grid custom rendering
            dgvParticipants.CellPainting += DgvParticipants_CellPainting;
            dgvParticipants.CellMouseClick += DgvParticipants_CellMouseClick;
            dgvParticipants.CellDoubleClick += DgvParticipants_CellDoubleClick;
            dgvParticipants.CellMouseMove += DgvParticipants_CellMouseMove;
            dgvParticipants.CellMouseLeave += (s, e) =>
            {
                _hoveredRowIndex = -1;
                _hoveredActionBtn = 0;
                dgvParticipants.Cursor = Cursors.Default;
            };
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
        // XUẤT DANH SÁCH NGƯỜI THAM GIA (Excel)
        // =========================================================================
        private readonly Button btnExport = new Button();

        private void SetupExportButton()
        {
            btnExport.Text = "Xuất Excel";
            btnExport.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnExport.Size = new Size(110, 38);
            btnExport.Location = new Point(btnSaveAttendance.Left - btnExport.Width - 10, btnSaveAttendance.Top);
            btnExport.FlatStyle = FlatStyle.Flat;
            btnExport.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnExport.BackColor = Color.White;
            btnExport.ForeColor = Color.FromArgb(51, 65, 85);
            btnExport.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            btnExport.Cursor = Cursors.Hand;
            btnExport.UseVisualStyleBackColor = false;
            btnExport.Click += BtnExport_Click;
            pnlRightFooter.Controls.Add(btnExport);
            lblPendingStatus.Width = Math.Max(120, btnExport.Left - lblPendingStatus.Left - 8);
            _toolTip.SetToolTip(btnExport, "Xuất danh sách sinh viên của sự kiện đang chọn ra file Excel");
        }

        private void BtnExport_Click(object? sender, EventArgs e)
        {
            if (_selectedEvent == null)
            {
                MessageBox.Show("Vui lòng chọn một sự kiện trước khi xuất danh sách.", "Xuất danh sách",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (_currentEventParticipants.Count == 0)
            {
                MessageBox.Show("Sự kiện này chưa có sinh viên đăng ký.", "Xuất danh sách",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (GetModifiedParticipants().Count > 0 &&
                MessageBox.Show("Có thay đổi điểm danh chưa lưu. File xuất ra sẽ dùng dữ liệu đang hiển thị (gồm cả thay đổi chưa lưu).\n\nTiếp tục?",
                    "Xuất danh sách", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            string safeName = string.Concat(_selectedEvent.TenSuKien.Split(System.IO.Path.GetInvalidFileNameChars()));
            using var dialog = new SaveFileDialog
            {
                Filter = "Excel (*.xlsx)|*.xlsx",
                FileName = $"DanhSach_{(safeName.Length > 60 ? safeName[..60] : safeName)}_{DateTime.Now:yyyyMMdd}.xlsx"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                ExportToExcel(dialog.FileName);
                MessageBox.Show($"Đã xuất {_currentEventParticipants.Count} sinh viên ra file:\n{dialog.FileName}", "Xuất danh sách",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không xuất được file: " + ex.Message, "Xuất danh sách", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>Ghi danh sách sinh viên của sự kiện đang chọn ra file Excel</summary>
        internal void ExportToExcel(string fileName)
        {
            if (_selectedEvent == null) throw new InvalidOperationException("Chưa chọn sự kiện.");
            {
                using var workbook = new ClosedXML.Excel.XLWorkbook();
                var ws = workbook.Worksheets.Add("Danh sách");
                ws.Cell(1, 1).Value = "DANH SÁCH SINH VIÊN THAM GIA SỰ KIỆN";
                ws.Cell(2, 1).Value = $"Sự kiện: {_selectedEvent.TenSuKien}";
                ws.Cell(3, 1).Value = $"Địa điểm: {_selectedEvent.DiaDiem}   Thời gian: {_selectedEvent.ThoiGianBatDau:dd/MM/yyyy HH:mm}";
                ws.Cell(1, 1).Style.Font.Bold = true;
                ws.Cell(1, 1).Style.Font.FontSize = 14;

                string[] headers = { "STT", "Mã SV", "Họ tên", "Lớp", "Email", "Số điện thoại", "Ngày đăng ký", "Trạng thái", "Điểm danh" };
                const int headerRow = 5;
                for (int c = 0; c < headers.Length; c++)
                    ws.Cell(headerRow, c + 1).Value = headers[c];
                var header = ws.Range(headerRow, 1, headerRow, headers.Length);
                header.Style.Font.Bold = true;
                header.Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.FromArgb(226, 232, 240);

                int row = headerRow + 1;
                foreach (var p in _currentEventParticipants)
                {
                    ws.Cell(row, 1).Value = row - headerRow;
                    ws.Cell(row, 2).Value = p.MaSinhVien;
                    ws.Cell(row, 3).Value = p.HoTen;
                    ws.Cell(row, 4).Value = p.Lop;
                    ws.Cell(row, 5).Value = p.Email;
                    ws.Cell(row, 6).Value = p.SoDienThoai;
                    ws.Cell(row, 7).Value = p.NgayDangKy?.ToString("dd/MM/yyyy HH:mm") ?? "";
                    ws.Cell(row, 8).Value = p.TrangThai;
                    ws.Cell(row, 9).Value = p.DiemDanh;
                    row++;
                }
                var table = ws.Range(headerRow, 1, row - 1, headers.Length);
                table.Style.Border.OutsideBorder = ClosedXML.Excel.XLBorderStyleValues.Thin;
                table.Style.Border.InsideBorder = ClosedXML.Excel.XLBorderStyleValues.Thin;

                var active = _currentEventParticipants.Where(p => p.TrangThai != "Đã hủy").ToList();
                ws.Cell(row + 1, 1).Value = $"Tổng đăng ký: {active.Count}   Có mặt: {active.Count(p => p.DiemDanh == "Đã điểm danh")}   "
                    + $"Vắng: {active.Count(p => p.DiemDanh == "Vắng")}   Chưa điểm danh: {active.Count(p => p.DiemDanh == "Chưa điểm danh")}";
                ws.Columns().AdjustToContents(headerRow, row);

                workbook.SaveAs(fileName);
            }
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

        // =========================================================================
        // CUSTOM PAINTING (KPI CARDS, SEARCH, BUTTONS, DATAGRIDVIEW)
        // =========================================================================
        private void SetupKpiCard(Panel card, KpiIconKind iconKind, string title, Func<string> getValue, Color circleBg, Color iconColor)
        {
            card.BackColor = Color.White;
            card.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                var rect = new Rectangle(0, 0, card.Width - 1, card.Height - 1);
                using var bgBrush = new SolidBrush(Color.White);
                using var cardPath = UiHelper.RoundedRect(rect, 10);
                e.Graphics.FillPath(bgBrush, cardPath);
                using var borderPen = new Pen(Color.FromArgb(226, 232, 240), 1);
                e.Graphics.DrawPath(borderPen, cardPath);

                int circleSize = 40;
                int circleX = 16;
                int circleY = (card.Height - circleSize) / 2;
                using var circleBrush = new SolidBrush(circleBg);
                e.Graphics.FillEllipse(circleBrush, circleX, circleY, circleSize, circleSize);

                DrawKpiVectorIcon(e.Graphics, iconKind, iconColor, new Rectangle(circleX, circleY, circleSize, circleSize));

                int textX = circleX + circleSize + 14;
                using var titleFont = new Font("Segoe UI", 8.5F);
                using var titleBrush = new SolidBrush(Color.FromArgb(100, 116, 139));
                e.Graphics.DrawString(title, titleFont, titleBrush, new PointF(textX, 14));

                using var valFont = new Font("Segoe UI", 15.5F, FontStyle.Bold);
                using var valBrush = new SolidBrush(Color.FromArgb(15, 23, 42));
                e.Graphics.DrawString(getValue(), valFont, valBrush, new PointF(textX, 32));
            };
        }

        private static void DrawKpiVectorIcon(Graphics g, KpiIconKind kind, Color color, Rectangle circle)
        {
            int cx = circle.X + circle.Width / 2;
            int cy = circle.Y + circle.Height / 2;
            using var pen = new Pen(color, 1.7F) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };

            switch (kind)
            {
                case KpiIconKind.Calendar:
                    g.DrawRoundedRectangle(pen, new Rectangle(cx - 8, cy - 6, 16, 14), 2);
                    g.DrawLine(pen, cx - 4, cy - 9, cx - 4, cy - 4);
                    g.DrawLine(pen, cx + 4, cy - 9, cx + 4, cy - 4);
                    g.DrawLine(pen, cx - 8, cy - 1, cx + 8, cy - 1);
                    break;

                case KpiIconKind.Users:
                    g.DrawEllipse(pen, cx - 6, cy - 7, 6, 6);
                    g.DrawArc(pen, cx - 9, cy + 1, 12, 8, 190, 160);
                    g.DrawEllipse(pen, cx + 1, cy - 6, 5, 5);
                    g.DrawArc(pen, cx + 1, cy + 2, 8, 7, 210, 130);
                    break;

                case KpiIconKind.CheckCircle:
                    g.DrawEllipse(pen, cx - 8, cy - 8, 16, 16);
                    g.DrawLines(pen, new[] { new Point(cx - 4, cy), new Point(cx - 1, cy + 3), new Point(cx + 5, cy - 3) });
                    break;

                case KpiIconKind.Clock:
                    g.DrawEllipse(pen, cx - 8, cy - 8, 16, 16);
                    g.DrawLines(pen, new[] { new Point(cx, cy - 4), new Point(cx, cy), new Point(cx + 3, cy + 2) });
                    break;
            }
        }

        private void PnlSearchBox_Paint(object? sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new Rectangle(0, 0, pnlSearchBox.Width - 1, pnlSearchBox.Height - 1);
            Color borderColor = txtSearch.Focused ? Color.FromArgb(59, 130, 246) : Color.FromArgb(203, 213, 225);

            using var path = UiHelper.RoundedRect(rect, 8);
            using var bgBrush = new SolidBrush(Color.White);
            e.Graphics.FillPath(bgBrush, path);
            using var pen = new Pen(borderColor, 1);
            e.Graphics.DrawPath(pen, path);

            // Magnifying glass vector icon
            using var iconPen = new Pen(Color.FromArgb(148, 163, 184), 1.5F) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            e.Graphics.DrawEllipse(iconPen, 10, 10, 10, 10);
            e.Graphics.DrawLine(iconPen, 19, 19, 23, 23);
        }

        private void BtnRefresh_Paint(object? sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new Rectangle(0, 0, btnRefresh.Width - 1, btnRefresh.Height - 1);
            Color bg = _isRefreshHovered ? Color.FromArgb(248, 250, 252) : Color.White;
            Color border = _isRefreshHovered ? Color.FromArgb(148, 163, 184) : Color.FromArgb(203, 213, 225);

            using var path = UiHelper.RoundedRect(rect, 8);
            using var bgBrush = new SolidBrush(bg);
            e.Graphics.FillPath(bgBrush, path);
            using var pen = new Pen(border, 1);
            e.Graphics.DrawPath(pen, path);

            // Refresh circular arrow icon
            using var iconPen = new Pen(Color.FromArgb(51, 65, 85), 1.5F) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            e.Graphics.DrawArc(iconPen, 13, 11, 12, 12, 35, 290);
            e.Graphics.DrawLine(iconPen, 23, 11, 25, 14);
            e.Graphics.DrawLine(iconPen, 25, 14, 21, 14);

            TextRenderer.DrawText(e.Graphics, "Làm mới", btnRefresh.Font,
                new Rectangle(26, 0, btnRefresh.Width - 30, btnRefresh.Height),
                Color.FromArgb(51, 65, 85),
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
        }

        private void BtnSaveAttendance_Paint(object? sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new Rectangle(0, 0, btnSaveAttendance.Width - 1, btnSaveAttendance.Height - 1);
            Color bg = _isSaving
                ? Color.FromArgb(147, 197, 253)
                : (_isSaveHovered ? Color.FromArgb(29, 78, 216) : Color.FromArgb(37, 99, 235));

            using var path = UiHelper.RoundedRect(rect, 8);
            using var bgBrush = new SolidBrush(bg);
            e.Graphics.FillPath(bgBrush, path);

            int pendingCount = GetModifiedParticipants().Count;
            string label = _isSaving
                ? "Đang lưu..."
                : (pendingCount > 0 ? $"Lưu điểm danh ({pendingCount})" : "Lưu điểm danh");

            // White dot badge + label centered cleanly
            using var dotBrush = new SolidBrush(Color.White);
            int dotX = pendingCount > 0 ? 14 : 22;
            e.Graphics.FillEllipse(dotBrush, dotX, (btnSaveAttendance.Height - 7) / 2, 7, 7);

            TextRenderer.DrawText(e.Graphics, label, btnSaveAttendance.Font,
                new Rectangle(dotX + 10, 0, btnSaveAttendance.Width - dotX - 16, btnSaveAttendance.Height),
                Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
        }

        private void DgvParticipants_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Graphics == null) return;

            var item = dgvParticipants.Rows[e.RowIndex].Tag as ParticipantItemDto;
            if (item == null) return;

            e.PaintBackground(e.CellBounds, true);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Font cellFont = e.CellStyle?.Font ?? dgvParticipants.Font;
            var textBounds = new Rectangle(e.CellBounds.X + 5, e.CellBounds.Y, e.CellBounds.Width - 7, e.CellBounds.Height);
            var textFlags = TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;

            if (e.ColumnIndex == colMaSv.Index)
            {
                TextRenderer.DrawText(e.Graphics, item.MaSinhVien, cellFont, textBounds,
                    Color.FromArgb(71, 85, 105), textFlags);
                e.Handled = true;
            }
            else if (e.ColumnIndex == colHoTen.Index)
            {
                TextRenderer.DrawText(e.Graphics, item.HoTen, cellFont, textBounds,
                    Color.FromArgb(15, 23, 42), textFlags);
                e.Handled = true;
            }
            else if (e.ColumnIndex == colEmail.Index)
            {
                TextRenderer.DrawText(e.Graphics, item.Email, cellFont, textBounds,
                    Color.FromArgb(71, 85, 105), textFlags);
                e.Handled = true;
            }
            else if (e.ColumnIndex == colSoDienThoai.Index)
            {
                TextRenderer.DrawText(e.Graphics, item.SoDienThoai, cellFont, textBounds,
                    Color.FromArgb(71, 85, 105), textFlags);
                e.Handled = true;
            }
            else if (e.ColumnIndex == colDiemDanh.Index)
            {
                bool isCancelled = item.TrangThai == "Đã hủy";
                bool isModified = !isCancelled && !string.Equals(item.DiemDanh, item.OriginalDiemDanh, StringComparison.Ordinal);

                Color bg, fg, dotColor;
                if (isCancelled)
                {
                    bg = Color.FromArgb(241, 245, 249);
                    dotColor = Color.FromArgb(148, 163, 184);
                    fg = Color.FromArgb(100, 116, 139);
                }
                else if (item.DiemDanh == "Đã điểm danh")
                {
                    bg = Color.FromArgb(220, 252, 231);
                    dotColor = Color.FromArgb(22, 163, 74);
                    fg = Color.FromArgb(21, 128, 61);
                }
                else if (item.DiemDanh == "Vắng")
                {
                    bg = Color.FromArgb(254, 226, 226);
                    dotColor = Color.FromArgb(220, 38, 38);
                    fg = Color.FromArgb(185, 28, 28);
                }
                else
                {
                    bg = Color.FromArgb(254, 243, 199);
                    dotColor = Color.FromArgb(217, 119, 6);
                    fg = Color.FromArgb(180, 83, 9);
                }

                using var pillFont = new Font("Segoe UI", 8F, FontStyle.Bold);
                Size measured = TextRenderer.MeasureText(item.DiemDanh, pillFont, Size.Empty, TextFormatFlags.NoPadding);
                int arrowSpace = isCancelled ? 6 : 15;
                int pillW = Math.Min(e.CellBounds.Width - 6, measured.Width + 22 + arrowSpace);
                int pillH = 24;
                int pillX = e.CellBounds.X + 3;
                int pillY = e.CellBounds.Y + (e.CellBounds.Height - pillH) / 2;

                var pillRect = new Rectangle(pillX, pillY, pillW, pillH);
                using var pillPath = UiHelper.RoundedRect(pillRect, 12);
                using var bgBrush = new SolidBrush(bg);
                e.Graphics.FillPath(bgBrush, pillPath);

                if (isModified)
                {
                    using var modPen = new Pen(Color.FromArgb(59, 130, 246), 1.4F);
                    e.Graphics.DrawPath(modPen, pillPath);
                }

                using var dotBrush = new SolidBrush(dotColor);
                e.Graphics.FillEllipse(dotBrush, pillX + 8, pillY + (pillH - 6) / 2, 6, 6);

                var labelRect = new Rectangle(pillX + 18, pillY, pillW - 18 - (isCancelled ? 5 : 14), pillH);
                TextRenderer.DrawText(e.Graphics, item.DiemDanh, pillFont, labelRect, fg,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);

                if (!isCancelled)
                {
                    int ax = pillRect.Right - 9;
                    int ay = pillY + pillH / 2 - 1;
                    using var arrowPen = new Pen(fg, 1.3F) { StartCap = LineCap.Round, EndCap = LineCap.Round };
                    e.Graphics.DrawLines(arrowPen, new[] { new Point(ax - 3, ay), new Point(ax, ay + 3), new Point(ax + 3, ay) });
                }

                e.Handled = true;
            }
            else if (e.ColumnIndex == colTrangThai.Index)
            {
                bool isCancelled = item.TrangThai == "Đã hủy";
                Color bg = isCancelled ? Color.FromArgb(254, 242, 242) : Color.FromArgb(241, 245, 249);
                Color fg = isCancelled ? Color.FromArgb(185, 28, 28) : Color.FromArgb(71, 85, 105);

                using var badgeFont = new Font("Segoe UI", 8F, FontStyle.Regular);
                Size measured = TextRenderer.MeasureText(item.TrangThai, badgeFont, Size.Empty, TextFormatFlags.NoPadding);
                int pillW = Math.Min(e.CellBounds.Width - 6, measured.Width + 18);
                int pillH = 24;
                int pillX = e.CellBounds.X + 3;
                int pillY = e.CellBounds.Y + (e.CellBounds.Height - pillH) / 2;

                var pillRect = new Rectangle(pillX, pillY, pillW, pillH);
                using var path = UiHelper.RoundedRect(pillRect, 12);
                using var brush = new SolidBrush(bg);
                e.Graphics.FillPath(brush, path);

                TextRenderer.DrawText(e.Graphics, item.TrangThai, badgeFont, pillRect, fg,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);

                e.Handled = true;
            }
            else if (e.ColumnIndex == colThaoTac.Index)
            {
                bool rowHovered = (_hoveredRowIndex == e.RowIndex);
                int centerY = e.CellBounds.Y + e.CellBounds.Height / 2;

                // Button 1: Eye icon (Xem chi tiết)
                int eyeCx = e.CellBounds.X + 18;
                if (rowHovered && _hoveredActionBtn == 1)
                {
                    using var hoverBrush = new SolidBrush(Color.FromArgb(239, 246, 255));
                    e.Graphics.FillEllipse(hoverBrush, eyeCx - 12, centerY - 12, 24, 24);
                }
                Color eyeColor = (rowHovered && _hoveredActionBtn == 1)
                    ? Color.FromArgb(37, 99, 235)
                    : Color.FromArgb(100, 116, 139);
                DrawEyeIcon(e.Graphics, eyeCx, centerY, eyeColor);

                // Button 2: Checkmark icon (Chuyển trạng thái điểm danh)
                int chkCx = e.CellBounds.X + 46;
                bool isCancelled = item.TrangThai == "Đã hủy";
                if (!isCancelled && rowHovered && _hoveredActionBtn == 2)
                {
                    using var hoverBrush = new SolidBrush(Color.FromArgb(240, 253, 244));
                    e.Graphics.FillEllipse(hoverBrush, chkCx - 12, centerY - 12, 24, 24);
                }
                Color chkColor = isCancelled
                    ? Color.FromArgb(203, 213, 225)
                    : (item.DiemDanh == "Đã điểm danh"
                        ? Color.FromArgb(22, 163, 74)
                        : ((rowHovered && _hoveredActionBtn == 2) ? Color.FromArgb(22, 163, 74) : Color.FromArgb(100, 116, 139)));
                DrawCheckIcon(e.Graphics, chkCx, centerY, chkColor);

                e.Handled = true;
            }
        }

        private static void DrawEyeIcon(Graphics g, int cx, int cy, Color color)
        {
            using var pen = new Pen(color, 1.5F) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            g.DrawArc(pen, cx - 8, cy - 5, 16, 10, 180, 180);
            g.DrawArc(pen, cx - 8, cy - 5, 16, 10, 0, 180);
            g.DrawEllipse(pen, cx - 2, cy - 2, 4, 4);
        }

        private static void DrawCheckIcon(Graphics g, int cx, int cy, Color color)
        {
            using var pen = new Pen(color, 1.7F) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
            g.DrawLines(pen, new[]
            {
                new Point(cx - 5, cy),
                new Point(cx - 1, cy + 4),
                new Point(cx + 6, cy - 4)
            });
        }

        private static void DrawRoundedCard(Panel panel, PaintEventArgs e, int radius)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);
            using var path = UiHelper.RoundedRect(rect, radius);
            using var bgBrush = new SolidBrush(Color.White);
            e.Graphics.FillPath(bgBrush, path);
            using var pen = new Pen(Color.FromArgb(226, 232, 240), 1);
            e.Graphics.DrawPath(pen, path);
        }


        // =========================================================================
        // CARD SỰ KIỆN BÊN TRÁI (MASTER ITEM)
        // =========================================================================
        private sealed class EventCardControl : Control
        {
            public ParticipantEventDto EventData { get; }
            private bool _isSelected;
            private bool _isHovered;

            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public bool IsSelected
            {
                get => _isSelected;
                set
                {
                    if (_isSelected != value)
                    {
                        _isSelected = value;
                        Invalidate();
                    }
                }
            }

            public event EventHandler? Clicked;

            public EventCardControl(ParticipantEventDto eventData)
            {
                EventData = eventData;
                SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
                Cursor = Cursors.Hand;
                BackColor = Color.White;
            }

            protected override void OnMouseEnter(EventArgs e)
            {
                base.OnMouseEnter(e);
                _isHovered = true;
                Invalidate();
            }

            protected override void OnMouseLeave(EventArgs e)
            {
                base.OnMouseLeave(e);
                _isHovered = false;
                Invalidate();
            }

            protected override void OnClick(EventArgs e)
            {
                base.OnClick(e);
                Clicked?.Invoke(this, EventArgs.Empty);
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                var rect = new Rectangle(0, 0, Width - 1, Height - 1);
                Color bg = _isSelected
                    ? Color.FromArgb(239, 246, 255)
                    : (_isHovered ? Color.FromArgb(248, 250, 252) : Color.White);
                Color border = _isSelected
                    ? Color.FromArgb(59, 130, 246)
                    : (_isHovered ? Color.FromArgb(203, 213, 225) : Color.FromArgb(226, 232, 240));
                float borderWidth = _isSelected ? 1.5F : 1F;

                using var path = UiHelper.RoundedRect(rect, 8);
                using var bgBrush = new SolidBrush(bg);
                e.Graphics.FillPath(bgBrush, path);
                using var borderPen = new Pen(border, borderWidth);
                e.Graphics.DrawPath(borderPen, path);

                // Line 1: Event title
                using var titleFont = new Font("Segoe UI", 9.25F, FontStyle.Bold);
                var titleRect = new Rectangle(12, 9, Width - 24, 20);
                TextRenderer.DrawText(e.Graphics, EventData.TenSuKien, titleFont, titleRect,
                    Color.FromArgb(15, 23, 42),
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

                // Line 2: Clock icon + time + participant count badge
                Color metaColor = Color.FromArgb(100, 116, 139);
                using var metaFont = new Font("Segoe UI", 8.25F);
                using var iconPen = new Pen(metaColor, 1.2F);

                // Clock icon at (13, 33)
                e.Graphics.DrawEllipse(iconPen, 13, 34, 10, 10);
                e.Graphics.DrawLines(iconPen, new[] { new Point(18, 36), new Point(18, 39), new Point(20, 40) });

                string timeStr = EventData.ThoiGianBatDau.HasValue
                    ? EventData.ThoiGianBatDau.Value.ToLocalTime().ToString("yyyy-MM-dd HH:mm")
                    : "Chưa có lịch";
                var timeRect = new Rectangle(27, 31, Width - 82, 16);
                TextRenderer.DrawText(e.Graphics, timeStr, metaFont, timeRect, metaColor,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

                string countStr = $"{EventData.TongSoNguoi} SV";
                Color countColor = _isSelected ? Color.FromArgb(37, 99, 235) : Color.FromArgb(100, 116, 139);
                using var countFont = new Font("Segoe UI", 8F, FontStyle.Bold);
                var countRect = new Rectangle(Width - 58, 31, 46, 16);
                TextRenderer.DrawText(e.Graphics, countStr, countFont, countRect, countColor,
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);

                // Line 3: Map pin icon + location
                e.Graphics.DrawEllipse(iconPen, 14, 52, 8, 8);
                e.Graphics.DrawLine(iconPen, 18, 60, 18, 63);
                string locStr = string.IsNullOrWhiteSpace(EventData.DiaDiem) ? "Chưa cập nhật" : EventData.DiaDiem;
                var locRect = new Rectangle(27, 50, Width - 39, 16);
                TextRenderer.DrawText(e.Graphics, locStr, metaFont, locRect, metaColor,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            }
        }
    }

    internal static class GraphicsExtensions
    {
        public static void DrawRoundedRectangle(this Graphics g, Pen pen, Rectangle rect, int radius)
        {
            using var path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            g.DrawPath(pen, path);
        }
    }
}
