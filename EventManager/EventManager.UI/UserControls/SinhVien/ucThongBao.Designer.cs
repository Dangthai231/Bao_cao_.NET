namespace EventManager.UI.UserControls.SinhVien
{
    partial class ucThongBao
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle headerStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle cellStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle altStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle dateStyle = new DataGridViewCellStyle();
            lblTitle = new Label();
            lblSubtitle = new Label();
            tlpBody = new TableLayoutPanel();
            pnlList = new Panel();
            dgvNotifications = new DataGridView();
            colDate = new DataGridViewTextBoxColumn();
            colTitle = new DataGridViewTextBoxColumn();
            colAudience = new DataGridViewTextBoxColumn();
            pnlListHeader = new Panel();
            lblListTitle = new Label();
            btnRefresh = new Button();
            pnlDetail = new Panel();
            txtContent = new TextBox();
            lblMeta = new Label();
            lblDetailTitle = new Label();
            pnlFooter = new Panel();
            lblCount = new Label();
            tlpBody.SuspendLayout();
            pnlList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNotifications).BeginInit();
            pnlListHeader.SuspendLayout();
            pnlDetail.SuspendLayout();
            pnlFooter.SuspendLayout();
            SuspendLayout();
            //
            // lblTitle
            //
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Font = new Font("Segoe UI", 23F, FontStyle.Bold);
            lblTitle.Location = new Point(24, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(1002, 44);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Thông báo";
            //
            // lblSubtitle
            //
            lblSubtitle.Dock = DockStyle.Top;
            lblSubtitle.ForeColor = Color.FromArgb(75, 94, 119);
            lblSubtitle.Location = new Point(24, 64);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(1002, 30);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Các thông báo về sự kiện đã được Ban Chấp hành duyệt và đăng";
            //
            // tlpBody
            //
            tlpBody.ColumnCount = 2;
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            tlpBody.Controls.Add(pnlList, 0, 0);
            tlpBody.Controls.Add(pnlDetail, 1, 0);
            tlpBody.Dock = DockStyle.Fill;
            tlpBody.Location = new Point(24, 94);
            tlpBody.Name = "tlpBody";
            tlpBody.RowCount = 1;
            tlpBody.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpBody.Size = new Size(1002, 504);
            tlpBody.TabIndex = 2;
            //
            // pnlList
            //
            pnlList.BackColor = Color.White;
            pnlList.Controls.Add(dgvNotifications);
            pnlList.Controls.Add(pnlListHeader);
            pnlList.Dock = DockStyle.Fill;
            pnlList.Margin = new Padding(0, 0, 10, 0);
            pnlList.Name = "pnlList";
            pnlList.Padding = new Padding(14);
            pnlList.TabIndex = 0;
            //
            // dgvNotifications
            //
            dgvNotifications.AllowUserToAddRows = false;
            dgvNotifications.AllowUserToDeleteRows = false;
            dgvNotifications.AllowUserToResizeRows = false;
            altStyle.BackColor = Color.FromArgb(242, 246, 250);
            dgvNotifications.AlternatingRowsDefaultCellStyle = altStyle;
            dgvNotifications.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNotifications.BackgroundColor = Color.White;
            dgvNotifications.BorderStyle = BorderStyle.None;
            dgvNotifications.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            headerStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = Color.FromArgb(237, 243, 250);
            headerStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            headerStyle.ForeColor = Color.FromArgb(20, 40, 72);
            headerStyle.Padding = new Padding(8, 3, 8, 3);
            headerStyle.SelectionBackColor = Color.FromArgb(225, 237, 252);
            headerStyle.SelectionForeColor = Color.FromArgb(20, 40, 72);
            dgvNotifications.ColumnHeadersDefaultCellStyle = headerStyle;
            dgvNotifications.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNotifications.Columns.AddRange(new DataGridViewColumn[] { colDate, colTitle, colAudience });
            cellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            cellStyle.BackColor = Color.White;
            cellStyle.Font = new Font("Segoe UI", 10F);
            cellStyle.ForeColor = Color.FromArgb(28, 46, 70);
            cellStyle.Padding = new Padding(8, 2, 8, 2);
            cellStyle.SelectionBackColor = Color.FromArgb(225, 237, 252);
            cellStyle.SelectionForeColor = Color.FromArgb(20, 40, 72);
            cellStyle.WrapMode = DataGridViewTriState.False;
            dgvNotifications.DefaultCellStyle = cellStyle;
            dgvNotifications.Dock = DockStyle.Fill;
            dgvNotifications.EnableHeadersVisualStyles = false;
            dgvNotifications.GridColor = Color.FromArgb(227, 234, 243);
            dgvNotifications.MultiSelect = false;
            dgvNotifications.Name = "dgvNotifications";
            dgvNotifications.ReadOnly = true;
            dgvNotifications.RowHeadersVisible = false;
            dgvNotifications.RowTemplate.Height = 39;
            dgvNotifications.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNotifications.TabIndex = 1;
            //
            // colDate
            //
            colDate.DataPropertyName = "SendDate";
            dateStyle.Format = "dd/MM/yyyy HH:mm";
            colDate.DefaultCellStyle = dateStyle;
            colDate.FillWeight = 70F;
            colDate.HeaderText = "Ngày đăng";
            colDate.Name = "colDate";
            colDate.ReadOnly = true;
            //
            // colTitle
            //
            colTitle.DataPropertyName = "Title";
            colTitle.FillWeight = 170F;
            colTitle.HeaderText = "Tiêu đề";
            colTitle.Name = "colTitle";
            colTitle.ReadOnly = true;
            //
            // colAudience
            //
            colAudience.DataPropertyName = "TargetAudience";
            colAudience.FillWeight = 80F;
            colAudience.HeaderText = "Đối tượng";
            colAudience.Name = "colAudience";
            colAudience.ReadOnly = true;
            //
            // pnlListHeader
            //
            pnlListHeader.Controls.Add(lblListTitle);
            pnlListHeader.Controls.Add(btnRefresh);
            pnlListHeader.Dock = DockStyle.Top;
            pnlListHeader.Name = "pnlListHeader";
            pnlListHeader.Padding = new Padding(0, 0, 0, 10);
            pnlListHeader.Size = new Size(560, 48);
            pnlListHeader.TabIndex = 0;
            //
            // lblListTitle
            //
            lblListTitle.Dock = DockStyle.Fill;
            lblListTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblListTitle.Name = "lblListTitle";
            lblListTitle.TabIndex = 0;
            lblListTitle.Text = "Danh sách thông báo";
            lblListTitle.TextAlign = ContentAlignment.MiddleLeft;
            //
            // btnRefresh
            //
            btnRefresh.BackColor = Color.White;
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.Dock = DockStyle.Right;
            btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(219, 228, 239);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(100, 38);
            btnRefresh.TabIndex = 1;
            btnRefresh.Text = "Làm mới";
            btnRefresh.UseVisualStyleBackColor = false;
            //
            // pnlDetail
            //
            pnlDetail.BackColor = Color.White;
            pnlDetail.Controls.Add(txtContent);
            pnlDetail.Controls.Add(lblMeta);
            pnlDetail.Controls.Add(lblDetailTitle);
            pnlDetail.Dock = DockStyle.Fill;
            pnlDetail.Margin = new Padding(0);
            pnlDetail.Name = "pnlDetail";
            pnlDetail.Padding = new Padding(14);
            pnlDetail.TabIndex = 1;
            //
            // txtContent
            //
            txtContent.BackColor = Color.White;
            txtContent.BorderStyle = BorderStyle.None;
            txtContent.Dock = DockStyle.Fill;
            txtContent.Multiline = true;
            txtContent.Name = "txtContent";
            txtContent.ReadOnly = true;
            txtContent.ScrollBars = ScrollBars.Vertical;
            txtContent.TabIndex = 2;
            //
            // lblMeta
            //
            lblMeta.Dock = DockStyle.Top;
            lblMeta.ForeColor = Color.FromArgb(75, 94, 119);
            lblMeta.Name = "lblMeta";
            lblMeta.Size = new Size(400, 30);
            lblMeta.TabIndex = 1;
            //
            // lblDetailTitle
            //
            lblDetailTitle.AutoEllipsis = true;
            lblDetailTitle.Dock = DockStyle.Top;
            lblDetailTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblDetailTitle.Name = "lblDetailTitle";
            lblDetailTitle.Size = new Size(400, 48);
            lblDetailTitle.TabIndex = 0;
            lblDetailTitle.Text = "Chọn một thông báo để xem nội dung";
            lblDetailTitle.TextAlign = ContentAlignment.MiddleLeft;
            //
            // pnlFooter
            //
            pnlFooter.Controls.Add(lblCount);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Padding = new Padding(14, 0, 14, 0);
            pnlFooter.Size = new Size(1002, 40);
            pnlFooter.TabIndex = 3;
            //
            // lblCount
            //
            lblCount.Dock = DockStyle.Fill;
            lblCount.ForeColor = Color.FromArgb(75, 94, 119);
            lblCount.Name = "lblCount";
            lblCount.TabIndex = 0;
            lblCount.Text = "Có 0 thông báo";
            lblCount.TextAlign = ContentAlignment.MiddleLeft;
            //
            // ucThongBao
            //
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(242, 246, 250);
            Controls.Add(tlpBody);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            Controls.Add(pnlFooter);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(28, 46, 70);
            Name = "ucThongBao";
            Padding = new Padding(24, 20, 24, 12);
            Size = new Size(1050, 650);
            tlpBody.ResumeLayout(false);
            pnlList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvNotifications).EndInit();
            pnlListHeader.ResumeLayout(false);
            pnlDetail.ResumeLayout(false);
            pnlDetail.PerformLayout();
            pnlFooter.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitle;
        private Label lblSubtitle;
        private TableLayoutPanel tlpBody;
        private Panel pnlList;
        private DataGridView dgvNotifications;
        private DataGridViewTextBoxColumn colDate;
        private DataGridViewTextBoxColumn colTitle;
        private DataGridViewTextBoxColumn colAudience;
        private Panel pnlListHeader;
        private Label lblListTitle;
        private Button btnRefresh;
        private Panel pnlDetail;
        private TextBox txtContent;
        private Label lblMeta;
        private Label lblDetailTitle;
        private Panel pnlFooter;
        private Label lblCount;
    }
}
