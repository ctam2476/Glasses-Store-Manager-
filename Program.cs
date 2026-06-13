using System;
using System.Windows.Forms;
using GlassesStoreManager.Forms;

namespace GlassesStoreManager
{
    public static class UserSession
    {
        public static string EmployeeId { get; set; } = string.Empty;
        public static string EmployeeName { get; set; } = string.Empty;
        public static string Position { get; set; } = string.Empty;
        
        public static bool IsAdmin => Position.Equals("Quản lý", StringComparison.OrdinalIgnoreCase);
    }

    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Khởi chạy Form đăng nhập trước
            FormLogin loginForm = new FormLogin();
            if (loginForm.ShowDialog() == DialogResult.OK)
            {
                // Nếu đăng nhập thành công, chạy Form chính
                Application.Run(new FormMain());
            }
            else
            {
                Application.Exit();
            }
        }
    }
}
