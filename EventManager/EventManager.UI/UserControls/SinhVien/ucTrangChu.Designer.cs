namespace EventManager.UI.UserControls.SinhVien
{
    partial class ucTrangChu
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
            DataGridViewCellStyle eventsAltStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle eventsHeaderStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle eventsCellStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle eventsDateStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle notiAltStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle notiHeaderStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle notiCellStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle notiDateStyle = new DataGridViewCellStyle();
            lblTitle = new Label();
            lblSubtitle = new Label();
            tlpCards = new TableLayoutPanel();
            lblUpcoming = new SinhVienMetricLabel();
            lblRegistered = new SinhVienMetricLabel();
            lblAttended = new SinhVienMetricLabel();
            lblNotifications = new SinhVienMetricLabel();
            tlpLists = new TableLayoutPanel();
            pnlMyEvents = new Panel();
            dgvMyEvents = new DataGridView();
            colEventTitle = new DataGridViewTextBoxColumn();
            colEventStart = new DataGridViewTextBoxColumn();
            colEventLocation = new DataGridViewTextBoxColumn();
            pnlMyEventsHeader = new Panel();
            lblMyEventsTitle = new Label();
            lnkMyEvents = new LinkLabel();
            pnlNotifications = new Panel();
            dgvNotifications = new DataGridView();
            colNotiTitle = new DataGridViewTextBoxColumn();
            colNotiDate = new DataGridViewTextBoxColumn();
            pnlNotificationsHeader = new Panel();
            lblNotificationsTitle = new Label();
            lnkNotifications = new LinkLabel();
            tlpCards.SuspendLayout();
            tlpLists.SuspendLayout();
            pnlMyEvents.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMyEvents).BeginInit();
            pnlMyEventsHeader.SuspendLayout();
            pnlNotifications.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNotifications).BeginInit();
            pnlNotificationsHeader.SuspendLayout();
            SuspendLayout();
            //
            // lblTitle ("Xin chào, <tên>" được gán trong code theo tài khoản đăng nhập)
            //
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Font = new Font("Segoe UI", 23F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(28, 46, 70);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(1002, 54);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Xin chào";
            //
            // lblSubtitle
            //
            lblSubtitle.Dock = DockStyle.Top;
            lblSubtitle.ForeColor = Color.FromArgb(75, 94, 119);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(1002, 30);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Tổng quan hoạt động của bạn: sự kiện sắp tham gia và thông báo mới";
            //
            // tlpCards: 4 thẻ thống kê chia đều một hàng
            //
            tlpCards.ColumnCount = 4;
            tlpCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpCards.Controls.Add(lblUpcoming, 0, 0);
            tlpCards.Controls.Add(lblRegistered, 1, 0);
            tlpCards.Controls.Add(lblAttended, 2, 0);
            tlpCards.Controls.Add(lblNotifications, 3, 0);
            tlpCards.Dock = DockStyle.Top;
            tlpCards.Name = "tlpCards";
            tlpCards.Padding = new Padding(0, 6, 0, 10);
            tlpCards.Size = new Size(1002, 104);
            tlpCards.TabIndex = 2;
            //
            // lblUpcoming
            //
            lblUpcoming.BackColor = Color.White;
            lblUpcoming.Dock = DockStyle.Fill;
            lblUpcoming.ForeColor = Color.FromArgb(30, 64, 175);
            lblUpcoming.Glyph = "";
            lblUpcoming.Margin = new Padding(0, 0, 12, 0);
            lblUpcoming.Name = "lblUpcoming";
            lblUpcoming.TabIndex = 0;
            lblUpcoming.Text = "Sự kiện sắp diễn ra\n...";
            //
            // lblRegistered
            //
            lblRegistered.BackColor = Color.White;
            lblRegistered.Dock = DockStyle.Fill;
            lblRegistered.ForeColor = Color.SeaGreen;
            lblRegistered.Glyph = "";
            lblRegistered.Margin = new Padding(0, 0, 12, 0);
            lblRegistered.Name = "lblRegistered";
            lblRegistered.TabIndex = 1;
            lblRegistered.Text = "Đang đăng ký\n...";
            //
            // lblAttended
            //
            lblAttended.BackColor = Color.White;
            lblAttended.Dock = DockStyle.Fill;
            lblAttended.ForeColor = Color.FromArgb(133, 80, 18);
            lblAttended.Glyph = "";
            lblAttended.Margin = new Padding(0, 0, 12, 0);
            lblAttended.Name = "lblAttended";
            lblAttended.TabIndex = 2;
            lblAttended.Text = "Đã tham gia\n...";
            //
            // lblNotifications
            //
            lblNotifications.BackColor = Color.White;
            lblNotifications.Dock = DockStyle.Fill;
            lblNotifications.ForeColor = Color.FromArgb(29, 78, 216);
            lblNotifications.Glyph = "";
            lblNotifications.Margin = new Padding(0, 0, 12, 0);
            lblNotifications.Name = "lblNotifications";
            lblNotifications.TabIndex = 3;
            lblNotifications.Text = "Thông báo\n...";
            //
            // tlpLists: sự kiện sắp tham gia (trái 55%) + thông báo mới (phải 45%)
            //
            tlpLists.ColumnCount = 2;
            tlpLists.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            tlpLists.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            tlpLists.Controls.Add(pnlMyEvents, 0, 0);
            tlpLists.Controls.Add(pnlNotifications, 1, 0);
            tlpLists.Dock = DockStyle.Fill;
            tlpLists.Name = "tlpLists";
            tlpLists.TabIndex = 3;
            //
            // pnlMyEvents
            //
            pnlMyEvents.BackColor = Color.White;
            pnlMyEvents.Controls.Add(dgvMyEvents);
            pnlMyEvents.Controls.Add(pnlMyEventsHeader);
            pnlMyEvents.Dock = DockStyle.Fill;
            pnlMyEvents.Margin = new Padding(0, 0, 12, 0);
            pnlMyEvents.Name = "pnlMyEvents";
            pnlMyEvents.Padding = new Padding(14);
            pnlMyEvents.TabIndex = 0;
            //
            // dgvMyEvents
            //
            dgvMyEvents.AllowUserToAddRows = false;
            dgvMyEvents.AllowUserToResizeRows = false;
            eventsAltStyle.BackColor = Color.FromArgb(242, 246, 250);
            dgvMyEvents.AlternatingRowsDefaultCellStyle = eventsAltStyle;
            dgvMyEvents.AutoGenerateColumns = false;
            dgvMyEvents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMyEvents.BackgroundColor = Color.White;
            dgvMyEvents.BorderStyle = BorderStyle.None;
            dgvMyEvents.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            eventsHeaderStyle.BackColor = Color.FromArgb(237, 243, 250);
            eventsHeaderStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            eventsHeaderStyle.ForeColor = Color.FromArgb(28, 46, 70);
            dgvMyEvents.ColumnHeadersDefaultCellStyle = eventsHeaderStyle;
            dgvMyEvents.ColumnHeadersHeight = 38;
            dgvMyEvents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvMyEvents.Columns.AddRange(new DataGridViewColumn[] { colEventTitle, colEventStart, colEventLocation });
            eventsCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            eventsCellStyle.SelectionForeColor = Color.FromArgb(28, 46, 70);
            dgvMyEvents.DefaultCellStyle = eventsCellStyle;
            dgvMyEvents.Dock = DockStyle.Fill;
            dgvMyEvents.EnableHeadersVisualStyles = false;
            dgvMyEvents.Name = "dgvMyEvents";
            dgvMyEvents.ReadOnly = true;
            dgvMyEvents.RowHeadersVisible = false;
            dgvMyEvents.RowTemplate.Height = 36;
            dgvMyEvents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMyEvents.TabIndex = 1;
            //
            // colEventTitle
            //
            colEventTitle.DataPropertyName = "EventTitle";
            colEventTitle.FillWeight = 50F;
            colEventTitle.HeaderText = "Sự kiện";
            colEventTitle.Name = "colEventTitle";
            colEventTitle.ReadOnly = true;
            //
            // colEventStart
            //
            colEventStart.DataPropertyName = "StartDate";
            eventsDateStyle.Format = "dd/MM/yyyy";
            colEventStart.DefaultCellStyle = eventsDateStyle;
            colEventStart.FillWeight = 25F;
            colEventStart.HeaderText = "Bắt đầu";
            colEventStart.Name = "colEventStart";
            colEventStart.ReadOnly = true;
            //
            // colEventLocation
            //
            colEventLocation.DataPropertyName = "Location";
            colEventLocation.FillWeight = 25F;
            colEventLocation.HeaderText = "Địa điểm";
            colEventLocation.Name = "colEventLocation";
            colEventLocation.ReadOnly = true;
            //
            // pnlMyEventsHeader
            //
            pnlMyEventsHeader.Controls.Add(lblMyEventsTitle);
            pnlMyEventsHeader.Controls.Add(lnkMyEvents);
            pnlMyEventsHeader.Dock = DockStyle.Top;
            pnlMyEventsHeader.Name = "pnlMyEventsHeader";
            pnlMyEventsHeader.Size = new Size(100, 40);
            pnlMyEventsHeader.TabIndex = 0;
            //
            // lblMyEventsTitle
            //
            lblMyEventsTitle.Dock = DockStyle.Fill;
            lblMyEventsTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblMyEventsTitle.ForeColor = Color.FromArgb(28, 46, 70);
            lblMyEventsTitle.Name = "lblMyEventsTitle";
            lblMyEventsTitle.TabIndex = 0;
            lblMyEventsTitle.Text = "Sự kiện sắp tham gia";
            lblMyEventsTitle.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lnkMyEvents
            //
            lnkMyEvents.Dock = DockStyle.Right;
            lnkMyEvents.LinkColor = Color.FromArgb(37, 99, 235);
            lnkMyEvents.Name = "lnkMyEvents";
            lnkMyEvents.Size = new Size(110, 40);
            lnkMyEvents.TabIndex = 1;
            lnkMyEvents.TabStop = true;
            lnkMyEvents.Text = "Xem tất cả";
            lnkMyEvents.TextAlign = ContentAlignment.MiddleRight;
            //
            // pnlNotifications
            //
            pnlNotifications.BackColor = Color.White;
            pnlNotifications.Controls.Add(dgvNotifications);
            pnlNotifications.Controls.Add(pnlNotificationsHeader);
            pnlNotifications.Dock = DockStyle.Fill;
            pnlNotifications.Margin = new Padding(0, 0, 12, 0);
            pnlNotifications.Name = "pnlNotifications";
            pnlNotifications.Padding = new Padding(14);
            pnlNotifications.TabIndex = 1;
            //
            // dgvNotifications
            //
            dgvNotifications.AllowUserToAddRows = false;
            dgvNotifications.AllowUserToResizeRows = false;
            notiAltStyle.BackColor = Color.FromArgb(242, 246, 250);
            dgvNotifications.AlternatingRowsDefaultCellStyle = notiAltStyle;
            dgvNotifications.AutoGenerateColumns = false;
            dgvNotifications.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNotifications.BackgroundColor = Color.White;
            dgvNotifications.BorderStyle = BorderStyle.None;
            dgvNotifications.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            notiHeaderStyle.BackColor = Color.FromArgb(237, 243, 250);
            notiHeaderStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            notiHeaderStyle.ForeColor = Color.FromArgb(28, 46, 70);
            dgvNotifications.ColumnHeadersDefaultCellStyle = notiHeaderStyle;
            dgvNotifications.ColumnHeadersHeight = 38;
            dgvNotifications.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvNotifications.Columns.AddRange(new DataGridViewColumn[] { colNotiTitle, colNotiDate });
            notiCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            notiCellStyle.SelectionForeColor = Color.FromArgb(28, 46, 70);
            dgvNotifications.DefaultCellStyle = notiCellStyle;
            dgvNotifications.Dock = DockStyle.Fill;
            dgvNotifications.EnableHeadersVisualStyles = false;
            dgvNotifications.Name = "dgvNotifications";
            dgvNotifications.ReadOnly = true;
            dgvNotifications.RowHeadersVisible = false;
            dgvNotifications.RowTemplate.Height = 36;
            dgvNotifications.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNotifications.TabIndex = 1;
            //
            // colNotiTitle
            //
            colNotiTitle.DataPropertyName = "Title";
            colNotiTitle.FillWeight = 65F;
            colNotiTitle.HeaderText = "Tiêu đề";
            colNotiTitle.Name = "colNotiTitle";
            colNotiTitle.ReadOnly = true;
            //
            // colNotiDate
            //
            colNotiDate.DataPropertyName = "SendDate";
            notiDateStyle.Format = "dd/MM/yyyy";
            colNotiDate.DefaultCellStyle = notiDateStyle;
            colNotiDate.FillWeight = 35F;
            colNotiDate.HeaderText = "Ngày gửi";
            colNotiDate.Name = "colNotiDate";
            colNotiDate.ReadOnly = true;
            //
            // pnlNotificationsHeader
            //
            pnlNotificationsHeader.Controls.Add(lblNotificationsTitle);
            pnlNotificationsHeader.Controls.Add(lnkNotifications);
            pnlNotificationsHeader.Dock = DockStyle.Top;
            pnlNotificationsHeader.Name = "pnlNotificationsHeader";
            pnlNotificationsHeader.Size = new Size(100, 40);
            pnlNotificationsHeader.TabIndex = 0;
            //
            // lblNotificationsTitle
            //
            lblNotificationsTitle.Dock = DockStyle.Fill;
            lblNotificationsTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblNotificationsTitle.ForeColor = Color.FromArgb(28, 46, 70);
            lblNotificationsTitle.Name = "lblNotificationsTitle";
            lblNotificationsTitle.TabIndex = 0;
            lblNotificationsTitle.Text = "Thông báo mới";
            lblNotificationsTitle.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lnkNotifications
            //
            lnkNotifications.Dock = DockStyle.Right;
            lnkNotifications.LinkColor = Color.FromArgb(37, 99, 235);
            lnkNotifications.Name = "lnkNotifications";
            lnkNotifications.Size = new Size(110, 40);
            lnkNotifications.TabIndex = 1;
            lnkNotifications.TabStop = true;
            lnkNotifications.Text = "Xem tất cả";
            lnkNotifications.TextAlign = ContentAlignment.MiddleRight;
            //
            // ucTrangChu
            //
            BackColor = Color.FromArgb(242, 246, 250);
            Controls.Add(tlpLists);
            Controls.Add(tlpCards);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            Font = new Font("Segoe UI", 10F);
            Name = "ucTrangChu";
            Padding = new Padding(24, 20, 24, 20);
            Size = new Size(1050, 650);
            tlpCards.ResumeLayout(false);
            tlpLists.ResumeLayout(false);
            pnlMyEvents.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMyEvents).EndInit();
            pnlMyEventsHeader.ResumeLayout(false);
            pnlNotifications.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvNotifications).EndInit();
            pnlNotificationsHeader.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitle;
        private Label lblSubtitle;
        private TableLayoutPanel tlpCards;
        private SinhVienMetricLabel lblUpcoming;
        private SinhVienMetricLabel lblRegistered;
        private SinhVienMetricLabel lblAttended;
        private SinhVienMetricLabel lblNotifications;
        private TableLayoutPanel tlpLists;
        private Panel pnlMyEvents;
        private DataGridView dgvMyEvents;
        private DataGridViewTextBoxColumn colEventTitle;
        private DataGridViewTextBoxColumn colEventStart;
        private DataGridViewTextBoxColumn colEventLocation;
        private Panel pnlMyEventsHeader;
        private Label lblMyEventsTitle;
        private LinkLabel lnkMyEvents;
        private Panel pnlNotifications;
        private DataGridView dgvNotifications;
        private DataGridViewTextBoxColumn colNotiTitle;
        private DataGridViewTextBoxColumn colNotiDate;
        private Panel pnlNotificationsHeader;
        private Label lblNotificationsTitle;
        private LinkLabel lnkNotifications;
    }
}
