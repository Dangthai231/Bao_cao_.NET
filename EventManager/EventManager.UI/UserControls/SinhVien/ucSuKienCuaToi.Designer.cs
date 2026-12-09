namespace EventManager.UI.UserControls.SinhVien
{
    partial class ucSuKienCuaToi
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
            lblTotal = new SinhVienMetricLabel();
            lblUpcoming = new SinhVienMetricLabel();
            lblAttended = new SinhVienMetricLabel();
            lblAbsent = new SinhVienMetricLabel();
            pnlList = new Panel();
            dgvRegistrations = new DataGridView();
            colCode = new DataGridViewTextBoxColumn();
            colEvent = new DataGridViewTextBoxColumn();
            colStartDate = new DataGridViewTextBoxColumn();
            colLocation = new DataGridViewTextBoxColumn();
            colEventStatus = new DataGridViewTextBoxColumn();
            colConfirmation = new DataGridViewTextBoxColumn();
            colAttendance = new DataGridViewTextBoxColumn();
            tlpFilter = new TableLayoutPanel();
            pnlShow = new Panel();
            cboFilter = new ComboBox();
            lblFilter = new Label();
            lblFilterHint = new Label();
            pnlListHeader = new Panel();
            pnlListHeaderGap1 = new Panel();
            pnlListHeaderGap2 = new Panel();
            lblListTitle = new Label();
            btnCancel = new Button();
            btnViewInfo = new Button();
            btnRefresh = new Button();
            pnlFooter = new Panel();
            lblCount = new Label();
            tlpCards.SuspendLayout();
            pnlList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRegistrations).BeginInit();
            tlpFilter.SuspendLayout();
            pnlShow.SuspendLayout();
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
            lblTitle.Text = "Sự kiện đã đăng ký";
            //
            // lblSubtitle
            //
            lblSubtitle.Dock = DockStyle.Top;
            lblSubtitle.ForeColor = Color.FromArgb(75, 94, 119);
            lblSubtitle.Location = new Point(24, 64);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(1002, 26);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Xem thông tin đăng ký, hủy đăng ký và theo dõi trạng thái tham gia";
            //
            // tlpCards
            //
            tlpCards.ColumnCount = 4;
            tlpCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpCards.Controls.Add(lblTotal, 0, 0);
            tlpCards.Controls.Add(lblUpcoming, 1, 0);
            tlpCards.Controls.Add(lblAttended, 2, 0);
            tlpCards.Controls.Add(lblAbsent, 3, 0);
            tlpCards.Dock = DockStyle.Top;
            tlpCards.Location = new Point(24, 90);
            tlpCards.Name = "tlpCards";
            tlpCards.RowCount = 1;
            tlpCards.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpCards.Size = new Size(1002, 96);
            tlpCards.TabIndex = 2;
            //
            // lblTotal
            //
            lblTotal.BackColor = Color.White;
            lblTotal.Dock = DockStyle.Fill;
            lblTotal.ForeColor = Color.FromArgb(22, 99, 192);
            lblTotal.Glyph = "";
            lblTotal.Margin = new Padding(0, 4, 10, 10);
            lblTotal.Name = "lblTotal";
            lblTotal.TabIndex = 0;
            lblTotal.Text = "Đang đăng ký\n0";
            //
            // lblUpcoming
            //
            lblUpcoming.BackColor = Color.White;
            lblUpcoming.Dock = DockStyle.Fill;
            lblUpcoming.ForeColor = Color.FromArgb(116, 76, 173);
            lblUpcoming.Glyph = "";
            lblUpcoming.Margin = new Padding(0, 4, 10, 10);
            lblUpcoming.Name = "lblUpcoming";
            lblUpcoming.TabIndex = 1;
            lblUpcoming.Text = "Sắp diễn ra\n0";
            //
            // lblAttended
            //
            lblAttended.BackColor = Color.White;
            lblAttended.Dock = DockStyle.Fill;
            lblAttended.ForeColor = Color.FromArgb(10, 130, 89);
            lblAttended.Glyph = "";
            lblAttended.Margin = new Padding(0, 4, 10, 10);
            lblAttended.Name = "lblAttended";
            lblAttended.TabIndex = 2;
            lblAttended.Text = "Đã tham gia\n0";
            //
            // lblAbsent
            //
            lblAbsent.BackColor = Color.White;
            lblAbsent.Dock = DockStyle.Fill;
            lblAbsent.ForeColor = Color.FromArgb(178, 34, 34);
            lblAbsent.Glyph = "";
            lblAbsent.Margin = new Padding(0, 4, 0, 10);
            lblAbsent.Name = "lblAbsent";
            lblAbsent.TabIndex = 3;
            lblAbsent.Text = "Vắng\n0";
            //
            // pnlList
            //
            pnlList.BackColor = Color.White;
            pnlList.Controls.Add(dgvRegistrations);
            pnlList.Controls.Add(tlpFilter);
            pnlList.Controls.Add(pnlListHeader);
            pnlList.Dock = DockStyle.Fill;
            pnlList.Location = new Point(24, 186);
            pnlList.Name = "pnlList";
            pnlList.Padding = new Padding(14);
            pnlList.Size = new Size(1002, 412);
            pnlList.TabIndex = 3;
            //
            // dgvRegistrations
            //
            dgvRegistrations.AllowUserToAddRows = false;
            dgvRegistrations.AllowUserToDeleteRows = false;
            dgvRegistrations.AllowUserToResizeRows = false;
            altStyle.BackColor = Color.FromArgb(242, 246, 250);
            dgvRegistrations.AlternatingRowsDefaultCellStyle = altStyle;
            dgvRegistrations.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRegistrations.BackgroundColor = Color.White;
            dgvRegistrations.BorderStyle = BorderStyle.None;
            dgvRegistrations.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            headerStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = Color.FromArgb(237, 243, 250);
            headerStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            headerStyle.ForeColor = Color.FromArgb(20, 40, 72);
            headerStyle.Padding = new Padding(8, 3, 8, 3);
            headerStyle.SelectionBackColor = Color.FromArgb(225, 237, 252);
            headerStyle.SelectionForeColor = Color.FromArgb(20, 40, 72);
            headerStyle.WrapMode = DataGridViewTriState.True;
            dgvRegistrations.ColumnHeadersDefaultCellStyle = headerStyle;
            dgvRegistrations.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRegistrations.Columns.AddRange(new DataGridViewColumn[] { colCode, colEvent, colStartDate, colLocation, colEventStatus, colConfirmation, colAttendance });
            cellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            cellStyle.BackColor = Color.White;
            cellStyle.Font = new Font("Segoe UI", 10F);
            cellStyle.ForeColor = Color.FromArgb(28, 46, 70);
            cellStyle.Padding = new Padding(8, 2, 8, 2);
            cellStyle.SelectionBackColor = Color.FromArgb(225, 237, 252);
            cellStyle.SelectionForeColor = Color.FromArgb(20, 40, 72);
            cellStyle.WrapMode = DataGridViewTriState.False;
            dgvRegistrations.DefaultCellStyle = cellStyle;
            dgvRegistrations.Dock = DockStyle.Fill;
            dgvRegistrations.EnableHeadersVisualStyles = false;
            dgvRegistrations.GridColor = Color.FromArgb(227, 234, 243);
            dgvRegistrations.Location = new Point(14, 138);
            dgvRegistrations.MultiSelect = false;
            dgvRegistrations.Name = "dgvRegistrations";
            dgvRegistrations.ReadOnly = true;
            dgvRegistrations.RowHeadersVisible = false;
            dgvRegistrations.RowTemplate.Height = 39;
            dgvRegistrations.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRegistrations.Size = new Size(974, 260);
            dgvRegistrations.TabIndex = 2;
            //
            // colCode
            //
            colCode.DataPropertyName = "ParticipantCode";
            colCode.FillWeight = 60F;
            colCode.HeaderText = "Mã ĐK";
            colCode.MinimumWidth = 70;
            colCode.Name = "colCode";
            colCode.ReadOnly = true;
            colCode.Visible = false;
            //
            // colEvent
            //
            colEvent.DataPropertyName = "EventTitle";
            colEvent.FillWeight = 170F;
            colEvent.HeaderText = "Sự kiện";
            colEvent.MinimumWidth = 82;
            colEvent.Name = "colEvent";
            colEvent.ReadOnly = true;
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
            colLocation.FillWeight = 120F;
            colLocation.HeaderText = "Địa điểm";
            colLocation.MinimumWidth = 82;
            colLocation.Name = "colLocation";
            colLocation.ReadOnly = true;
            //
            // colEventStatus
            //
            colEventStatus.DataPropertyName = "EventStatus";
            colEventStatus.HeaderText = "Trạng thái";
            colEventStatus.MinimumWidth = 82;
            colEventStatus.Name = "colEventStatus";
            colEventStatus.ReadOnly = true;
            //
            // colConfirmation
            //
            colConfirmation.DataPropertyName = "ConfirmationStatus";
            colConfirmation.HeaderText = "Đăng ký";
            colConfirmation.MinimumWidth = 82;
            colConfirmation.Name = "colConfirmation";
            colConfirmation.ReadOnly = true;
            //
            // colAttendance
            //
            colAttendance.DataPropertyName = "AttendanceStatus";
            colAttendance.FillWeight = 115F;
            colAttendance.HeaderText = "Tham gia";
            colAttendance.MinimumWidth = 82;
            colAttendance.Name = "colAttendance";
            colAttendance.ReadOnly = true;
            //
            // tlpFilter
            //
            tlpFilter.BackColor = Color.FromArgb(243, 247, 252);
            tlpFilter.ColumnCount = 2;
            tlpFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 260F));
            tlpFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpFilter.Controls.Add(pnlShow, 0, 0);
            tlpFilter.Controls.Add(lblFilterHint, 1, 0);
            tlpFilter.Dock = DockStyle.Top;
            tlpFilter.Location = new Point(14, 62);
            tlpFilter.Name = "tlpFilter";
            tlpFilter.Padding = new Padding(12, 10, 12, 8);
            tlpFilter.RowCount = 1;
            tlpFilter.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
            tlpFilter.Size = new Size(974, 76);
            tlpFilter.TabIndex = 1;
            //
            // pnlShow
            //
            pnlShow.Controls.Add(cboFilter);
            pnlShow.Controls.Add(lblFilter);
            pnlShow.Dock = DockStyle.Fill;
            pnlShow.Margin = new Padding(0, 0, 10, 0);
            pnlShow.Name = "pnlShow";
            pnlShow.TabIndex = 0;
            //
            // cboFilter
            //
            cboFilter.AccessibleName = "Hiển thị";
            cboFilter.BackColor = Color.White;
            cboFilter.Dock = DockStyle.Top;
            cboFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFilter.ForeColor = Color.FromArgb(28, 46, 70);
            cboFilter.Name = "cboFilter";
            cboFilter.TabIndex = 1;
            //
            // lblFilter
            //
            lblFilter.Dock = DockStyle.Top;
            lblFilter.ForeColor = Color.FromArgb(65, 88, 116);
            lblFilter.Name = "lblFilter";
            lblFilter.Size = new Size(100, 21);
            lblFilter.TabIndex = 0;
            lblFilter.Text = "Hiển thị";
            //
            // lblFilterHint
            //
            lblFilterHint.Dock = DockStyle.Fill;
            lblFilterHint.ForeColor = Color.FromArgb(75, 94, 119);
            lblFilterHint.Name = "lblFilterHint";
            lblFilterHint.Padding = new Padding(0, 21, 0, 0);
            lblFilterHint.TabIndex = 1;
            lblFilterHint.Text = "Chọn một dòng để xem thông tin hoặc hủy đăng ký (chỉ hủy được trước khi sự kiện bắt đầu).";
            lblFilterHint.TextAlign = ContentAlignment.MiddleLeft;
            //
            // pnlListHeader
            //
            pnlListHeader.Controls.Add(lblListTitle);
            pnlListHeader.Controls.Add(btnRefresh);
            pnlListHeader.Controls.Add(pnlListHeaderGap1);
            pnlListHeader.Controls.Add(btnViewInfo);
            pnlListHeader.Controls.Add(pnlListHeaderGap2);
            pnlListHeader.Controls.Add(btnCancel);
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
            // pnlListHeaderGap2
            //
            pnlListHeaderGap2.Dock = DockStyle.Right;
            pnlListHeaderGap2.Name = "pnlListHeaderGap2";
            pnlListHeaderGap2.Size = new Size(10, 38);
            pnlListHeaderGap2.TabIndex = 9;
            //
            // lblListTitle
            //
            lblListTitle.Dock = DockStyle.Fill;
            lblListTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblListTitle.Name = "lblListTitle";
            lblListTitle.TabIndex = 0;
            lblListTitle.Text = "Danh sách đăng ký";
            lblListTitle.TextAlign = ContentAlignment.MiddleLeft;
            //
            // btnCancel
            //
            btnCancel.BackColor = Color.FromArgb(178, 34, 34);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatAppearance.MouseOverBackColor = Color.FromArgb(145, 28, 28);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCancel.ForeColor = Color.White;
            btnCancel.Dock = DockStyle.Right;
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(140, 36);
            btnCancel.TabIndex = 0;
            btnCancel.Text = "Hủy đăng ký";
            btnCancel.UseVisualStyleBackColor = false;
            //
            // btnViewInfo
            //
            btnViewInfo.BackColor = Color.White;
            btnViewInfo.Cursor = Cursors.Hand;
            btnViewInfo.FlatAppearance.BorderColor = Color.FromArgb(219, 228, 239);
            btnViewInfo.FlatStyle = FlatStyle.Flat;
            btnViewInfo.Dock = DockStyle.Right;
            btnViewInfo.Name = "btnViewInfo";
            btnViewInfo.Size = new Size(160, 36);
            btnViewInfo.TabIndex = 1;
            btnViewInfo.Text = "Xem thông tin đăng ký";
            btnViewInfo.UseVisualStyleBackColor = false;
            //
            // btnRefresh
            //
            btnRefresh.BackColor = Color.White;
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(219, 228, 239);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Dock = DockStyle.Right;
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(100, 36);
            btnRefresh.TabIndex = 2;
            btnRefresh.Text = "Làm mới";
            btnRefresh.UseVisualStyleBackColor = false;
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
            lblCount.Text = "Hiển thị 0 đăng ký";
            lblCount.TextAlign = ContentAlignment.MiddleLeft;
            //
            // ucSuKienCuaToi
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
            Name = "ucSuKienCuaToi";
            Padding = new Padding(24, 20, 24, 12);
            Size = new Size(1050, 650);
            tlpCards.ResumeLayout(false);
            pnlList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRegistrations).EndInit();
            tlpFilter.ResumeLayout(false);
            pnlShow.ResumeLayout(false);
            pnlListHeader.ResumeLayout(false);
            pnlListHeader.PerformLayout();
            pnlFooter.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitle;
        private Label lblSubtitle;
        private TableLayoutPanel tlpCards;
        private SinhVienMetricLabel lblTotal;
        private SinhVienMetricLabel lblUpcoming;
        private SinhVienMetricLabel lblAttended;
        private SinhVienMetricLabel lblAbsent;
        private Panel pnlList;
        private DataGridView dgvRegistrations;
        private DataGridViewTextBoxColumn colCode;
        private DataGridViewTextBoxColumn colEvent;
        private DataGridViewTextBoxColumn colStartDate;
        private DataGridViewTextBoxColumn colLocation;
        private DataGridViewTextBoxColumn colEventStatus;
        private DataGridViewTextBoxColumn colConfirmation;
        private DataGridViewTextBoxColumn colAttendance;
        private TableLayoutPanel tlpFilter;
        private Panel pnlShow;
        private ComboBox cboFilter;
        private Label lblFilter;
        private Label lblFilterHint;
        private Panel pnlListHeader;
        private Label lblListTitle;
        private Panel pnlListHeaderGap1;
        private Panel pnlListHeaderGap2;
        private Button btnCancel;
        private Button btnViewInfo;
        private Button btnRefresh;
        private Panel pnlFooter;
        private Label lblCount;
    }
}
