using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace EventManager.UI.UserControls.CanBo
{
    partial class ucManageNotifications
    {
        private IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle headerStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle cellStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle dateCellStyle = new DataGridViewCellStyle();

            pnlPageHeader = new Panel();
            lblPageTitle = new Label();
            lblPageSubtitle = new Label();

            tlpKpi = new TableLayoutPanel();
            pnlKpiTotal = new Panel();
            lblKpiTotalTitle = new Label();
            lblKpiTotalValue = new Label();
            pnlKpiPublished = new Panel();
            lblKpiPublishedTitle = new Label();
            lblKpiPublishedValue = new Label();
            pnlKpiPending = new Panel();
            lblKpiPendingTitle = new Label();
            lblKpiPendingValue = new Label();
            pnlKpiDraft = new Panel();
            lblKpiDraftTitle = new Label();
            lblKpiDraftValue = new Label();

            tlpMain = new TableLayoutPanel();

            pnlListCard = new Panel();
            pnlSearchRow = new Panel();
            pnlSearchBox = new Panel();
            txtSearch = new TextBox();
            btnRefresh = new Button();
            pnlTabs = new Panel();
            btnTabMine = new Button();
            btnTabPublished = new Button();
            btnTabPending = new Button();
            btnTabDraft = new Button();
            btnTabReceived = new Button();
            pnlTabIndicator = new Panel();
            pnlGridHost = new Panel();
            dgvNotifications = new DataGridView();
            colCode = new DataGridViewTextBoxColumn();
            colTitle = new DataGridViewTextBoxColumn();
            colAudience = new DataGridViewTextBoxColumn();
            colSendDate = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            colActions = new DataGridViewTextBoxColumn();
            lblEmptyGrid = new Label();

            pnlDetailCard = new Panel();
            pnlDetailHeader = new Panel();
            lblFormTitle = new Label();
            lblFormBadge = new Label();
            pnlFormFooter = new Panel();
            flpButtons = new FlowLayoutPanel();
            btnNew = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            btnSaveDraft = new Button();
            btnSend = new Button();
            pnlFormBody = new Panel();
            pnlReviewNote = new Panel();
            lblReviewNote = new Label();
            lblEventLabel = new Label();
            pnlEventCombo = new Panel();
            cboRelatedEvent = new ComboBox();
            lblTitleLabel = new Label();
            pnlTitleInput = new Panel();
            txtTitle = new TextBox();
            lblAudienceLabel = new Label();
            pnlAudienceCombo = new Panel();
            cboTargetAudience = new ComboBox();
            lblContentLabel = new Label();
            pnlContentInput = new Panel();
            txtContent = new TextBox();
            tlpMetaRow = new TableLayoutPanel();
            pnlSendDateCol = new Panel();
            lblSendDateLabel = new Label();
            pnlSendDateBox = new Panel();
            lblSendDateValue = new Label();
            pnlStatusCol = new Panel();
            lblStatusLabel = new Label();
            pnlStatusBox = new Panel();
            lblStatusValue = new Label();

            pnlPageHeader.SuspendLayout();
            tlpKpi.SuspendLayout();
            pnlKpiTotal.SuspendLayout();
            pnlKpiPublished.SuspendLayout();
            pnlKpiPending.SuspendLayout();
            pnlKpiDraft.SuspendLayout();
            tlpMain.SuspendLayout();
            pnlListCard.SuspendLayout();
            pnlSearchRow.SuspendLayout();
            pnlSearchBox.SuspendLayout();
            pnlTabs.SuspendLayout();
            pnlGridHost.SuspendLayout();
            ((ISupportInitialize)dgvNotifications).BeginInit();
            pnlDetailCard.SuspendLayout();
            pnlDetailHeader.SuspendLayout();
            pnlFormFooter.SuspendLayout();
            flpButtons.SuspendLayout();
            pnlFormBody.SuspendLayout();
            pnlReviewNote.SuspendLayout();
            pnlEventCombo.SuspendLayout();
            pnlTitleInput.SuspendLayout();
            pnlAudienceCombo.SuspendLayout();
            pnlContentInput.SuspendLayout();
            tlpMetaRow.SuspendLayout();
            pnlSendDateCol.SuspendLayout();
            pnlSendDateBox.SuspendLayout();
            pnlStatusCol.SuspendLayout();
            pnlStatusBox.SuspendLayout();
            SuspendLayout();

            // ── Page Header ──
            pnlPageHeader.Name = "pnlPageHeader";
            pnlPageHeader.Dock = DockStyle.Top;
            pnlPageHeader.Height = 56;
            pnlPageHeader.Padding = new Padding(2, 0, 2, 4);

            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.Text = "Quản lý thông báo sự kiện";
            lblPageTitle.Font = new Font("Segoe UI", 16.5F, FontStyle.Bold);
            lblPageTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblPageTitle.Dock = DockStyle.Top;
            lblPageTitle.Height = 32;
            lblPageTitle.TextAlign = ContentAlignment.BottomLeft;

            lblPageSubtitle.Name = "lblPageSubtitle";
            lblPageSubtitle.Text = "Soạn thảo và gửi thông báo trực tiếp tới sinh viên và ban tổ chức";
            lblPageSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblPageSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblPageSubtitle.Dock = DockStyle.Fill;
            lblPageSubtitle.TextAlign = ContentAlignment.TopLeft;

            pnlPageHeader.Controls.Add(lblPageSubtitle);
            pnlPageHeader.Controls.Add(lblPageTitle);

            // ── KPI Row ──
            tlpKpi.Name = "tlpKpi";
            tlpKpi.Dock = DockStyle.Top;
            tlpKpi.Height = 82;
            tlpKpi.ColumnCount = 4;
            tlpKpi.RowCount = 1;
            tlpKpi.Margin = new Padding(0);
            tlpKpi.Padding = new Padding(0, 2, 0, 8);
            tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKpi.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            static void ConfigureKpiCard(Panel card, Label lblTitle, Label lblVal, string titleText, Padding margin)
            {
                card.BackColor = Color.White;
                card.Dock = DockStyle.Fill;
                card.Margin = margin;
                card.Padding = new Padding(62, 12, 12, 10);
                card.Cursor = Cursors.Hand;

                lblTitle.Text = titleText;
                lblTitle.Font = new Font("Segoe UI", 9F);
                lblTitle.ForeColor = Color.FromArgb(100, 116, 139);
                lblTitle.Dock = DockStyle.Top;
                lblTitle.Height = 19;
                lblTitle.TextAlign = ContentAlignment.MiddleLeft;
                lblTitle.AutoEllipsis = true;
                lblTitle.Cursor = Cursors.Hand;

                lblVal.Text = "0";
                lblVal.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
                lblVal.ForeColor = Color.FromArgb(15, 23, 42);
                lblVal.Dock = DockStyle.Fill;
                lblVal.TextAlign = ContentAlignment.TopLeft;
                lblVal.Cursor = Cursors.Hand;

                card.Controls.Add(lblVal);
                card.Controls.Add(lblTitle);
            }

            pnlKpiTotal.Name = "pnlKpiTotal";
            lblKpiTotalTitle.Name = "lblKpiTotalTitle";
            lblKpiTotalValue.Name = "lblKpiTotalValue";
            ConfigureKpiCard(pnlKpiTotal, lblKpiTotalTitle, lblKpiTotalValue, "Tổng thông báo", new Padding(0, 2, 8, 2));

            pnlKpiPublished.Name = "pnlKpiPublished";
            lblKpiPublishedTitle.Name = "lblKpiPublishedTitle";
            lblKpiPublishedValue.Name = "lblKpiPublishedValue";
            ConfigureKpiCard(pnlKpiPublished, lblKpiPublishedTitle, lblKpiPublishedValue, "Đã duyệt / Đã đăng", new Padding(4, 2, 8, 2));

            pnlKpiPending.Name = "pnlKpiPending";
            lblKpiPendingTitle.Name = "lblKpiPendingTitle";
            lblKpiPendingValue.Name = "lblKpiPendingValue";
            ConfigureKpiCard(pnlKpiPending, lblKpiPendingTitle, lblKpiPendingValue, "Chờ duyệt", new Padding(4, 2, 8, 2));

            pnlKpiDraft.Name = "pnlKpiDraft";
            lblKpiDraftTitle.Name = "lblKpiDraftTitle";
            lblKpiDraftValue.Name = "lblKpiDraftValue";
            ConfigureKpiCard(pnlKpiDraft, lblKpiDraftTitle, lblKpiDraftValue, "Nháp / Từ chối", new Padding(4, 2, 0, 2));

            tlpKpi.Controls.Add(pnlKpiTotal, 0, 0);
            tlpKpi.Controls.Add(pnlKpiPublished, 1, 0);
            tlpKpi.Controls.Add(pnlKpiPending, 2, 0);
            tlpKpi.Controls.Add(pnlKpiDraft, 3, 0);

            // ── Main Master/Detail Split ──
            tlpMain.Name = "tlpMain";
            tlpMain.Dock = DockStyle.Fill;
            tlpMain.ColumnCount = 2;
            tlpMain.RowCount = 1;
            tlpMain.Padding = new Padding(0, 4, 0, 0);
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // ── Left Card ──
            pnlListCard.Name = "pnlListCard";
            pnlListCard.Dock = DockStyle.Fill;
            pnlListCard.BackColor = Color.White;
            pnlListCard.Margin = new Padding(0, 0, 8, 0);
            pnlListCard.Padding = new Padding(16, 14, 16, 12);

            pnlSearchRow.Name = "pnlSearchRow";
            pnlSearchRow.Dock = DockStyle.Top;
            pnlSearchRow.Height = 36;

            btnRefresh.Name = "btnRefresh";
            btnRefresh.Dock = DockStyle.Right;
            btnRefresh.Width = 36;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.BackColor = Color.White;
            btnRefresh.ForeColor = Color.FromArgb(71, 85, 105);
            btnRefresh.Text = string.Empty;
            btnRefresh.AccessibleName = "Làm mới danh sách thông báo";
            btnRefresh.Cursor = Cursors.Hand;

            pnlSearchBox.Name = "pnlSearchBox";
            pnlSearchBox.Dock = DockStyle.Fill;
            pnlSearchBox.BackColor = Color.FromArgb(248, 250, 252);
            pnlSearchBox.Padding = new Padding(32, 7, 10, 6);
            pnlSearchBox.Margin = new Padding(0, 0, 8, 0);

            txtSearch.Name = "txtSearch";
            txtSearch.Dock = DockStyle.Fill;
            txtSearch.BorderStyle = BorderStyle.None;
            txtSearch.BackColor = Color.FromArgb(248, 250, 252);
            txtSearch.ForeColor = Color.FromArgb(15, 23, 42);
            txtSearch.Font = new Font("Segoe UI", 9.5F);
            txtSearch.PlaceholderText = "Tìm theo tiêu đề, đối tượng, mã...";
            pnlSearchBox.Controls.Add(txtSearch);

            var pnlSearchSpacer = new Panel
            {
                Dock = DockStyle.Right,
                Width = 8,
                BackColor = Color.Transparent
            };

            pnlSearchRow.Controls.Add(pnlSearchBox);
            pnlSearchRow.Controls.Add(pnlSearchSpacer);
            pnlSearchRow.Controls.Add(btnRefresh);

            // ── Filter Tabs ──
            pnlTabs.Name = "pnlTabs";
            pnlTabs.Dock = DockStyle.Top;
            pnlTabs.Height = 44;
            pnlTabs.Padding = new Padding(0, 8, 0, 0);

            static Button CreateTabButton(string name, string text)
            {
                var btn = new Button
                {
                    Name = name,
                    Text = text,
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.White,
                    ForeColor = Color.FromArgb(100, 116, 139),
                    Font = new Font("Segoe UI", 9F),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Height = 34,
                    UseVisualStyleBackColor = false,
                    Cursor = Cursors.Hand
                };
                btn.FlatAppearance.BorderSize = 0;
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(248, 250, 252);
                btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(241, 245, 249);
                return btn;
            }

            btnTabMine = CreateTabButton("btnTabMine", "Của tôi (0)");
            btnTabPublished = CreateTabButton("btnTabPublished", "Đã đăng (0)");
            btnTabPending = CreateTabButton("btnTabPending", "Chờ duyệt (0)");
            btnTabDraft = CreateTabButton("btnTabDraft", "Nháp / Từ chối (0)");
            btnTabReceived = CreateTabButton("btnTabReceived", "Nhận được (0)");

            pnlTabIndicator.Name = "pnlTabIndicator";
            pnlTabIndicator.BackColor = Color.FromArgb(37, 99, 235);
            pnlTabIndicator.Height = 2;
            pnlTabIndicator.Width = 80;
            pnlTabIndicator.Location = new Point(0, 42);

            pnlTabs.Controls.Add(btnTabMine);
            pnlTabs.Controls.Add(btnTabPublished);
            pnlTabs.Controls.Add(btnTabPending);
            pnlTabs.Controls.Add(btnTabDraft);
            pnlTabs.Controls.Add(btnTabReceived);
            pnlTabs.Controls.Add(pnlTabIndicator);

            // ── DataGridView ──
            pnlGridHost.Name = "pnlGridHost";
            pnlGridHost.Dock = DockStyle.Fill;
            pnlGridHost.Padding = new Padding(0, 8, 0, 0);

            dgvNotifications.Name = "dgvNotifications";
            dgvNotifications.Dock = DockStyle.Fill;
            dgvNotifications.BackgroundColor = Color.White;
            dgvNotifications.BorderStyle = BorderStyle.None;
            dgvNotifications.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvNotifications.GridColor = Color.FromArgb(241, 245, 249);
            dgvNotifications.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvNotifications.EnableHeadersVisualStyles = false;
            dgvNotifications.AllowUserToAddRows = false;
            dgvNotifications.AllowUserToDeleteRows = false;
            dgvNotifications.AllowUserToResizeRows = false;
            dgvNotifications.MultiSelect = false;
            dgvNotifications.ReadOnly = true;
            dgvNotifications.RowHeadersVisible = false;
            dgvNotifications.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNotifications.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNotifications.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvNotifications.ColumnHeadersHeight = 36;
            dgvNotifications.RowTemplate.Height = 40;

            headerStyle.BackColor = Color.FromArgb(248, 250, 252);
            headerStyle.ForeColor = Color.FromArgb(71, 85, 105);
            headerStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            headerStyle.SelectionBackColor = Color.FromArgb(248, 250, 252);
            headerStyle.SelectionForeColor = Color.FromArgb(71, 85, 105);
            headerStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            headerStyle.Padding = new Padding(6, 0, 6, 0);
            dgvNotifications.ColumnHeadersDefaultCellStyle = headerStyle;

            cellStyle.BackColor = Color.White;
            cellStyle.ForeColor = Color.FromArgb(30, 41, 59);
            cellStyle.Font = new Font("Segoe UI", 9F);
            cellStyle.SelectionBackColor = Color.FromArgb(239, 246, 255);
            cellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
            cellStyle.Padding = new Padding(6, 0, 6, 0);
            dgvNotifications.DefaultCellStyle = cellStyle;

            dateCellStyle.Format = "dd/MM/yyyy";
            dateCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            colCode.Name = "colCode";
            colCode.HeaderText = "Mã";
            colCode.DataPropertyName = "NotificationCode";
            colCode.FillWeight = 52F;
            colCode.MinimumWidth = 52;
            colCode.SortMode = DataGridViewColumnSortMode.NotSortable;

            colTitle.Name = "colTitle";
            colTitle.HeaderText = "Tiêu đề";
            colTitle.DataPropertyName = "Title";
            colTitle.FillWeight = 132F;
            colTitle.MinimumWidth = 96;
            colTitle.SortMode = DataGridViewColumnSortMode.NotSortable;

            colAudience.Name = "colAudience";
            colAudience.HeaderText = "Đối tượng";
            colAudience.DataPropertyName = "TargetAudience";
            colAudience.FillWeight = 94F;
            colAudience.MinimumWidth = 78;
            colAudience.SortMode = DataGridViewColumnSortMode.NotSortable;

            colSendDate.Name = "colSendDate";
            colSendDate.HeaderText = "Ngày gửi";
            colSendDate.DataPropertyName = "SendDate";
            colSendDate.DefaultCellStyle = dateCellStyle;
            colSendDate.FillWeight = 76F;
            colSendDate.MinimumWidth = 74;
            colSendDate.SortMode = DataGridViewColumnSortMode.NotSortable;

            colStatus.Name = "colStatus";
            colStatus.HeaderText = "Trạng thái";
            colStatus.DataPropertyName = "DisplayStatus";
            colStatus.FillWeight = 88F;
            colStatus.MinimumWidth = 84;
            colStatus.SortMode = DataGridViewColumnSortMode.NotSortable;

            colActions.Name = "colActions";
            colActions.HeaderText = "Thao tác";
            colActions.FillWeight = 72F;
            colActions.MinimumWidth = 68;
            colActions.SortMode = DataGridViewColumnSortMode.NotSortable;
            colActions.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colActions.HeaderCell.Style.Padding = new Padding(0);

            dgvNotifications.Columns.AddRange(new DataGridViewColumn[]
            {
                colCode, colTitle, colAudience, colSendDate, colStatus, colActions
            });

            lblEmptyGrid.Name = "lblEmptyGrid";
            lblEmptyGrid.Text = "Chưa có thông báo nào trong mục này.";
            lblEmptyGrid.Font = new Font("Segoe UI", 9.5F);
            lblEmptyGrid.ForeColor = Color.FromArgb(148, 163, 184);
            lblEmptyGrid.BackColor = Color.White;
            lblEmptyGrid.TextAlign = ContentAlignment.MiddleCenter;
            lblEmptyGrid.Dock = DockStyle.Fill;
            lblEmptyGrid.Visible = false;

            pnlGridHost.Controls.Add(dgvNotifications);
            pnlGridHost.Controls.Add(lblEmptyGrid);

            pnlListCard.Controls.Add(pnlGridHost);
            pnlListCard.Controls.Add(pnlTabs);
            pnlListCard.Controls.Add(pnlSearchRow);

            // ── Right Detail / Compose Card ──
            pnlDetailCard.Name = "pnlDetailCard";
            pnlDetailCard.Dock = DockStyle.Fill;
            pnlDetailCard.BackColor = Color.White;
            pnlDetailCard.Margin = new Padding(8, 0, 0, 0);
            pnlDetailCard.Padding = new Padding(18, 14, 18, 14);

            pnlDetailHeader.Name = "pnlDetailHeader";
            pnlDetailHeader.Dock = DockStyle.Top;
            pnlDetailHeader.Height = 36;
            pnlDetailHeader.Padding = new Padding(0, 0, 0, 8);

            lblFormTitle.Name = "lblFormTitle";
            lblFormTitle.Text = "Soạn thông báo mới";
            lblFormTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblFormTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblFormTitle.Dock = DockStyle.Fill;
            lblFormTitle.TextAlign = ContentAlignment.MiddleLeft;

            lblFormBadge.Name = "lblFormBadge";
            lblFormBadge.Text = "Mới";
            lblFormBadge.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblFormBadge.ForeColor = Color.FromArgb(71, 85, 105);
            lblFormBadge.BackColor = Color.FromArgb(241, 245, 249);
            lblFormBadge.Dock = DockStyle.Right;
            lblFormBadge.AutoSize = false;
            lblFormBadge.Width = 76;
            lblFormBadge.TextAlign = ContentAlignment.MiddleCenter;

            pnlDetailHeader.Controls.Add(lblFormTitle);
            pnlDetailHeader.Controls.Add(lblFormBadge);

            // ── Detail Footer Buttons ──
            pnlFormFooter.Name = "pnlFormFooter";
            pnlFormFooter.Dock = DockStyle.Bottom;
            pnlFormFooter.Height = 46;
            pnlFormFooter.Padding = new Padding(0, 10, 0, 0);

            flpButtons.Name = "flpButtons";
            flpButtons.Dock = DockStyle.Fill;
            flpButtons.FlowDirection = FlowDirection.RightToLeft;
            flpButtons.WrapContents = false;
            flpButtons.Padding = new Padding(0);

            static void SetupActionBtn(Button b, string name, string text, int width, Color back, Color fore)
            {
                b.Name = name;
                b.Text = text;
                b.Size = new Size(width, 34);
                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderSize = 0;
                b.BackColor = back;
                b.ForeColor = fore;
                b.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
                b.Margin = new Padding(4, 0, 0, 0);
                b.Padding = new Padding(0);
                b.TextAlign = ContentAlignment.MiddleCenter;
                b.UseVisualStyleBackColor = false;
                b.Cursor = Cursors.Hand;
            }

            // Added in RightToLeft order so visual order left->right is:
            // Soạn mới | Xóa | Cập nhật | Lưu nháp | Gửi thông báo
            SetupActionBtn(btnSend, "btnSend", "Gửi thông báo", 108, Color.FromArgb(37, 99, 235), Color.White);
            SetupActionBtn(btnSaveDraft, "btnSaveDraft", "Lưu nháp", 78, Color.White, Color.FromArgb(51, 65, 85));
            SetupActionBtn(btnUpdate, "btnUpdate", "Cập nhật", 78, Color.White, Color.FromArgb(51, 65, 85));
            SetupActionBtn(btnDelete, "btnDelete", "Xóa", 56, Color.FromArgb(220, 38, 38), Color.White);
            SetupActionBtn(btnNew, "btnNew", "Soạn mới", 78, Color.White, Color.FromArgb(51, 65, 85));

            flpButtons.Controls.Add(btnSend);
            flpButtons.Controls.Add(btnSaveDraft);
            flpButtons.Controls.Add(btnUpdate);
            flpButtons.Controls.Add(btnDelete);
            flpButtons.Controls.Add(btnNew);

            pnlFormFooter.Controls.Add(flpButtons);

            // ── Detail Form Body ──
            pnlFormBody.Name = "pnlFormBody";
            pnlFormBody.Dock = DockStyle.Fill;
            pnlFormBody.AutoScroll = true;
            pnlFormBody.Padding = new Padding(0, 6, 0, 4);

            // Rejection / review note banner (visible only when rejected/has ReviewNote)
            pnlReviewNote.Name = "pnlReviewNote";
            pnlReviewNote.Dock = DockStyle.Top;
            pnlReviewNote.Height = 42;
            pnlReviewNote.BackColor = Color.FromArgb(254, 242, 242);
            pnlReviewNote.Padding = new Padding(10, 6, 10, 6);
            pnlReviewNote.Visible = false;

            lblReviewNote.Name = "lblReviewNote";
            lblReviewNote.Dock = DockStyle.Fill;
            lblReviewNote.Font = new Font("Segoe UI", 8.8F, FontStyle.Regular);
            lblReviewNote.ForeColor = Color.FromArgb(185, 28, 28);
            lblReviewNote.AutoEllipsis = true;
            lblReviewNote.TextAlign = ContentAlignment.MiddleLeft;
            pnlReviewNote.Controls.Add(lblReviewNote);

            static Label CreateFieldLabel(string name, string text) => new Label
            {
                Name = name,
                Text = text,
                Font = new Font("Segoe UI", 9.2F, FontStyle.Bold),
                ForeColor = Color.FromArgb(51, 65, 85),
                Dock = DockStyle.Top,
                Height = 24,
                Padding = new Padding(0, 4, 0, 2),
                TextAlign = ContentAlignment.BottomLeft
            };

            lblEventLabel = CreateFieldLabel("lblEventLabel", "Sự kiện liên quan (tùy chọn)");
            pnlEventCombo.Name = "pnlEventCombo";
            pnlEventCombo.Dock = DockStyle.Top;
            pnlEventCombo.Height = 34;
            pnlEventCombo.BackColor = Color.White;
            pnlEventCombo.Padding = new Padding(30, 4, 8, 4);

            cboRelatedEvent.Name = "cboRelatedEvent";
            cboRelatedEvent.Dock = DockStyle.Fill;
            cboRelatedEvent.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRelatedEvent.FlatStyle = FlatStyle.Flat;
            cboRelatedEvent.BackColor = Color.White;
            cboRelatedEvent.ForeColor = Color.FromArgb(15, 23, 42);
            cboRelatedEvent.Font = new Font("Segoe UI", 9.5F);
            pnlEventCombo.Controls.Add(cboRelatedEvent);

            lblTitleLabel = CreateFieldLabel("lblTitleLabel", "Tiêu đề thông báo *");
            pnlTitleInput.Name = "pnlTitleInput";
            pnlTitleInput.Dock = DockStyle.Top;
            pnlTitleInput.Height = 34;
            pnlTitleInput.BackColor = Color.White;
            pnlTitleInput.Padding = new Padding(10, 7, 10, 5);

            txtTitle.Name = "txtTitle";
            txtTitle.Dock = DockStyle.Fill;
            txtTitle.BorderStyle = BorderStyle.None;
            txtTitle.BackColor = Color.White;
            txtTitle.ForeColor = Color.FromArgb(15, 23, 42);
            txtTitle.Font = new Font("Segoe UI", 9.5F);
            txtTitle.PlaceholderText = "Nhập tiêu đề thông báo...";
            pnlTitleInput.Controls.Add(txtTitle);

            lblAudienceLabel = CreateFieldLabel("lblAudienceLabel", "Đối tượng nhận thông báo *");
            pnlAudienceCombo.Name = "pnlAudienceCombo";
            pnlAudienceCombo.Dock = DockStyle.Top;
            pnlAudienceCombo.Height = 34;
            pnlAudienceCombo.BackColor = Color.White;
            pnlAudienceCombo.Padding = new Padding(30, 4, 8, 4);

            cboTargetAudience.Name = "cboTargetAudience";
            cboTargetAudience.Dock = DockStyle.Fill;
            cboTargetAudience.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTargetAudience.FlatStyle = FlatStyle.Flat;
            cboTargetAudience.BackColor = Color.White;
            cboTargetAudience.ForeColor = Color.FromArgb(15, 23, 42);
            cboTargetAudience.Font = new Font("Segoe UI", 9.5F);
            cboTargetAudience.Items.AddRange(new object[]
            {
                "Tất cả người tham gia",
                "Sinh viên",
                "Cán bộ sự kiện",
                "Ban tổ chức",
                "Đại biểu",
                "Khách mời"
            });
            cboTargetAudience.SelectedIndex = 0;
            pnlAudienceCombo.Controls.Add(cboTargetAudience);

            lblContentLabel = CreateFieldLabel("lblContentLabel", "Nội dung thông báo *");
            pnlContentInput.Name = "pnlContentInput";
            pnlContentInput.Dock = DockStyle.Top;
            pnlContentInput.Height = 112;
            pnlContentInput.BackColor = Color.White;
            pnlContentInput.Padding = new Padding(10, 8, 8, 8);

            txtContent.Name = "txtContent";
            txtContent.Dock = DockStyle.Fill;
            txtContent.BorderStyle = BorderStyle.None;
            txtContent.Multiline = true;
            txtContent.ScrollBars = ScrollBars.Vertical;
            txtContent.BackColor = Color.White;
            txtContent.ForeColor = Color.FromArgb(15, 23, 42);
            txtContent.Font = new Font("Segoe UI", 9.5F);
            txtContent.PlaceholderText = "Nhập nội dung chi tiết thông báo...";
            pnlContentInput.Controls.Add(txtContent);

            tlpMetaRow.Name = "tlpMetaRow";
            tlpMetaRow.Dock = DockStyle.Top;
            tlpMetaRow.Height = 62;
            tlpMetaRow.ColumnCount = 2;
            tlpMetaRow.RowCount = 1;
            tlpMetaRow.Padding = new Padding(0, 4, 0, 0);
            tlpMetaRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpMetaRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpMetaRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            pnlSendDateCol.Name = "pnlSendDateCol";
            pnlSendDateCol.Dock = DockStyle.Fill;
            pnlSendDateCol.Margin = new Padding(0, 0, 6, 0);

            lblSendDateLabel.Name = "lblSendDateLabel";
            lblSendDateLabel.Text = "Ngày gửi";
            lblSendDateLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSendDateLabel.ForeColor = Color.FromArgb(51, 65, 85);
            lblSendDateLabel.Dock = DockStyle.Top;
            lblSendDateLabel.Height = 20;

            pnlSendDateBox.Name = "pnlSendDateBox";
            pnlSendDateBox.Dock = DockStyle.Fill;
            pnlSendDateBox.BackColor = Color.FromArgb(248, 250, 252);
            pnlSendDateBox.Padding = new Padding(10, 2, 10, 2);

            lblSendDateValue.Name = "lblSendDateValue";
            lblSendDateValue.Dock = DockStyle.Fill;
            lblSendDateValue.Text = DateTime.Today.ToString("dd/MM/yyyy");
            lblSendDateValue.Font = new Font("Segoe UI", 9.5F);
            lblSendDateValue.ForeColor = Color.FromArgb(51, 65, 85);
            lblSendDateValue.TextAlign = ContentAlignment.MiddleLeft;
            pnlSendDateBox.Controls.Add(lblSendDateValue);

            pnlSendDateCol.Controls.Add(pnlSendDateBox);
            pnlSendDateCol.Controls.Add(lblSendDateLabel);

            pnlStatusCol.Name = "pnlStatusCol";
            pnlStatusCol.Dock = DockStyle.Fill;
            pnlStatusCol.Margin = new Padding(6, 0, 0, 0);

            lblStatusLabel.Name = "lblStatusLabel";
            lblStatusLabel.Text = "Trạng thái";
            lblStatusLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStatusLabel.ForeColor = Color.FromArgb(51, 65, 85);
            lblStatusLabel.Dock = DockStyle.Top;
            lblStatusLabel.Height = 20;

            pnlStatusBox.Name = "pnlStatusBox";
            pnlStatusBox.Dock = DockStyle.Fill;
            pnlStatusBox.BackColor = Color.FromArgb(248, 250, 252);
            pnlStatusBox.Padding = new Padding(10, 2, 10, 2);

            lblStatusValue.Name = "lblStatusValue";
            lblStatusValue.Dock = DockStyle.Fill;
            lblStatusValue.Text = "Soạn mới";
            lblStatusValue.Font = new Font("Segoe UI", 9.5F);
            lblStatusValue.ForeColor = Color.FromArgb(51, 65, 85);
            lblStatusValue.TextAlign = ContentAlignment.MiddleLeft;
            pnlStatusBox.Controls.Add(lblStatusValue);

            pnlStatusCol.Controls.Add(pnlStatusBox);
            pnlStatusCol.Controls.Add(lblStatusLabel);

            tlpMetaRow.Controls.Add(pnlSendDateCol, 0, 0);
            tlpMetaRow.Controls.Add(pnlStatusCol, 1, 0);

            // Reverse order of Dock=Top additions so visual top-to-bottom order matches:
            // pnlReviewNote -> Event -> Title -> Audience -> Content -> MetaRow
            pnlFormBody.Controls.Add(tlpMetaRow);
            pnlFormBody.Controls.Add(pnlContentInput);
            pnlFormBody.Controls.Add(lblContentLabel);
            pnlFormBody.Controls.Add(pnlAudienceCombo);
            pnlFormBody.Controls.Add(lblAudienceLabel);
            pnlFormBody.Controls.Add(pnlTitleInput);
            pnlFormBody.Controls.Add(lblTitleLabel);
            pnlFormBody.Controls.Add(pnlEventCombo);
            pnlFormBody.Controls.Add(lblEventLabel);
            pnlFormBody.Controls.Add(pnlReviewNote);

            pnlDetailCard.Controls.Add(pnlFormBody);
            pnlDetailCard.Controls.Add(pnlFormFooter);
            pnlDetailCard.Controls.Add(pnlDetailHeader);

            tlpMain.Controls.Add(pnlListCard, 0, 0);
            tlpMain.Controls.Add(pnlDetailCard, 1, 0);

            // ── UserControl Root ──
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(242, 246, 250);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(15, 23, 42);
            Name = "ucManageNotifications";
            Padding = new Padding(4, 0, 4, 2);
            Size = new Size(1060, 620);

            Controls.Add(tlpMain);
            Controls.Add(tlpKpi);
            Controls.Add(pnlPageHeader);

            pnlPageHeader.ResumeLayout(false);
            tlpKpi.ResumeLayout(false);
            pnlKpiTotal.ResumeLayout(false);
            pnlKpiPublished.ResumeLayout(false);
            pnlKpiPending.ResumeLayout(false);
            pnlKpiDraft.ResumeLayout(false);
            tlpMain.ResumeLayout(false);
            pnlListCard.ResumeLayout(false);
            pnlSearchRow.ResumeLayout(false);
            pnlSearchBox.ResumeLayout(false);
            pnlSearchBox.PerformLayout();
            pnlTabs.ResumeLayout(false);
            pnlGridHost.ResumeLayout(false);
            ((ISupportInitialize)dgvNotifications).EndInit();
            pnlDetailCard.ResumeLayout(false);
            pnlDetailHeader.ResumeLayout(false);
            pnlFormFooter.ResumeLayout(false);
            flpButtons.ResumeLayout(false);
            pnlFormBody.ResumeLayout(false);
            pnlReviewNote.ResumeLayout(false);
            pnlEventCombo.ResumeLayout(false);
            pnlTitleInput.ResumeLayout(false);
            pnlTitleInput.PerformLayout();
            pnlAudienceCombo.ResumeLayout(false);
            pnlContentInput.ResumeLayout(false);
            pnlContentInput.PerformLayout();
            tlpMetaRow.ResumeLayout(false);
            pnlSendDateCol.ResumeLayout(false);
            pnlSendDateBox.ResumeLayout(false);
            pnlStatusCol.ResumeLayout(false);
            pnlStatusBox.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlPageHeader;
        private Label lblPageTitle;
        private Label lblPageSubtitle;

        private TableLayoutPanel tlpKpi;
        private Panel pnlKpiTotal;
        private Label lblKpiTotalTitle;
        private Label lblKpiTotalValue;
        private Panel pnlKpiPublished;
        private Label lblKpiPublishedTitle;
        private Label lblKpiPublishedValue;
        private Panel pnlKpiPending;
        private Label lblKpiPendingTitle;
        private Label lblKpiPendingValue;
        private Panel pnlKpiDraft;
        private Label lblKpiDraftTitle;
        private Label lblKpiDraftValue;

        private TableLayoutPanel tlpMain;

        private Panel pnlListCard;
        private Panel pnlSearchRow;
        private Panel pnlSearchBox;
        private TextBox txtSearch;
        private Button btnRefresh;
        private Panel pnlTabs;
        private Button btnTabMine;
        private Button btnTabPublished;
        private Button btnTabPending;
        private Button btnTabDraft;
        private Button btnTabReceived;
        private Panel pnlTabIndicator;
        private Panel pnlGridHost;
        private DataGridView dgvNotifications;
        private DataGridViewTextBoxColumn colCode;
        private DataGridViewTextBoxColumn colTitle;
        private DataGridViewTextBoxColumn colAudience;
        private DataGridViewTextBoxColumn colSendDate;
        private DataGridViewTextBoxColumn colStatus;
        private DataGridViewTextBoxColumn colActions;
        private Label lblEmptyGrid;

        private Panel pnlDetailCard;
        private Panel pnlDetailHeader;
        private Label lblFormTitle;
        private Label lblFormBadge;
        private Panel pnlFormFooter;
        private FlowLayoutPanel flpButtons;
        private Button btnNew;
        private Button btnDelete;
        private Button btnUpdate;
        private Button btnSaveDraft;
        private Button btnSend;
        private Panel pnlFormBody;
        private Panel pnlReviewNote;
        private Label lblReviewNote;
        private Label lblEventLabel;
        private Panel pnlEventCombo;
        private ComboBox cboRelatedEvent;
        private Label lblTitleLabel;
        private Panel pnlTitleInput;
        private TextBox txtTitle;
        private Label lblAudienceLabel;
        private Panel pnlAudienceCombo;
        private ComboBox cboTargetAudience;
        private Label lblContentLabel;
        private Panel pnlContentInput;
        private TextBox txtContent;
        private TableLayoutPanel tlpMetaRow;
        private Panel pnlSendDateCol;
        private Label lblSendDateLabel;
        private Panel pnlSendDateBox;
        private Label lblSendDateValue;
        private Panel pnlStatusCol;
        private Label lblStatusLabel;
        private Panel pnlStatusBox;
        private Label lblStatusValue;
    }
}
