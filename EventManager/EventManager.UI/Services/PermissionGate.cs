using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EventManager.UI.Services
{
    /// <summary>
    /// Đồng bộ quyền chi tiết (Admin cấp cho Cán bộ / Sinh viên) với giao diện:
    /// nút menu của chức năng chưa được cấp quyền sẽ bị khóa. API vẫn kiểm tra quyền ở mỗi request
    /// nên quyền bị thu hồi trong lúc đang dùng sẽ bị chặn ngay cả khi nút còn mở.
    /// </summary>
    public static class PermissionGate
    {
        private class MyPermissions
        {
            public bool Restricted { get; set; }
            public List<string> Permissions { get; set; } = new();
        }

        public static async Task ApplyAsync(Control owner, IReadOnlyDictionary<Button, string[]> menu, ToolTip toolTip)
        {
            MyPermissions? mine;
            try
            {
                mine = await ApiService.Instance.GetJsonAsync<MyPermissions>("api/auth/my-permissions");
            }
            catch
            {
                // Không lấy được quyền (mất kết nối...) => để nguyên menu; API vẫn chặn nếu không có quyền
                return;
            }
            if (owner.IsDisposed || mine == null) return;

            foreach (var (button, anyOf) in menu)
            {
                bool allowed = !mine.Restricted || anyOf.Any(mine.Permissions.Contains);
                button.Enabled = allowed;
                toolTip.SetToolTip(button, allowed ? "" : "Bạn chưa được Admin cấp quyền dùng chức năng này.");
            }
        }
    }
}
