using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EventManager.UI.Services
{
    /// <summary>
    /// Đồng bộ quyền chi tiết (Admin cấp cho Cán bộ / Sinh viên) với giao diện:
    /// nút menu của chức năng chưa được cấp quyền sẽ bị khóa. Quyền được tải lại định kỳ
    /// nên Admin cấp / thu hồi quyền thì giao diện đổi theo mà không cần đăng nhập lại.
    /// API vẫn kiểm tra quyền ở mỗi request.
    /// </summary>
    public static class PermissionGate
    {
        private const int RefreshMs = 20_000;

        public class MyPermissions
        {
            public bool Restricted { get; set; }
            public List<string> Permissions { get; set; } = new();

            public bool HasAny(params string[] anyOf) => !Restricted || anyOf.Any(Permissions.Contains);
        }

        /// <summary>Quyền của tài khoản đang đăng nhập; null nếu không tải được (mất kết nối...).</summary>
        public static async Task<MyPermissions?> GetMineAsync()
        {
            try
            {
                return await ApiService.Instance.GetJsonAsync<MyPermissions>("api/auth/my-permissions");
            }
            catch
            {
                return null; // Giữ nguyên giao diện; API vẫn chặn nếu không có quyền
            }
        }

        /// <summary>Áp quyền lên các nút menu ngay và tự làm mới định kỳ cho tới khi form đóng.</summary>
        public static async Task ApplyAsync(Control owner, IReadOnlyDictionary<Button, string[]> menu, ToolTip toolTip)
        {
            await ApplyOnceAsync(owner, menu, toolTip);

            var timer = new System.Windows.Forms.Timer { Interval = RefreshMs };
            bool busy = false;
            timer.Tick += async (_, _) =>
            {
                if (busy || owner.IsDisposed) return;
                busy = true;
                try { await ApplyOnceAsync(owner, menu, toolTip); }
                finally { busy = false; }
            };
            owner.Disposed += (_, _) => timer.Dispose();
            timer.Start();
        }

        private static async Task ApplyOnceAsync(Control owner, IReadOnlyDictionary<Button, string[]> menu, ToolTip toolTip)
        {
            var mine = await GetMineAsync();
            if (mine == null || owner.IsDisposed) return;

            foreach (var (button, anyOf) in menu)
            {
                bool allowed = mine.HasAny(anyOf);
                if (button.Enabled == allowed) continue;
                button.Enabled = allowed;
                toolTip.SetToolTip(button, allowed ? "" : "Bạn chưa được Admin cấp quyền dùng chức năng này.");
            }
        }
    }
}
