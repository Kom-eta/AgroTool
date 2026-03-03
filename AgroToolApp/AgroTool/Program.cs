using AgroTool;
using System;
using System.Windows.Forms;

namespace FarmManagementApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Запускаем форму авторизации
            Application.Run(new LoginForm());
        }
    }
}