using EventManager.UI.Models;
using EventManager.UI.Services;
using EventManager.UI.UserControls;
using EventManager.UI.UserControls.Admin;
using EventManager.UI.UserControls.CanBo;
using static EventManager.UI.UserControls.UiHelper;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EventManager.UI.Forms.Canbo
{
    public partial class CanBoDashboard : Form
    {
        private readonly ApiService _apiService = ApiService.Instance;
        private readonly PageHost _pages;

        public CanBoDashboard()
        {
            InitializeComponent();
            _pages = new PageHost(this, pnlMenu, pnlContent, lblManHinh, pnlSidebar.BackColor);
            SetMenuIcon(btnHome, "\uE80F");
            SetMenuIcon(btnDocuments, "\uE8A5");
            SetMenuIcon(btnParticipants, "\uE716");
            SetMenuIcon(btnNotifications, "\uEA8F");
            SetMenuIcon(btnPlans, "\uE8A1");
            SetMenuIcon(btnReports, "\uE9D9");
            SetMenuIcon(btnDoiMatKhau, "\uE72E");
        }

        public CanBoDashboard(UserSession session) : this()
        {
            lblTaiKhoan.Text = !string.IsNullOrWhiteSpace(session.FullName) ? session.FullName
                : !string.IsNullOrWhiteSpace(session.Username) ? session.Username : "Cán bộ";

            btnHome.Click += (s, e) => OpenHome();
            btnDocuments.Click += (s, e) => OpenDocuments();
            btnParticipants.Click += (s, e) => OpenParticipants();
            btnNotifications.Click += (s, e) => OpenNotifications();
            btnPlans.Click += (s, e) => OpenPlans();
            btnReports.Click += (s, e) => OpenReports();
            btnDoiMatKhau.Click += (s, e) => ShowPage(btnDoiMatKhau, new ucDoiMatKhau());

            btnMenu.Click += (s, e) => pnlSidebar.Visible = !pnlSidebar.Visible;
            btnLogout.Click += (_, _) => Logout();

            txtTimKiemChung.KeyDown += TxtTimKiemChung_KeyDown;
            btnTimKiemChung.Click += async (_, _) => await TimKiemAsync();

            OpenHome();
        }


        public void OpenHome() => ShowPage(btnHome, new ucCanBoHome());
        public void OpenDocuments() => ShowPage(btnDocuments, new ucQuanLyTaiLieu());
        public void OpenParticipants() => ShowPage(btnParticipants, new ucQuanLyNguoiThamGia());
        public void OpenNotifications() => ShowPage(btnNotifications, new ucThongBaoCanBo());
        public void OpenReports() => ShowPage(btnReports, new ucBaoCaoThongKe());
        public void OpenPlans() => ShowPage(btnPlans, KeepPage(btnPlans, () => new ucKeHoachSuKien()));

        private void ShowPage(Button menuButton, UserControl page) => _pages.Show(menuButton, page);
        private UserControl KeepPage(Button menuButton, Func<UserControl> create) => _pages.Keep(menuButton, create);

        private async void TxtTimKiemChung_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            await TimKiemAsync();
        }

        private async Task TimKiemAsync()
        {
            var keyword = txtTimKiemChung.Text.Trim();
            if (keyword.Length == 0) return;

            btnTimKiemChung.Enabled = false;
            btnTimKiemChung.Text = "…";
            try
            {
                // Mỗi nguồn tìm riêng: thiếu quyền ở một chức năng (403) không làm hỏng cả kết quả tìm kiếm
                static async Task<List<T>> OrEmpty<T>(Task<List<T>> task)
                {
                    try { return await task ?? new List<T>(); }
                    catch { return new List<T>(); }
                }
                var eventsTask = OrEmpty(_apiService.GetCanBoAllEventsAsync());
                var docsTask = OrEmpty(_apiService.GetDocumentsAsync());
                var notifsTask = OrEmpty(_apiService.GetNotificationsAsync());
                var participantsTask = OrEmpty(_apiService.GetParticipantsByEventAsync(null, keyword));

                await Task.WhenAll(eventsTask, docsTask, notifsTask, participantsTask);
                if (IsDisposed || Disposing) return;

                bool Matches(string? text) => !string.IsNullOrEmpty(text) && text.Contains(keyword, StringComparison.OrdinalIgnoreCase);

                var results = (await eventsTask)
                    .Where(e => Matches($"{e.Title} {e.Location} {AdminHelper.EventStatusText(e.Status)}"))
                    .Select(e => new SearchResult("Sự kiện", e.Title, e.Location ?? e.StartDate.ToString("dd/MM/yyyy HH:mm")))
                    .Concat((await docsTask)
                        .Where(d => Matches($"{d.FileName} {d.FileType} {d.UploadedBy}"))
                        .Select(d => new SearchResult("Tài liệu", d.FileName, $"{d.FileType} · {d.FileSize}")))
                    .Concat((await notifsTask)
                        .Where(n => Matches($"{n.NotificationCode} {n.Title} {n.Content} {n.TargetAudience}"))
                        .Select(n => new SearchResult("Thông báo", n.Title ?? "", n.NotificationCode ?? "")))
                    .Concat((await participantsTask)
                        .Select(p => new SearchResult("Người tham gia", $"{p.MaSinhVien} - {p.HoTen}", $"{p.TenSuKien} ({p.DiemDanh})")))
                    .ToList();

                ShowSearchResults(this, keyword, results);
            }
            catch (Exception ex)
            {
                if (!IsDisposed && !Disposing)
                    UiHelper.ShowError(ex);
            }
            finally
            {
                if (!IsDisposed && !Disposing)
                {
                    btnTimKiemChung.Text = "Tìm";
                    btnTimKiemChung.Enabled = true;
                }
            }
        }
    }
}
