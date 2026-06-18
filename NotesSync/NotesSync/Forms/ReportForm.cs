using System.Data;
using NotesSync.Controllers;
using NotesSync.Services;

namespace NotesSync.Forms
{
    /// <summary>Окно формирования отчётов (паттерн «Фабрика»).</summary>
    public class ReportForm : Form
    {
        private readonly NoteController _noteController;
        private readonly NotebookController _notebookController;
        private readonly ExportService _exportService;
        private readonly ComboBox _typeBox = new();
        private readonly ComboBox _formatBox = new();

        public ReportForm(NoteController noteController, NotebookController notebookController, ExportService exportService)
        {
            _noteController = noteController;
            _notebookController = notebookController;
            _exportService = exportService;
            BuildUi();
        }

        private void BuildUi()
        {
            Text = "Формирование отчёта";
            ClientSize = new Size(420, 230);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.White;

            Controls.Add(new Label { Text = "Тип отчёта:", Location = new Point(24, 24), AutoSize = true });
            _typeBox.SetBounds(24, 46, 372, 27);
            _typeBox.DropDownStyle = ComboBoxStyle.DropDownList;
            _typeBox.Items.AddRange(new object[]
            {
                "Все заметки", "Список блокнотов", "Состояние синхронизации"
            });
            _typeBox.SelectedIndex = 0;

            Controls.Add(new Label { Text = "Формат:", Location = new Point(24, 88), AutoSize = true });
            _formatBox.SetBounds(24, 110, 372, 27);
            _formatBox.DropDownStyle = ComboBoxStyle.DropDownList;
            foreach (var f in ReportFactory.GetAvailableFormats()) _formatBox.Items.Add(f);
            _formatBox.SelectedIndex = 0;

            var generateButton = new Button { Text = "Сформировать" };
            generateButton.SetBounds(180, 168, 105, 36);
            generateButton.BackColor = Color.FromArgb(0, 120, 215);
            generateButton.ForeColor = Color.White;
            generateButton.FlatStyle = FlatStyle.Flat;
            generateButton.Click += (s, e) => Generate();

            var cancelButton = new Button { Text = "Отмена", DialogResult = DialogResult.Cancel };
            cancelButton.SetBounds(291, 168, 105, 36);
            CancelButton = cancelButton;

            Controls.AddRange(new Control[] { _typeBox, _formatBox, generateButton, cancelButton });
        }

        private void Generate()
        {
            string format = _formatBox.SelectedItem.ToString();
            var report = ReportFactory.CreateReport(format);

            DataTable table;
            string title;
            switch (_typeBox.SelectedIndex)
            {
                case 1:
                    _notebookController.RecalculateCounts(_noteController.Notes);
                    table = _exportService.BuildNotebooksTable(_notebookController.Notebooks);
                    title = "Список блокнотов";
                    break;
                case 2:
                    table = _exportService.BuildSyncStatusTable(_noteController.Notes);
                    title = "Состояние синхронизации";
                    break;
                default:
                    table = _exportService.BuildNotesTable(_noteController.Notes);
                    title = "Список заметок";
                    break;
            }

            using var dialog = new SaveFileDialog
            {
                Filter = $"{report.Description}|*{report.FileExtension}",
                FileName = $"{title}_{DateTime.Now:yyyyMMdd}{report.FileExtension}"
            };
            if (dialog.ShowDialog() != DialogResult.OK) return;

            try
            {
                report.Generate(table, dialog.FileName, title);
                Logger.LogInfo($"Сформирован отчёт: {dialog.FileName}");
                if (MessageBox.Show("Отчёт сформирован. Открыть файл?", "Готово",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(dialog.FileName) { UseShellExecute = true });
                }
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                Logger.LogError("Ошибка формирования отчёта", ex);
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
