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
            SetupKpiCard(cardTotalEvents, "Tổng sự kiện", () => _events.Count.ToString());
            SetupKpiCard(cardTotalParticipants, "Tổng người tham gia", () => (_globalSummary?.TongSoNguoi ?? 0).ToString());
            SetupKpiCard(cardAttended, "Đã điểm danh", () => (_globalSummary?.DaDiemDanh ?? 0).ToString());
            SetupKpiCard(cardNotCheckedIn, "Chưa điểm danh", () => (_globalSummary?.ChuaDiemDanh ?? 0).ToString());

            // Master-Detail Outer Cards
            pnlEventsCard.Paint += (s, e) => DrawFlatBorder(pnlEventsCard, e);
            pnlParticipantsCard.Paint += (s, e) => DrawFlatBorder(pnlParticipantsCard, e);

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

            // Ô tìm kiếm viền phẳng + kính lúp
            pnlSearchBox.Paint += PnlSearchBox_Paint;
            pnlSearchBox.Click += (s, e) => txtSearch.Focus();
            txtSearch.GotFocus += (s, e) => pnlSearchBox.Invalidate();
            txtSearch.LostFocus += (s, e) => pnlSearchBox.Invalidate();

            SetupFlatButtons();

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
            UpdateSaveButtonText();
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
            UpdateSaveButtonText();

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
        // VẼ GIAO DIỆN PHẲNG (Ô SỐ LIỆU, KHUNG, LƯỚI)
        // Font dùng chung để không tạo Font mới mỗi lần vẽ.
        // =========================================================================
        private static readonly Color BorderColor = Color.FromArgb(226, 232, 240);
        private static readonly Font KpiTitleFont = new Font("Segoe UI", 8.5F);
        private static readonly Font KpiValueFont = new Font("Segoe UI", 15.5F, FontStyle.Bold);
        private static readonly Font StatusFont = new Font("Segoe UI", 8.5F, FontStyle.Bold);

        private void SetupKpiCard(Panel card, string title, Func<string> getValue)
        {
            card.BackColor = Color.White;
            card.Paint += (s, e) =>
            {
                DrawFlatBorder(card, e);
                TextRenderer.DrawText(e.Graphics, title, KpiTitleFont, new Point(16, 12), Color.FromArgb(100, 116, 139));
                TextRenderer.DrawText(e.Graphics, getValue(), KpiValueFont, new Point(14, 30), Color.FromArgb(15, 23, 42));
            };
        }

        private static void DrawFlatBorder(Control control, PaintEventArgs e)
        {
            using var pen = new Pen(BorderColor, 1);
            e.Graphics.DrawRectangle(pen, 0, 0, control.Width - 1, control.Height - 1);
        }

        private void PnlSearchBox_Paint(object? sender, PaintEventArgs e)
        {
            Color borderColor = txtSearch.Focused ? Color.FromArgb(59, 130, 246) : Color.FromArgb(203, 213, 225);
            using var pen = new Pen(borderColor, 1);
            e.Graphics.DrawRectangle(pen, 0, 0, pnlSearchBox.Width - 1, pnlSearchBox.Height - 1);

            // Biểu tượng kính lúp
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var iconPen = new Pen(Color.FromArgb(148, 163, 184), 1.5F);
            e.Graphics.DrawEllipse(iconPen, 10, 10, 10, 10);
            e.Graphics.DrawLine(iconPen, 19, 19, 23, 23);
        }

        private void SetupFlatButtons()
        {
            btnRefresh.Text = "Làm mới";
            btnRefresh.FlatAppearance.BorderSize = 1;
            btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnRefresh.FlatAppearance.MouseOverBackColor = Color.FromArgb(248, 250, 252);

            btnSaveAttendance.BackColor = Color.FromArgb(37, 99, 235);
            btnSaveAttendance.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            UpdateSaveButtonText();
        }

        private void UpdateSaveButtonText()
        {
            int pendingCount = GetModifiedParticipants().Count;
            btnSaveAttendance.Text = _isSaving
                ? "Đang lưu..."
                : (pendingCount > 0 ? $"Lưu điểm danh ({pendingCount})" : "Lưu điểm danh");
        }

        private void DgvParticipants_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Graphics == null) return;

            var item = dgvParticipants.Rows[e.RowIndex].Tag as ParticipantItemDto;
            if (item == null) return;

            e.PaintBackground(e.CellBounds, true);

            Font cellFont = e.CellStyle?.Font ?? dgvParticipants.Font;
            var textBounds = new Rectangle(e.CellBounds.X + 5, e.CellBounds.Y, e.CellBounds.Width - 7, e.CellBounds.Height);
            var textFlags = TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;
            Color subText = Color.FromArgb(71, 85, 105);
            bool isCancelled = item.TrangThai == "Đã hủy";

            if (e.ColumnIndex == colMaSv.Index)
                TextRenderer.DrawText(e.Graphics, item.MaSinhVien, cellFont, textBounds, subText, textFlags);
            else if (e.ColumnIndex == colHoTen.Index)
                TextRenderer.DrawText(e.Graphics, item.HoTen, cellFont, textBounds, Color.FromArgb(15, 23, 42), textFlags);
            else if (e.ColumnIndex == colEmail.Index)
                TextRenderer.DrawText(e.Graphics, item.Email, cellFont, textBounds, subText, textFlags);
            else if (e.ColumnIndex == colSoDienThoai.Index)
                TextRenderer.DrawText(e.Graphics, item.SoDienThoai, cellFont, textBounds, subText, textFlags);
            else if (e.ColumnIndex == colDiemDanh.Index)
            {
                // Chữ màu theo trạng thái, mũi tên ▾ báo có thể bấm để đổi
                Color fg = isCancelled ? Color.FromArgb(100, 116, 139)
                    : item.DiemDanh == "Đã điểm danh" ? Color.FromArgb(21, 128, 61)
                    : item.DiemDanh == "Vắng" ? Color.FromArgb(185, 28, 28)
                    : Color.FromArgb(180, 83, 9);
                string text = isCancelled ? item.DiemDanh : item.DiemDanh + "  ▾";
                TextRenderer.DrawText(e.Graphics, text, StatusFont, textBounds, fg, textFlags);

                // Ô đã đổi nhưng chưa lưu: viền xanh 1px
                if (!isCancelled && !string.Equals(item.DiemDanh, item.OriginalDiemDanh, StringComparison.Ordinal))
                {
                    using var modPen = new Pen(Color.FromArgb(59, 130, 246), 1);
                    e.Graphics.DrawRectangle(modPen, e.CellBounds.X + 2, e.CellBounds.Y + 4, e.CellBounds.Width - 5, e.CellBounds.Height - 9);
                }
            }
            else if (e.ColumnIndex == colTrangThai.Index)
            {
                Color fg = isCancelled ? Color.FromArgb(185, 28, 28) : subText;
                TextRenderer.DrawText(e.Graphics, item.TrangThai, cellFont, textBounds, fg, textFlags);
            }
            else if (e.ColumnIndex == colThaoTac.Index)
            {
                bool rowHovered = _hoveredRowIndex == e.RowIndex;
                int centerY = e.CellBounds.Y + e.CellBounds.Height / 2;
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                // Nút 1: Xem chi tiết
                Color eyeColor = (rowHovered && _hoveredActionBtn == 1)
                    ? Color.FromArgb(37, 99, 235)
                    : Color.FromArgb(100, 116, 139);
                DrawEyeIcon(e.Graphics, e.CellBounds.X + 18, centerY, eyeColor);

                // Nút 2: Chuyển trạng thái điểm danh
                Color chkColor = isCancelled
                    ? Color.FromArgb(203, 213, 225)
                    : (item.DiemDanh == "Đã điểm danh" || (rowHovered && _hoveredActionBtn == 2)
                        ? Color.FromArgb(22, 163, 74)
                        : Color.FromArgb(100, 116, 139));
                DrawCheckIcon(e.Graphics, e.CellBounds.X + 46, centerY, chkColor);
            }
            else return;

            e.Handled = true;
        }

        private static void DrawEyeIcon(Graphics g, int cx, int cy, Color color)
        {
            using var pen = new Pen(color, 1.5F);
            g.DrawArc(pen, cx - 8, cy - 5, 16, 10, 180, 180);
            g.DrawArc(pen, cx - 8, cy - 5, 16, 10, 0, 180);
            g.DrawEllipse(pen, cx - 2, cy - 2, 4, 4);
        }

        private static void DrawCheckIcon(Graphics g, int cx, int cy, Color color)
        {
            using var pen = new Pen(color, 1.7F);
            g.DrawLines(pen, new[]
            {
                new Point(cx - 5, cy),
                new Point(cx - 1, cy + 4),
                new Point(cx + 6, cy - 4)
            });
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

            private static readonly Font TitleFont = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            private static readonly Font MetaFont = new Font("Segoe UI", 8.25F);

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);

                // Khung phẳng: nền + viền 1px, mục đang chọn có viền xanh
                Color bg = _isSelected
                    ? Color.FromArgb(239, 246, 255)
                    : (_isHovered ? Color.FromArgb(248, 250, 252) : Color.White);
                Color border = _isSelected
                    ? Color.FromArgb(59, 130, 246)
                    : (_isHovered ? Color.FromArgb(203, 213, 225) : Color.FromArgb(226, 232, 240));
                e.Graphics.Clear(bg);
                using var borderPen = new Pen(border, 1);
                e.Graphics.DrawRectangle(borderPen, 0, 0, Width - 1, Height - 1);

                var flags = TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;
                Color metaColor = Color.FromArgb(100, 116, 139);

                // Dòng 1: tên sự kiện
                TextRenderer.DrawText(e.Graphics, EventData.TenSuKien, TitleFont,
                    new Rectangle(12, 9, Width - 24, 20), Color.FromArgb(15, 23, 42), flags);

                // Dòng 2: thời gian + số sinh viên
                string timeStr = EventData.ThoiGianBatDau.HasValue
                    ? EventData.ThoiGianBatDau.Value.ToLocalTime().ToString("yyyy-MM-dd HH:mm")
                    : "Chưa có lịch";
                TextRenderer.DrawText(e.Graphics, timeStr, MetaFont, new Rectangle(12, 31, Width - 70, 16), metaColor, flags);

                Color countColor = _isSelected ? Color.FromArgb(37, 99, 235) : metaColor;
                TextRenderer.DrawText(e.Graphics, $"{EventData.TongSoNguoi} SV", MetaFont, new Rectangle(Width - 58, 31, 46, 16),
                    countColor, TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);

                // Dòng 3: địa điểm
                string locStr = string.IsNullOrWhiteSpace(EventData.DiaDiem) ? "Chưa cập nhật" : EventData.DiaDiem;
                TextRenderer.DrawText(e.Graphics, locStr, MetaFont, new Rectangle(12, 50, Width - 24, 16), metaColor, flags);
            }
        }
    }
}
