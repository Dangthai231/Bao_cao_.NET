using EventManager.UI.Forms.Admin;
using EventManager.UI.Models;
using EventManager.UI.Services;
using System.ComponentModel;

namespace EventManager.UI.UserControls.Admin
{
    /// <summary>
    /// Quản lý thông báo: tạo (đăng ngay, không qua duyệt), cập nhật, gỡ, tra cứu.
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
            AdminGridHelper.AddColumn(dgvThongBao, "Title", "Thông báo");
            AdminGridHelper.AddColumn(dgvThongBao, "CreatorName", "Người tạo");
            AdminGridHelper.AddColumn(dgvThongBao, "SendDate", "Ngày gửi", "dd/MM/yyyy HH:mm");
            AdminGridHelper.AddColumn(dgvThongBao, "Status", "Trạng thái");
            AdminGridHelper.AddActionColumns(dgvThongBao, item => GetActions((AdminNotificationDto)item),
                "Chi tiết", "Sửa", "Đăng", "Gỡ", "Xóa");
            AdminGridHelper.StyleActionColumns(dgvThongBao, 44);
            AdminGridHelper.UseActionIcons(dgvThongBao);
            dgvThongBao.CellContentClick += dgvThongBao_CellContentClick;

            // Người nhận: "Tất cả" = không lọc; "Cán bộ"/"Sinh viên" = thông báo mà nhóm đó nhận được
            cboDoiTuongLoc.Items.AddRange(new object[] { "Tất cả", "Cán bộ", "Sinh viên" });
            cboDoiTuongLoc.SelectedIndex = 0;
            cboDoiTuongLoc.SelectedIndexChanged += (_, _) => ShowFirstPage();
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
            btnTaoThongBao.Click += async (s, e) => await CreateAsync();
            cboTrangThaiLoc.SelectedIndexChanged += (_, _) => ShowFirstPage();

            Load += async (s, e) =>
            {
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
            // Luồng: Chưa đăng → (bấm Đăng) → Đã đăng → (bấm Gỡ) → Đã gỡ. Đã gỡ thì chỉ xem.
            // Chỉ bản nháp (Chưa đăng) mới được Xóa hẳn.
            if (n.Status == "Chưa đăng") return new[] { "Chi tiết", "Sửa", "Đăng", "Xóa" };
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
                lblTong.Text = "Tổng\r\n" + _notifications.Count;
                lblChoDuyet.Text = "Chưa đăng\r\n" + _notifications.Count(n => n.Status == "Chưa đăng");
                lblDaDuyet.Text = "Đã gỡ\r\n" + _notifications.Count(n => n.Status == "Đã gỡ");
                lblDaDang.Text = "Đã đăng\r\n" + _notifications.Count(n => n.Status == "Đã đăng");

                ApDungBoLoc();
            }
            catch (Exception ex)
            {
                if (IsDisposed) return;
                lblTrangThai.Text = "Không tải được dữ liệu";
                if (!silent) UiHelper.ShowError(ex);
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
                // Lọc theo người nhận: thông báo gửi "Tất cả" thì cả Cán bộ và Sinh viên đều nhận
                && (cboDoiTuongLoc.SelectedIndex <= 0 || n.TargetAudience == "Tất cả"
                    || n.TargetAudience == cboDoiTuongLoc.SelectedItem as string)).ToList();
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
                ? "Không tìm thấy thông báo phù hợp."
                : $"Hiển thị {rows.Count} thông báo";
        }

        // 3. Bấm nút trên lưới: xem, sửa, gỡ
        private async void dgvThongBao_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            string? action = AdminGridHelper.GetClickedAction(dgvThongBao, e);
            if (action == null) return;

            if (dgvThongBao.Rows[e.RowIndex].DataBoundItem is not AdminNotificationDto n) return;
            (bool Success, string Message) result;

            switch (action)
            {
                case "Chi tiết":
                    ShowDetail(n);
                    return;
                case "Sửa":
                    await EditAsync(n);
                    return;
                case "Đăng":
                    // Bắt buộc chọn đối tượng nhận, rồi xác nhận lại đúng đối tượng đã chọn
                    var audience = AdminHelper.ChooseAudience(FindForm());
                    if (audience == null) return;
                    if (!AdminHelper.Confirm($"Đăng thông báo {n.NotificationCode} \"{n.Title}\"?\n\n"
                        + $"Đối tượng nhận: {audience.Value.Label}\n"
                        + "Chỉ nhóm này nhìn thấy thông báo sau khi đăng.")) return;
                    result = await _apiService.PublishNotificationAsync(n.Id, audience.Value.Value);
                    break;
                case "Xóa":
                    if (!AdminHelper.Confirm($"Xóa thông báo chưa đăng {n.NotificationCode} \"{n.Title}\"?\n"
                        + "Thông báo sẽ bị xóa hẳn và không thể khôi phục.")) return;
                    result = await _apiService.DeleteDraftNotificationAsync(n.Id);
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
            if (await AdminHelper.SubmitFormAsync(this, form, () => _apiService.CreateAdminNotificationAsync(form.Result)))
                await LoadDataAsync();
        }

        // 5. Cập nhật thông báo
        private async Task EditAsync(AdminNotificationDto n)
        {
            using var form = new ThongBaoForm(n);
            if (await AdminHelper.SubmitFormAsync(this, form, () => _apiService.UpdateAdminNotificationAsync(n.Id, form.Result)))
                await LoadDataAsync();
        }

        // 6. Xem chi tiết thông báo
        private void ShowDetail(AdminNotificationDto n)
        {
            string text =
                $"Tiêu đề: {n.Title}\n" +
                $"Đối tượng: {n.TargetAudience}\n" +
                $"Người tạo: {n.CreatorName}\n" +
                $"Trạng thái: {n.Status}\n\n" +
                $"{n.Content}";
            MessageBox.Show(text, "Chi tiết thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
