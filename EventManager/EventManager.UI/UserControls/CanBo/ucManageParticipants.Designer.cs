namespace EventManager.UI.UserControls.CanBo
{
    partial class ucQuanLyNguoiThamGia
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
            pnlHeader = new System.Windows.Forms.Panel();
            lblTitle = new System.Windows.Forms.Label();
            lblSubtitle = new System.Windows.Forms.Label();

            pnlCards = new System.Windows.Forms.TableLayoutPanel();
            cardTotalEvents = new System.Windows.Forms.Panel();
            cardTotalParticipants = new System.Windows.Forms.Panel();
            cardAttended = new System.Windows.Forms.Panel();
            cardNotCheckedIn = new System.Windows.Forms.Panel();

            pnlMainSplit = new System.Windows.Forms.TableLayoutPanel();
            pnlEventsCard = new System.Windows.Forms.Panel();
            pnlEventsHeader = new System.Windows.Forms.Panel();
            lblEventsHeader = new System.Windows.Forms.Label();
            pnlEventList = new System.Windows.Forms.Panel();

            pnlParticipantsCard = new System.Windows.Forms.Panel();
            pnlRightHeader = new System.Windows.Forms.Panel();
            lblSelectedEventTitle = new System.Windows.Forms.Label();
            lblEventStats = new System.Windows.Forms.Label();
            pnlSearchBox = new System.Windows.Forms.Panel();
            txtSearch = new System.Windows.Forms.TextBox();
            btnRefresh = new System.Windows.Forms.Button();

            pnlGridHost = new System.Windows.Forms.Panel();
            dgvParticipants = new System.Windows.Forms.DataGridView();
            colMaSv = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colHoTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colSoDienThoai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colDiemDanh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colTrangThai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colThaoTac = new System.Windows.Forms.DataGridViewTextBoxColumn();
            lblEmptyState = new System.Windows.Forms.Label();

            pnlRightFooter = new System.Windows.Forms.Panel();
            lblPendingStatus = new System.Windows.Forms.Label();
            btnSaveAttendance = new System.Windows.Forms.Button();

            pnlHeader.SuspendLayout();
            pnlCards.SuspendLayout();
            pnlMainSplit.SuspendLayout();
            pnlEventsCard.SuspendLayout();
            pnlEventsHeader.SuspendLayout();
            pnlParticipantsCard.SuspendLayout();
            pnlRightHeader.SuspendLayout();
            pnlSearchBox.SuspendLayout();
            pnlGridHost.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvParticipants).BeginInit();
            pnlRightFooter.SuspendLayout();
            SuspendLayout();

            // ── pnlHeader ──
            pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            pnlHeader.BackColor = System.Drawing.Color.Transparent;
            pnlHeader.Location = new System.Drawing.Point(14, 14);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new System.Drawing.Size(976, 52);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblSubtitle);

            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 15.5F, System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            lblTitle.Location = new System.Drawing.Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Quản lý người tham gia";

            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new System.Drawing.Point(2, 30);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Text = "Điểm danh và quản lý sinh viên theo từng sự kiện";

            // ── pnlCards (4 KPI Cards) ──
            pnlCards.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            pnlCards.BackColor = System.Drawing.Color.Transparent;
            pnlCards.ColumnCount = 4;
            pnlCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            pnlCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            pnlCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            pnlCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            pnlCards.Location = new System.Drawing.Point(14, 72);
            pnlCards.Name = "pnlCards";
            pnlCards.RowCount = 1;
            pnlCards.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            pnlCards.Size = new System.Drawing.Size(976, 72);
            pnlCards.Controls.Add(cardTotalEvents, 0, 0);
            pnlCards.Controls.Add(cardTotalParticipants, 1, 0);
            pnlCards.Controls.Add(cardAttended, 2, 0);
            pnlCards.Controls.Add(cardNotCheckedIn, 3, 0);

            cardTotalEvents.Dock = System.Windows.Forms.DockStyle.Fill;
            cardTotalEvents.Margin = new System.Windows.Forms.Padding(0, 0, 9, 0);
            cardTotalEvents.Name = "cardTotalEvents";

            cardTotalParticipants.Dock = System.Windows.Forms.DockStyle.Fill;
            cardTotalParticipants.Margin = new System.Windows.Forms.Padding(4, 0, 5, 0);
            cardTotalParticipants.Name = "cardTotalParticipants";

            cardAttended.Dock = System.Windows.Forms.DockStyle.Fill;
            cardAttended.Margin = new System.Windows.Forms.Padding(5, 0, 4, 0);
            cardAttended.Name = "cardAttended";

            cardNotCheckedIn.Dock = System.Windows.Forms.DockStyle.Fill;
            cardNotCheckedIn.Margin = new System.Windows.Forms.Padding(9, 0, 0, 0);
            cardNotCheckedIn.Name = "cardNotCheckedIn";

            // ── pnlMainSplit (Master-Detail) ──
            pnlMainSplit.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            pnlMainSplit.BackColor = System.Drawing.Color.Transparent;
            pnlMainSplit.ColumnCount = 2;
            pnlMainSplit.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 258F));
            pnlMainSplit.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            pnlMainSplit.Location = new System.Drawing.Point(14, 154);
            pnlMainSplit.Name = "pnlMainSplit";
            pnlMainSplit.RowCount = 1;
            pnlMainSplit.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            pnlMainSplit.Size = new System.Drawing.Size(976, 492);
            pnlMainSplit.Controls.Add(pnlEventsCard, 0, 0);
            pnlMainSplit.Controls.Add(pnlParticipantsCard, 1, 0);

            // ── Left Card: Danh sách sự kiện ──
            pnlEventsCard.BackColor = System.Drawing.Color.White;
            pnlEventsCard.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlEventsCard.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            pnlEventsCard.Name = "pnlEventsCard";
            pnlEventsCard.Padding = new System.Windows.Forms.Padding(1);
            pnlEventsCard.Controls.Add(pnlEventList);
            pnlEventsCard.Controls.Add(pnlEventsHeader);

            pnlEventsHeader.BackColor = System.Drawing.Color.White;
            pnlEventsHeader.Dock = System.Windows.Forms.DockStyle.Top;
            pnlEventsHeader.Name = "pnlEventsHeader";
            pnlEventsHeader.Size = new System.Drawing.Size(269, 46);
            pnlEventsHeader.Controls.Add(lblEventsHeader);

            lblEventsHeader.AutoSize = true;
            lblEventsHeader.Font = new System.Drawing.Font("Segoe UI", 10.75F, System.Drawing.FontStyle.Bold);
            lblEventsHeader.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            lblEventsHeader.Location = new System.Drawing.Point(14, 13);
            lblEventsHeader.Name = "lblEventsHeader";
            lblEventsHeader.Text = "Danh sách sự kiện";

            pnlEventList.AutoScroll = true;
            pnlEventList.BackColor = System.Drawing.Color.White;
            pnlEventList.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlEventList.Name = "pnlEventList";
            pnlEventList.Padding = new System.Windows.Forms.Padding(12, 2, 12, 12);

            // ── Right Card: Danh sách người tham gia theo sự kiện ──
            pnlParticipantsCard.BackColor = System.Drawing.Color.White;
            pnlParticipantsCard.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlParticipantsCard.Margin = new System.Windows.Forms.Padding(0);
            pnlParticipantsCard.Name = "pnlParticipantsCard";
            pnlParticipantsCard.Padding = new System.Windows.Forms.Padding(1);
            pnlParticipantsCard.Controls.Add(pnlGridHost);
            pnlParticipantsCard.Controls.Add(pnlRightFooter);
            pnlParticipantsCard.Controls.Add(pnlRightHeader);

            pnlRightHeader.BackColor = System.Drawing.Color.White;
            pnlRightHeader.Dock = System.Windows.Forms.DockStyle.Top;
            pnlRightHeader.Name = "pnlRightHeader";
            pnlRightHeader.Size = new System.Drawing.Size(677, 68);
            pnlRightHeader.Controls.Add(lblSelectedEventTitle);
            pnlRightHeader.Controls.Add(lblEventStats);
            pnlRightHeader.Controls.Add(pnlSearchBox);
            pnlRightHeader.Controls.Add(btnRefresh);

            lblSelectedEventTitle.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            lblSelectedEventTitle.AutoEllipsis = true;
            lblSelectedEventTitle.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            lblSelectedEventTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            lblSelectedEventTitle.Location = new System.Drawing.Point(16, 12);
            lblSelectedEventTitle.Name = "lblSelectedEventTitle";
            lblSelectedEventTitle.Size = new System.Drawing.Size(344, 24);
            lblSelectedEventTitle.Text = "Chọn sự kiện để xem danh sách";

            lblEventStats.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            lblEventStats.AutoEllipsis = true;
            lblEventStats.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            lblEventStats.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            lblEventStats.Location = new System.Drawing.Point(16, 39);
            lblEventStats.Name = "lblEventStats";
            lblEventStats.Size = new System.Drawing.Size(344, 18);
            lblEventStats.Text = "Tổng: 0  |  Đã điểm danh: 0  |  Vắng: 0  |  Chưa: 0";

            pnlSearchBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            pnlSearchBox.BackColor = System.Drawing.Color.White;
            pnlSearchBox.Cursor = System.Windows.Forms.Cursors.IBeam;
            pnlSearchBox.Location = new System.Drawing.Point(368, 17);
            pnlSearchBox.Name = "pnlSearchBox";
            pnlSearchBox.Size = new System.Drawing.Size(192, 34);
            pnlSearchBox.Controls.Add(txtSearch);

            txtSearch.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtSearch.BackColor = System.Drawing.Color.White;
            txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.None;
            txtSearch.Font = new System.Drawing.Font("Segoe UI", 9F);
            txtSearch.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            txtSearch.Location = new System.Drawing.Point(30, 9);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Tìm theo tên, mã SV...";
            txtSearch.Size = new System.Drawing.Size(152, 16);

            btnRefresh.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnRefresh.BackColor = System.Drawing.Color.White;
            btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnRefresh.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Bold);
            btnRefresh.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            btnRefresh.Location = new System.Drawing.Point(568, 17);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new System.Drawing.Size(92, 34);
            btnRefresh.Text = "";
            btnRefresh.UseVisualStyleBackColor = false;

            // ── pnlGridHost & DataGridView ──
            pnlGridHost.BackColor = System.Drawing.Color.White;
            pnlGridHost.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlGridHost.Name = "pnlGridHost";
            pnlGridHost.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            pnlGridHost.Controls.Add(lblEmptyState);
            pnlGridHost.Controls.Add(dgvParticipants);

            dgvParticipants.AllowUserToAddRows = false;
            dgvParticipants.AllowUserToDeleteRows = false;
            dgvParticipants.AllowUserToResizeRows = false;
            dgvParticipants.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvParticipants.BackgroundColor = System.Drawing.Color.White;
            dgvParticipants.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dgvParticipants.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dgvParticipants.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dgvParticipants.ColumnHeadersHeight = 38;
            dgvParticipants.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvParticipants.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvParticipants.EnableHeadersVisualStyles = false;
            dgvParticipants.GridColor = System.Drawing.Color.FromArgb(241, 245, 249);
            dgvParticipants.MultiSelect = false;
            dgvParticipants.Name = "dgvParticipants";
            dgvParticipants.ReadOnly = true;
            dgvParticipants.RowHeadersVisible = false;
            dgvParticipants.RowTemplate.Height = 46;
            dgvParticipants.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            dgvParticipants.ColumnHeadersDefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle
            {
                Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft,
                BackColor = System.Drawing.Color.FromArgb(248, 250, 252),
                Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(71, 85, 105),
                Padding = new System.Windows.Forms.Padding(5, 0, 2, 0),
                SelectionBackColor = System.Drawing.Color.FromArgb(248, 250, 252),
                SelectionForeColor = System.Drawing.Color.FromArgb(71, 85, 105)
            };

            dgvParticipants.DefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle
            {
                Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft,
                BackColor = System.Drawing.Color.White,
                Font = new System.Drawing.Font("Segoe UI", 8.5F),
                ForeColor = System.Drawing.Color.FromArgb(30, 41, 59),
                Padding = new System.Windows.Forms.Padding(5, 0, 2, 0),
                SelectionBackColor = System.Drawing.Color.FromArgb(248, 250, 252),
                SelectionForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
            };

            colMaSv.HeaderText = "Mã SV";
            colMaSv.Name = "colMaSv";
            colMaSv.FillWeight = 82F;
            colMaSv.MinimumWidth = 76;
            colMaSv.ReadOnly = true;

            colHoTen.HeaderText = "Họ tên";
            colHoTen.Name = "colHoTen";
            colHoTen.FillWeight = 112F;
            colHoTen.MinimumWidth = 96;
            colHoTen.ReadOnly = true;

            colEmail.HeaderText = "Email";
            colEmail.Name = "colEmail";
            colEmail.FillWeight = 138F;
            colEmail.MinimumWidth = 112;
            colEmail.ReadOnly = true;

            colSoDienThoai.HeaderText = "Số điện thoại";
            colSoDienThoai.Name = "colSoDienThoai";
            colSoDienThoai.FillWeight = 98F;
            colSoDienThoai.MinimumWidth = 90;
            colSoDienThoai.ReadOnly = true;

            colDiemDanh.HeaderText = "Điểm danh";
            colDiemDanh.Name = "colDiemDanh";
            colDiemDanh.FillWeight = 128F;
            colDiemDanh.MinimumWidth = 118;
            colDiemDanh.ReadOnly = true;

            colTrangThai.HeaderText = "Trạng thái";
            colTrangThai.Name = "colTrangThai";
            colTrangThai.FillWeight = 88F;
            colTrangThai.MinimumWidth = 84;
            colTrangThai.ReadOnly = true;

            colThaoTac.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            colThaoTac.HeaderText = "Thao tác";
            colThaoTac.Name = "colThaoTac";
            colThaoTac.ReadOnly = true;
            colThaoTac.Width = 68;

            dgvParticipants.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[]
            {
                colMaSv, colHoTen, colEmail, colSoDienThoai, colDiemDanh, colTrangThai, colThaoTac
            });

            lblEmptyState.BackColor = System.Drawing.Color.White;
            lblEmptyState.Dock = System.Windows.Forms.DockStyle.Fill;
            lblEmptyState.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            lblEmptyState.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            lblEmptyState.Name = "lblEmptyState";
            lblEmptyState.Text = "Chưa có sinh viên nào đăng ký tham gia sự kiện này.";
            lblEmptyState.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            lblEmptyState.Visible = false;

            // ── pnlRightFooter ──
            pnlRightFooter.BackColor = System.Drawing.Color.White;
            pnlRightFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            pnlRightFooter.Name = "pnlRightFooter";
            pnlRightFooter.Size = new System.Drawing.Size(677, 58);
            pnlRightFooter.Controls.Add(lblPendingStatus);
            pnlRightFooter.Controls.Add(btnSaveAttendance);

            lblPendingStatus.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            lblPendingStatus.AutoEllipsis = true;
            lblPendingStatus.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            lblPendingStatus.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            lblPendingStatus.Location = new System.Drawing.Point(16, 19);
            lblPendingStatus.Name = "lblPendingStatus";
            lblPendingStatus.Size = new System.Drawing.Size(470, 20);
            lblPendingStatus.Text = "Bấm vào cột Điểm danh hoặc ✓ để điểm danh, sau đó bấm Lưu điểm danh";

            btnSaveAttendance.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnSaveAttendance.BackColor = System.Drawing.Color.White;
            btnSaveAttendance.Cursor = System.Windows.Forms.Cursors.Hand;
            btnSaveAttendance.FlatAppearance.BorderSize = 0;
            btnSaveAttendance.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSaveAttendance.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Bold);
            btnSaveAttendance.ForeColor = System.Drawing.Color.White;
            btnSaveAttendance.Location = new System.Drawing.Point(499, 10);
            btnSaveAttendance.Name = "btnSaveAttendance";
            btnSaveAttendance.Size = new System.Drawing.Size(162, 38);
            btnSaveAttendance.Text = "";
            btnSaveAttendance.UseVisualStyleBackColor = false;

            // ── ucQuanLyNguoiThamGia ──
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            Controls.Add(pnlMainSplit);
            Controls.Add(pnlCards);
            Controls.Add(pnlHeader);
            Name = "ucQuanLyNguoiThamGia";
            Size = new System.Drawing.Size(1004, 660);

            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlCards.ResumeLayout(true);
            pnlCards.PerformLayout();
            pnlMainSplit.ResumeLayout(true);
            pnlMainSplit.PerformLayout();
            pnlEventsCard.ResumeLayout(true);
            pnlEventsHeader.ResumeLayout(false);
            pnlEventsHeader.PerformLayout();
            pnlParticipantsCard.ResumeLayout(true);
            pnlRightHeader.ResumeLayout(true);
            pnlSearchBox.ResumeLayout(false);
            pnlSearchBox.PerformLayout();
            pnlGridHost.ResumeLayout(true);
            ((System.ComponentModel.ISupportInitialize)dgvParticipants).EndInit();
            pnlRightFooter.ResumeLayout(true);
            ResumeLayout(true);
            PerformLayout();
        }

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;

        private System.Windows.Forms.TableLayoutPanel pnlCards;
        private System.Windows.Forms.Panel cardTotalEvents;
        private System.Windows.Forms.Panel cardTotalParticipants;
        private System.Windows.Forms.Panel cardAttended;
        private System.Windows.Forms.Panel cardNotCheckedIn;

        private System.Windows.Forms.TableLayoutPanel pnlMainSplit;
        private System.Windows.Forms.Panel pnlEventsCard;
        private System.Windows.Forms.Panel pnlEventsHeader;
        private System.Windows.Forms.Label lblEventsHeader;
        private System.Windows.Forms.Panel pnlEventList;

        private System.Windows.Forms.Panel pnlParticipantsCard;
        private System.Windows.Forms.Panel pnlRightHeader;
        private System.Windows.Forms.Label lblSelectedEventTitle;
        private System.Windows.Forms.Label lblEventStats;
        private System.Windows.Forms.Panel pnlSearchBox;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnRefresh;

        private System.Windows.Forms.Panel pnlGridHost;
        private System.Windows.Forms.DataGridView dgvParticipants;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaSv;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHoTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmail;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoDienThoai;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDiemDanh;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTrangThai;
        private System.Windows.Forms.DataGridViewTextBoxColumn colThaoTac;
        private System.Windows.Forms.Label lblEmptyState;

        private System.Windows.Forms.Panel pnlRightFooter;
        private System.Windows.Forms.Label lblPendingStatus;
        private System.Windows.Forms.Button btnSaveAttendance;
    }
}
