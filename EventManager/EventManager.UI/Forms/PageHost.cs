using EventManager.UI.UserControls;

namespace EventManager.UI.Forms
{
    /// <summary>
    /// Chuyển trang trong Dashboard, dùng chung cho Admin, Cán bộ và Sinh viên:
    /// tô sáng nút menu đang chọn, đổi tiêu đề và thay UserControl trong vùng nội dung.
    /// </summary>
    public sealed class PageHost
    {
        private static readonly Color ActiveColor = Color.FromArgb(37, 99, 235);

        private readonly Control _menu;
        private readonly Control _content;
        private readonly Label _title;
        private readonly Color _menuColor;

        // Trang có ô nhập liệu (kế hoạch, hồ sơ...) được giữ lại khi chuyển trang để không mất nội dung đang nhập;
        // các trang khác tạo mới mỗi lần mở để luôn tải dữ liệu mới nhất.
        private readonly Dictionary<Button, UserControl> _keptPages = new();

        public PageHost(Form owner, Control menu, Control content, Label title, Color menuColor)
        {
            _menu = menu;
            _content = content;
            _title = title;
            _menuColor = menuColor;
            owner.Disposed += (_, _) => DisposeKeptPages();
        }

        public void Show(Button menuButton, UserControl page)
        {
            foreach (Control control in _menu.Controls)
                control.BackColor = _menuColor;
            menuButton.BackColor = ActiveColor;
            _title.Text = menuButton.Text;

            if (_content.Controls.Count == 1 && _content.Controls[0] == page) return;
            ClearContent();

            page.Dock = DockStyle.Fill;
            if (!_fittedPages.Contains(page))
            {
                _fittedPages.Add(page);
                page.Disposed += (_, _) => _fittedPages.Remove(page);
                // Cửa sổ thấp (laptop 1366x768, Windows phóng to 125%/150%): trang cuộn dọc thay vì ép bảng
                // chỉ còn 0-1 dòng. Màn hình đủ cao (≥ MinPageHeight) thì không bật cuộn, giao diện như cũ.
                page.Resize += (_, _) => UpdatePageScroll(page);
                UiHelper.KeepShortColumnsReadable(page);
            }
            _content.Controls.Add(page);
        }

        /// <summary>
        /// Chiều cao tối thiểu (đơn vị 100%) của vùng trang. Cửa sổ phóng to trên màn hình 1920x1080 có vùng trang
        /// cao khoảng 684 nên không hiện thanh cuộn; màn hình thấp hơn thì trang cuộn dọc.
        /// </summary>
        private const int MinPageHeight = 640;

        private static void UpdatePageScroll(UserControl page)
        {
            int minHeight = page.LogicalToDeviceUnits(MinPageHeight);
            bool tooShort = page.Height < minHeight;
            if (page.AutoScroll == tooShort) return;
            page.AutoScrollMinSize = tooShort ? new Size(0, minHeight) : Size.Empty;
            page.AutoScroll = tooShort;
        }
        private readonly HashSet<UserControl> _fittedPages = new();

        /// <summary>Lấy lại trang đã giữ của nút menu này; chưa có (hoặc đã bị hủy) thì tạo mới.</summary>
        public UserControl Keep(Button menuButton, Func<UserControl> create)
        {
            if (!_keptPages.TryGetValue(menuButton, out var page) || page.IsDisposed)
            {
                page = create();
                _keptPages[menuButton] = page;
            }
            return page;
        }

        // Trang được giữ chỉ gỡ khỏi màn hình, các trang khác thì hủy luôn
        private void ClearContent()
        {
            while (_content.Controls.Count > 0)
            {
                var old = _content.Controls[0];
                if (old is UserControl uc && _keptPages.ContainsValue(uc)) _content.Controls.Remove(old);
                else old.Dispose();
            }
        }

        private void DisposeKeptPages()
        {
            foreach (var page in _keptPages.Values)
                if (!page.IsDisposed) page.Dispose();
            _keptPages.Clear();
        }
    }
}
