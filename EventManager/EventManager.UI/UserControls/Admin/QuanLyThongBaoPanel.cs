using EventManager.UI.Forms.Admin;
using EventManager.UI.Models;
using EventManager.UI.Services;
using System.ComponentModel;

namespace EventManager.UI.UserControls.Admin
{
    /// <summary>
    /// Quản lý thông báo: tạo (đăng ngay), cập nhật, duyệt (= đăng) / từ chối, gỡ, tra cứu.
    /// Mỗi tab lọc theo một trạng thái.
    /// </summary>
    public partial class QuanLyThongBaoPanel : UserControl
    {
        private readonly ApiService _apiService = ApiService.Instance;
        private int _page;
        private bool _isLoading;
        private readonly System.Windows.Forms.Timer _refreshTimer = new() { Interval = 15_000 };
        private DateTime? _fromDate;
        private DateTime? _throughDate;
        private List<AdminNotificationDto> _notifications = new List<AdminNotificationDto>();

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool ShowPendingTab { get; set; }

        public QuanLyThongBaoPanel()
        {
            InitializeComponent();
            _refreshTimer.Tick += async (_, _) =>
            {
                if (Visible && !IsDisposed) await LoadDataAsync(silent: true);
            };
            VisibleChanged += (_, _) => _refreshTimer.Enabled = Visible && !IsDisposed;
            Disposed += (_, _) => _refreshTimer.Dispose();
            _refreshTimer.Enabled = Visible;
            if (AdminHelper.IsDesignMode) return;

            AdminHelper.ArrangeFilterButtons(pnlThaoTac, pnlNutLoc, btnTimKiem, btnXoaLoc, cboDoiTuongLoc,
                oneRowMinWidth: 790, oneRowHeight: 82, twoRowHeight: 132);

            AdminHelper.SetupFilter(this, txtTimKiem, btnTimKiem, btnXoaLoc, "Tìm thông báo theo bộ lọc");

            // Lưới thông báo chỉ có 1 bộ cột nên tạo cột một lần
            AdminGridHelper.Setup(dgvThongBao);
            AdminGridHelper.ShowStatusWhenEmpty(dgvThongBao, lblTrangThai);
            dgvThongBao.Columns.Add(AdminGridHelper.CreateRowNumberColumn(this));
            AdminGridHelper.ShowRowNumbers(dgvThongBao, () => _page);
            AdminGridHelper.AddColumn(dgvThongBao, "NotificationCode", "Mã");
            AdminGridHelper.AddColumn(dgvThongBao, "Title", "Thông báo");
            AdminGridHelper.AddColumn(dgvThongBao, "CreatorName", "Người tạo");
            AdminGridHelper.AddColumn(dgvThongBao, "SendDate", "Ngày gửi", "dd/MM/yyyy HH:mm");
            AdminGridHelper.AddColumn(dgvThongBao, "Status", "Trạng thái");
            AdminGridHelper.AddActionColumns(dgvThongBao, item => GetActions((AdminNotificationDto)item),
                "Chi tiết", "Sửa", "Duyệt", "Từ chối", "Gỡ");
            AdminGridHelper.StyleActionColumns(dgvThongBao, 44);
            AdminGridHelper.UseActionIcons(dgvThongBao);
            dgvThongBao.CellContentClick += dgvThongBao_CellContentClick;

            cboDoiTuongLoc.Items.Add("Mọi đối tượng");
            cboDoiTuongLoc.SelectedIndex = 0;
            AdminHelper.ConfigureOptionalDate(dtpTuNgay);
            AdminHelper.ConfigureOptionalDate(dtpDenNgay);
            btnXoaLoc.Click += (s, e) =>
            {
                txtTimKiem.Clear();
                dtpTuNgay.Checked = false;
                dtpDenNgay.Checked = false;
                _fromDate = null;
                _throughDate = null;
                cboDoiTuongLoc.SelectedIndex = 0;
                cboTrangThaiLoc.SelectedIndex = 0;
                ShowFirstPage();
            };
            btnTimKiem.Click += (s, e) =>
            {
                if (!AdminHelper.ReadDateFilter(dtpTuNgay, dtpDenNgay, lblTrangThai, out var from, out var through)) return;
                _fromDate = from;
                _throughDate = through;
                ShowFirstPage();
            };
            btnLamMoi.Click += async (s, e) => await LoadDataAsync();
            btnTaoThongBao.Click += async (s, e) => await CreateAsync();
            cboTrangThaiLoc.SelectedIndexChanged += (_, _) => ShowFirstPage();

            Load += async (s, e) =>
            {
                if (ShowPendingTab) cboTrangThaiLoc.SelectedItem = AdminHelper.StatusPending;
                await LoadDataAsync();
            };
        }

        /// <summary>Lọc lại và quay về trang 1</summary>
        private void ShowFirstPage()
        {
            _page = 0;
            ApDungBoLoc();
        }

        /// <summary>Các nút được phép theo trạng thái thông báo</summary>
        private static string[] GetActions(AdminNotificationDto n)
        {
            if (AdminHelper.IsPendingNotification(n.Status)) return new[] { "Chi tiết", "Sửa", "Duyệt", "Từ chối" };
            // Luồng: Chờ duyệt → Đã đăng (khi duyệt) / Từ chối; Đã đăng → Đã gỡ
            if (n.Status == "Từ chối") return new[] { "Chi tiết", "Sửa" };
            if (n.Status == "Đã đăng") return new[] { "Chi tiết", "Sửa", "Gỡ" };
            return new[] { "Chi tiết" };
        }

        // 1. Xem danh sách thông báo (tải từ API).
        //    silent = true: tải ngầm 15 giây/lần, không hiện "đang tải", dữ liệu không đổi thì bỏ qua.
        private async Task LoadDataAsync(bool silent = false)
        {
            if (_isLoading || IsDisposed) return;
            _isLoading = true;
            if (!silent) lblTrangThai.Text = "Đang tải dữ liệu…";
            try
            {
                var notifications = await _apiService.GetAdminNotificationsAsync("");
                if (IsDisposed) return;
                if (silent && System.Text.Json.JsonSerializer.Serialize(_notifications)
                    == System.Text.Json.JsonSerializer.Serialize(notifications)) return;
                _notifications = notifications;
                var previousFilter = cboDoiTuongLoc.SelectedItem as string;
                cboDoiTuongLoc.Items.Clear();
                cboDoiTuongLoc.Items.Add("Mọi đối tượng");
                cboDoiTuongLoc.Items.AddRange(_notifications.Select(item => item.TargetAudience)
                    .Where(name => !string.IsNullOrWhiteSpace(name)).Distinct().OrderBy(name => name).Cast<object>().ToArray());
                cboDoiTuongLoc.SelectedIndex = Math.Max(0, cboDoiTuongLoc.Items.IndexOf(previousFilter ?? ""));

                int pending = _notifications.Count(n => AdminHelper.IsPendingNotification(n.Status));
                lblTong.Text = "Tổng\r\n" + _notifications.Count;
                lblChoDuyet.Text = "Chờ duyệt\r\n" + pending;
                lblDaDuyet.Text = "Đã gỡ\r\n" + _notifications.Count(n => n.Status == "Đã gỡ");
                lblDaDang.Text = "Đã đăng\r\n" + _notifications.Count(n => n.Status == "Đã đăng");

                ApDungBoLoc();
            }
            catch (Exception ex)
            {
                if (IsDisposed) return;
                lblTrangThai.Text = "Không tải được dữ liệu";
                if (!silent) AdminHelper.ShowError(ex);
            }
            finally
            {
                _isLoading = false;
            }
        }

        // 2. Tra cứu: lọc theo tab trạng thái, từ khóa, ngày rồi phân trang
        private void ApDungBoLoc()
        {
            string status = cboTrangThaiLoc.SelectedItem as string ?? "Tất cả";
            List<AdminNotificationDto> rows;

            if (status == "Tất cả")
                rows = _notifications;
            else if (status == AdminHelper.StatusPending)
                rows = _notifications.Where(n => AdminHelper.IsPendingNotification(n.Status)).ToList();
            else
                rows = _notifications.Where(n => n.Status == status).ToList();

            string keyword = txtTimKiem.Text.Trim();
            if (keyword.Length > 0)
                rows = rows.Where(n => (n.Title ?? "").Contains(keyword, StringComparison.OrdinalIgnoreCase)
                    || (n.NotificationCode ?? "").Contains(keyword, StringComparison.OrdinalIgnoreCase)
                    || (n.Content ?? "").Contains(keyword, StringComparison.OrdinalIgnoreCase)
                    || (n.CreatorName ?? "").Contains(keyword, StringComparison.OrdinalIgnoreCase)).ToList();
            rows = rows.Where(n => (_fromDate == null || n.SendDate.Date >= _fromDate.Value)
                && (_throughDate == null || n.SendDate.Date <= _throughDate.Value)
                && (cboDoiTuongLoc.SelectedIndex <= 0 || n.TargetAudience == cboDoiTuongLoc.SelectedItem as string)).ToList();
            // Giữ dòng đang chọn sau khi tải lại
            var selectedId = (dgvThongBao.CurrentRow?.DataBoundItem as AdminNotificationDto)?.Id;
            _page = AdminGridHelper.BindPage(dgvThongBao, pnlSoTrang, rows, _page, page =>
            {
                if (page == _page) return;
                _page = page;
                ApDungBoLoc();
            });
            var selectedRow = dgvThongBao.Rows.Cast<DataGridViewRow>()
                .FirstOrDefault(row => selectedId != null && (row.DataBoundItem as AdminNotificationDto)?.Id == selectedId);
            if (selectedRow != null) dgvThongBao.CurrentCell = selectedRow.Cells[0];
            lblTrangThai.Text = rows.Count == 0
                ? (status == AdminHelper.StatusPending && !_notifications.Any(n => AdminHelper.IsPendingNotification(n.Status))
                    ? "Không có thông báo chờ duyệt."
                    : "Không tìm thấy thông báo phù hợp.")
                : $"Hiển thị {rows.Count} thông báo";
        }

        // 3. Bấm nút trên lưới: xem, sửa, duyệt, từ chối, gỡ
        private async void dgvThongBao_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            string? action = AdminGridHelper.GetClickedAction(dgvThongBao, e);
            if (action == null) return;

            if (dgvThongBao.Rows[e.RowIndex].DataBoundItem is not AdminNotificationDto n) return;
            (bool Success, string Message) result;
            string? reason;

            switch (action)
            {
                case "Chi tiết":
                    ShowDetail(n);
                    return;
                case "Sửa":
                    await EditAsync(n);
                    return;
                case "Duyệt":
                case "Từ chối":
                    bool approved = action == "Duyệt";
                    if (!AdminHelper.AskReview(this, approved, $"Duyệt thông báo {n.NotificationCode}?",
                            "Từ chối thông báo " + n.NotificationCode, out reason)) return;
                    result = await _apiService.ReviewNotificationAsync(n.Id, approved, reason);
                    break;
                case "Gỡ":
                    if (!AdminHelper.Confirm($"Gỡ thông báo {n.NotificationCode} khỏi danh sách đã đăng?")) return;
                    result = await _apiService.WithdrawNotificationAsync(n.Id);
                    break;
                default:
                    return;
            }

            if (AdminHelper.ShowResult(result))
                await LoadDataAsync();
        }

        // 4. Tạo thông báo
        private async Task CreateAsync()
        {
            using var form = new ThongBaoForm();
            if (form.ShowDialog(this) != DialogResult.OK) return;
            if (AdminHelper.ShowResult(await _apiService.CreateAdminNotificationAsync(form.Result)))
                await LoadDataAsync();
        }

        // 5. Cập nhật thông báo
        private async Task EditAsync(AdminNotificationDto n)
        {
            using var form = new ThongBaoForm(n);
            if (form.ShowDialog(this) != DialogResult.OK) return;
            if (AdminHelper.ShowResult(await _apiService.UpdateAdminNotificationAsync(n.Id, form.Result)))
                await LoadDataAsync();
        }

        // 6. Xem chi tiết thông báo
        private void ShowDetail(AdminNotificationDto n)
        {
            string text =
                $"Mã: {n.NotificationCode}\n" +
                $"Tiêu đề: {n.Title}\n" +
                $"Đối tượng: {n.TargetAudience}\n" +
                $"Người tạo: {n.CreatorName}\n" +
                $"Trạng thái: {n.Status}\n" +
                $"Ghi chú duyệt: {n.ReviewNote}\n\n" +
                $"{n.Content}";
            MessageBox.Show(text, "Chi tiết thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
