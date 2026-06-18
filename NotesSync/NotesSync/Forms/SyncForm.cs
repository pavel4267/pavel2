using NotesSync.Controllers;
using NotesSync.Models;
using NotesSync.Services;

namespace NotesSync.Forms
{
    /// <summary>Окно облачной синхронизации заметок.</summary>
    public class SyncForm : Form
    {
        private readonly CloudSyncService _syncService;
        private readonly NoteController _noteController;
        private readonly Label _modeLabel = new();
        private readonly Label _lastSyncLabel = new();
        private readonly ListBox _log = new();
        private readonly Button _syncButton = new();
        private readonly Button _modeButton = new();

        public SyncForm(CloudSyncService syncService, NoteController noteController)
        {
            _syncService = syncService;
            _noteController = noteController;
            BuildUi();
            _syncService.SyncProgress += OnProgress;
            UpdateLabels();
        }

        private void BuildUi()
        {
            Text = "Облачная синхронизация";
            ClientSize = new Size(480, 380);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.White;

            var title = new Label
            {
                Text = "Синхронизация с облаком",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 120, 215),
                Location = new Point(20, 16),
                AutoSize = true
            };

            _modeLabel.Font = new Font("Segoe UI", 10);
            _modeLabel.SetBounds(20, 56, 440, 24);
            _lastSyncLabel.Font = new Font("Segoe UI", 10);
            _lastSyncLabel.SetBounds(20, 82, 440, 24);

            _syncButton.Text = "Синхронизировать сейчас";
            _syncButton.SetBounds(20, 116, 220, 38);
            _syncButton.BackColor = Color.FromArgb(0, 120, 215);
            _syncButton.ForeColor = Color.White;
            _syncButton.FlatStyle = FlatStyle.Flat;
            _syncButton.Click += (s, e) => RunSync();

            _modeButton.Text = "Переключить режим";
            _modeButton.SetBounds(250, 116, 210, 38);
            _modeButton.Click += (s, e) => { _syncService.ToggleMode(); UpdateLabels(); };

            Controls.Add(new Label { Text = "Журнал операций:", Location = new Point(20, 166), AutoSize = true });
            _log.SetBounds(20, 188, 440, 140);
            _log.Font = new Font("Consolas", 9);

            var closeButton = new Button { Text = "Закрыть", DialogResult = DialogResult.OK };
            closeButton.SetBounds(355, 336, 105, 32);
            CancelButton = closeButton;

            Controls.AddRange(new Control[]
            {
                title, _modeLabel, _lastSyncLabel, _syncButton, _modeButton, _log, closeButton
            });
        }

        private void RunSync()
        {
            _log.Items.Clear();
            var result = _syncService.Synchronize(_noteController.Notes.ToList());
            if (result.Success)
            {
                _noteController.ReplaceAll(_noteController.Notes.ToList());
                MessageBox.Show(result.Message, "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(result.Message, "Синхронизация", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            UpdateLabels();
        }

        private void OnProgress(object sender, string message)
        {
            _log.Items.Add($"{DateTime.Now:HH:mm:ss}  {message}");
            _log.TopIndex = _log.Items.Count - 1;
        }

        private void UpdateLabels()
        {
            var online = _syncService.Mode == ConnectionMode.Online;
            _modeLabel.Text = $"Режим: {(online ? "● В сети" : "● Автономно")}";
            _modeLabel.ForeColor = online ? Color.Green : Color.Gray;
            _lastSyncLabel.Text = _syncService.LastSync.HasValue
                ? $"Последняя синхронизация: {_syncService.LastSync:dd.MM.yyyy HH:mm:ss}"
                : "Последняя синхронизация: ещё не выполнялась";
            _syncButton.Enabled = online;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _syncService.SyncProgress -= OnProgress;
            base.OnFormClosed(e);
        }
    }
}
