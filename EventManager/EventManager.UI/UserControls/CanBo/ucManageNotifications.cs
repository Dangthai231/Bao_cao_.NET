using EventManager.UI.Models;
using EventManager.UI.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EventManager.UI.UserControls.CanBo
{
    public partial class ucManageNotifications : UserControl
    {
        private enum FilterTab
        {
            Mine,
            Published,
            Pending,
            DraftOrRejected,
            Received
        }

        private enum KpiIconKind
        {
            Bell,
            Send,
            Clock,
            Edit
        }

        private sealed class EventChoice
        {
            public int Id { get; set; }
            public string DisplayText { get; set; } = string.Empty;
            public string Title { get; set; } = string.Empty;
            public override string ToString() => DisplayText;
        }

        private sealed class NotificationRowVm
        {
            public NotificationDto Dto { get; init; } = new();
            public string NotificationCode => Dto.NotificationCode ?? string.Empty;
            public string Title => Dto.Title ?? string.Empty;
            public string TargetAudience => Dto.TargetAudience ?? string.Empty;
            public DateTime SendDate => Dto.SendDate;
            public string DisplayStatus { get; init; } = string.Empty;
            public bool IsEditable { get; init; }
        }

        private static readonly Regex EventTagRegex = new(
            @"(?:\r?\n)*\[Sự kiện liên quan:\s*(?<title>.+?)(?:\s*\(#(?<id>\d+)\))?\]\s*$",
            RegexOptions.Compiled | RegexOptions.Singleline);

        private readonly ApiService _apiService = ApiService.Instance;
        private List<NotificationDto> _allNotifications = new();
        private NotificationDto? _selectedNotification;
        private (string Title, string Content, int Event, int Audience) _loadedFields;

        private (string Title, string Content, int Event, int Audience) EditorFields =>
            (txtTitle.Text, txtContent.Text, cboRelatedEvent.SelectedIndex, cboTargetAudience.SelectedIndex);
        private FilterTab _activeTab = FilterTab.Mine;
        private int _hoverRowIndex = -1;
        private int _hoverActionIndex = -1; // 0 = Edit/View, 1 = Delete
        private bool _isLoading;
        private readonly System.Windows.Forms.Timer _refreshTimer = new() { Interval = 15_000 };
        private bool _isSaving;
        private bool _isReadOnlyMode;

        public ucManageNotifications()
        {
            InitializeComponent();
            _refreshTimer.Tick += async (_, _) =>
            {
                if (Visible && !IsDisposed && !_isSaving) await ReloadNotificationsAsync(silent: true);
            };
            VisibleChanged += (_, _) => _refreshTimer.Enabled = Visible && !IsDisposed;
            Disposed += (_, _) => _refreshTimer.Dispose();
            _refreshTimer.Enabled = Visible;
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

            EnableDoubleBuffering(dgvNotifications);
            dgvNotifications.AutoGenerateColumns = false;

            SetupVisualStyling();
            WireEvents();
            InitializeEventComboFallback();
            ResetForm();
        }

        private void SetupVisualStyling()
        {
            // Rounded KPI cards with soft border + crisp vector icon
            AttachKpiCardPainter(pnlKpiTotal, Color.FromArgb(239, 246, 255), Color.FromArgb(37, 99, 235), KpiIconKind.Bell);
            AttachKpiCardPainter(pnlKpiPublished, Color.FromArgb(236, 253, 245), Color.FromArgb(22, 163, 74), KpiIconKind.Send);
            AttachKpiCardPainter(pnlKpiPending, Color.FromArgb(254, 249, 195), Color.FromArgb(217, 119, 6), KpiIconKind.Clock);
            AttachKpiCardPainter(pnlKpiDraft, Color.FromArgb(241, 245, 249), Color.FromArgb(100, 116, 139), KpiIconKind.Edit);

            // Outer white rounded cards
            AttachRoundedCard(pnlListCard, 10, Color.White, Color.FromArgb(226, 232, 240));
            AttachRoundedCard(pnlDetailCard, 10, Color.White, Color.FromArgb(226, 232, 240));

            // Detail header bottom divider
            pnlDetailHeader.Paint += (s, e) =>
            {
                using var pen = new Pen(Color.FromArgb(241, 245, 249), 1);
                e.Graphics.DrawLine(pen, 0, pnlDetailHeader.Height - 1, pnlDetailHeader.Width, pnlDetailHeader.Height - 1);
            };

            // Status pill badge in right card header
            lblFormBadge.Paint += LblFormBadge_Paint;

            // Review note banner rounded outline
            AttachRoundedCard(pnlReviewNote, 6, Color.FromArgb(254, 242, 242), Color.FromArgb(254, 202, 202));

            // Tabs bottom border line
            pnlTabs.Paint += (s, e) =>
            {
                using var pen = new Pen(Color.FromArgb(226, 232, 240), 1);
                e.Graphics.DrawLine(pen, 0, pnlTabs.Height - 1, pnlTabs.Width, pnlTabs.Height - 1);
            };

            // Search box with left magnifying glass icon
            AttachRoundedCard(pnlSearchBox, 6, Color.FromArgb(248, 250, 252), Color.FromArgb(226, 232, 240));
            pnlSearchBox.Paint += (s, e) => DrawSearchIcon(e.Graphics, 10, (pnlSearchBox.Height - 14) / 2);

            // Refresh icon button
            AttachRoundedCard(btnRefresh, 6, Color.White, Color.FromArgb(226, 232, 240));
            btnRefresh.Paint += (s, e) =>
            {
                DrawRefreshIcon(e.Graphics, (btnRefresh.Width - 16) / 2, (btnRefresh.Height - 16) / 2, btnRefresh.ForeColor);
            };

            // Input wrappers & icons
            AttachRoundedCard(pnlEventCombo, 6, Color.White, Color.FromArgb(203, 213, 225));
            pnlEventCombo.Paint += (s, e) => DrawCalendarIcon(e.Graphics, 9, (pnlEventCombo.Height - 14) / 2);

            AttachRoundedCard(pnlTitleInput, 6, Color.White, Color.FromArgb(203, 213, 225));
            AttachRoundedCard(pnlAudienceCombo, 6, Color.White, Color.FromArgb(203, 213, 225));
            pnlAudienceCombo.Paint += (s, e) => DrawUsersIcon(e.Graphics, 9, (pnlAudienceCombo.Height - 14) / 2);

            AttachRoundedCard(pnlContentInput, 6, Color.White, Color.FromArgb(203, 213, 225));
            AttachRoundedCard(pnlSendDateBox, 6, Color.FromArgb(248, 250, 252), Color.FromArgb(226, 232, 240));
            AttachRoundedCard(pnlStatusBox, 6, Color.FromArgb(248, 250, 252), Color.FromArgb(226, 232, 240));

            // Action buttons custom rounded borders + crisp icons
            StyleActionButton(btnNew, "new", isOutline: true, Color.FromArgb(203, 213, 225));
            StyleActionButton(btnDelete, "delete", isOutline: false, Color.FromArgb(220, 38, 38));
            StyleActionButton(btnUpdate, "update", isOutline: true, Color.FromArgb(203, 213, 225));
            StyleActionButton(btnSend, "send", isOutline: false, Color.FromArgb(37, 99, 235));
        }

        private void WireEvents()
        {
            Load += async (_, _) => await LoadInitialDataAsync();

            // Clicking KPI cards jumps directly to the matching filter tab
            void BindKpiClick(Control container, FilterTab tab)
            {
                container.Click += (_, _) => SwitchTab(tab);
                foreach (Control child in container.Controls)
                    child.Click += (_, _) => SwitchTab(tab);
            }
            BindKpiClick(pnlKpiTotal, FilterTab.Mine);
            BindKpiClick(pnlKpiPublished, FilterTab.Published);
            BindKpiClick(pnlKpiPending, FilterTab.Pending);
            BindKpiClick(pnlKpiDraft, FilterTab.DraftOrRejected);

            btnTabMine.Click += (_, _) => SwitchTab(FilterTab.Mine);
            btnTabPublished.Click += (_, _) => SwitchTab(FilterTab.Published);
            btnTabPending.Click += (_, _) => SwitchTab(FilterTab.Pending);
            btnTabDraft.Click += (_, _) => SwitchTab(FilterTab.DraftOrRejected);
            btnTabReceived.Click += (_, _) => SwitchTab(FilterTab.Received);

            pnlTabs.Resize += (_, _) => LayoutTabs();
            pnlFormBody.Resize += (_, _) => AdjustContentHeight();

            txtSearch.TextChanged += (_, _) => ApplyFilterAndBindGrid();
            txtSearch.KeyDown += async (_, e) =>
            {
                if (e.KeyCode != Keys.Enter) return;
                e.SuppressKeyPress = true;
                await ReloadNotificationsAsync();
            };
            btnRefresh.Click += async (_, _) => await ReloadNotificationsAsync();

            dgvNotifications.CellClick += DgvNotifications_CellClick;
            dgvNotifications.CellMouseMove += DgvNotifications_CellMouseMove;
            dgvNotifications.CellMouseLeave += (_, _) =>
            {
                if (_hoverRowIndex >= 0 || _hoverActionIndex >= 0)
                {
                    _hoverRowIndex = -1;
                    _hoverActionIndex = -1;
                    dgvNotifications.Cursor = Cursors.Default;
                    dgvNotifications.InvalidateColumn(colActions.Index);
                }
            };
            dgvNotifications.CellPainting += DgvNotifications_CellPainting;

            btnNew.Click += (_, _) => ResetForm();
            btnDelete.Click += async (_, _) => await DeleteSelectedAsync();
            btnUpdate.Click += async (_, _) => await SaveNotificationAsync(submitMode: "update");
            btnSend.Click += async (_, _) => await SaveNotificationAsync(submitMode: "send");
        }

        private void InitializeEventComboFallback()
        {
            cboRelatedEvent.Items.Clear();
            cboRelatedEvent.Items.Add(new EventChoice { Id = 0, DisplayText = "-- Không liên kết sự kiện --", Title = string.Empty });
            cboRelatedEvent.SelectedIndex = 0;
        }

        private async Task LoadInitialDataAsync()
        {
            await Task.WhenAll(LoadEventsComboAsync(), ReloadNotificationsAsync());
            LayoutTabs();
            AdjustContentHeight();
        }

        private async Task LoadEventsComboAsync()
        {
            try
            {
                var events = await _apiService.GetCanBoAllEventsAsync();
                if (IsDisposed || Disposing) return;

                int? previousSelectedId = (cboRelatedEvent.SelectedItem as EventChoice)?.Id;
                cboRelatedEvent.BeginUpdate();
                cboRelatedEvent.Items.Clear();
                cboRelatedEvent.Items.Add(new EventChoice
                {
                    Id = 0,
                    DisplayText = "-- Không liên kết sự kiện --",
                    Title = string.Empty
                });

                foreach (var ev in events.OrderByDescending(e => e.StartDate))
                {
                    cboRelatedEvent.Items.Add(new EventChoice
                    {
                        Id = ev.Id,
                        Title = ev.Title,
                        DisplayText = $"{ev.Title} ({ev.StartDate:dd/MM/yyyy})"
                    });
                }

                SelectEventInCombo(previousSelectedId, null);
                cboRelatedEvent.EndUpdate();
            }
            catch
            {
                // Keep default option if event list temporarily fails
            }
        }

        private async Task ReloadNotificationsAsync(bool silent = false)
        {
            if (_isLoading) return;
            _isLoading = true;
            btnRefresh.Enabled = false;
            try
            {
                var list = await _apiService.GetNotificationsAsync();
                if (IsDisposed || Disposing) return;

                bool listChanged = !silent || System.Text.Json.JsonSerializer.Serialize(_allNotifications)
                    != System.Text.Json.JsonSerializer.Serialize(list);
                if (listChanged)
                {
                    _allNotifications = list ?? new List<NotificationDto>();
                    RefreshSummaryAndTabs();
                    ApplyFilterAndBindGrid();
                }
                if (silent && _selectedNotification != null && EditorFields == _loadedFields)
                {
                    var updated = _allNotifications.FirstOrDefault(n => n.Id == _selectedNotification.Id);
                    if (updated == null) ResetForm();
                    else if (updated.Status != _selectedNotification.Status
                        || (listChanged && _isReadOnlyMode))
                        LoadNotificationIntoForm(updated, focusTitle: false);
                }
            }
            catch (Exception ex)
            {
                if (!silent && !IsDisposed && !Disposing)
                    MessageBox.Show("Không thể tải danh sách thông báo: " + ex.Message, "Lỗi kết nối",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isLoading = false;
                if (!IsDisposed && !Disposing)
                    btnRefresh.Enabled = true;
            }
        }

        private static string NormalizeStatus(string? rawStatus)
        {
            string s = (rawStatus ?? string.Empty).Trim();
            return s switch
            {
                "" or "Đã gửi" or "Chờ duyệt" => "Chờ duyệt",
                "Nháp" or "Nhap" => "Nháp",
                "Đã đăng" => "Đã đăng",
                "Đã duyệt" => "Đã duyệt",
                "Từ chối" => "Từ chối",
                "Đã hủy" => "Đã hủy",
                "Đã gỡ" => "Đã gỡ",
                _ => s
            };
        }

        private static bool IsLockedStatus(string? rawStatus)
        {
            string norm = NormalizeStatus(rawStatus);
            return norm is "Đã đăng" or "Đã gỡ";
        }

        private static bool IsReceivedAudience(string? targetAudience)
        {
            string s = (targetAudience ?? string.Empty).Trim().ToLowerInvariant();
            return string.IsNullOrEmpty(s)
                || s is "tất cả" or "cán bộ";
        }

        private List<NotificationDto> GetMineList() => _allNotifications.Where(n => n.IsMine).ToList();

        private void RefreshSummaryAndTabs()
        {
            var mine = GetMineList();
            int total = mine.Count;
            int published = mine.Count(n => NormalizeStatus(n.Status) is "Đã đăng");
            int pending = mine.Count(n => NormalizeStatus(n.Status) == "Chờ duyệt");
            int draftOrRejected = mine.Count(n => NormalizeStatus(n.Status) is "Từ chối" or "Đã gỡ");
            int received = _allNotifications.Count(n => NormalizeStatus(n.Status) == "Đã đăng" && IsReceivedAudience(n.TargetAudience));

            lblKpiTotalValue.Text = total.ToString();
            lblKpiPublishedValue.Text = published.ToString();
            lblKpiPendingValue.Text = pending.ToString();
            lblKpiDraftValue.Text = draftOrRejected.ToString();

            btnTabMine.Text = $"Của tôi ({total})";
            btnTabPublished.Text = $"Đã đăng ({published})";
            btnTabPending.Text = $"Chờ duyệt ({pending})";
            btnTabDraft.Text = $"Từ chối / Đã gỡ ({draftOrRejected})";
            btnTabReceived.Text = $"Nhận được ({received})";

            LayoutTabs();
        }

        private void SwitchTab(FilterTab tab)
        {
            _activeTab = tab;
            LayoutTabs();
            ApplyFilterAndBindGrid();
        }

        private void LayoutTabs()
        {
            if (pnlTabs.Width <= 0) return;

            var tabPairs = new (Button Btn, FilterTab Tab)[]
            {
                (btnTabMine, FilterTab.Mine),
                (btnTabPublished, FilterTab.Published),
                (btnTabPending, FilterTab.Pending),
                (btnTabDraft, FilterTab.DraftOrRejected),
                (btnTabReceived, FilterTab.Received)
            };

            pnlTabs.SuspendLayout();
            int x = 0;
            int tabTop = 4;
            int tabHeight = 36;
            using var g = pnlTabs.CreateGraphics();

            Button activeBtn = btnTabMine;
            foreach (var (btn, tab) in tabPairs)
            {
                bool isActive = tab == _activeTab;
                btn.Font = new Font("Segoe UI", 8.8F, isActive ? FontStyle.Bold : FontStyle.Regular);
                btn.ForeColor = isActive ? Color.FromArgb(37, 99, 235) : Color.FromArgb(100, 116, 139);

                var measured = TextRenderer.MeasureText(g, btn.Text, btn.Font, new Size(int.MaxValue, tabHeight), TextFormatFlags.SingleLine);
                btn.Location = new Point(x, tabTop);
                btn.Size = new Size(measured.Width + 12, tabHeight);
                x += btn.Width + 4;

                if (isActive) activeBtn = btn;
            }

            pnlTabIndicator.Location = new Point(activeBtn.Left, pnlTabs.Height - pnlTabIndicator.Height);
            pnlTabIndicator.Width = activeBtn.Width;
            pnlTabIndicator.BringToFront();
            pnlTabs.ResumeLayout();
        }

        private void ApplyFilterAndBindGrid()
        {
            IEnumerable<NotificationDto> source = _activeTab switch
            {
                FilterTab.Mine => GetMineList(),
                FilterTab.Published => GetMineList().Where(n => NormalizeStatus(n.Status) is "Đã đăng"),
                FilterTab.Pending => GetMineList().Where(n => NormalizeStatus(n.Status) == "Chờ duyệt"),
                FilterTab.DraftOrRejected => GetMineList().Where(n => NormalizeStatus(n.Status) is "Từ chối" or "Đã gỡ"),
                FilterTab.Received => _allNotifications.Where(n => NormalizeStatus(n.Status) == "Đã đăng" && IsReceivedAudience(n.TargetAudience)),
                _ => GetMineList()
            };

            string keyword = txtSearch.Text.Trim();
            if (!string.IsNullOrEmpty(keyword))
            {
                source = source.Where(n =>
                    (!string.IsNullOrEmpty(n.NotificationCode) && n.NotificationCode.Contains(keyword, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrEmpty(n.Title) && n.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrEmpty(n.TargetAudience) && n.TargetAudience.Contains(keyword, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrEmpty(n.Content) && n.Content.Contains(keyword, StringComparison.OrdinalIgnoreCase)));
            }

            var rows = source.Select(n => new NotificationRowVm
            {
                Dto = n,
                DisplayStatus = NormalizeStatus(n.Status),
                IsEditable = n.IsMine && !IsLockedStatus(n.Status)
            }).ToList();

            dgvNotifications.DataSource = rows;
            lblEmptyGrid.Text = _activeTab == FilterTab.Received
                ? "Chưa có thông báo nào được gửi tới bạn."
                : "Chưa có thông báo nào trong mục này.";
            lblEmptyGrid.Visible = rows.Count == 0;
            dgvNotifications.Visible = rows.Count > 0;

            if (rows.Count > 0 && _selectedNotification != null)
            {
                int matchIdx = rows.FindIndex(r => r.NotificationCode == _selectedNotification.NotificationCode);
                if (matchIdx >= 0)
                    dgvNotifications.Rows[matchIdx].Selected = true;
                else
                    dgvNotifications.ClearSelection();
            }
            else
            {
                dgvNotifications.ClearSelection();
            }
        }

        private async void DgvNotifications_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvNotifications.Rows.Count) return;
            if (dgvNotifications.Rows[e.RowIndex].DataBoundItem is not NotificationRowVm vm) return;

            if (e.ColumnIndex == colActions.Index)
            {
                var cellRect = dgvNotifications.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, false);
                var cursorPos = dgvNotifications.PointToClient(Cursor.Position);
                int relX = cursorPos.X - cellRect.Left;

                if (vm.IsEditable)
                {
                    var (editRect, deleteRect) = GetActionButtonRects(cellRect);
                    if (editRect.Contains(cellRect.Left + relX, cellRect.Top + cellRect.Height / 2))
                    {
                        LoadNotificationIntoForm(vm.Dto, focusTitle: true);
                        return;
                    }
                    if (deleteRect.Contains(cellRect.Left + relX, cellRect.Top + cellRect.Height / 2))
                    {
                        LoadNotificationIntoForm(vm.Dto, focusTitle: false);
                        await DeleteSelectedAsync();
                        return;
                    }
                }
            }

            LoadNotificationIntoForm(vm.Dto, focusTitle: false);
        }

        private void DgvNotifications_CellMouseMove(object? sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colActions.Index || e.RowIndex >= dgvNotifications.Rows.Count)
            {
                if (_hoverRowIndex >= 0 || _hoverActionIndex >= 0)
                {
                    _hoverRowIndex = -1;
                    _hoverActionIndex = -1;
                    dgvNotifications.Cursor = Cursors.Default;
                    dgvNotifications.InvalidateColumn(colActions.Index);
                }
                return;
            }

            if (dgvNotifications.Rows[e.RowIndex].DataBoundItem is not NotificationRowVm vm) return;
            var cellRect = dgvNotifications.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, false);
            var pt = new Point(cellRect.Left + e.X, cellRect.Top + e.Y);
            int hit = -1;

            if (vm.IsEditable)
            {
                var (editRect, deleteRect) = GetActionButtonRects(cellRect);
                if (editRect.Contains(pt)) hit = 0;
                else if (deleteRect.Contains(pt)) hit = 1;
            }
            else
            {
                var viewRect = GetSingleViewButtonRect(cellRect);
                if (viewRect.Contains(pt)) hit = 0;
            }

            if (hit != _hoverActionIndex || e.RowIndex != _hoverRowIndex)
            {
                _hoverRowIndex = e.RowIndex;
                _hoverActionIndex = hit;
                dgvNotifications.Cursor = hit >= 0 ? Cursors.Hand : Cursors.Default;
                dgvNotifications.InvalidateRow(e.RowIndex);
            }
        }

        private void DgvNotifications_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.RowIndex >= dgvNotifications.Rows.Count) return;
            if (dgvNotifications.Rows[e.RowIndex].DataBoundItem is not NotificationRowVm vm) return;

            if (e.ColumnIndex == colStatus.Index)
            {
                e.PaintBackground(e.CellBounds, true);
                DrawStatusPillInCell(e.Graphics!, e.CellBounds, vm.DisplayStatus);
                e.Handled = true;
            }
            else if (e.ColumnIndex == colActions.Index)
            {
                e.PaintBackground(e.CellBounds, true);
                bool hoverEdit = _hoverRowIndex == e.RowIndex && _hoverActionIndex == 0;
                bool hoverDelete = _hoverRowIndex == e.RowIndex && _hoverActionIndex == 1;

                if (vm.IsEditable)
                {
                    var (editRect, deleteRect) = GetActionButtonRects(e.CellBounds);
                    DrawCellIconButton(e.Graphics!, editRect, hoverEdit, Color.FromArgb(239, 246, 255), Color.FromArgb(37, 99, 235), drawEdit: true);
                    DrawCellIconButton(e.Graphics!, deleteRect, hoverDelete, Color.FromArgb(254, 242, 242), Color.FromArgb(220, 38, 38), drawEdit: false);
                }
                else
                {
                    var viewRect = GetSingleViewButtonRect(e.CellBounds);
                    DrawViewEyeButton(e.Graphics!, viewRect, hoverEdit);
                }
                e.Handled = true;
            }
        }

        private static (Rectangle EditRect, Rectangle DeleteRect) GetActionButtonRects(Rectangle cellBounds)
        {
            int btnSize = 22;
            int gap = 6;
            int totalW = btnSize * 2 + gap;
            int startX = cellBounds.Left + (cellBounds.Width - totalW) / 2;
            int y = cellBounds.Top + (cellBounds.Height - btnSize) / 2;
            return (new Rectangle(startX, y, btnSize, btnSize), new Rectangle(startX + btnSize + gap, y, btnSize, btnSize));
        }

        private static Rectangle GetSingleViewButtonRect(Rectangle cellBounds)
        {
            int btnSize = 22;
            int x = cellBounds.Left + (cellBounds.Width - btnSize) / 2;
            int y = cellBounds.Top + (cellBounds.Height - btnSize) / 2;
            return new Rectangle(x, y, btnSize, btnSize);
        }

        private void LoadNotificationIntoForm(NotificationDto dto, bool focusTitle)
        {
            _selectedNotification = dto;
            string displayStatus = NormalizeStatus(dto.Status);
            bool editable = dto.IsMine && !IsLockedStatus(dto.Status);
            _isReadOnlyMode = !editable;

            var (cleanContent, eventId, eventTitle) = ExtractEventFromContent(dto.Content);
            SelectEventInCombo(eventId, eventTitle);

            txtTitle.Text = dto.Title ?? string.Empty;
            SetTargetAudienceCombo(dto.TargetAudience);
            txtContent.Text = cleanContent;
            lblSendDateValue.Text = dto.SendDate != default ? dto.SendDate.ToString("dd/MM/yyyy") : DateTime.Today.ToString("dd/MM/yyyy");
            lblStatusValue.Text = displayStatus;

            lblFormTitle.Text = editable ? $"Chỉnh sửa thông báo {dto.NotificationCode}" : $"Chi tiết thông báo {dto.NotificationCode}";
            lblFormBadge.Text = displayStatus;
            lblFormBadge.Tag = displayStatus;
            lblFormBadge.Invalidate();

            if (!string.IsNullOrWhiteSpace(dto.ReviewNote) && displayStatus == "Từ chối")
            {
                lblReviewNote.Text = "Lý do từ chối: " + dto.ReviewNote;
                pnlReviewNote.Visible = true;
            }
            else
            {
                pnlReviewNote.Visible = false;
            }

            ApplyEditableState(editable);
            _loadedFields = EditorFields;
            if (focusTitle && editable) txtTitle.Focus();
        }

        private void ResetForm()
        {
            _selectedNotification = null;
            _isReadOnlyMode = false;

            if (cboRelatedEvent.Items.Count > 0) cboRelatedEvent.SelectedIndex = 0;
            txtTitle.Clear();
            if (cboTargetAudience.Items.Count > 0) cboTargetAudience.SelectedIndex = 0;
            txtContent.Clear();
            lblSendDateValue.Text = DateTime.Today.ToString("dd/MM/yyyy");
            lblStatusValue.Text = "Soạn mới";
            pnlReviewNote.Visible = false;

            lblFormTitle.Text = "Soạn thông báo mới";
            lblFormBadge.Text = "Mới";
            lblFormBadge.Tag = "Mới";
            lblFormBadge.Invalidate();

            ApplyEditableState(editable: true);
            dgvNotifications.ClearSelection();
        }

        private void ApplyEditableState(bool editable)
        {
            cboRelatedEvent.Enabled = editable;
            cboTargetAudience.Enabled = editable;
            txtTitle.ReadOnly = !editable;
            txtContent.ReadOnly = !editable;

            Color boxBack = editable ? Color.White : Color.FromArgb(248, 250, 252);
            pnlEventCombo.BackColor = boxBack;
            cboRelatedEvent.BackColor = boxBack;
            pnlTitleInput.BackColor = boxBack;
            txtTitle.BackColor = boxBack;
            pnlAudienceCombo.BackColor = boxBack;
            cboTargetAudience.BackColor = boxBack;
            pnlContentInput.BackColor = boxBack;
            txtContent.BackColor = boxBack;

            btnDelete.Invalidate();
            btnUpdate.Invalidate();
            btnSend.Invalidate();
        }

        private void SelectEventInCombo(int? eventId, string? eventTitle)
        {
            if (cboRelatedEvent.Items.Count == 0) return;
            for (int i = 0; i < cboRelatedEvent.Items.Count; i++)
            {
                if (cboRelatedEvent.Items[i] is EventChoice choice)
                {
                    if (eventId.HasValue && eventId.Value > 0 && choice.Id == eventId.Value)
                    {
                        cboRelatedEvent.SelectedIndex = i;
                        return;
                    }
                    if (!string.IsNullOrWhiteSpace(eventTitle) &&
                        string.Equals(choice.Title, eventTitle, StringComparison.OrdinalIgnoreCase))
                    {
                        cboRelatedEvent.SelectedIndex = i;
                        return;
                    }
                }
            }
            cboRelatedEvent.SelectedIndex = 0;
        }

        private void SetTargetAudienceCombo(string? audience)
        {
            string val = string.IsNullOrWhiteSpace(audience) ? "Tất cả" : audience.Trim();
            int idx = cboTargetAudience.Items.IndexOf(val);
            if (idx < 0)
            {
                cboTargetAudience.Items.Add(val);
                idx = cboTargetAudience.Items.Count - 1;
            }
            cboTargetAudience.SelectedIndex = idx;
        }

        private static (string CleanContent, int? EventId, string? EventTitle) ExtractEventFromContent(string? fullContent)
        {
            string content = fullContent ?? string.Empty;
            var match = EventTagRegex.Match(content);
            if (!match.Success) return (content, null, null);

            string clean = content[..match.Index].TrimEnd();
            int? evId = int.TryParse(match.Groups["id"].Value, out int parsed) ? parsed : null;
            string evTitle = match.Groups["title"].Value.Trim();
            return (clean, evId, evTitle);
        }

        private string ComposeContentWithSelectedEvent(string cleanContent)
        {
            var stripped = EventTagRegex.Replace(cleanContent, string.Empty).TrimEnd();
            if (cboRelatedEvent.SelectedItem is EventChoice choice && choice.Id > 0)
                return $"{stripped}\r\n\r\n[Sự kiện liên quan: {choice.Title} (#{choice.Id})]";
            return stripped;
        }

        private async Task SaveNotificationAsync(string submitMode)
        {
            if (_isSaving) return;

            if (_isReadOnlyMode && _selectedNotification != null)
            {
                MessageBox.Show(
                    "Thông báo này đã được Admin duyệt/đăng hoặc không thuộc quyền chỉnh sửa của bạn.\nVui lòng bấm \"Soạn mới\" để tạo thông báo mới.",
                    "Không thể chỉnh sửa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (submitMode == "update" && _selectedNotification == null)
            {
                MessageBox.Show(
                    "Vui lòng chọn một thông báo trong bảng bên trái để cập nhật, hoặc bấm \"Gửi thông báo\" để tạo mới.",
                    "Chưa chọn thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string title = txtTitle.Text.Trim();
            string cleanContent = txtContent.Text.Trim();
            if (string.IsNullOrEmpty(title))
            {
                MessageBox.Show("Vui lòng nhập tiêu đề thông báo!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTitle.Focus();
                return;
            }
            if (string.IsNullOrEmpty(cleanContent))
            {
                MessageBox.Show("Vui lòng nhập nội dung thông báo!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtContent.Focus();
                return;
            }

            var dto = new NotificationDto
            {
                NotificationCode = _selectedNotification?.NotificationCode ?? string.Empty,
                Title = title,
                Content = ComposeContentWithSelectedEvent(cleanContent),
                TargetAudience = cboTargetAudience.SelectedItem?.ToString() ?? "Tất cả",
                SendDate = DateTime.Now,
                Status = "Chờ duyệt"
            };

            _isSaving = true;
            SetActionButtonsEnabled(false);
            try
            {
                bool isCreating = _selectedNotification == null;
                var (success, message) = isCreating
                    ? await _apiService.CreateNotificationAsync(dto)
                    : await _apiService.UpdateNotificationAsync(dto);

                if (IsDisposed || Disposing) return;

                if (!success)
                {
                    MessageBox.Show(message, "Không thể lưu thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show(message, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _activeTab = FilterTab.Pending;
                await ReloadNotificationsAsync();
                ResetForm();
            }
            catch (Exception ex)
            {
                if (!IsDisposed && !Disposing)
                    MessageBox.Show("Lỗi xử lý thông báo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isSaving = false;
                if (!IsDisposed && !Disposing)
                    SetActionButtonsEnabled(true);
            }
        }

        private async Task DeleteSelectedAsync()
        {
            if (_isSaving) return;

            if (_selectedNotification == null)
            {
                MessageBox.Show("Vui lòng chọn thông báo cần rút ở bảng bên trái!", "Chưa chọn thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!_selectedNotification.IsMine || IsLockedStatus(_selectedNotification.Status))
            {
                MessageBox.Show("Không thể xóa thông báo đã được Admin duyệt/đăng hoặc của người khác!",
                    "Không có quyền xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                $"Bạn có chắc chắn muốn rút thông báo \"{_selectedNotification.Title}\" ({_selectedNotification.NotificationCode})?",
                "Xác nhận rút", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes) return;

            _isSaving = true;
            SetActionButtonsEnabled(false);
            try
            {
                var (success, message) = await _apiService.DeleteNotificationAsync(_selectedNotification.NotificationCode!);
                if (IsDisposed || Disposing) return;

                if (!success)
                {
                    MessageBox.Show(message, "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show(message, "Đã rút", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await ReloadNotificationsAsync();
                ResetForm();
            }
            catch (Exception ex)
            {
                if (!IsDisposed && !Disposing)
                    MessageBox.Show("Lỗi khi xóa thông báo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isSaving = false;
                if (!IsDisposed && !Disposing)
                    SetActionButtonsEnabled(true);
            }
        }

        private void SetActionButtonsEnabled(bool enabled)
        {
            btnNew.Enabled = enabled;
            btnDelete.Enabled = enabled;
            btnUpdate.Enabled = enabled;
            btnSend.Enabled = enabled;
        }

        private void AdjustContentHeight()
        {
            if (pnlFormBody.ClientSize.Height <= 0) return;
            int nonContent = (pnlReviewNote.Visible ? pnlReviewNote.Height : 0)
                + lblEventLabel.Height + pnlEventCombo.Height
                + lblTitleLabel.Height + pnlTitleInput.Height
                + lblAudienceLabel.Height + pnlAudienceCombo.Height
                + lblContentLabel.Height
                + tlpMetaRow.Height + 18;
            int target = pnlFormBody.ClientSize.Height - nonContent;
            pnlContentInput.Height = Math.Max(96, Math.Min(target, 280));
        }

        // ─────────────────────────────────────────────
        // Custom Vector Drawing Helpers (Razor-sharp at 100%+)
        // ─────────────────────────────────────────────

        private static void EnableDoubleBuffering(Control control)
        {
            typeof(Control)
                .GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)
                ?.SetValue(control, true);
        }

        private static GraphicsPath CreateRoundedPath(Rectangle rect, int radius)
        {
            var path = new GraphicsPath();
            int d = Math.Max(1, radius * 2);
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private static void AttachRoundedCard(Control ctrl, int radius, Color fillColor, Color borderColor)
        {
            ctrl.Paint += (_, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                var rect = new Rectangle(0, 0, ctrl.Width - 1, ctrl.Height - 1);
                if (rect.Width <= 2 || rect.Height <= 2) return;
                using var path = CreateRoundedPath(rect, radius);
                using var pen = new Pen(borderColor, 1F);
                e.Graphics.DrawPath(pen, path);
            };
        }

        private static void AttachKpiCardPainter(Panel card, Color circleBg, Color iconColor, KpiIconKind iconKind)
        {
            card.Paint += (_, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                var rect = new Rectangle(0, 0, card.Width - 1, card.Height - 1);
                if (rect.Width <= 4 || rect.Height <= 4) return;

                using var path = CreateRoundedPath(rect, 10);
                using var fill = new SolidBrush(Color.White);
                using var border = new Pen(Color.FromArgb(226, 232, 240), 1F);
                e.Graphics.FillPath(fill, path);
                e.Graphics.DrawPath(border, path);

                int circleSize = 38;
                int circleX = 14;
                int circleY = (card.Height - circleSize) / 2;
                using var circleBrush = new SolidBrush(circleBg);
                e.Graphics.FillEllipse(circleBrush, circleX, circleY, circleSize, circleSize);

                int cx = circleX + circleSize / 2;
                int cy = circleY + circleSize / 2;
                DrawKpiVectorIcon(e.Graphics, cx, cy, iconColor, iconKind);
            };
        }

        private static void DrawKpiVectorIcon(Graphics g, int cx, int cy, Color color, KpiIconKind kind)
        {
            using var pen = new Pen(color, 1.6F) { LineJoin = LineJoin.Round, StartCap = LineCap.Round, EndCap = LineCap.Round };
            switch (kind)
            {
                case KpiIconKind.Bell:
                    g.DrawArc(pen, cx - 5, cy - 6, 10, 10, 180, 180);
                    g.DrawLine(pen, cx - 5, cy - 1, cx - 7, cy + 4);
                    g.DrawLine(pen, cx + 5, cy - 1, cx + 7, cy + 4);
                    g.DrawLine(pen, cx - 7, cy + 4, cx + 7, cy + 4);
                    g.DrawArc(pen, cx - 2, cy + 4, 4, 3, 0, 180);
                    break;

                case KpiIconKind.Send:
                    var pts = new[]
                    {
                        new PointF(cx - 7, cy - 1),
                        new PointF(cx + 7, cy - 6),
                        new PointF(cx + 2, cy + 7),
                        new PointF(cx - 1, cy + 1)
                    };
                    g.DrawPolygon(pen, pts);
                    g.DrawLine(pen, cx - 1, cy + 1, cx + 7, cy - 6);
                    break;

                case KpiIconKind.Clock:
                    g.DrawEllipse(pen, cx - 7, cy - 7, 14, 14);
                    g.DrawLine(pen, cx, cy - 4, cx, cy);
                    g.DrawLine(pen, cx, cy, cx + 3.5F, cy + 2);
                    break;

                case KpiIconKind.Edit:
                    g.DrawRectangle(pen, cx - 6, cy - 6, 12, 12);
                    g.DrawLine(pen, cx - 1, cy + 1, cx + 5, cy - 5);
                    break;
            }
        }

        private void StyleActionButton(Button btn, string iconKind, bool isOutline, Color accentOrBorder)
        {
            btn.Paint += (_, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                var rect = new Rectangle(0, 0, btn.Width - 1, btn.Height - 1);
                if (rect.Width <= 4 || rect.Height <= 4) return;

                bool muted = _isReadOnlyMode && iconKind != "new";
                Color backColor = isOutline
                    ? Color.White
                    : (muted ? Color.FromArgb(203, 213, 225) : accentOrBorder);
                Color borderColor = isOutline
                    ? Color.FromArgb(203, 213, 225)
                    : backColor;
                Color foreColor = isOutline
                    ? (muted ? Color.FromArgb(148, 163, 184) : Color.FromArgb(51, 65, 85))
                    : Color.White;

                using var path = CreateRoundedPath(rect, 6);
                using var fill = new SolidBrush(backColor);
                using var border = new Pen(borderColor, 1F);
                g.FillPath(fill, path);
                g.DrawPath(border, path);

                int iconX = 10;
                int iconY = btn.Height / 2;
                DrawButtonIcon(g, iconX, iconY, foreColor, iconKind);

                var textRect = new Rectangle(18, 0, btn.Width - 20, btn.Height);
                TextRenderer.DrawText(g, btn.Text, btn.Font, textRect, foreColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
            };
        }

        private static void DrawButtonIcon(Graphics g, int cx, int cy, Color color, string kind)
        {
            using var pen = new Pen(color, 1.4F) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
            switch (kind)
            {
                case "new":
                    g.DrawArc(pen, cx - 5, cy - 5, 10, 10, 35, 290);
                    g.DrawLine(pen, cx + 2, cy - 5, cx + 5, cy - 5);
                    g.DrawLine(pen, cx + 5, cy - 5, cx + 5, cy - 2);
                    break;
                case "delete":
                    g.DrawLine(pen, cx - 4, cy - 3, cx + 4, cy - 3);
                    g.DrawLine(pen, cx - 2, cy - 5, cx + 2, cy - 5);
                    g.DrawRectangle(pen, cx - 3, cy - 3, 6, 8);
                    break;
                case "update":
                    g.DrawLines(pen, new[] { new Point(cx - 5, cy), new Point(cx - 1, cy + 4), new Point(cx + 5, cy - 3) });
                    break;
                case "draft":
                    DrawPencilGlyph(g, cx, cy, pen);
                    break;
                case "send":
                    var pts = new[] { new PointF(cx - 5, cy - 1), new PointF(cx + 5, cy - 4), new PointF(cx + 1, cy + 5) };
                    g.DrawPolygon(pen, pts);
                    break;
            }
        }

        private void LblFormBadge_Paint(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(pnlDetailCard.BackColor);

            string status = lblFormBadge.Tag as string ?? lblFormBadge.Text;
            var (bg, fg) = GetStatusPalette(status);

            var rect = new Rectangle(1, 3, lblFormBadge.Width - 2, lblFormBadge.Height - 6);
            using var path = CreateRoundedPath(rect, rect.Height / 2);
            using var brush = new SolidBrush(bg);
            g.FillPath(brush, path);

            TextRenderer.DrawText(g, lblFormBadge.Text, lblFormBadge.Font, rect, fg,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
        }

        private static (Color Back, Color Fore) GetStatusPalette(string status) => status switch
        {
            "Đã đăng" => (Color.FromArgb(220, 252, 231), Color.FromArgb(21, 128, 61)),
            "Chờ duyệt" or "Đã gửi" => (Color.FromArgb(254, 243, 199), Color.FromArgb(180, 83, 9)),
            "Từ chối" or "Đã hủy" or "Đã gỡ" => (Color.FromArgb(254, 226, 226), Color.FromArgb(220, 38, 38)),
            _ => (Color.FromArgb(241, 245, 249), Color.FromArgb(71, 85, 105))
        };

        private static void DrawStatusPillInCell(Graphics g, Rectangle cellBounds, string status)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var (bg, fg) = GetStatusPalette(status);
            var pillFont = new Font("Segoe UI", 8.2F, FontStyle.Bold);
            try
            {
                var measured = TextRenderer.MeasureText(g, status, pillFont, new Size(int.MaxValue, 22), TextFormatFlags.SingleLine);
                int pillW = Math.Min(cellBounds.Width - 8, measured.Width + 20);
                int pillH = 22;
                var pillRect = new Rectangle(
                    cellBounds.Left + 4,
                    cellBounds.Top + (cellBounds.Height - pillH) / 2,
                    pillW,
                    pillH);

                using var path = CreateRoundedPath(pillRect, pillH / 2);
                using var bgBrush = new SolidBrush(bg);
                g.FillPath(bgBrush, path);

                using var dotBrush = new SolidBrush(fg);
                g.FillEllipse(dotBrush, pillRect.Left + 8, pillRect.Top + (pillH - 5) / 2, 5, 5);

                var textRect = new Rectangle(pillRect.Left + 15, pillRect.Top, pillW - 18, pillH);
                TextRenderer.DrawText(g, status, pillFont, textRect, fg,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            }
            finally
            {
                pillFont.Dispose();
            }
        }

        private static void DrawCellIconButton(Graphics g, Rectangle rect, bool hover, Color hoverBg, Color fg, bool drawEdit)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            if (hover)
            {
                using var path = CreateRoundedPath(rect, 5);
                using var bg = new SolidBrush(hoverBg);
                g.FillPath(bg, path);
            }

            using var pen = new Pen(fg, 1.35F) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
            int cx = rect.Left + rect.Width / 2;
            int cy = rect.Top + rect.Height / 2;
            if (drawEdit)
            {
                DrawPencilGlyph(g, cx, cy, pen);
            }
            else
            {
                g.DrawLine(pen, cx - 4, cy - 3, cx + 4, cy - 3);
                g.DrawLine(pen, cx - 2, cy - 5, cx + 2, cy - 5);
                g.DrawRectangle(pen, cx - 3, cy - 3, 6, 8);
            }
        }

        private static void DrawPencilGlyph(Graphics g, int cx, int cy, Pen pen)
        {
            var body = new[]
            {
                new PointF(cx - 5, cy + 5),
                new PointF(cx - 4, cy + 1),
                new PointF(cx + 2.5F, cy - 5.5F),
                new PointF(cx + 5.5F, cy - 2.5F),
                new PointF(cx - 1, cy + 4)
            };
            g.DrawPolygon(pen, body);
        }

        private static void DrawViewEyeButton(Graphics g, Rectangle rect, bool hover)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            if (hover)
            {
                using var path = CreateRoundedPath(rect, 5);
                using var bg = new SolidBrush(Color.FromArgb(241, 245, 249));
                g.FillPath(bg, path);
            }
            using var pen = new Pen(Color.FromArgb(148, 163, 184), 1.3F);
            int cx = rect.Left + rect.Width / 2;
            int cy = rect.Top + rect.Height / 2;
            g.DrawArc(pen, cx - 6, cy - 4, 12, 8, 190, 160);
            g.DrawArc(pen, cx - 6, cy - 4, 12, 8, 10, 160);
            g.DrawEllipse(pen, cx - 2, cy - 2, 4, 4);
        }

        private static void DrawSearchIcon(Graphics g, int x, int y)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var pen = new Pen(Color.FromArgb(148, 163, 184), 1.5F) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            g.DrawEllipse(pen, x, y, 10, 10);
            g.DrawLine(pen, x + 8.5F, y + 8.5F, x + 13, y + 13);
        }

        private static void DrawRefreshIcon(Graphics g, int x, int y, Color color)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var pen = new Pen(color, 1.5F) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            g.DrawArc(pen, x + 1, y + 1, 13, 13, 40, 285);
            g.DrawLine(pen, x + 11, y + 2, x + 14, y + 4);
            g.DrawLine(pen, x + 14, y + 4, x + 11, y + 6);
        }

        private static void DrawCalendarIcon(Graphics g, int x, int y)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var pen = new Pen(Color.FromArgb(148, 163, 184), 1.3F);
            g.DrawRectangle(pen, x + 1, y + 2, 12, 10);
            g.DrawLine(pen, x + 4, y, x + 4, y + 3);
            g.DrawLine(pen, x + 10, y, x + 10, y + 3);
            g.DrawLine(pen, x + 1, y + 5, x + 13, y + 5);
        }

        private static void DrawUsersIcon(Graphics g, int x, int y)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var pen = new Pen(Color.FromArgb(148, 163, 184), 1.3F);
            g.DrawEllipse(pen, x + 3, y + 1, 5, 5);
            g.DrawArc(pen, x + 1, y + 7, 9, 6, 180, 180);
            g.DrawArc(pen, x + 8, y + 2, 4, 4, 270, 180);
            g.DrawArc(pen, x + 9, y + 8, 5, 5, 200, 120);
        }
    }
}
