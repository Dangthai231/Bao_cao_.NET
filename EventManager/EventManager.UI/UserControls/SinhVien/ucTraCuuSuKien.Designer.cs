namespace EventManager.UI.UserControls.SinhVien
{
    partial class ucTraCuuSuKien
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
            tlpCards = new TableLayoutPanel();
            lblStatTotal = new SinhVienMetricLabel();
            lblStatUpcoming = new SinhVienMetricLabel();
            lblStatOpen = new SinhVienMetricLabel();
            lblStatRegistered = new SinhVienMetricLabel();
            pnlList = new Panel();
            dgvEvents = new DataGridView();
            colTitle = new DataGridViewTextBoxColumn();
            colStartDate = new DataGridViewTextBoxColumn();
            colLocation = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            colSlot = new DataGridViewTextBoxColumn();
            colMyStatus = new DataGridViewTextBoxColumn();
            tlpFilter = new TableLayoutPanel();
            pnlKeyword = new Panel();
            txtKeyword = new TextBox();
            lblKeyword = new Label();
            pnlFrom = new Panel();
            dtpFrom = new DateTimePicker();
            lblFrom = new Label();
            pnlTo = new Panel();
            dtpTo = new DateTimePicker();
            lblTo = new Label();
            pnlFilterButtons = new FlowLayoutPanel();
            btnSearch = new Button();
            btnClear = new Button();
            pnlListHeader = new Panel();
            pnlListHeaderGap1 = new Panel();
            lblListTitle = new Label();
            btnRegister = new Button();
            btnViewDetail = new Button();
            pnlFooter = new Panel();
            lblCount = new Label();
            tlpCards.SuspendLayout();
            pnlList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEvents).BeginInit();
            tlpFilter.SuspendLayout();
            pnlKeyword.SuspendLayout();
            pnlFrom.SuspendLayout();
            pnlTo.SuspendLayout();
            pnlFilterButtons.SuspendLayout();
            pnlListHeader.SuspendLayout();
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
            lblTitle.Text = "Tra cứu sự kiện";
            //
            // lblSubtitle
            //
            lblSubtitle.Dock = DockStyle.Top;
            lblSubtitle.ForeColor = Color.FromArgb(75, 94, 119);
            lblSubtitle.Location = new Point(24, 64);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(1002, 26);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Tìm kiếm, lọc theo ngày, xem chi tiết và đăng ký tham gia sự kiện";
            //
            // tlpCards
            //
            tlpCards.ColumnCount = 4;
            tlpCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpCards.Controls.Add(lblStatTotal, 0, 0);
            tlpCards.Controls.Add(lblStatUpcoming, 1, 0);
            tlpCards.Controls.Add(lblStatOpen, 2, 0);
            tlpCards.Controls.Add(lblStatRegistered, 3, 0);
            tlpCards.Dock = DockStyle.Top;
            tlpCards.Location = new Point(24, 90);
            tlpCards.Name = "tlpCards";
            tlpCards.RowCount = 1;
            tlpCards.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpCards.Size = new Size(1002, 96);
            tlpCards.TabIndex = 2;
            //
            // lblStatTotal
            //
            lblStatTotal.BackColor = Color.White;
            lblStatTotal.Dock = DockStyle.Fill;
            lblStatTotal.ForeColor = Color.FromArgb(22, 99, 192);
            lblStatTotal.Glyph = "";
            lblStatTotal.Margin = new Padding(0, 4, 10, 10);
            lblStatTotal.Name = "lblStatTotal";
            lblStatTotal.TabIndex = 0;
            lblStatTotal.Text = "Tổng sự kiện\n0";
            //
            // lblStatUpcoming
            //
            lblStatUpcoming.BackColor = Color.White;
            lblStatUpcoming.Dock = DockStyle.Fill;
            lblStatUpcoming.ForeColor = Color.FromArgb(116, 76, 173);
            lblStatUpcoming.Glyph = "";
            lblStatUpcoming.Margin = new Padding(0, 4, 10, 10);
            lblStatUpcoming.Name = "lblStatUpcoming";
            lblStatUpcoming.TabIndex = 1;
            lblStatUpcoming.Text = "Sắp diễn ra\n0";
            //
            // lblStatOpen
            //
            lblStatOpen.BackColor = Color.White;
            lblStatOpen.Dock = DockStyle.Fill;
            lblStatOpen.ForeColor = Color.FromArgb(10, 130, 89);
            lblStatOpen.Glyph = "";
            lblStatOpen.Margin = new Padding(0, 4, 10, 10);
            lblStatOpen.Name = "lblStatOpen";
            lblStatOpen.TabIndex = 2;
            lblStatOpen.Text = "Có thể đăng ký\n0";
            //
            // lblStatRegistered
            //
            lblStatRegistered.BackColor = Color.White;
            lblStatRegistered.Dock = DockStyle.Fill;
            lblStatRegistered.ForeColor = Color.FromArgb(156, 93, 0);
            lblStatRegistered.Glyph = "";
            lblStatRegistered.Margin = new Padding(0, 4, 0, 10);
            lblStatRegistered.Name = "lblStatRegistered";
            lblStatRegistered.TabIndex = 3;
            lblStatRegistered.Text = "Bạn đã đăng ký\n0";
            //
            // pnlList
            //
            pnlList.BackColor = Color.White;
            pnlList.Controls.Add(dgvEvents);
            pnlList.Controls.Add(tlpFilter);
            pnlList.Controls.Add(pnlListHeader);
            pnlList.Dock = DockStyle.Fill;
            pnlList.Location = new Point(24, 186);
            pnlList.Name = "pnlList";
            pnlList.Padding = new Padding(14);
            pnlList.Size = new Size(1002, 412);
            pnlList.TabIndex = 3;
            //
            // dgvEvents
            //
            dgvEvents.AllowUserToAddRows = false;
            dgvEvents.AllowUserToDeleteRows = false;
            dgvEvents.AllowUserToResizeRows = false;
            altStyle.BackColor = Color.FromArgb(242, 246, 250);
            dgvEvents.AlternatingRowsDefaultCellStyle = altStyle;
            dgvEvents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEvents.BackgroundColor = Color.White;
            dgvEvents.BorderStyle = BorderStyle.None;
            dgvEvents.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            headerStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = Color.FromArgb(237, 243, 250);
            headerStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            headerStyle.ForeColor = Color.FromArgb(20, 40, 72);
            headerStyle.Padding = new Padding(8, 3, 8, 3);
            headerStyle.SelectionBackColor = Color.FromArgb(225, 237, 252);
            headerStyle.SelectionForeColor = Color.FromArgb(20, 40, 72);
            headerStyle.WrapMode = DataGridViewTriState.True;
            dgvEvents.ColumnHeadersDefaultCellStyle = headerStyle;
            dgvEvents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEvents.Columns.AddRange(new DataGridViewColumn[] { colTitle, colStartDate, colLocation, colStatus, colSlot, colMyStatus });
            cellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            cellStyle.BackColor = Color.White;
            cellStyle.Font = new Font("Segoe UI", 10F);
            cellStyle.ForeColor = Color.FromArgb(28, 46, 70);
            cellStyle.Padding = new Padding(8, 2, 8, 2);
            cellStyle.SelectionBackColor = Color.FromArgb(225, 237, 252);
            cellStyle.SelectionForeColor = Color.FromArgb(20, 40, 72);
            cellStyle.WrapMode = DataGridViewTriState.False;
            dgvEvents.DefaultCellStyle = cellStyle;
            dgvEvents.Dock = DockStyle.Fill;
            dgvEvents.EnableHeadersVisualStyles = false;
            dgvEvents.GridColor = Color.FromArgb(227, 234, 243);
            dgvEvents.Location = new Point(14, 138);
            dgvEvents.MultiSelect = false;
            dgvEvents.Name = "dgvEvents";
            dgvEvents.ReadOnly = true;
            dgvEvents.RowHeadersVisible = false;
            dgvEvents.RowTemplate.Height = 39;
            dgvEvents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEvents.Size = new Size(974, 260);
            dgvEvents.TabIndex = 2;
            //
            // colTitle
            //
            colTitle.DataPropertyName = "Title";
            colTitle.FillWeight = 180F;
            colTitle.HeaderText = "Tên sự kiện";
            colTitle.MinimumWidth = 82;
            colTitle.Name = "colTitle";
            colTitle.ReadOnly = true;
            //
            // colStartDate
            //
            colStartDate.DataPropertyName = "StartDate";
            dateStyle.Format = "dd/MM/yyyy HH:mm";
            colStartDate.DefaultCellStyle = dateStyle;
            colStartDate.FillWeight = 105F;
            colStartDate.HeaderText = "Bắt đầu";
            colStartDate.MinimumWidth = 82;
            colStartDate.Name = "colStartDate";
            colStartDate.ReadOnly = true;
            //
            // colLocation
            //
            colLocation.DataPropertyName = "Location";
            colLocation.FillWeight = 140F;
            colLocation.HeaderText = "Địa điểm";
            colLocation.MinimumWidth = 82;
            colLocation.Name = "colLocation";
            colLocation.ReadOnly = true;
            //
            // colStatus
            //
            colStatus.DataPropertyName = "Status";
            colStatus.HeaderText = "Trạng thái";
            colStatus.MinimumWidth = 82;
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            //
            // colSlot
            //
            colSlot.DataPropertyName = "SlotText";
            colSlot.FillWeight = 70F;
            colSlot.HeaderText = "Đăng ký";
            colSlot.MinimumWidth = 70;
            colSlot.Name = "colSlot";
            colSlot.ReadOnly = true;
            //
            // colMyStatus
            //
            colMyStatus.DataPropertyName = "MyStatusText";
            colMyStatus.FillWeight = 110F;
            colMyStatus.HeaderText = "Của tôi";
            colMyStatus.MinimumWidth = 82;
            colMyStatus.Name = "colMyStatus";
            colMyStatus.ReadOnly = true;
            //
            // tlpFilter
            //
            tlpFilter.BackColor = Color.FromArgb(243, 247, 252);
            tlpFilter.ColumnCount = 4;
            tlpFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80F));
            tlpFilter.Controls.Add(pnlKeyword, 0, 0);
            tlpFilter.Controls.Add(pnlFrom, 1, 0);
            tlpFilter.Controls.Add(pnlTo, 2, 0);
            tlpFilter.Controls.Add(pnlFilterButtons, 3, 0);
            tlpFilter.Dock = DockStyle.Top;
            tlpFilter.Location = new Point(14, 62);
            tlpFilter.Name = "tlpFilter";
            tlpFilter.Padding = new Padding(12, 10, 12, 8);
            tlpFilter.RowCount = 1;
            tlpFilter.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
            tlpFilter.Size = new Size(974, 76);
            tlpFilter.TabIndex = 1;
            //
            // pnlKeyword
            //
            pnlKeyword.Controls.Add(txtKeyword);
            pnlKeyword.Controls.Add(lblKeyword);
            pnlKeyword.Dock = DockStyle.Fill;
            pnlKeyword.Margin = new Padding(0, 0, 10, 0);
            pnlKeyword.Name = "pnlKeyword";
            pnlKeyword.TabIndex = 0;
            //
            // txtKeyword
            //
            txtKeyword.BackColor = Color.White;
            txtKeyword.BorderStyle = BorderStyle.FixedSingle;
            txtKeyword.Dock = DockStyle.Top;
            txtKeyword.ForeColor = Color.FromArgb(28, 46, 70);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.PlaceholderText = "Tên sự kiện, địa điểm";
            txtKeyword.TabIndex = 1;
            //
            // lblKeyword
            //
            lblKeyword.Dock = DockStyle.Top;
            lblKeyword.ForeColor = Color.FromArgb(65, 88, 116);
            lblKeyword.Name = "lblKeyword";
            lblKeyword.Size = new Size(100, 21);
            lblKeyword.TabIndex = 0;
            lblKeyword.Text = "Từ khóa";
            //
            // pnlFrom
            //
            pnlFrom.Controls.Add(dtpFrom);
            pnlFrom.Controls.Add(lblFrom);
            pnlFrom.Dock = DockStyle.Fill;
            pnlFrom.Margin = new Padding(0, 0, 6, 0);
            pnlFrom.Name = "pnlFrom";
            pnlFrom.TabIndex = 1;
            //
            // dtpFrom
            //
            dtpFrom.AccessibleName = "Từ ngày";
            dtpFrom.Checked = false;
            dtpFrom.CustomFormat = "'Chưa chọn'";
            dtpFrom.Dock = DockStyle.Top;
            dtpFrom.Format = DateTimePickerFormat.Custom;
            dtpFrom.Name = "dtpFrom";
            dtpFrom.ShowCheckBox = true;
            dtpFrom.TabIndex = 1;
            //
            // lblFrom
            //
            lblFrom.Dock = DockStyle.Top;
            lblFrom.ForeColor = Color.FromArgb(65, 88, 116);
            lblFrom.Name = "lblFrom";
            lblFrom.Size = new Size(100, 21);
            lblFrom.TabIndex = 0;
            lblFrom.Text = "Từ ngày";
            //
            // pnlTo
            //
            pnlTo.Controls.Add(dtpTo);
            pnlTo.Controls.Add(lblTo);
            pnlTo.Dock = DockStyle.Fill;
            pnlTo.Margin = new Padding(0, 0, 10, 0);
            pnlTo.Name = "pnlTo";
            pnlTo.TabIndex = 2;
            //
            // dtpTo
            //
            dtpTo.AccessibleName = "Đến ngày";
            dtpTo.Checked = false;
            dtpTo.CustomFormat = "'Chưa chọn'";
            dtpTo.Dock = DockStyle.Top;
            dtpTo.Format = DateTimePickerFormat.Custom;
            dtpTo.Name = "dtpTo";
            dtpTo.ShowCheckBox = true;
            dtpTo.TabIndex = 1;
            //
            // lblTo
            //
            lblTo.Dock = DockStyle.Top;
            lblTo.ForeColor = Color.FromArgb(65, 88, 116);
            lblTo.Name = "lblTo";
            lblTo.Size = new Size(100, 21);
            lblTo.TabIndex = 0;
            lblTo.Text = "Đến ngày";
            //
            // pnlFilterButtons
            //
            pnlFilterButtons.Controls.Add(btnSearch);
            pnlFilterButtons.Controls.Add(btnClear);
            pnlFilterButtons.Dock = DockStyle.Fill;
            pnlFilterButtons.FlowDirection = FlowDirection.RightToLeft;
            pnlFilterButtons.Margin = new Padding(0);
            pnlFilterButtons.Name = "pnlFilterButtons";
            pnlFilterButtons.Padding = new Padding(10, 21, 0, 0);
            pnlFilterButtons.TabIndex = 3;
            pnlFilterButtons.WrapContents = false;
            //
            // btnSearch
            //
            btnSearch.AccessibleName = "Tìm sự kiện";
            btnSearch.BackColor = Color.FromArgb(20, 40, 72);
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatAppearance.MouseOverBackColor = Color.FromArgb(31, 83, 145);
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe MDL2 Assets", 10F);
            btnSearch.ForeColor = Color.White;
            btnSearch.Margin = new Padding(0);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(32, 27);
            btnSearch.TabIndex = 0;
            btnSearch.Text = "";
            btnSearch.UseVisualStyleBackColor = false;
            //
            // btnClear
            //
            btnClear.AccessibleName = "Xóa bộ lọc";
            btnClear.BackColor = Color.White;
            btnClear.Cursor = Cursors.Hand;
            btnClear.FlatAppearance.BorderColor = Color.FromArgb(219, 228, 239);
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe MDL2 Assets", 10F);
            btnClear.Margin = new Padding(0, 0, 6, 0);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(32, 27);
            btnClear.TabIndex = 1;
            btnClear.Text = "";
            btnClear.UseVisualStyleBackColor = false;
            //
            // pnlListHeader
            //
            pnlListHeader.Controls.Add(lblListTitle);
            pnlListHeader.Controls.Add(btnViewDetail);
            pnlListHeader.Controls.Add(pnlListHeaderGap1);
            pnlListHeader.Controls.Add(btnRegister);
            pnlListHeader.Dock = DockStyle.Top;
            pnlListHeader.Location = new Point(14, 14);
            pnlListHeader.Name = "pnlListHeader";
            pnlListHeader.Padding = new Padding(0, 0, 0, 10);
            pnlListHeader.Size = new Size(974, 48);
            pnlListHeader.TabIndex = 0;
            //
            // pnlListHeaderGap1
            //
            pnlListHeaderGap1.Dock = DockStyle.Right;
            pnlListHeaderGap1.Name = "pnlListHeaderGap1";
            pnlListHeaderGap1.Size = new Size(10, 38);
            pnlListHeaderGap1.TabIndex = 9;
            //
            // lblListTitle
            //
            lblListTitle.Dock = DockStyle.Fill;
            lblListTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblListTitle.Name = "lblListTitle";
            lblListTitle.TabIndex = 0;
            lblListTitle.Text = "Danh sách sự kiện";
            lblListTitle.TextAlign = ContentAlignment.MiddleLeft;
            //
            // btnRegister
            //
            btnRegister.BackColor = Color.FromArgb(24, 98, 184);
            btnRegister.Cursor = Cursors.Hand;
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.FlatAppearance.MouseOverBackColor = Color.FromArgb(43, 75, 119);
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRegister.ForeColor = Color.White;
            btnRegister.Dock = DockStyle.Right;
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(170, 36);
            btnRegister.TabIndex = 0;
            btnRegister.Text = "+ Đăng ký tham gia";
            btnRegister.UseVisualStyleBackColor = false;
            //
            // btnViewDetail
            //
            btnViewDetail.BackColor = Color.White;
            btnViewDetail.Cursor = Cursors.Hand;
            btnViewDetail.FlatAppearance.BorderColor = Color.FromArgb(219, 228, 239);
            btnViewDetail.FlatStyle = FlatStyle.Flat;
            btnViewDetail.Dock = DockStyle.Right;
            btnViewDetail.Name = "btnViewDetail";
            btnViewDetail.Size = new Size(120, 36);
            btnViewDetail.TabIndex = 1;
            btnViewDetail.Text = "Xem chi tiết";
            btnViewDetail.UseVisualStyleBackColor = false;
            //
            // pnlFooter
            //
            pnlFooter.Controls.Add(lblCount);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Location = new Point(24, 598);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Padding = new Padding(14, 0, 14, 0);
            pnlFooter.Size = new Size(1002, 40);
            pnlFooter.TabIndex = 4;
            //
            // lblCount
            //
            lblCount.Dock = DockStyle.Fill;
            lblCount.ForeColor = Color.FromArgb(75, 94, 119);
            lblCount.Name = "lblCount";
            lblCount.TabIndex = 0;
            lblCount.Text = "Tìm thấy 0 sự kiện";
            lblCount.TextAlign = ContentAlignment.MiddleLeft;
            //
            // ucTraCuuSuKien
            //
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(242, 246, 250);
            Controls.Add(pnlList);
            Controls.Add(tlpCards);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            Controls.Add(pnlFooter);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(28, 46, 70);
            Name = "ucTraCuuSuKien";
            Padding = new Padding(24, 20, 24, 12);
            Size = new Size(1050, 650);
            tlpCards.ResumeLayout(false);
            pnlList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvEvents).EndInit();
            tlpFilter.ResumeLayout(false);
            pnlKeyword.ResumeLayout(false);
            pnlKeyword.PerformLayout();
            pnlFrom.ResumeLayout(false);
            pnlTo.ResumeLayout(false);
            pnlFilterButtons.ResumeLayout(false);
            pnlListHeader.ResumeLayout(false);
            pnlListHeader.PerformLayout();
            pnlFooter.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitle;
        private Label lblSubtitle;
        private TableLayoutPanel tlpCards;
        private SinhVienMetricLabel lblStatTotal;
        private SinhVienMetricLabel lblStatUpcoming;
        private SinhVienMetricLabel lblStatOpen;
        private SinhVienMetricLabel lblStatRegistered;
        private Panel pnlList;
        private DataGridView dgvEvents;
        private DataGridViewTextBoxColumn colTitle;
        private DataGridViewTextBoxColumn colStartDate;
        private DataGridViewTextBoxColumn colLocation;
        private DataGridViewTextBoxColumn colStatus;
        private DataGridViewTextBoxColumn colSlot;
        private DataGridViewTextBoxColumn colMyStatus;
        private TableLayoutPanel tlpFilter;
        private Panel pnlKeyword;
        private TextBox txtKeyword;
        private Label lblKeyword;
        private Panel pnlFrom;
        private DateTimePicker dtpFrom;
        private Label lblFrom;
        private Panel pnlTo;
        private DateTimePicker dtpTo;
        private Label lblTo;
        private FlowLayoutPanel pnlFilterButtons;
        private Button btnSearch;
        private Button btnClear;
        private Panel pnlListHeader;
        private Label lblListTitle;
        private Panel pnlListHeaderGap1;
        private Button btnRegister;
        private Button btnViewDetail;
        private Panel pnlFooter;
        private Label lblCount;
    }
}
