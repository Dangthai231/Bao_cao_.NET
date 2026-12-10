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
        }

        public CanBoDashboard(UserSession session) : this()
        {
            lblTaiKhoan.Text = !string.IsNullOrWhiteSpace(session.FullName) ? session.FullName
                : !string.IsNullOrWhiteSpace(session.Username) ? session.Username : "Cán bộ";
            EnableChangePassword(lblTaiKhoan);

            btnHome.Click += (s, e) => OpenHome();
            btnDocuments.Click += (s, e) => OpenDocuments();
            btnParticipants.Click += (s, e) => OpenParticipants();
            btnNotifications.Click += (s, e) => OpenNotifications();
            btnPlans.Click += (s, e) => OpenPlans();

            btnMenu.Click += (s, e) => pnlSidebar.Visible = !pnlSidebar.Visible;
            btnLogout.Click += (_, _) => Logout();

            OpenHome();
        }


        public void OpenHome() => ShowPage(btnHome, new ucCanBoHome());
        public void OpenDocuments() => ShowPage(btnDocuments, new ucQuanLyTaiLieu());
        public void OpenParticipants() => ShowPage(btnParticipants, new ucQuanLyNguoiThamGia());
        public void OpenNotifications() => ShowPage(btnNotifications, new ucThongBaoCanBo());
        public void OpenPlans() => ShowPage(btnPlans, KeepPage(btnPlans, () => new ucKeHoachSuKien()));

        private void ShowPage(Button menuButton, UserControl page) => _pages.Show(menuButton, page);
        private UserControl KeepPage(Button menuButton, Func<UserControl> create) => _pages.Keep(menuButton, create);

    }
}
