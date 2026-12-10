namespace EventManager.UI.UserControls.CanBo
{
    partial class ucKeHoachSuKien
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
            DataGridViewCellStyle moneyStyle = new DataGridViewCellStyle();
            lblTitle = new Label();
            lblSubtitle = new Label();
            tlpBody = new TableLayoutPanel();
            pnlForm = new Panel();
            tlpForm = new TableLayoutPanel();
            lblPlanName = new Label();
            txtPlanName = new TextBox();
            lblObjective = new Label();
            txtObjective = new TextBox();
            lblLocation = new Label();
            txtLocation = new TextBox();
            lblStart = new Label();
            lblEnd = new Label();
            dtpStart = new DateTimePicker();
            dtpEnd = new DateTimePicker();
            lblBudget = new Label();
            nudBudget = new NumericUpDown();
            lblMaxParticipants = new Label();
            nudMaxParticipants = new NumericUpDown();
            components = new System.ComponentModel.Container();
            toolTip = new ToolTip(components);
            lblDescription = new Label();
            txtDescription = new TextBox();
            pnlFormButtons = new FlowLayoutPanel();
            btnSave = new Button();
            btnNew = new Button();
            btnDelete = new Button();
            lblFormTitle = new Label();
            pnlList = new Panel();
            dgvPlans = new DataGridView();
            colName = new DataGridViewTextBoxColumn();
            colStart = new DataGridViewTextBoxColumn();
            colLocation = new DataGridViewTextBoxColumn();
            colBudget = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            colNote = new DataGridViewTextBoxColumn();
            colEvent = new DataGridViewTextBoxColumn();
            lblHint = new Label();
            pnlListHeader = new Panel();
            lblListTitle = new Label();
            btnRefresh = new Button();
            tlpBody.SuspendLayout();
            pnlForm.SuspendLayout();
            tlpForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudBudget).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudMaxParticipants).BeginInit();
            pnlFormButtons.SuspendLayout();
            pnlList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPlans).BeginInit();
            pnlListHeader.SuspendLayout();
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
            lblTitle.Text = "Kế hoạch sự kiện";
            //
            // lblSubtitle
            //
            lblSubtitle.Dock = DockStyle.Top;
            lblSubtitle.ForeColor = Color.FromArgb(75, 94, 119);
            lblSubtitle.Location = new Point(24, 64);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(1002, 30);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Lập kế hoạch tổ chức sự kiện và gửi Admin duyệt. Kế hoạch được duyệt sẽ tạo sự kiện do bạn phụ trách.";
            //
            // tlpBody
            //
            tlpBody.ColumnCount = 2;
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
            tlpBody.Controls.Add(pnlForm, 0, 0);
            tlpBody.Controls.Add(pnlList, 1, 0);
            tlpBody.Dock = DockStyle.Fill;
            tlpBody.Location = new Point(24, 94);
            tlpBody.Name = "tlpBody";
            tlpBody.RowCount = 1;
            tlpBody.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpBody.Size = new Size(1002, 544);
            tlpBody.TabIndex = 2;
            //
            // pnlForm
            //
            pnlForm.BackColor = Color.White;
            pnlForm.Controls.Add(tlpForm);
            pnlForm.Controls.Add(lblFormTitle);
            pnlForm.Dock = DockStyle.Fill;
            pnlForm.AutoScroll = true;
            pnlForm.Margin = new Padding(0, 0, 10, 0);
            pnlForm.Name = "pnlForm";
            pnlForm.Padding = new Padding(14);
            pnlForm.TabIndex = 0;
            //
            // tlpForm
            //
            tlpForm.ColumnCount = 2;
            tlpForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpForm.Controls.Add(lblPlanName, 0, 0);
            tlpForm.Controls.Add(txtPlanName, 0, 1);
            tlpForm.Controls.Add(lblObjective, 0, 2);
            tlpForm.Controls.Add(txtObjective, 0, 3);
            tlpForm.Controls.Add(lblLocation, 0, 4);
            tlpForm.Controls.Add(txtLocation, 0, 5);
            tlpForm.Controls.Add(lblStart, 0, 6);
            tlpForm.Controls.Add(lblEnd, 1, 6);
            tlpForm.Controls.Add(dtpStart, 0, 7);
            tlpForm.Controls.Add(dtpEnd, 1, 7);
            tlpForm.Controls.Add(lblBudget, 0, 8);
            tlpForm.Controls.Add(nudBudget, 0, 9);
            tlpForm.Controls.Add(lblMaxParticipants, 1, 8);
            tlpForm.Controls.Add(nudMaxParticipants, 1, 9);
            tlpForm.Controls.Add(lblDescription, 0, 10);
            tlpForm.Controls.Add(txtDescription, 0, 11);
            tlpForm.Controls.Add(pnlFormButtons, 0, 12);
            tlpForm.Dock = DockStyle.Top;
            tlpForm.AutoSize = true;
            tlpForm.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpForm.Name = "tlpForm";
            tlpForm.RowCount = 13;
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tlpForm.SetColumnSpan(lblPlanName, 2);
            tlpForm.SetColumnSpan(txtPlanName, 2);
            tlpForm.SetColumnSpan(lblObjective, 2);
            tlpForm.SetColumnSpan(txtObjective, 2);
            tlpForm.SetColumnSpan(lblLocation, 2);
            tlpForm.SetColumnSpan(txtLocation, 2);
            tlpForm.SetColumnSpan(lblDescription, 2);
            tlpForm.SetColumnSpan(txtDescription, 2);
            tlpForm.SetColumnSpan(pnlFormButtons, 2);
            tlpForm.TabIndex = 1;
            //
            // lblPlanName
            //
            lblPlanName.Dock = DockStyle.Fill;
            lblPlanName.ForeColor = Color.FromArgb(65, 88, 116);
            lblPlanName.Name = "lblPlanName";
            lblPlanName.TabIndex = 0;
            lblPlanName.Text = "Tên kế hoạch (*)";
            lblPlanName.TextAlign = ContentAlignment.BottomLeft;
            //
            // txtPlanName
            //
            txtPlanName.BorderStyle = BorderStyle.FixedSingle;
            txtPlanName.Dock = DockStyle.Top;
            txtPlanName.Margin = new Padding(0, 4, 0, 0);
            txtPlanName.MaxLength = 200;
            txtPlanName.Name = "txtPlanName";
            txtPlanName.TabIndex = 1;
            //
            // lblObjective
            //
            lblObjective.Dock = DockStyle.Fill;
            lblObjective.ForeColor = Color.FromArgb(65, 88, 116);
            lblObjective.Name = "lblObjective";
            lblObjective.TabIndex = 2;
            lblObjective.Text = "Mục tiêu";
            lblObjective.TextAlign = ContentAlignment.BottomLeft;
            //
            // txtObjective
            //
            txtObjective.BorderStyle = BorderStyle.FixedSingle;
            txtObjective.Dock = DockStyle.Top;
            txtObjective.Margin = new Padding(0, 4, 0, 0);
            txtObjective.Name = "txtObjective";
            txtObjective.TabIndex = 3;
            //
            // lblLocation
            //
            lblLocation.Dock = DockStyle.Fill;
            lblLocation.ForeColor = Color.FromArgb(65, 88, 116);
            lblLocation.Name = "lblLocation";
            lblLocation.TabIndex = 4;
            lblLocation.Text = "Địa điểm";
            lblLocation.TextAlign = ContentAlignment.BottomLeft;
            //
            // txtLocation
            //
            txtLocation.BorderStyle = BorderStyle.FixedSingle;
            txtLocation.Dock = DockStyle.Top;
            txtLocation.Margin = new Padding(0, 4, 0, 0);
            txtLocation.Name = "txtLocation";
            txtLocation.TabIndex = 5;
            //
            // lblStart
            //
            lblStart.Dock = DockStyle.Fill;
            lblStart.ForeColor = Color.FromArgb(65, 88, 116);
            lblStart.Name = "lblStart";
            lblStart.TabIndex = 6;
            lblStart.Text = "Bắt đầu (*)";
            lblStart.TextAlign = ContentAlignment.BottomLeft;
            //
            // lblEnd
            //
            lblEnd.Dock = DockStyle.Fill;
            lblEnd.ForeColor = Color.FromArgb(65, 88, 116);
            lblEnd.Name = "lblEnd";
            lblEnd.TabIndex = 7;
            lblEnd.Text = "Kết thúc";
            lblEnd.TextAlign = ContentAlignment.BottomLeft;
            //
            // dtpStart
            //
            dtpStart.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpStart.Dock = DockStyle.Top;
            dtpStart.Format = DateTimePickerFormat.Custom;
            dtpStart.Margin = new Padding(0, 4, 8, 0);
            dtpStart.Name = "dtpStart";
            dtpStart.TabIndex = 8;
            //
            // dtpEnd
            //
            dtpEnd.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpEnd.Dock = DockStyle.Top;
            dtpEnd.Format = DateTimePickerFormat.Custom;
            dtpEnd.Margin = new Padding(0, 4, 0, 0);
            dtpEnd.Name = "dtpEnd";
            dtpEnd.TabIndex = 9;
            //
            // lblBudget
            //
            lblBudget.Dock = DockStyle.Fill;
            lblBudget.ForeColor = Color.FromArgb(65, 88, 116);
            lblBudget.Name = "lblBudget";
            lblBudget.TabIndex = 10;
            lblBudget.Text = "Kinh phí (VNĐ)";
            lblBudget.TextAlign = ContentAlignment.BottomLeft;
            //
            // nudBudget
            //
            nudBudget.Dock = DockStyle.Top;
            nudBudget.Increment = new decimal(new int[] { 100000, 0, 0, 0 });
            nudBudget.Margin = new Padding(0, 4, 8, 0);
            nudBudget.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            nudBudget.Name = "nudBudget";
            nudBudget.TabIndex = 11;
            nudBudget.ThousandsSeparator = true;
            //
            // lblMaxParticipants
            //
            lblMaxParticipants.Dock = DockStyle.Fill;
            lblMaxParticipants.ForeColor = Color.FromArgb(65, 88, 116);
            lblMaxParticipants.Name = "lblMaxParticipants";
            lblMaxParticipants.TabIndex = 20;
            lblMaxParticipants.Text = "Số chỗ";
            lblMaxParticipants.TextAlign = ContentAlignment.BottomLeft;
            //
            // nudMaxParticipants
            //
            nudMaxParticipants.Dock = DockStyle.Top;
            nudMaxParticipants.Increment = new decimal(new int[] { 10, 0, 0, 0 });
            nudMaxParticipants.Margin = new Padding(0, 4, 8, 0);
            nudMaxParticipants.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudMaxParticipants.Name = "nudMaxParticipants";
            nudMaxParticipants.TabIndex = 21;
            toolTip.SetToolTip(nudMaxParticipants, "0 = không giới hạn số người đăng ký");
            //
            // lblDescription
            //
            lblDescription.Dock = DockStyle.Fill;
            lblDescription.ForeColor = Color.FromArgb(65, 88, 116);
            lblDescription.Name = "lblDescription";
            lblDescription.TabIndex = 12;
            lblDescription.Text = "Mô tả / nội dung chương trình";
            lblDescription.TextAlign = ContentAlignment.BottomLeft;
            //
            // txtDescription
            //
            txtDescription.BorderStyle = BorderStyle.FixedSingle;
            txtDescription.Dock = DockStyle.Fill;
            txtDescription.Margin = new Padding(0, 4, 0, 4);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.ScrollBars = ScrollBars.Vertical;
            txtDescription.TabIndex = 13;
            //
            // pnlFormButtons
            //
            pnlFormButtons.Controls.Add(btnSave);
            pnlFormButtons.Controls.Add(btnNew);
            pnlFormButtons.Controls.Add(btnDelete);
            pnlFormButtons.Dock = DockStyle.Fill;
            pnlFormButtons.FlowDirection = FlowDirection.RightToLeft;
            pnlFormButtons.Margin = new Padding(0);
            pnlFormButtons.Name = "pnlFormButtons";
            pnlFormButtons.Padding = new Padding(0, 8, 0, 0);
            pnlFormButtons.TabIndex = 14;
            pnlFormButtons.WrapContents = false;
            //
            // btnSave
            //
            btnSave.BackColor = Color.FromArgb(24, 98, 184);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatAppearance.MouseOverBackColor = Color.FromArgb(43, 75, 119);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Margin = new Padding(0);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(130, 36);
            btnSave.TabIndex = 0;
            btnSave.Text = "Gửi duyệt";
            btnSave.UseVisualStyleBackColor = false;
            //
            // btnNew
            //
            btnNew.BackColor = Color.White;
            btnNew.Cursor = Cursors.Hand;
            btnNew.FlatAppearance.BorderColor = Color.FromArgb(219, 228, 239);
            btnNew.FlatStyle = FlatStyle.Flat;
            btnNew.Margin = new Padding(0, 0, 8, 0);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(100, 36);
            btnNew.TabIndex = 1;
            btnNew.Text = "Làm mới";
            btnNew.UseVisualStyleBackColor = false;
            //
            // btnDelete
            //
            btnDelete.BackColor = Color.White;
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatAppearance.BorderColor = Color.FromArgb(219, 228, 239);
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.ForeColor = Color.Firebrick;
            btnDelete.Margin = new Padding(0, 0, 8, 0);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(80, 36);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = false;
            //
            // lblFormTitle
            //
            lblFormTitle.Dock = DockStyle.Top;
            lblFormTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblFormTitle.Name = "lblFormTitle";
            lblFormTitle.Size = new Size(360, 34);
            lblFormTitle.TabIndex = 0;
            lblFormTitle.Text = "Lập kế hoạch mới";
            lblFormTitle.TextAlign = ContentAlignment.MiddleLeft;
            //
            // pnlList
            //
            pnlList.BackColor = Color.White;
            pnlList.Controls.Add(dgvPlans);
            pnlList.Controls.Add(lblHint);
            pnlList.Controls.Add(pnlListHeader);
            pnlList.Dock = DockStyle.Fill;
            pnlList.Margin = new Padding(0);
            pnlList.Name = "pnlList";
            pnlList.Padding = new Padding(14);
            pnlList.TabIndex = 1;
            //
            // dgvPlans
            //
            dgvPlans.AllowUserToAddRows = false;
            dgvPlans.AllowUserToDeleteRows = false;
            dgvPlans.AllowUserToResizeRows = false;
            altStyle.BackColor = Color.FromArgb(242, 246, 250);
            dgvPlans.AlternatingRowsDefaultCellStyle = altStyle;
            dgvPlans.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPlans.BackgroundColor = Color.White;
            dgvPlans.BorderStyle = BorderStyle.None;
            dgvPlans.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            headerStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = Color.FromArgb(237, 243, 250);
            headerStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            headerStyle.ForeColor = Color.FromArgb(20, 40, 72);
            headerStyle.Padding = new Padding(8, 3, 8, 3);
            headerStyle.SelectionBackColor = Color.FromArgb(225, 237, 252);
            headerStyle.SelectionForeColor = Color.FromArgb(20, 40, 72);
            headerStyle.WrapMode = DataGridViewTriState.True;
            dgvPlans.ColumnHeadersDefaultCellStyle = headerStyle;
            dgvPlans.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPlans.Columns.AddRange(new DataGridViewColumn[] { colName, colStart, colLocation, colBudget, colStatus, colNote, colEvent });
            cellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            cellStyle.BackColor = Color.White;
            cellStyle.Font = new Font("Segoe UI", 10F);
            cellStyle.ForeColor = Color.FromArgb(28, 46, 70);
            cellStyle.Padding = new Padding(8, 2, 8, 2);
            cellStyle.SelectionBackColor = Color.FromArgb(225, 237, 252);
            cellStyle.SelectionForeColor = Color.FromArgb(20, 40, 72);
            cellStyle.WrapMode = DataGridViewTriState.False;
            dgvPlans.DefaultCellStyle = cellStyle;
            dgvPlans.Dock = DockStyle.Fill;
            dgvPlans.EnableHeadersVisualStyles = false;
            dgvPlans.GridColor = Color.FromArgb(227, 234, 243);
            dgvPlans.MultiSelect = false;
            dgvPlans.Name = "dgvPlans";
            dgvPlans.ReadOnly = true;
            dgvPlans.RowHeadersVisible = false;
            dgvPlans.RowTemplate.Height = 39;
            dgvPlans.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPlans.TabIndex = 2;
            //
            // colName
            //
            colName.DataPropertyName = "PlanName";
            colName.FillWeight = 160F;
            colName.HeaderText = "Kế hoạch";
            colName.Name = "colName";
            colName.ReadOnly = true;
            //
            // colStart
            //
            colStart.DataPropertyName = "StartDate";
            dateStyle.Format = "dd/MM/yyyy HH:mm";
            colStart.DefaultCellStyle = dateStyle;
            colStart.FillWeight = 105F;
            colStart.HeaderText = "Bắt đầu";
            colStart.Name = "colStart";
            colStart.ReadOnly = true;
            //
            // colLocation
            //
            colLocation.DataPropertyName = "Location";
            colLocation.HeaderText = "Địa điểm";
            colLocation.Name = "colLocation";
            colLocation.ReadOnly = true;
            //
            // colBudget
            //
            colBudget.DataPropertyName = "Budget";
            moneyStyle.Format = "N0";
            colBudget.DefaultCellStyle = moneyStyle;
            colBudget.FillWeight = 80F;
            colBudget.HeaderText = "Kinh phí";
            colBudget.Name = "colBudget";
            colBudget.ReadOnly = true;
            //
            // colStatus
            //
            colStatus.DataPropertyName = "Status";
            colStatus.FillWeight = 85F;
            colStatus.HeaderText = "Trạng thái";
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            //
            // colNote
            //
            colNote.DataPropertyName = "ReviewNote";
            colNote.FillWeight = 120F;
            colNote.HeaderText = "Ghi chú của Admin";
            colNote.Name = "colNote";
            colNote.ReadOnly = true;
            //
            // colEvent
            //
            colEvent.DataPropertyName = "EventTitle";
            colEvent.FillWeight = 120F;
            colEvent.HeaderText = "Sự kiện đã tạo";
            colEvent.Name = "colEvent";
            colEvent.ReadOnly = true;
            //
            // lblHint
            //
            lblHint.Dock = DockStyle.Bottom;
            lblHint.ForeColor = Color.FromArgb(75, 94, 119);
            lblHint.Name = "lblHint";
            lblHint.Size = new Size(600, 32);
            lblHint.TabIndex = 1;
            lblHint.Text = "Chọn kế hoạch \"Chờ duyệt\" hoặc \"Từ chối\" để sửa và gửi lại.";
            lblHint.TextAlign = ContentAlignment.MiddleLeft;
            //
            // pnlListHeader
            //
            pnlListHeader.Controls.Add(lblListTitle);
            pnlListHeader.Controls.Add(btnRefresh);
            pnlListHeader.Dock = DockStyle.Top;
            pnlListHeader.Name = "pnlListHeader";
            pnlListHeader.Padding = new Padding(0, 0, 0, 10);
            pnlListHeader.Size = new Size(600, 48);
            pnlListHeader.TabIndex = 0;
            //
            // lblListTitle
            //
            lblListTitle.Dock = DockStyle.Fill;
            lblListTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblListTitle.Name = "lblListTitle";
            lblListTitle.TabIndex = 0;
            lblListTitle.Text = "Kế hoạch đã gửi";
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
            // ucKeHoachSuKien
            //
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(242, 246, 250);
            Controls.Add(tlpBody);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(28, 46, 70);
            Name = "ucKeHoachSuKien";
            Padding = new Padding(24, 20, 24, 12);
            Size = new Size(1050, 650);
            tlpBody.ResumeLayout(false);
            pnlForm.ResumeLayout(false);
            tlpForm.ResumeLayout(false);
            tlpForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudBudget).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudMaxParticipants).EndInit();
            pnlFormButtons.ResumeLayout(false);
            pnlList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPlans).EndInit();
            pnlListHeader.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitle;
        private Label lblSubtitle;
        private TableLayoutPanel tlpBody;
        private Panel pnlForm;
        private TableLayoutPanel tlpForm;
        private Label lblPlanName;
        private TextBox txtPlanName;
        private Label lblObjective;
        private TextBox txtObjective;
        private Label lblLocation;
        private TextBox txtLocation;
        private Label lblStart;
        private Label lblEnd;
        private DateTimePicker dtpStart;
        private DateTimePicker dtpEnd;
        private Label lblBudget;
        private NumericUpDown nudBudget;
        private Label lblMaxParticipants;
        private NumericUpDown nudMaxParticipants;
        private ToolTip toolTip;
        private Label lblDescription;
        private TextBox txtDescription;
        private FlowLayoutPanel pnlFormButtons;
        private Button btnSave;
        private Button btnNew;
        private Button btnDelete;
        private Label lblFormTitle;
        private Panel pnlList;
        private DataGridView dgvPlans;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colStart;
        private DataGridViewTextBoxColumn colLocation;
        private DataGridViewTextBoxColumn colBudget;
        private DataGridViewTextBoxColumn colStatus;
        private DataGridViewTextBoxColumn colNote;
        private DataGridViewTextBoxColumn colEvent;
        private Label lblHint;
        private Panel pnlListHeader;
        private Label lblListTitle;
        private Button btnRefresh;
    }
}
