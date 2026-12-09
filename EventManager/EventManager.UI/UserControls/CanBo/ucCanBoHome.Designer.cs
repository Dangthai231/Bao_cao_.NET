using EventManager.UI.UserControls.Admin;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace EventManager.UI.UserControls
{
    partial class ucCanBoHome
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            layTongQuan = new TableLayoutPanel();
            pnlSuKien = new Panel();
            pnlChoXuLy = new TableLayoutPanel();
            lblSuKien = new Label();
            lblChoXuLy = new Label();
            lblSoViec = new Label();
            lblTieuDe = new Label();
            dgvSapDienRa = new DataGridView();
            pnlThongKe = new TableLayoutPanel();
            lblTrangThai = new Label();
            lblTongTaiKhoan = new AdminMetricLabel();
            lblTongSuKien = new AdminMetricLabel();
            lblSapDienRa = new AdminMetricLabel();
            lblDaDang = new AdminMetricLabel();
            btnXemSuKien = new Button();
            btnDiemDanhCho = new Button();

            ((System.ComponentModel.ISupportInitialize)dgvSapDienRa).BeginInit();
            pnlThongKe.SuspendLayout();
            pnlSuKien.SuspendLayout();
            pnlChoXuLy.SuspendLayout();
            layTongQuan.SuspendLayout();
            SuspendLayout();

            Name = "ucCanBoHome";
            Size = new Size(1050, 650);
            Padding = new Padding(6, 4, 6, 0);
            BackColor = Color.FromArgb(242, 246, 250);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(28, 46, 70);
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;

            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Text = "Chỉ số hoạt động";
            lblTieuDe.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTieuDe.Dock = DockStyle.Top;
            lblTieuDe.Height = 36;

            pnlThongKe.Name = "pnlThongKe";
            pnlThongKe.Dock = DockStyle.Top;
            pnlThongKe.Height = 96;
            pnlThongKe.ColumnCount = 4;
            pnlThongKe.RowCount = 1;
            pnlThongKe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            pnlThongKe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            pnlThongKe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            pnlThongKe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            pnlThongKe.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            lblTongTaiKhoan.Name = "lblTongTaiKhoan";
            lblTongTaiKhoan.Text = "Tổng tài khoản\r\n—";
            lblTongTaiKhoan.BackColor = Color.White;
            lblTongTaiKhoan.Dock = DockStyle.Fill;
            lblTongTaiKhoan.Margin = new Padding(0, 4, 10, 10);
            lblTongTaiKhoan.BorderStyle = BorderStyle.None;
            lblTongTaiKhoan.ForeColor = Color.FromArgb(22, 99, 192);
            lblTongTaiKhoan.Glyph = "\uE716";

            lblTongSuKien.Name = "lblTongSuKien";
            lblTongSuKien.Text = "Tổng sự kiện\r\n—";
            lblTongSuKien.BackColor = Color.White;
            lblTongSuKien.Dock = DockStyle.Fill;
            lblTongSuKien.Margin = new Padding(0, 4, 10, 10);
            lblTongSuKien.BorderStyle = BorderStyle.None;
            lblTongSuKien.ForeColor = Color.FromArgb(116, 76, 173);
            lblTongSuKien.Glyph = "\uE787";

            lblSapDienRa.Name = "lblSapDienRa";
            lblSapDienRa.Text = "Sắp diễn ra\r\n—";
            lblSapDienRa.BackColor = Color.White;
            lblSapDienRa.Dock = DockStyle.Fill;
            lblSapDienRa.Margin = new Padding(0, 4, 10, 10);
            lblSapDienRa.BorderStyle = BorderStyle.None;
            lblSapDienRa.ForeColor = Color.FromArgb(10, 130, 89);
            lblSapDienRa.Glyph = "\uE917";

            lblDaDang.Name = "lblDaDang";
            lblDaDang.Text = "Thông báo đã đăng\r\n—";
            lblDaDang.BackColor = Color.White;
            lblDaDang.Dock = DockStyle.Fill;
            lblDaDang.Margin = new Padding(0, 4, 0, 10);
            lblDaDang.BorderStyle = BorderStyle.None;
            lblDaDang.ForeColor = Color.FromArgb(156, 93, 0);
            lblDaDang.Glyph = "\uEA8F";

            pnlThongKe.Controls.Add(lblTongTaiKhoan, 0, 0);
            pnlThongKe.Controls.Add(lblTongSuKien, 1, 0);
            pnlThongKe.Controls.Add(lblSapDienRa, 2, 0);
            pnlThongKe.Controls.Add(lblDaDang, 3, 0);


            void StyleActionButton(Button btn, string name, string text, Padding margin)
            {
                btn.Name = name;
                btn.Text = text;
                btn.Height = 36;
                btn.MinimumSize = new Size(0, 36);
                btn.Margin = margin;
                btn.Padding = new Padding(8, 0, 8, 0);
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 1;
                btn.FlatAppearance.BorderColor = Color.FromArgb(219, 228, 239);
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(225, 237, 252);
                btn.BackColor = Color.FromArgb(242, 246, 250);
                btn.ForeColor = Color.FromArgb(28, 46, 70);
                btn.UseVisualStyleBackColor = false;
                btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                btn.Cursor = Cursors.Hand;
            }


            // ── Bảng Tình hình sự kiện (mọi sự kiện, xếp theo trạng thái) ──
            dgvSapDienRa.Name = "dgvSapDienRa";
            dgvSapDienRa.Dock = DockStyle.Fill;
            dgvSapDienRa.ReadOnly = true;
            dgvSapDienRa.AllowUserToAddRows = false;
            dgvSapDienRa.AllowUserToDeleteRows = false;
            dgvSapDienRa.AllowUserToResizeRows = false;
            dgvSapDienRa.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSapDienRa.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSapDienRa.MultiSelect = false;
            dgvSapDienRa.RowHeadersVisible = false;
            dgvSapDienRa.BackgroundColor = Color.White;
            dgvSapDienRa.EnableHeadersVisualStyles = false;
            dgvSapDienRa.BorderStyle = BorderStyle.FixedSingle;
            dgvSapDienRa.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvSapDienRa.GridColor = Color.FromArgb(219, 228, 239);
            dgvSapDienRa.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSapDienRa.RowTemplate.Height = 39;

            dgvSapDienRa.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(237, 243, 250),
                ForeColor = Color.FromArgb(20, 40, 72),
                SelectionBackColor = Color.FromArgb(225, 237, 252),
                SelectionForeColor = Color.FromArgb(20, 40, 72),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Padding = new Padding(8, 3, 8, 3),
                WrapMode = DataGridViewTriState.True
            };
            dgvSapDienRa.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.White,
                ForeColor = Color.FromArgb(28, 46, 70),
                SelectionBackColor = Color.FromArgb(225, 237, 252),
                SelectionForeColor = Color.FromArgb(20, 40, 72),
                Padding = new Padding(8, 2, 8, 2),
                WrapMode = DataGridViewTriState.False
            };
            dgvSapDienRa.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(242, 246, 250)
            };

            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Dock = DockStyle.Bottom;
            lblTrangThai.Height = 30;
            lblTrangThai.ForeColor = Color.FromArgb(75, 94, 119);
            lblTrangThai.TextAlign = ContentAlignment.MiddleLeft;
            lblTrangThai.Text = "";

            layTongQuan.Name = "layTongQuan";
            layTongQuan.Dock = DockStyle.Fill;
            layTongQuan.ColumnCount = 2;
            layTongQuan.RowCount = 1;
            layTongQuan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 63F));
            layTongQuan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 37F));
            layTongQuan.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            pnlSuKien.Name = "pnlSuKien";
            pnlSuKien.Dock = DockStyle.Fill;
            pnlSuKien.Margin = new Padding(0, 0, 12, 0);
            pnlSuKien.Padding = new Padding(14);
            pnlSuKien.BackColor = Color.White;

            lblSuKien.Name = "lblSuKien";
            lblSuKien.Text = "Tình hình sự kiện";
            lblSuKien.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblSuKien.Height = 32;
            lblSuKien.Dock = DockStyle.Top;

            StyleActionButton(btnXemSuKien, "btnXemSuKien", "Xem tất cả sự kiện", new Padding(0, 8, 0, 0));
            btnXemSuKien.Dock = DockStyle.Bottom;

            pnlSuKien.Controls.Add(dgvSapDienRa);
            pnlSuKien.Controls.Add(btnXemSuKien);
            pnlSuKien.Controls.Add(lblSuKien);

            pnlChoXuLy.Name = "pnlChoXuLy";
            pnlChoXuLy.Dock = DockStyle.Fill;
            pnlChoXuLy.Margin = new Padding(0);
            pnlChoXuLy.Padding = new Padding(14);
            pnlChoXuLy.BackColor = Color.White;
            pnlChoXuLy.ColumnCount = 1;
            pnlChoXuLy.RowCount = 4;
            pnlChoXuLy.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            pnlChoXuLy.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            pnlChoXuLy.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            pnlChoXuLy.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            lblChoXuLy.Name = "lblChoXuLy";
            lblChoXuLy.Text = "Việc cần xử lý";
            lblChoXuLy.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblChoXuLy.Dock = DockStyle.Fill;

            lblSoViec.Name = "lblSoViec";
            lblSoViec.Text = "— việc đang chờ";
            lblSoViec.Dock = DockStyle.Fill;

StyleActionButton(btnDiemDanhCho, "btnDiemDanhCho", "Sinh viên chưa điểm danh", new Padding(0, 2, 0, 6));
            btnDiemDanhCho.Dock = DockStyle.Fill;
            btnDiemDanhCho.TextAlign = ContentAlignment.MiddleLeft;

            pnlChoXuLy.Controls.Add(lblChoXuLy, 0, 0);
            pnlChoXuLy.Controls.Add(lblSoViec, 0, 1);
            pnlChoXuLy.Controls.Add(btnDiemDanhCho, 0, 2);

            layTongQuan.Controls.Add(pnlSuKien, 0, 0);
            layTongQuan.Controls.Add(pnlChoXuLy, 1, 0);

            Controls.Add(layTongQuan);
            Controls.Add(pnlThongKe);
            Controls.Add(lblTieuDe);
            Controls.Add(lblTrangThai);

            pnlThongKe.ResumeLayout(false);
            pnlSuKien.ResumeLayout(false);
            pnlChoXuLy.ResumeLayout(false);
            layTongQuan.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvSapDienRa).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private TableLayoutPanel layTongQuan;
        private Panel pnlSuKien;
        private TableLayoutPanel pnlChoXuLy;
        private Label lblSuKien;
        private Label lblChoXuLy;
        private Label lblSoViec;
        private DataGridView dgvSapDienRa;
        private TableLayoutPanel pnlThongKe;
        private Label lblTrangThai;
        private Button btnXemSuKien;
        private Button btnDiemDanhCho;
        private Label lblTieuDe;
        private AdminMetricLabel lblTongTaiKhoan;
        private AdminMetricLabel lblTongSuKien;
        private AdminMetricLabel lblSapDienRa;
        private AdminMetricLabel lblDaDang;
    }
}
