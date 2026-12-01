using ClosedXML.Excel;
using EventManager.UI.Models;
using EventManager.UI.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace EventManager.UI.UserControls
{
    public partial class ucQuanLyTaiLieu : UserControl
    {
        private UserSession _session;
        private readonly ApiService _apiService = ApiService.Instance;

        public ucQuanLyTaiLieu()
        {
            InitializeComponent();
            // Tắt chế độ tự tạo cột thừa để nó dùng đúng 5 cột bạn đã vẽ
            dgvDocuments.AutoGenerateColumns = false;

            // Map tên thuộc tính trong DocumentDto vào từng cột của DataGridView (theo đúng thứ tự bạn đã tạo)
            dgvDocuments.Columns[0].DataPropertyName = "FileName";
            dgvDocuments.Columns[1].DataPropertyName = "FileType";
            dgvDocuments.Columns[2].DataPropertyName = "FileSize";
            dgvDocuments.Columns[3].DataPropertyName = "UploadDate";
            dgvDocuments.Columns[4].DataPropertyName = "UploadedBy";

            pnlTableCard.Paint += (s, e) =>
            {
                using var pen = new Pen(Color.FromArgb(226, 232, 240), 1);
                e.Graphics.DrawRectangle(pen, 0, 0, pnlTableCard.Width - 1, pnlTableCard.Height - 1);
            };

            ApplyButtonRounded(btnUpload, 6);
            ApplyButtonRounded(btnExport, 6);
            ApplyButtonRounded(btnDelete, 6);

            // Cột "Sự kiện" và ô chọn sự kiện khi tải lên (tài liệu chung hoặc tài liệu của sự kiện mình phụ trách)
            dgvDocuments.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Sự kiện", DataPropertyName = "EventTitle", Name = "colEvent" });
            var lblEvent = new Label { Text = "Gắn với:", AutoSize = true, Font = new Font("Segoe UI", 9F), ForeColor = Color.FromArgb(71, 85, 105),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right };
            cboUploadEvent = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 260, Font = new Font("Segoe UI", 9.25F),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right };
            cboUploadEvent.Items.Add(new DocumentEventOption { Id = 0, Title = "Tài liệu chung" });
            cboUploadEvent.SelectedIndex = 0;
            cboUploadEvent.Location = new Point(pnlTableCard.Right - cboUploadEvent.Width, btnUpload.Top + 6);
            lblEvent.Location = new Point(cboUploadEvent.Left - 62, btnUpload.Top + 10);
            Controls.Add(lblEvent);
            Controls.Add(cboUploadEvent);

            this.Load += ucManageDocuments_Load;
            // Nhấp đúp một dòng để tải tài liệu về máy
            dgvDocuments.CellDoubleClick += async (s, e) => { if (e.RowIndex >= 0) await DownloadSelectedAsync(); };
        }

        private void ApplyButtonRounded(Button btn, int radius)
        {
            void update()
            {
                if (btn.Width <= 0 || btn.Height <= 0) return;
                using var path = new GraphicsPath();
                int d = radius * 2;
                path.AddArc(0, 0, d, d, 180, 90);
                path.AddArc(btn.Width - d, 0, d, d, 270, 90);
                path.AddArc(btn.Width - d, btn.Height - d, d, d, 0, 90);
                path.AddArc(0, btn.Height - d, d, d, 90, 90);
                path.CloseFigure();
                btn.Region?.Dispose();
                btn.Region = new Region(path);
            }
            update();
            btn.SizeChanged += (s, e) => update();
        }

        // Tạo sự kiện Load cho UserControl (Nhấp đúp chuột vào nền giao diện để tự sinh ra hàm này)
        private readonly ComboBox cboUploadEvent;

        private async Task LoadUploadEventsAsync()
        {
            try
            {
                var events = await _apiService.GetDocumentEventsAsync();
                if (IsDisposed) return;
                int keep = (cboUploadEvent.SelectedItem as DocumentEventOption)?.Id ?? 0;
                cboUploadEvent.Items.Clear();
                cboUploadEvent.Items.Add(new DocumentEventOption { Id = 0, Title = "Tài liệu chung" });
                foreach (var ev in events) cboUploadEvent.Items.Add(ev);
                cboUploadEvent.SelectedItem = cboUploadEvent.Items.OfType<DocumentEventOption>().FirstOrDefault(x => x.Id == keep) ?? cboUploadEvent.Items[0];
            }
            catch
            {
                // Không tải được danh sách sự kiện: vẫn tải lên được tài liệu chung
            }
        }

        private async void ucManageDocuments_Load(object sender, EventArgs e)
        {
            if (cboUploadEvent.Items.Count <= 1) await LoadUploadEventsAsync();
            try
            {
                // Lấy dữ liệu từ BE và đổ thẳng vào DataSource của bảng
                var documents = await _apiService.GetDocumentsAsync();
                dgvDocuments.DataSource = documents;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách tài liệu: " + ex.Message);
            }
        }

        private async Task DownloadSelectedAsync()
        {
            if (dgvDocuments.CurrentRow?.DataBoundItem is not DocumentDto doc) return;
            using var sfd = new SaveFileDialog { FileName = doc.FileName, Filter = "Tất cả các file|*.*" };
            if (sfd.ShowDialog() != DialogResult.OK) return;

            var (data, message) = await _apiService.DownloadDocumentAsync(doc.Id);
            if (data == null)
            {
                MessageBox.Show(message, "Không tải được", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            File.WriteAllBytes(sfd.FileName, data);
            MessageBox.Show("Đã tải tài liệu về: " + sfd.FileName, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private async void btnUpload_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Tất cả các file|*.*|Word|*.docx|Excel|*.xlsx|PDF|*.pdf";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                // Phân tích file người dùng vừa chọn
                FileInfo fileInfo = new FileInfo(ofd.FileName);
                if (fileInfo.Length > 10 * 1024 * 1024)
                {
                    MessageBox.Show("File vượt quá 10 MB, vui lòng chọn file nhỏ hơn!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Tính dung lượng file cho đẹp (KB hoặc MB)
                long sizeBytes = fileInfo.Length;
                string sizeStr = sizeBytes > 1024 * 1024
                    ? $"{(sizeBytes / 1024f / 1024f):0.##} MB"
                    : $"{(sizeBytes / 1024f):0} KB";

                // Gói thành DTO gửi lên DB
                var newDoc = new DocumentDto
                {
                    FileName = fileInfo.Name,
                    FileType = fileInfo.Extension.Replace(".", "").ToUpper(),
                    FileSize = sizeStr,
                    EventId = (cboUploadEvent.SelectedItem as DocumentEventOption)?.Id ?? 0,
                    // Gửi kèm nội dung file để máy chủ lưu, sau này tải về được
                    FileContentBase64 = Convert.ToBase64String(File.ReadAllBytes(ofd.FileName))
                };

                // Gọi API lưu DB
                var (isUploaded, uploadMessage) = await _apiService.UploadDocumentAsync(newDoc);

                if (isUploaded)
                {
                    MessageBox.Show("Tải lên và lưu vào cơ sở dữ liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    // Gọi lại sự kiện Load để bảng tự động hiện dòng mới thêm
                    ucManageDocuments_Load(sender, e);
                }
                else
                {
                    MessageBox.Show("Lỗi khi lưu vào máy chủ: " + uploadMessage, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private async void btnExport_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra bảng có dữ liệu hay không
            if (dgvDocuments.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // 2. Mở hộp thoại chọn vị trí lưu file
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Excel Workbook|*.xlsx";
            sfd.FileName = "DanhSachTaiLieu_Export.xlsx";
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // 3. Khởi tạo Workbook và Worksheet của ClosedXML
                    using (XLWorkbook workbook = new XLWorkbook())
                    {
                        var worksheet = workbook.Worksheets.Add("TaiLieuSuKien");
                        // 4. Ghi tiêu đề các cột (Dòng 1)
                        for (int i = 0; i < dgvDocuments.Columns.Count; i++)
                        {
                            worksheet.Cell(1, i + 1).Value = dgvDocuments.Columns[i].HeaderText;
                            worksheet.Cell(1, i + 1).Style.Font.Bold = true; // In đậm
                        }
                        // 5. Duyệt qua từng dòng trên DataGridView để ghi dữ liệu (Từ dòng 2 trở đi)
                        for (int i = 0; i < dgvDocuments.Rows.Count; i++)
                        {
                            for (int j = 0; j < dgvDocuments.Columns.Count; j++)
                            {
                                worksheet.Cell(i + 2, j + 1).Value = dgvDocuments.Rows[i].Cells[j].Value?.ToString();
                            }
                        }
                        // Tự động căn chỉnh độ rộng cột vừa vặn với nội dung (tùy chọn)
                        worksheet.Columns().AdjustToContents();
                        // 6. Lưu file ra đường dẫn đã chọn
                        workbook.SaveAs(sfd.FileName);
                        MessageBox.Show("Xuất file Excel thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Có lỗi khi xuất file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra xem người dùng đã chọn dòng nào trên bảng DataGridView chưa
            if (dgvDocuments.CurrentRow != null)
            {
                // 2. Ép kiểu dữ liệu của dòng đang chọn về DocumentDto để lấy ID và Tên file
                var selectedDoc = (DocumentDto)dgvDocuments.CurrentRow.DataBoundItem;
                int docId = selectedDoc.Id;
                string docName = selectedDoc.FileName;

                // 3. Hiển thị hộp thoại cảnh báo xác nhận trước khi xóa
                DialogResult result = MessageBox.Show($"Bạn có chắc chắn muốn xóa tài liệu '{docName}' không?\nDữ liệu sẽ bị xóa vĩnh viễn khỏi hệ thống!",
                                                      "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                // 4. Nếu người dùng chọn Yes
                if (result == DialogResult.Yes)
                {
                    try
                    {
                        // Gọi API gửi lệnh xóa bằng ID xuống Backend (để xóa trong DB)
                        var (isDeleted, deleteMessage) = await _apiService.DeleteDocumentAsync(docId);

                        if (isDeleted)
                        {
                            MessageBox.Show("Xóa tài liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // 5. Gọi lại hàm Load của UserControl để làm mới lại bảng dữ liệu (Grid)
                            ucManageDocuments_Load(sender, e);
                        }
                        else
                        {
                            MessageBox.Show("Xóa thất bại: " + deleteMessage, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        // Bắt lỗi nếu mất mạng hoặc Backend chưa chạy
                        MessageBox.Show("Lỗi kết nối đến máy chủ: " + ex.Message, "Lỗi Server", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một tài liệu trong bảng để xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
