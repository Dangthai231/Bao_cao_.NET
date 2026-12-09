using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace EventManager.UI.UserControls.CanBo
{
    // Phần XUẤT EXCEL của trang Điểm danh: tạo nút "Xuất Excel" và ghi file .xlsx.
    public partial class ucQuanLyNguoiThamGia
    {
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
}
