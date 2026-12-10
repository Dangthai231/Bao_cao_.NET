namespace EventManager.UI.UserControls.CanBo
{
    partial class ucThongBaoCanBo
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
            DataGridViewCellStyle dateStyle = new DataGridViewCellStyle();
            lblTitle = new Label();
            lblSubtitle = new Label();
            tlpBody = new TableLayoutPanel();
            pnlList = new Panel();
            dgvNotifications = new DataGridView();
            colTitle = new DataGridViewTextBoxColumn();
            colSendDate = new DataGridViewTextBoxColumn();
            pnlListGap = new Panel();
            pnlSearchRow = new Panel();
            txtSearch = new TextBox();
            lblCount = new Label();
            pnlDetail = new Panel();
            txtContent = new TextBox();
            lblMeta = new Label();
            lblDetailTitle = new Label();
            tlpBody.SuspendLayout();
            pnlList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNotifications).BeginInit();
            pnlSearchRow.SuspendLayout();
            pnlDetail.SuspendLayout();
            SuspendLayout();
            //
            // lblTitle
            //
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Font = new Font("Segoe UI", 23F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(28, 46, 70);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(1002, 54);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Thông báo";
            //
            // lblSubtitle
            //
            lblSubtitle.Dock = DockStyle.Top;
            lblSubtitle.ForeColor = Color.FromArgb(75, 94, 119);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(1002, 34);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Xem các thông báo Admin gửi tới cán bộ";
            //
            // tlpBody: danh sách (trái 55%) + nội dung thông báo (phải 45%)
            //
            tlpBody.ColumnCount = 2;
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            tlpBody.Controls.Add(pnlList, 0, 0);
            tlpBody.Controls.Add(pnlDetail, 1, 0);
            tlpBody.Dock = DockStyle.Fill;
            tlpBody.Name = "tlpBody";
            tlpBody.TabIndex = 2;
            //
            // pnlList: ô tìm kiếm + danh sách thông báo
            //
            pnlList.BackColor = Color.White;
            pnlList.Controls.Add(dgvNotifications);
            pnlList.Controls.Add(pnlListGap);
            pnlList.Controls.Add(pnlSearchRow);
            pnlList.Dock = DockStyle.Fill;
            pnlList.Margin = new Padding(0, 0, 12, 0);
            pnlList.Name = "pnlList";
            pnlList.Padding = new Padding(14);
            pnlList.TabIndex = 0;
            //
            // dgvNotifications
            //
            dgvNotifications.AllowUserToAddRows = false;
            dgvNotifications.AllowUserToResizeRows = false;
            dgvNotifications.AutoGenerateColumns = false;
            dgvNotifications.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNotifications.BackgroundColor = Color.White;
            dgvNotifications.BorderStyle = BorderStyle.None;
            dgvNotifications.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            headerStyle.BackColor = Color.FromArgb(237, 243, 250);
            headerStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvNotifications.ColumnHeadersDefaultCellStyle = headerStyle;
            dgvNotifications.ColumnHeadersHeight = 38;
            dgvNotifications.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvNotifications.Columns.AddRange(new DataGridViewColumn[] { colTitle, colSendDate });
            cellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            cellStyle.SelectionForeColor = Color.FromArgb(28, 46, 70);
            dgvNotifications.DefaultCellStyle = cellStyle;
            dgvNotifications.Dock = DockStyle.Fill;
            dgvNotifications.EnableHeadersVisualStyles = false;
            dgvNotifications.MultiSelect = false;
            dgvNotifications.Name = "dgvNotifications";
            dgvNotifications.ReadOnly = true;
            dgvNotifications.RowHeadersVisible = false;
            dgvNotifications.RowTemplate.Height = 36;
            dgvNotifications.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNotifications.TabIndex = 2;
            //
            // colTitle
            //
            colTitle.DataPropertyName = "Title";
            colTitle.FillWeight = 52F;
            colTitle.HeaderText = "Tiêu đề";
            colTitle.Name = "colTitle";
            colTitle.ReadOnly = true;
            //
            // colSendDate
            //
            colSendDate.DataPropertyName = "SendDate";
            dateStyle.Format = "dd/MM/yyyy HH:mm";
            colSendDate.DefaultCellStyle = dateStyle;
            colSendDate.FillWeight = 30F;
            colSendDate.HeaderText = "Ngày gửi";
            colSendDate.Name = "colSendDate";
            colSendDate.ReadOnly = true;
            //
            // pnlListGap: khoảng trống giữa ô tìm kiếm và danh sách
            //
            pnlListGap.Dock = DockStyle.Top;
            pnlListGap.Name = "pnlListGap";
            pnlListGap.Size = new Size(100, 8);
            pnlListGap.TabIndex = 1;
            //
            // pnlSearchRow
            //
            pnlSearchRow.Controls.Add(txtSearch);
            pnlSearchRow.Controls.Add(lblCount);
            pnlSearchRow.Dock = DockStyle.Top;
            pnlSearchRow.Name = "pnlSearchRow";
            pnlSearchRow.Size = new Size(100, 40);
            pnlSearchRow.TabIndex = 0;
            //
            // txtSearch
            //
            txtSearch.Dock = DockStyle.Fill;
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Tìm theo mã, tiêu đề, nội dung";
            txtSearch.TabIndex = 0;
            //
            // lblCount
            //
            lblCount.Dock = DockStyle.Right;
            lblCount.ForeColor = Color.FromArgb(75, 94, 119);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(140, 40);
            lblCount.TabIndex = 1;
            lblCount.TextAlign = ContentAlignment.MiddleRight;
            //
            // pnlDetail: nội dung thông báo đang chọn
            //
            pnlDetail.BackColor = Color.White;
            pnlDetail.Controls.Add(txtContent);
            pnlDetail.Controls.Add(lblMeta);
            pnlDetail.Controls.Add(lblDetailTitle);
            pnlDetail.Dock = DockStyle.Fill;
            pnlDetail.Name = "pnlDetail";
            pnlDetail.Padding = new Padding(18);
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
            lblMeta.Size = new Size(100, 30);
            lblMeta.TabIndex = 1;
            //
            // lblDetailTitle
            //
            lblDetailTitle.Dock = DockStyle.Top;
            lblDetailTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblDetailTitle.ForeColor = Color.FromArgb(28, 46, 70);
            lblDetailTitle.Name = "lblDetailTitle";
            lblDetailTitle.Size = new Size(100, 60);
            lblDetailTitle.TabIndex = 0;
            //
            // ucThongBaoCanBo
            //
            BackColor = Color.FromArgb(242, 246, 250);
            Controls.Add(tlpBody);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            Font = new Font("Segoe UI", 10F);
            Name = "ucThongBaoCanBo";
            Padding = new Padding(24, 20, 24, 20);
            Size = new Size(1050, 650);
            tlpBody.ResumeLayout(false);
            pnlList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvNotifications).EndInit();
            pnlSearchRow.ResumeLayout(false);
            pnlSearchRow.PerformLayout();
            pnlDetail.ResumeLayout(false);
            pnlDetail.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitle;
        private Label lblSubtitle;
        private TableLayoutPanel tlpBody;
        private Panel pnlList;
        private DataGridView dgvNotifications;
        private DataGridViewTextBoxColumn colTitle;
        private DataGridViewTextBoxColumn colSendDate;
        private Panel pnlListGap;
        private Panel pnlSearchRow;
        private TextBox txtSearch;
        private Label lblCount;
        private Panel pnlDetail;
        private TextBox txtContent;
        private Label lblMeta;
        private Label lblDetailTitle;
    }
}
