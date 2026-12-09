using EventManager.UI.Models;
using EventManager.UI.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EventManager.UI.UserControls.SinhVien
{
    /// <summary>
    /// Trang chủ Sinh viên: thống kê nhanh, sự kiện sắp tham gia và thông báo mới nhất.
    /// Giao diện vẽ trong Designer (ucTrangChu.Designer.cs), file này chỉ xử lý dữ liệu.
    /// </summary>
    public partial class ucTrangChu : UserControl
    {
        private readonly ApiService _apiService = ApiService.Instance;
        private readonly UserSession _session;

        // Gọi khi bấm "Xem tất cả" (Dashboard truyền vào để mở đúng trang)
        public event Action? OpenMyEvents;
        public event Action? OpenNotifications;

        public ucTrangChu(UserSession session)
        {
            InitializeComponent();
            _session = session;

            // Phần phụ thuộc người đăng nhập / tự vẽ nên đặt trong code
            lblTitle.Text = "Xin chào, " + (string.IsNullOrWhiteSpace(session?.FullName) ? session?.Username : session.FullName);
            SinhVienTheme.AttachCardBorder(pnlMyEvents, pnlNotifications);

            lnkMyEvents.LinkClicked += (s, e) => OpenMyEvents?.Invoke();
            lnkNotifications.LinkClicked += (s, e) => OpenNotifications?.Invoke();
            Load += async (s, e) => await LoadDataAsync();
        }

        private async Task LoadDataAsync()
        {
            try
            {
                var eventsTask = _apiService.GetStudentEventsAsync(_session.UserId, "", null, null);
                var registrationsTask = _apiService.GetMyRegistrationsAsync(_session.UserId);
                var notificationsTask = _apiService.GetStudentNotificationsAsync();
                await Task.WhenAll(eventsTask, registrationsTask, notificationsTask);
                if (IsDisposed) return;

                var now = DateTime.Now;
                var events = eventsTask.Result ?? new List<StudentEventDto>();
                var active = (registrationsTask.Result ?? new List<RegistrationDto>())
                    .Where(r => r.ConfirmationStatus != "Đã hủy").ToList();
                var notifications = (notificationsTask.Result ?? new List<StudentNotificationDto>())
                    .OrderByDescending(n => n.SendDate).ToList();

                lblUpcoming.SetValue(events.Count(e => e.StartDate > now).ToString());
                lblRegistered.SetValue(active.Count(r => (r.EndDate ?? r.StartDate) >= now).ToString());
                lblAttended.SetValue(active.Count(r => r.AttendanceStatus == "Đã điểm danh" || r.AttendanceStatus == "Có mặt").ToString());
                lblNotifications.SetValue(notifications.Count.ToString());

                dgvMyEvents.DataSource = active.Where(r => (r.EndDate ?? r.StartDate) >= now)
                    .OrderBy(r => r.StartDate).Take(5).ToList();
                dgvNotifications.DataSource = notifications.Take(5).ToList();
                dgvMyEvents.ClearSelection();
                dgvNotifications.ClearSelection();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex, "Không tải được trang chủ.");
            }
        }
    }
}
