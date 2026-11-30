using Bai7.Services;

namespace Bai7
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            if (args.Contains("--demo", StringComparer.OrdinalIgnoreCase))
            {
                Application.Run(new MainForm(new DemoFoodService(), "Tài khoản demo", true));
                return;
            }

            Application.Run(new LoginForm());
        }
    }
}
