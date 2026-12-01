using System;
using System.Windows.Forms;
using EventManager.UI.Forms.Auth; // Gọi tới thư mục chứa LoginForm của bạn

namespace EventManager.UI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Các cấu hình mặc định của WinForms .NET mới
            ApplicationConfiguration.Initialize();

            // Token hết hạn / tài khoản bị Admin khóa: báo 1 lần rồi quay về màn hình đăng nhập
            bool handled = false;
            EventManager.UI.Services.ApiService.SessionExpired += message =>
            {
                if (handled) return;
                handled = true;
                void Restart()
                {
                    MessageBox.Show(message, "Hết phiên đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    Application.Restart();
                }
                var form = Application.OpenForms.Count > 0 ? Application.OpenForms[0] : null;
                if (form != null && form.InvokeRequired) form.BeginInvoke((Action)Restart); else Restart();
            };

            // Trỏ Form bắt đầu là LoginForm
            Application.Run(new LoginForm());
        }
    }
}