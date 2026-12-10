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
            components = new System.ComponentModel.Container();
            toolTip = new System.Windows.Forms.ToolTip(components);
            attendanceMenu = new System.Windows.Forms.ContextMenuStrip(components);
            mnuDaDiemDanh = new System.Windows.Forms.ToolStripMenuItem();
            mnuVang = new System.Windows.Forms.ToolStripMenuItem();
            mnuChuaDiemDanh = new System.Windows.Forms.ToolStripMenuItem();
            pnlHeader = new System.Windows.Forms.Panel();
            lblTitle = new System.Windows.Forms.Label();
            lblSubtitle = new System.Windows.Forms.Label();

            pnlCards = new System.Windows.Forms.TableLayoutPanel();
            cardTotalEvents = new EventManager.UI.UserControls.Admin.AdminMetricLabel();
            cardTotalParticipants = new EventManager.UI.UserControls.Admin.AdminMetricLabel();
            cardAttended = new EventManager.UI.UserControls.Admin.AdminMetricLabel();
            cardNotCheckedIn = new EventManager.UI.UserControls.Admin.AdminMetricLabel();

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
            pnlRightHeaderLine = new System.Windows.Forms.Panel();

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
            btnExport = new System.Windows.Forms.Button();
            pnlRightFooterLine = new System.Windows.Forms.Panel();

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
            attendanceMenu.SuspendLayout();
            SuspendLayout();

            // ── pnlHeader ──
            pnlHeader.BackColor = System.Drawing.Color.Transparent;
            pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            pnlHeader.Height = 60;
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new System.Windows.Forms.Padding(0, 0, 0, 8);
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

            // ── pnlCards: 4 thẻ thống kê (AdminMetricLabel, giống trang chủ) ──
            pnlCards.BackColor = System.Drawing.Color.Transparent;
            pnlCards.ColumnCount = 4;
            pnlCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            pnlCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            pnlCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            pnlCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            pnlCards.Dock = System.Windows.Forms.DockStyle.Top;
            pnlCards.Height = 80;
            pnlCards.Name = "pnlCards";
            pnlCards.RowCount = 1;
            pnlCards.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            pnlCards.Padding = new System.Windows.Forms.Padding(0, 4, 0, 8);
            pnlCards.Controls.Add(cardTotalEvents, 0, 0);
            pnlCards.Controls.Add(cardTotalParticipants, 1, 0);
            pnlCards.Controls.Add(cardAttended, 2, 0);
            pnlCards.Controls.Add(cardNotCheckedIn, 3, 0);

            cardTotalEvents.Dock = System.Windows.Forms.DockStyle.Fill;
            cardTotalEvents.Margin = new System.Windows.Forms.Padding(0, 0, 9, 0);
            cardTotalEvents.Name = "cardTotalEvents";
            cardTotalEvents.BackColor = System.Drawing.Color.White;
            cardTotalEvents.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            cardTotalEvents.Glyph = "\uE787";
            cardTotalEvents.Text = "Tổng sự kiện\r\n0";

            cardTotalParticipants.Dock = System.Windows.Forms.DockStyle.Fill;
            cardTotalParticipants.Margin = new System.Windows.Forms.Padding(4, 0, 5, 0);
            cardTotalParticipants.Name = "cardTotalParticipants";
            cardTotalParticipants.BackColor = System.Drawing.Color.White;
            cardTotalParticipants.ForeColor = System.Drawing.Color.FromArgb(22, 163, 74);
            cardTotalParticipants.Glyph = "\uE716";
            cardTotalParticipants.Text = "Tổng người tham gia\r\n0";

            cardAttended.Dock = System.Windows.Forms.DockStyle.Fill;
            cardAttended.Margin = new System.Windows.Forms.Padding(5, 0, 4, 0);
            cardAttended.Name = "cardAttended";
            cardAttended.BackColor = System.Drawing.Color.White;
            cardAttended.ForeColor = System.Drawing.Color.FromArgb(13, 148, 136);
            cardAttended.Glyph = "\uE73E";
            cardAttended.Text = "Đã điểm danh\r\n0";

            cardNotCheckedIn.Dock = System.Windows.Forms.DockStyle.Fill;
            cardNotCheckedIn.Margin = new System.Windows.Forms.Padding(9, 0, 0, 0);
            cardNotCheckedIn.Name = "cardNotCheckedIn";
            cardNotCheckedIn.BackColor = System.Drawing.Color.White;
            cardNotCheckedIn.ForeColor = System.Drawing.Color.FromArgb(217, 119, 6);
            cardNotCheckedIn.Glyph = "\uE917";
            cardNotCheckedIn.Text = "Chưa điểm danh\r\n0";

            // ── pnlMainSplit (Master-Detail) ──
            pnlMainSplit.BackColor = System.Drawing.Color.Transparent;
            pnlMainSplit.ColumnCount = 2;
            pnlMainSplit.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 258F));
            pnlMainSplit.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            pnlMainSplit.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlMainSplit.Name = "pnlMainSplit";
            pnlMainSplit.RowCount = 1;
            pnlMainSplit.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            pnlMainSplit.Controls.Add(pnlEventsCard, 0, 0);
            pnlMainSplit.Controls.Add(pnlParticipantsCard, 1, 0);

            // ── Left Card: Danh sách sự kiện ──
            pnlEventsCard.BackColor = System.Drawing.Color.FromArgb(226, 232, 240); // màu viền (Padding = 1)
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
            pnlParticipantsCard.BackColor = System.Drawing.Color.FromArgb(226, 232, 240); // màu viền (Padding = 1)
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
            pnlRightHeader.Controls.Add(pnlRightHeaderLine);

            pnlRightHeaderLine.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            pnlRightHeaderLine.Dock = System.Windows.Forms.DockStyle.Bottom;
            pnlRightHeaderLine.Name = "pnlRightHeaderLine";
            pnlRightHeaderLine.Size = new System.Drawing.Size(677, 1);

            lblSelectedEventTitle.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            lblSelectedEventTitle.AutoEllipsis = true;
            lblSelectedEventTitle.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            lblSelectedEventTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            lblSelectedEventTitle.Location = new System.Drawing.Point(16, 12);
            lblSelectedEventTitle.Name = "lblSelectedEventTitle";
            lblSelectedEventTitle.UseMnemonic = false; // hiện đúng ký tự "&" trong tên sự kiện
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
            btnRefresh.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            btnRefresh.FlatAppearance.BorderSize = 1;
            btnRefresh.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnRefresh.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Bold);
            btnRefresh.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            btnRefresh.Location = new System.Drawing.Point(568, 17);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new System.Drawing.Size(92, 34);
            btnRefresh.Text = "Làm mới";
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
            pnlRightFooter.Controls.Add(btnExport);
            pnlRightFooter.Controls.Add(pnlRightFooterLine);

            pnlRightFooterLine.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            pnlRightFooterLine.Dock = System.Windows.Forms.DockStyle.Top;
            pnlRightFooterLine.Name = "pnlRightFooterLine";
            pnlRightFooterLine.Size = new System.Drawing.Size(677, 1);

            lblPendingStatus.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            lblPendingStatus.AutoEllipsis = true;
            lblPendingStatus.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            lblPendingStatus.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            lblPendingStatus.Location = new System.Drawing.Point(16, 19);
            lblPendingStatus.Name = "lblPendingStatus";
            lblPendingStatus.Size = new System.Drawing.Size(355, 20);
            lblPendingStatus.Text = "Bấm vào cột Điểm danh hoặc ✓ để điểm danh, sau đó bấm Lưu điểm danh";

            btnSaveAttendance.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnSaveAttendance.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            btnSaveAttendance.Cursor = System.Windows.Forms.Cursors.Hand;
            btnSaveAttendance.FlatAppearance.BorderSize = 0;
            btnSaveAttendance.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(29, 78, 216);
            btnSaveAttendance.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSaveAttendance.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Bold);
            btnSaveAttendance.ForeColor = System.Drawing.Color.White;
            btnSaveAttendance.Location = new System.Drawing.Point(499, 10);
            btnSaveAttendance.Name = "btnSaveAttendance";
            btnSaveAttendance.Size = new System.Drawing.Size(162, 38);
            btnSaveAttendance.Text = "Lưu điểm danh";
            btnSaveAttendance.UseVisualStyleBackColor = false;

            btnExport.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnExport.BackColor = System.Drawing.Color.White;
            btnExport.Cursor = System.Windows.Forms.Cursors.Hand;
            btnExport.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnExport.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Bold);
            btnExport.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            btnExport.Location = new System.Drawing.Point(379, 10);
            btnExport.Name = "btnExport";
            btnExport.Size = new System.Drawing.Size(110, 38);
            btnExport.Text = "Xuất Excel";
            toolTip.SetToolTip(btnExport, "Xuất danh sách sinh viên của sự kiện đang chọn ra file Excel");
            btnExport.UseVisualStyleBackColor = false;

            // ── attendanceMenu: menu chọn trạng thái khi bấm cột Điểm danh ──
            attendanceMenu.Font = new System.Drawing.Font("Segoe UI", 9F);
            attendanceMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { mnuDaDiemDanh, mnuVang, mnuChuaDiemDanh });
            attendanceMenu.Name = "attendanceMenu";

            mnuDaDiemDanh.ForeColor = System.Drawing.Color.FromArgb(21, 128, 61);
            mnuDaDiemDanh.Name = "mnuDaDiemDanh";
            mnuDaDiemDanh.Text = "Đã điểm danh";

            mnuVang.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);
            mnuVang.Name = "mnuVang";
            mnuVang.Text = "Vắng";

            mnuChuaDiemDanh.ForeColor = System.Drawing.Color.FromArgb(180, 83, 9);
            mnuChuaDiemDanh.Name = "mnuChuaDiemDanh";
            mnuChuaDiemDanh.Text = "Chưa điểm danh";

            // ── ucQuanLyNguoiThamGia ──
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            Padding = new System.Windows.Forms.Padding(14, 14, 14, 8);
            // Dock order: Fill first, then Top items bottom-to-top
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
            attendanceMenu.ResumeLayout(false);
            ResumeLayout(true);
            PerformLayout();
        }

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;

        private System.Windows.Forms.TableLayoutPanel pnlCards;
        private EventManager.UI.UserControls.Admin.AdminMetricLabel cardTotalEvents;
        private EventManager.UI.UserControls.Admin.AdminMetricLabel cardTotalParticipants;
        private EventManager.UI.UserControls.Admin.AdminMetricLabel cardAttended;
        private EventManager.UI.UserControls.Admin.AdminMetricLabel cardNotCheckedIn;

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
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Panel pnlRightHeaderLine;
        private System.Windows.Forms.Panel pnlRightFooterLine;
        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.ContextMenuStrip attendanceMenu;
        private System.Windows.Forms.ToolStripMenuItem mnuDaDiemDanh;
        private System.Windows.Forms.ToolStripMenuItem mnuVang;
        private System.Windows.Forms.ToolStripMenuItem mnuChuaDiemDanh;
    }
}
