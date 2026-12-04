using System;
using System.Drawing;
using System.Windows.Forms;

namespace EventManager.UI.Forms.Admin
{
    partial class DuyetKeHoachForm
    {
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            dgvChiTiet = new DataGridView();
            btnDong = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).BeginInit();
            SuspendLayout();
            // 
            // dgvChiTiet
            // 
            dgvChiTiet.AllowUserToAddRows = false;
            dgvChiTiet.AllowUserToDeleteRows = false;
            dgvChiTiet.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(243, 247, 252);
            dgvChiTiet.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvChiTiet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChiTiet.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvChiTiet.BackgroundColor = Color.White;
            dgvChiTiet.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(20, 40, 72);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.Padding = new Padding(8, 3, 8, 3);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(20, 40, 72);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvChiTiet.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvChiTiet.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(28, 46, 70);
            dataGridViewCellStyle3.Padding = new Padding(8, 2, 8, 2);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(225, 237, 252);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(20, 40, 72);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvChiTiet.DefaultCellStyle = dataGridViewCellStyle3;
            dgvChiTiet.Dock = DockStyle.Fill;
            dgvChiTiet.EnableHeadersVisualStyles = false;
            dgvChiTiet.GridColor = Color.FromArgb(219, 228, 239);
            dgvChiTiet.Location = new Point(21, 22);
            dgvChiTiet.Margin = new Padding(4, 4, 4, 4);
            dgvChiTiet.Name = "dgvChiTiet";
            dgvChiTiet.ReadOnly = true;
            dgvChiTiet.RowHeadersVisible = false;
            dgvChiTiet.RowHeadersWidth = 51;
            dgvChiTiet.RowTemplate.Height = 34;
            dgvChiTiet.Size = new Size(961, 551);
            dgvChiTiet.TabIndex = 0;
            // 
            // btnDong
            // 
            btnDong.BackColor = Color.FromArgb(243, 247, 252);
            btnDong.Cursor = Cursors.Hand;
            btnDong.DialogResult = DialogResult.Cancel;
            btnDong.Dock = DockStyle.Bottom;
            btnDong.FlatAppearance.BorderColor = Color.FromArgb(219, 228, 239);
            btnDong.FlatAppearance.MouseOverBackColor = Color.FromArgb(225, 237, 252);
            btnDong.FlatStyle = FlatStyle.Flat;
            btnDong.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDong.ForeColor = Color.FromArgb(28, 46, 70);
            btnDong.Location = new Point(21, 573);
            btnDong.Margin = new Padding(4, 4, 4, 4);
            btnDong.Name = "btnDong";
            btnDong.Size = new Size(961, 54);
            btnDong.TabIndex = 1;
            btnDong.Text = "Đóng";
            btnDong.UseVisualStyleBackColor = false;
            // 
            // DuyetKeHoachForm
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btnDong;
            ClientSize = new Size(1003, 649);
            Controls.Add(dgvChiTiet);
            Controls.Add(btnDong);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(28, 46, 70);
            Margin = new Padding(4, 4, 4, 4);
            MinimumSize = new Size(792, 470);
            Name = "DuyetKeHoachForm";
            Padding = new Padding(21, 22, 21, 22);
            StartPosition = FormStartPosition.CenterParent;
            Text = "Duyệt kế hoạch";
            Load += DuyetKeHoachForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).EndInit();
            ResumeLayout(false);
        }

        private DataGridView dgvChiTiet;
        private Button btnDong;
    }
}
