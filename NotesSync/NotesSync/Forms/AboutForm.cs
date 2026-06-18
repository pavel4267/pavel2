namespace NotesSync.Forms
{
    /// <summary>Окно «О программе».</summary>
    public class AboutForm : Form
    {
        public AboutForm()
        {
            Text = "О программе";
            ClientSize = new Size(460, 320);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.White;

            var title = new Label
            {
                Text = "Облачные заметки",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 120, 215),
                Location = new Point(20, 20),
                AutoSize = true
            };

            var info = new Label
            {
                Text =
                    "Версия 1.0\n\n" +
                    "Настольное приложение для ведения заметок с облачной\n" +
                    "синхронизацией. Разработано на C# / .NET (Windows Forms).\n\n" +
                    "Архитектура: Model-View-Controller (MVC), принципы SOLID.\n" +
                    "Паттерны: Наблюдатель, Стратегия, Фабрика, Снимок (Memento).\n\n" +
                    "Возможности:\n" +
                    "  • заметки и блокноты (категории), теги, закрепление;\n" +
                    "  • двусторонняя синхронизация с облаком, режимы онлайн/офлайн;\n" +
                    "  • авторизация пользователей (SHA-256);\n" +
                    "  • поиск и фильтрация заметок;\n" +
                    "  • отчёты в форматах PDF, Excel, CSV;\n" +
                    "  • отмена и повтор действий, автосохранение.",
                Location = new Point(22, 64),
                Size = new Size(420, 210),
                Font = new Font("Segoe UI", 9.5f)
            };

            var okButton = new Button
            {
                Text = "OK",
                DialogResult = DialogResult.OK,
                Size = new Size(100, 32),
                Location = new Point(340, 278)
            };
            AcceptButton = okButton;

            Controls.AddRange(new Control[] { title, info, okButton });
        }
    }
}
