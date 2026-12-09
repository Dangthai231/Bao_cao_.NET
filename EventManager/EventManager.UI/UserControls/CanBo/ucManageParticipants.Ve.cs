using EventManager.UI.Models;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace EventManager.UI.UserControls.CanBo
{
    // Phần TỰ VẼ của trang Điểm danh: thẻ thống kê, ô tìm kiếm, nút Làm mới / Lưu,
    // các ô trong bảng sinh viên và thẻ sự kiện bên trái.
    public partial class ucQuanLyNguoiThamGia
    {
        private enum KpiIconKind
        {
            Calendar,
            Users,
            CheckCircle,
            Clock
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

        // Vẽ từng ô của bảng sinh viên. Mỗi cột gọi một hàm vẽ riêng ở bên dưới.
        private void DgvParticipants_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Graphics == null) return;
            if (dgvParticipants.Rows[e.RowIndex].Tag is not ParticipantItemDto item) return;

            e.PaintBackground(e.CellBounds, true);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Color gray = Color.FromArgb(71, 85, 105);
            if (e.ColumnIndex == colMaSv.Index) DrawTextCell(e, item.MaSinhVien, gray);
            else if (e.ColumnIndex == colHoTen.Index) DrawTextCell(e, item.HoTen, Color.FromArgb(15, 23, 42));
            else if (e.ColumnIndex == colEmail.Index) DrawTextCell(e, item.Email, gray);
            else if (e.ColumnIndex == colSoDienThoai.Index) DrawTextCell(e, item.SoDienThoai, gray);
            else if (e.ColumnIndex == colDiemDanh.Index) DrawAttendancePill(e, item);
            else if (e.ColumnIndex == colTrangThai.Index) DrawStatusBadge(e, item);
            else if (e.ColumnIndex == colThaoTac.Index) DrawActionButtons(e, item);
            else return;

            e.Handled = true;
        }

        // Ô chữ thường (Mã SV, Họ tên, Email, SĐT): chữ dài thì hiện "..."
        private void DrawTextCell(DataGridViewCellPaintingEventArgs e, string? text, Color color)
        {
            Font cellFont = e.CellStyle?.Font ?? dgvParticipants.Font;
            var textBounds = new Rectangle(e.CellBounds.X + 5, e.CellBounds.Y, e.CellBounds.Width - 7, e.CellBounds.Height);
            TextRenderer.DrawText(e.Graphics!, text, cellFont, textBounds, color,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }

        // Cột Điểm danh: nhãn bo tròn có chấm màu + mũi tên xuống (bấm để chọn).
        // Viền xanh = đã đổi nhưng chưa lưu.
        private static void DrawAttendancePill(DataGridViewCellPaintingEventArgs e, ParticipantItemDto item)
        {
            var g = e.Graphics!;
            bool isCancelled = item.TrangThai == "Đã hủy";
            bool isModified = !isCancelled && !string.Equals(item.DiemDanh, item.OriginalDiemDanh, StringComparison.Ordinal);
            var (bg, dotColor, fg) = GetAttendanceColors(item, isCancelled);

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
            g.FillPath(bgBrush, pillPath);

            if (isModified)
            {
                using var modPen = new Pen(Color.FromArgb(59, 130, 246), 1.4F);
                g.DrawPath(modPen, pillPath);
            }

            using var dotBrush = new SolidBrush(dotColor);
            g.FillEllipse(dotBrush, pillX + 8, pillY + (pillH - 6) / 2, 6, 6);

            var labelRect = new Rectangle(pillX + 18, pillY, pillW - 18 - (isCancelled ? 5 : 14), pillH);
            TextRenderer.DrawText(g, item.DiemDanh, pillFont, labelRect, fg,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);

            if (!isCancelled)
            {
                int ax = pillRect.Right - 9;
                int ay = pillY + pillH / 2 - 1;
                using var arrowPen = new Pen(fg, 1.3F) { StartCap = LineCap.Round, EndCap = LineCap.Round };
                g.DrawLines(arrowPen, new[] { new Point(ax - 3, ay), new Point(ax, ay + 3), new Point(ax + 3, ay) });
            }
        }

        // Màu (nền, chấm, chữ) theo trạng thái điểm danh: xám = đã hủy, xanh lá = có mặt, đỏ = vắng, vàng = chưa
        private static (Color Bg, Color Dot, Color Fg) GetAttendanceColors(ParticipantItemDto item, bool isCancelled)
        {
            if (isCancelled)
                return (Color.FromArgb(241, 245, 249), Color.FromArgb(148, 163, 184), Color.FromArgb(100, 116, 139));
            return item.DiemDanh switch
            {
                "Đã điểm danh" => (Color.FromArgb(220, 252, 231), Color.FromArgb(22, 163, 74), Color.FromArgb(21, 128, 61)),
                "Vắng" => (Color.FromArgb(254, 226, 226), Color.FromArgb(220, 38, 38), Color.FromArgb(185, 28, 28)),
                _ => (Color.FromArgb(254, 243, 199), Color.FromArgb(217, 119, 6), Color.FromArgb(180, 83, 9))
            };
        }

        // Cột Trạng thái đăng ký: nhãn bo tròn, đỏ nếu "Đã hủy"
        private static void DrawStatusBadge(DataGridViewCellPaintingEventArgs e, ParticipantItemDto item)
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
            e.Graphics!.FillPath(brush, path);

            TextRenderer.DrawText(e.Graphics, item.TrangThai, badgeFont, pillRect, fg,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);
        }

        // Cột Thao tác: nút con mắt (xem chi tiết) và nút dấu tích (đổi điểm danh), sáng lên khi rê chuột
        private void DrawActionButtons(DataGridViewCellPaintingEventArgs e, ParticipantItemDto item)
        {
            var g = e.Graphics!;
            bool rowHovered = (_hoveredRowIndex == e.RowIndex);
            int centerY = e.CellBounds.Y + e.CellBounds.Height / 2;

            // Nút 1: con mắt
            int eyeCx = e.CellBounds.X + 18;
            bool eyeHovered = rowHovered && _hoveredActionBtn == 1;
            if (eyeHovered)
            {
                using var hoverBrush = new SolidBrush(Color.FromArgb(239, 246, 255));
                g.FillEllipse(hoverBrush, eyeCx - 12, centerY - 12, 24, 24);
            }
            DrawEyeIcon(g, eyeCx, centerY, eyeHovered ? Color.FromArgb(37, 99, 235) : Color.FromArgb(100, 116, 139));

            // Nút 2: dấu tích (mờ nếu sinh viên đã hủy đăng ký)
            int chkCx = e.CellBounds.X + 46;
            bool isCancelled = item.TrangThai == "Đã hủy";
            bool chkHovered = rowHovered && _hoveredActionBtn == 2;
            if (!isCancelled && chkHovered)
            {
                using var hoverBrush = new SolidBrush(Color.FromArgb(240, 253, 244));
                g.FillEllipse(hoverBrush, chkCx - 12, centerY - 12, 24, 24);
            }
            Color chkColor = isCancelled
                ? Color.FromArgb(203, 213, 225)
                : (item.DiemDanh == "Đã điểm danh" || chkHovered ? Color.FromArgb(22, 163, 74) : Color.FromArgb(100, 116, 139));
            DrawCheckIcon(g, chkCx, centerY, chkColor);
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
