using System;
using System.Windows.Forms;

namespace Lab05_Bai05
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            using var loginForm = new FormDangNhap();
            if (loginForm.ShowDialog() == DialogResult.OK)
            {
                Application.Run(new FormTrangChinh());
            }
        }
    }
}