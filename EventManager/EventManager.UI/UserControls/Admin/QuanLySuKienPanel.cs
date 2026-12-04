using EventManager.UI.Forms.Admin;
using EventManager.UI.Models;
using EventManager.UI.Services;
using System.ComponentModel;

namespace EventManager.UI.UserControls.Admin
{
    /// <summary>
    /// Quản lý sự kiện: tạo, sửa, tra cứu, phân công cán bộ, theo dõi tiến độ
    /// và duyệt kế hoạch tổ chức (tab thứ 2).
    /// </summary>
    public partial class QuanLySuKienPanel : UserControl
    {
        private readonly ApiService _apiService = ApiService.Instance;
        private int _page;
        private readonly AdminDataLoader _loader = new();
        private DateTime? _fromDate;
        private DateTime? _throughDate;
        private List<AdminEventDto> _events = new List<AdminEventDto>();
        private List<AdminPlanDto> _plans = new List<AdminPlanDto>();

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool ShowPlansTab { get; set; }

        private bool IsPlansTab => tabSuKien.SelectedIndex == 1;

        public QuanLySuKienPanel()
        {
            InitializeComponent();
            if (AdminHelper.IsDesignMode) return;

            AdminHelper.ArrangeFilterButtons(pnlThaoTac, pnlNutLoc, btnTimKiem, btnXoaLoc, cboCanBoLoc,
                oneRowMinWidth: 772, oneRowHeight: 76, twoRowHeight: 126);

            AdminHelper.SetupFilter(this, txtTimKiem, btnTimKiem, btnXoaLoc, "Tìm sự kiện theo bộ lọc");

            AdminGridHelper.Setup(dgvSuKien);
            AdminGridHelper.ShowStatusWhenEmpty(dgvSuKien, lblTrangThai);
            AdminGridHelper.UseActionIcons(dgvSuKien);
            AdminGridHelper.ShowRowNumbers(dgvSuKien, () => _page);
            dgvSuKien.CellContentClick += dgvSuKien_CellContentClick;

            AdminHelper.ConfigureOptionalDate(dtpTuNgay);
            AdminHelper.ConfigureOptionalDate(dtpDenNgay);
            btnXoaLoc.Click += (s, e) =>
            {
                txtTimKiem.Clear();
                dtpTuNgay.Checked = false;
                dtpDenNgay.Checked = false;
                _fromDate = null;
                _throughDate = null;
                cboCanBoLoc.SelectedIndex = 0;
                cboTrangThai.SelectedIndex = 0;
                ResetPageForFilters();
            };
            btnTimKiem.Click += (s, e) =>
            {
                if (!AdminHelper.ReadDateFilter(dtpTuNgay, dtpDenNgay, lblTrangThai, out var from, out var through)) return;
                _fromDate = from;
                _throughDate = through;
                ResetPageForFilters();
            };
            btnLamMoi.Click += async (s, e) => await LoadDataAsync();
            btnTaoSuKien.Click += async (s, e) => await CreateEventAsync();
            cboTrangThai.SelectedIndexChanged += (s, e) => ResetPageForFilters();
            tabSuKien.SelectedIndexChanged += (s, e) =>
            {
                tabSuKien.SelectedTab?.Controls.Add(dgvSuKien);
                _page = 0;
                ShowCurrentTab();
            };

            Load += async (s, e) =>
            {
                if (ShowPlansTab) tabSuKien.SelectedIndex = 1;
                await LoadDataAsync();
            };
        }

        // 1. Xem danh sách sự kiện và kế hoạch (tải từ API)
        private Task LoadDataAsync() => _loader.LoadAsync(this, lblTrangThai, "Đang tải dữ liệu…",
            async () => (Events: await _apiService.GetAdminEventsAsync(""), Plans: await _apiService.GetPlansAsync()),
            data =>
            {
                _events = data.Events;
                _plans = data.Plans;
                var previousFilter = cboCanBoLoc.SelectedItem as string;
                cboCanBoLoc.Items.Clear();
                cboCanBoLoc.Items.Add("Tất cả cán bộ");
                cboCanBoLoc.Items.AddRange(_events.Select(item => item.ManagerName)
                    .Where(name => !string.IsNullOrWhiteSpace(name)).Distinct().OrderBy(name => name).Cast<object>().ToArray());
                cboCanBoLoc.SelectedIndex = Math.Max(0, cboCanBoLoc.Items.IndexOf(previousFilter ?? ""));

                lblTongSuKien.Text = "Tổng sự kiện\r\n" + _events.Count;
                lblSapDienRa.Text = "Sắp diễn ra\r\n" + _events.Count(ev => ev.Status == "Ongoing" && ev.StartDate >= DateTime.Now);
                lblLuotDangKy.Text = "Lượt đăng ký\r\n" + _events.Sum(ev => ev.RegisteredCount);
                int pending = _plans.Count(plan => plan.Status == AdminHelper.StatusPending);
                lblKeHoachChoDuyet.Text = "KH chờ duyệt\r\n" + pending;
                tabKeHoach.Text = $"Kế hoạch ({pending} chờ duyệt)";

                ShowCurrentTab();
            });

        private void ShowCurrentTab()
        {
            if (IsPlansTab)
                ShowPlans();
            else
                ShowEvents();
        }

        private void ResetPageForFilters()
        {
            if (!IsPlansTab)
                _page = 0;
            ShowCurrentTab();
        }

        // 2. Tra cứu sự kiện: lọc theo từ khóa, trạng thái, ngày rồi phân trang
        private void ShowEvents()
        {
            string statusFilter = AdminHelper.EventStatusCode(cboTrangThai.Text);
            string keyword = txtTimKiem.Text.Trim();
            var filtered = _events
                .Where(ev => (cboTrangThai.SelectedIndex <= 0 || ev.Status == statusFilter)
                    && (keyword.Length == 0 || ev.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                        || ev.Id.ToString() == keyword)
                    && (_fromDate == null || ev.StartDate.Date >= _fromDate.Value)
                    && (_throughDate == null || ev.StartDate.Date <= _throughDate.Value)
                    && (cboCanBoLoc.SelectedIndex <= 0 || ev.ManagerName == cboCanBoLoc.SelectedItem as string))
                .ToList();

            AdminGridHelper.Setup(dgvSuKien);
            AdminGridHelper.AddColumn(dgvSuKien, "Id", "Mã");
            AdminGridHelper.AddColumn(dgvSuKien, "Title", "Sự kiện");
            AdminGridHelper.AddColumn(dgvSuKien, "StartDate", "Bắt đầu", "dd/MM/yyyy HH:mm");
            AdminGridHelper.AddColumn(dgvSuKien, "RegisteredCount", "Đăng ký");
            AdminGridHelper.AddColumn(dgvSuKien, "ManagerName", "Cán bộ phụ trách");
            AdminGridHelper.AddColumn(dgvSuKien, "Status", "Trạng thái");
            AddEventActionColumns(item => new[] { "Chi tiết", "Sửa", "Phân công", "Theo dõi" },
                "Chi tiết", "Sửa", "Phân công", "Theo dõi");

            BindPage(filtered);
            lblTrangThai.Text = filtered.Count == 0 ? "Không tìm thấy sự kiện phù hợp." : $"Hiển thị {filtered.Count} sự kiện";
        }

        // 3. Danh sách kế hoạch tổ chức (tab 2)
        private void ShowPlans()
        {
            AdminGridHelper.Setup(dgvSuKien);
            AdminGridHelper.AddColumn(dgvSuKien, "Id", "Mã");
            AdminGridHelper.AddColumn(dgvSuKien, "PlanName", "Kế hoạch");
            AdminGridHelper.AddColumn(dgvSuKien, "StartDate", "Bắt đầu", "dd/MM/yyyy");
            AdminGridHelper.AddColumn(dgvSuKien, "Budget", "Ngân sách", "N0");
            AdminGridHelper.AddColumn(dgvSuKien, "Status", "Trạng thái");
            AddEventActionColumns(
                item => ((AdminPlanDto)item).Status == AdminHelper.StatusPending ? new[] { "Chi tiết", "Duyệt", "Từ chối" } : new[] { "Chi tiết" },
                "Chi tiết", "Duyệt", "Từ chối");

            BindPage(_plans);
            lblTrangThai.Text = _plans.Count == 0 ? "Chưa có kế hoạch để duyệt." : $"Hiển thị {_plans.Count} kế hoạch";
        }

        private void BindPage<T>(List<T> rows)
            => _page = AdminGridHelper.BindPage(dgvSuKien, pnlSoTrang, rows, _page, ChangePage);

        private void ChangePage(int page)
        {
            if (page == _page) return;
            _page = page;
            ShowCurrentTab();
        }

        private void AddEventActionColumns(Func<object, string[]> allowedActions, params string[] actions)
        {
            dgvSuKien.Columns.Insert(0, AdminGridHelper.CreateRowNumberColumn(this));
            AdminGridHelper.AddActionColumns(dgvSuKien, allowedActions, actions);
            AdminGridHelper.StyleActionColumns(dgvSuKien, 48);
        }

        // 4. Bấm nút trên lưới => gọi đúng thao tác bên dưới
        private async void dgvSuKien_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            string? action = AdminGridHelper.GetClickedAction(dgvSuKien, e);
            if (action == null) return;

            object? item = dgvSuKien.Rows[e.RowIndex].DataBoundItem;
            if (item is AdminEventDto ev)
            {
                switch (action)
                {
                    case "Chi tiết": ShowEventDetail(ev); break;
                    case "Sửa": await EditEventAsync(ev); break;
                    case "Phân công": await AssignManagerAsync(ev); break;
                    case "Theo dõi": await ShowProgressAsync(ev); break;
                }
            }
            else if (item is AdminPlanDto plan)
            {
                switch (action)
                {
                    case "Chi tiết": ShowPlanDetail(plan); break;
                    case "Duyệt": await ReviewPlanAsync(plan, true); break;
                    case "Từ chối": await ReviewPlanAsync(plan, false); break;
                }
            }
        }

        private void ShowEventDetail(AdminEventDto ev)
        {
            string end = ev.EndDate?.ToString("dd/MM/yyyy HH:mm") ?? "Chưa xác định";
            string detail = $"Mã: {ev.Id}\nSự kiện: {ev.Title}\n"
                + $"Bắt đầu: {ev.StartDate:dd/MM/yyyy HH:mm}\nKết thúc: {end}\n"
                + $"Địa điểm: {ev.Location}\nCán bộ phụ trách: {ev.ManagerName ?? "Chưa phân công"}\n"
                + $"Trạng thái: {AdminHelper.EventStatusText(ev.Status)}\n"
                + $"Đã đăng ký: {ev.RegisteredCount} / {ev.MaxParticipants}\n\n{ev.Description}";
            MessageBox.Show(this, detail, "Chi tiết sự kiện", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // 5. Tạo sự kiện
        private async Task CreateEventAsync()
        {
            using var form = new SuKienForm();
            if (form.ShowDialog(this) != DialogResult.OK) return;
            if (AdminHelper.ShowResult(await _apiService.CreateAdminEventAsync(form.Result)))
                await LoadDataAsync();
        }

        // 6. Sửa sự kiện
        private async Task EditEventAsync(AdminEventDto ev)
        {
            using var form = new SuKienForm(ev);
            if (form.ShowDialog(this) != DialogResult.OK) return;
            if (AdminHelper.ShowResult(await _apiService.UpdateAdminEventAsync(ev.Id, form.Result)))
                await LoadDataAsync();
        }

        // 7. Phân công cán bộ phụ trách
        private async Task AssignManagerAsync(AdminEventDto ev)
        {
            try
            {
                var staff = (await _apiService.GetAccountsAsync("CanBo")).Where(account => account.IsActive).ToList();
                if (staff.Count == 0)
                {
                    MessageBox.Show("Chưa có tài khoản cán bộ nào đang hoạt động.", "Thông báo");
                    return;
                }

                using var form = new PhanCongCanBoForm(ev, staff);
                if (form.ShowDialog(this) != DialogResult.OK) return;
                if (form.SelectedManagerId == ev.ManagerId)
                {
                    MessageBox.Show(this, "Sự kiện đã được phân công cho cán bộ này.", "Phân công");
                    return;
                }
                var manager = staff.First(account => account.Id == form.SelectedManagerId);
                if (!AdminHelper.Confirm($"Phân công {manager.FullName} phụ trách sự kiện {ev.Title}?")) return;
                if (AdminHelper.ShowResult(await _apiService.AssignManagerAsync(ev.Id, form.SelectedManagerId)))
                    await LoadDataAsync();
            }
            catch (Exception ex)
            {
                AdminHelper.ShowError(ex);
            }
        }

        // 8. Theo dõi tiến độ sự kiện
        private async Task ShowProgressAsync(AdminEventDto ev)
        {
            try
            {
                var progress = await _apiService.GetEventProgressAsync(ev.Id);
                if (progress.LegacyTasksUnavailable)
                    MessageBox.Show(this, "Thiếu bảng công việc hoặc sự kiện của Cán bộ. Tiến độ chỉ tính theo dữ liệu trong bảng Tasks.",
                        "Theo dõi tiến độ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                using var form = new TheoDoiSuKienForm(progress);
                form.ShowDialog(this);
            }
            catch (Exception ex)
            {
                AdminHelper.ShowError(ex);
            }
        }

        private void ShowPlanDetail(AdminPlanDto plan)
        {
            using var form = new DuyetKeHoachForm(plan);
            form.ShowDialog(this);
        }

        // 9. Duyệt / từ chối kế hoạch
        private async Task ReviewPlanAsync(AdminPlanDto plan, bool approved)
        {
            // Duyệt kế hoạch => API tạo sự kiện mới từ kế hoạch
            if (!AdminHelper.AskReview(this, approved,
                    $"Duyệt kế hoạch \"{plan.PlanName}\"?\nHệ thống sẽ tạo sự kiện mới từ kế hoạch này.",
                    "Từ chối kế hoạch", out string? reason)) return;

            if (AdminHelper.ShowResult(await _apiService.ReviewPlanAsync(plan.Id, approved, reason)))
                await LoadDataAsync();
        }
    }
}
