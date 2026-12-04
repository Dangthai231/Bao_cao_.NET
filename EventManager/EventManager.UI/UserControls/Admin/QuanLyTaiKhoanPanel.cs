using EventManager.UI.Forms.Admin;
using EventManager.UI.Models;
using EventManager.UI.Services;
using System.ComponentModel;

namespace EventManager.UI.UserControls.Admin
{
    /// <summary>
    /// Quản lý tài khoản: tạo, sửa, khóa/mở, đặt lại mật khẩu, tra cứu
    /// và duyệt yêu cầu thay đổi thông tin (tab thứ 2).
    /// </summary>
    public partial class QuanLyTaiKhoanPanel : UserControl
    {
        private readonly ApiService _apiService = ApiService.Instance;
        private readonly AdminDataLoader _loader = new();
        private List<AdminAccountDto> _accounts = new List<AdminAccountDto>();
        private List<AdminChangeRequestDto> _requests = new List<AdminChangeRequestDto>();
        private int _page;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool ShowRequestsTab { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string InitialKeyword { get; set; } = "";

        private bool IsRequestsTab => tabTaiKhoan.SelectedIndex == 1;

        public QuanLyTaiKhoanPanel()
        {
            InitializeComponent();
            if (AdminHelper.IsDesignMode) return;

            AdminHelper.SetupFilter(this, txtTimKiem, btnTimKiem, btnXoaLoc, "Tìm tài khoản theo bộ lọc", searchOnEnter: false);

            AdminGridHelper.Setup(dgvTaiKhoan);
            AdminGridHelper.ShowStatusWhenEmpty(dgvTaiKhoan, lblTrangThai);
            AdminGridHelper.ShowRowNumbers(dgvTaiKhoan, () => _page);
            AdminGridHelper.UseActionIcons(dgvTaiKhoan, GetAccountIconAction);
            dgvTaiKhoan.CellContentClick += dgvTaiKhoan_CellContentClick;
            dgvTaiKhoan.CellToolTipTextNeeded += (_, e) =>
            {
                if (GetAccountIconAction(e.RowIndex, e.ColumnIndex) is string action)
                    e.ToolTipText = action == "Đặt lại MK" ? "Đặt lại mật khẩu" : action;
            };

            btnXoaLoc.Click += (s, e) =>
            {
                txtTimKiem.Clear();
                cboVaiTro.SelectedIndex = 0;
                cboTinhTrang.SelectedIndex = 0;
                ShowFirstPage();
            };
            btnTimKiem.Click += (s, e) => ShowFirstPage();
            btnLamMoi.Click += async (s, e) => { _page = 0; await LoadDataAsync(); };
            btnTaoTaiKhoan.Click += async (s, e) => await CreateAccountAsync();
            cboVaiTro.SelectedIndexChanged += (s, e) => ShowFirstPage();
            cboTinhTrang.SelectedIndexChanged += (s, e) => ShowFirstPage();
            tabTaiKhoan.SelectedIndexChanged += (s, e) =>
            {
                // Dùng chung một lưới cho cả 2 tab
                tabTaiKhoan.SelectedTab?.Controls.Add(dgvTaiKhoan);
                ShowFirstPage();
            };

            Load += async (s, e) =>
            {
                txtTimKiem.Text = InitialKeyword;
                if (ShowRequestsTab) tabTaiKhoan.SelectedIndex = 1;
                await LoadDataAsync();
            };
        }

        // 1. Xem danh sách tài khoản và yêu cầu đổi thông tin (tải từ API)
        private Task LoadDataAsync() => _loader.LoadAsync(this, lblTrangThai, "Đang tải dữ liệu…",
            async () => (Accounts: await _apiService.GetAccountsAsync(), Requests: await _apiService.GetChangeRequestsAsync()),
            data =>
            {
                _accounts = data.Accounts;
                _requests = data.Requests;

                int pending = _requests.Count(r => r.Status == AdminHelper.StatusPending);
                lblTong.Text = "Tổng\r\n" + _accounts.Count;
                lblHoatDong.Text = "Hoạt động\r\n" + _accounts.Count(a => a.IsActive);
                lblBiKhoa.Text = "Bị khóa\r\n" + _accounts.Count(a => !a.IsActive);
                lblChoDuyet.Text = "Chờ duyệt\r\n" + pending;
                tabYeuCau.Text = $"Yêu cầu hồ sơ ({pending} chờ duyệt)";

                ShowCurrentTab();
            });

        /// <summary>Lọc lại và quay về trang 1</summary>
        private void ShowFirstPage()
        {
            _page = 0;
            ShowCurrentTab();
        }

        private void ShowCurrentTab()
        {
            if (IsRequestsTab)
                ShowRequests();
            else
                ShowAccounts();
        }

        // ─── Tab 1: danh sách tài khoản (lọc + phân trang) ───────────
        private void ShowAccounts()
        {
            string keyword = txtTimKiem.Text.Trim();
            var filtered = _accounts.Where(a =>
                (cboVaiTro.SelectedIndex <= 0 || a.Role == cboVaiTro.Text) &&
                (cboTinhTrang.SelectedIndex <= 0 || a.IsActive == (cboTinhTrang.SelectedIndex == 1)) &&
                (keyword == "" || ($"{a.Username} {a.FullName} {a.Email} {a.StudentCode}").Contains(keyword, StringComparison.OrdinalIgnoreCase)
                    || a.Id.ToString() == keyword))
                .ToList();

            AdminGridHelper.Setup(dgvTaiKhoan);
            dgvTaiKhoan.Columns.Add(AdminGridHelper.CreateRowNumberColumn(this));
            AdminGridHelper.AddColumn(dgvTaiKhoan, "Id", "Mã");
            var idColumn = dgvTaiKhoan.Columns["colId"];
            idColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            idColumn.MinimumWidth = LogicalToDeviceUnits(48);
            idColumn.Width = LogicalToDeviceUnits(64);
            idColumn.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            idColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            AdminGridHelper.AddColumn(dgvTaiKhoan, "Username", "Tên đăng nhập");
            AdminGridHelper.AddColumn(dgvTaiKhoan, "FullName", "Họ tên");
            AdminGridHelper.AddColumn(dgvTaiKhoan, "Role", "Vai trò");
            dgvTaiKhoan.Columns["colRole"].MinimumWidth = LogicalToDeviceUnits(116);
            AdminGridHelper.AddColumn(dgvTaiKhoan, "IsActive", "Trạng thái");
            AdminGridHelper.AddActionColumns(dgvTaiKhoan, item => new[] { "Chi tiết", "Sửa", "Khóa/Mở", "Đặt lại MK" },
                "Chi tiết", "Sửa", "Khóa/Mở", "Đặt lại MK");
            foreach (var column in dgvTaiKhoan.Columns.OfType<DataGridViewButtonColumn>())
            {
                column.HeaderText = column.Text switch
                {
                    "Chi tiết" => "Xem",
                    "Khóa/Mở" => "Khóa",
                    "Đặt lại MK" => "Mật khẩu",
                    _ => column.Text
                };
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                column.HeaderCell.Style.Padding = new Padding(LogicalToDeviceUnits(4), 0, LogicalToDeviceUnits(4), 0);
                column.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
                column.MinimumWidth = LogicalToDeviceUnits(48);
                column.Resizable = DataGridViewTriState.False;
            }

            BindPage(filtered);
            lblTrangThai.Text = filtered.Count == 0 ? "Không tìm thấy tài khoản phù hợp." : $"Hiển thị {filtered.Count} tài khoản";
        }

        // ─── Tab 2: yêu cầu thay đổi thông tin ───────────────────────
        private void ShowRequests()
        {
            AdminGridHelper.Setup(dgvTaiKhoan);
            AdminGridHelper.AddColumn(dgvTaiKhoan, "Id", "Mã");
            AdminGridHelper.AddColumn(dgvTaiKhoan, "Username", "Tài khoản");
            AdminGridHelper.AddColumn(dgvTaiKhoan, "NewFullName", "Họ tên đề xuất");
            AdminGridHelper.AddColumn(dgvTaiKhoan, "NewEmail", "Email đề xuất");
            AdminGridHelper.AddColumn(dgvTaiKhoan, "Status", "Trạng thái");
            AdminGridHelper.AddActionColumns(dgvTaiKhoan,
                item => ((AdminChangeRequestDto)item).Status == AdminHelper.StatusPending ? new[] { "Chi tiết", "Duyệt", "Từ chối" } : new[] { "Chi tiết" },
                "Chi tiết", "Duyệt", "Từ chối");

            BindPage(_requests);
            lblTrangThai.Text = _requests.Count == 0 ? "Chưa có yêu cầu đổi thông tin để duyệt." : $"Hiển thị {_requests.Count} yêu cầu";
        }

        private void BindPage<T>(List<T> rows)
            => _page = AdminGridHelper.BindPage(dgvTaiKhoan, pnlSoTrang, rows, _page, ChangePage);

        private void ChangePage(int page)
        {
            if (page == _page) return;
            _page = page;
            ShowCurrentTab();
        }

        /// <summary>Nút "Khóa/Mở" hiện biểu tượng khóa hoặc mở khóa tùy trạng thái tài khoản</summary>
        private string? GetAccountIconAction(int rowIndex, int columnIndex)
        {
            string? action = AdminGridHelper.GetButtonAction(dgvTaiKhoan, rowIndex, columnIndex);
            if (action == null || dgvTaiKhoan.Rows[rowIndex].DataBoundItem is not AdminAccountDto account)
                return null;

            return action == "Khóa/Mở"
                ? (account.IsActive ? "Khóa tài khoản" : "Mở khóa tài khoản")
                : action;
        }

        // 2. Bấm nút trên lưới => gọi đúng thao tác bên dưới
        private async void dgvTaiKhoan_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            string? action = AdminGridHelper.GetClickedAction(dgvTaiKhoan, e);
            if (action == null) return;

            object? item = dgvTaiKhoan.Rows[e.RowIndex].DataBoundItem;
            if (item is AdminAccountDto account)
            {
                switch (action)
                {
                    case "Chi tiết": ShowAccountDetail(account); break;
                    case "Sửa": await EditAccountAsync(account); break;
                    case "Khóa/Mở": await ToggleLockAsync(account); break;
                    case "Đặt lại MK": await ResetPasswordAsync(account); break;
                }
            }
            else if (item is AdminChangeRequestDto request)
            {
                switch (action)
                {
                    case "Chi tiết": ShowRequestDetail(request); break;
                    case "Duyệt": await ReviewRequestAsync(request, true); break;
                    case "Từ chối": await ReviewRequestAsync(request, false); break;
                }
            }
        }

        // 3. Tạo tài khoản
        private async Task CreateAccountAsync()
        {
            using var form = new TaoTaiKhoanForm();
            if (form.ShowDialog(this) != DialogResult.OK) return;
            if (AdminHelper.ShowResult(await _apiService.CreateAccountAsync(form.Result)))
                await LoadDataAsync();
        }

        // 4. Sửa tài khoản
        private async Task EditAccountAsync(AdminAccountDto account)
        {
            using var form = new TaoTaiKhoanForm(account);
            if (form.ShowDialog(this) != DialogResult.OK) return;
            if (AdminHelper.ShowResult(await _apiService.UpdateAccountAsync(account.Id, form.Result)))
                await LoadDataAsync();
        }

        // 5. Khóa / mở khóa tài khoản
        private async Task ToggleLockAsync(AdminAccountDto account)
        {
            string action = account.IsActive ? "khóa" : "mở khóa";
            if (!AdminHelper.Confirm($"Bạn có chắc muốn {action} tài khoản \"{account.Username}\"?")) return;

            if (AdminHelper.ShowResult(await _apiService.SetAccountActiveAsync(account.Id, !account.IsActive)))
                await LoadDataAsync();
        }

        // 6. Đặt lại mật khẩu
        private async Task ResetPasswordAsync(AdminAccountDto account)
        {
            using var form = TaoTaiKhoanForm.ForResetPassword(account);
            if (form.ShowDialog(this) != DialogResult.OK) return;
            AdminHelper.ShowResult(await _apiService.ResetPasswordAsync(account.Id, form.Result.Password ?? ""));
        }

        // 7. Duyệt / từ chối yêu cầu đổi thông tin
        private async Task ReviewRequestAsync(AdminChangeRequestDto request, bool approved)
        {
            if (!AdminHelper.AskReview(this, approved,
                    $"Duyệt yêu cầu thay đổi thông tin của \"{request.Username}\"?",
                    "Từ chối yêu cầu thay đổi thông tin", out string? reason)) return;

            if (AdminHelper.ShowResult(await _apiService.ReviewChangeRequestAsync(request.Id, approved, reason)))
                await LoadDataAsync();
        }

        // 8. Xem chi tiết tài khoản / yêu cầu
        private void ShowAccountDetail(AdminAccountDto a)
        {
            string text =
                $"Tên đăng nhập: {a.Username}\n" +
                $"Họ tên: {a.FullName}\n" +
                $"Vai trò: {a.Role}\n" +
                $"Email: {a.Email}\n" +
                $"Điện thoại: {a.PhoneNumber}\n" +
                $"Mã sinh viên: {a.StudentCode}\n" +
                $"Lớp: {a.ClassName}\n" +
                $"Trạng thái: {(a.IsActive ? "Hoạt động" : "Bị khóa")}";
            MessageBox.Show(text, "Chi tiết tài khoản", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ShowRequestDetail(AdminChangeRequestDto r)
        {
            using var form = new DuyetThongTinForm(r);
            form.ShowDialog(this);
        }
    }
}
