using NotesSync.Forms;
using NotesSync.Services;
using QuestPDF.Infrastructure;

namespace NotesSync
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Logger.Initialize();
            QuestPDF.Settings.License = LicenseType.Community;

            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (s, e) =>
            {
                Logger.LogError("Необработанное исключение в потоке UI", e.Exception);
                MessageBox.Show($"Произошла ошибка: {e.Exception.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            };
            AppDomain.CurrentDomain.UnhandledException += (s, e) =>
                Logger.LogError("Критическая ошибка", e.ExceptionObject as Exception);

            ApplicationConfiguration.Initialize();

            var dataService = new DataService();
            if (!dataService.HasData())
                dataService.InitializeSampleData();

            using var login = new LoginForm(dataService);
            if (login.ShowDialog() == DialogResult.OK)
                Application.Run(new MainForm(dataService, login.AuthController));
        }
    }
}
