using NotesSync.Controllers;
using NotesSync.Models;
using NotesSync.Services;

namespace NotesSync.Forms
{
    /// <summary>Главное окно приложения «Облачные заметки».</summary>
    public class MainForm : Form
    {
        private readonly DataService _dataService;
        private readonly AuthController _authController;
        private readonly NoteController _noteController;
        private readonly NotebookController _notebookController;
        private readonly CloudSyncService _syncService;
        private readonly ExportService _exportService = new();
        private readonly UndoManager _undoManager;

        private readonly DataGridView _notesGrid = new();
        private readonly ListBox _notebooksList = new();
        private readonly TextBox _searchBox = new();
        private readonly CheckBox _pinnedCheck = new();
        private readonly CheckBox _archiveCheck = new();
        private readonly StatusStrip _statusStrip = new();
        private readonly ToolStripStatusLabel _statusLabel = new();
        private readonly ToolStripStatusLabel _syncLabel = new();
        private readonly ToolStripStatusLabel _modeLabel = new();
        private readonly System.Windows.Forms.Timer _autoSaveTimer = new();

        private ToolStripMenuItem _undoItem;
        private ToolStripMenuItem _redoItem;
        private bool _dirty;

        public MainForm(DataService dataService, AuthController authController)
        {
            _dataService = dataService;
            _authController = authController;
            _noteController = new NoteController(dataService);
            _notebookController = new NotebookController(dataService);
            _syncService = new CloudSyncService(new LocalFolderCloudStorage());
            _undoManager = new UndoManager(new NotesState(_noteController, _notebookController));

            BuildUi();
            WireEvents();
            RefreshNotebooks();
            RefreshNotes();
            UpdateUndoRedoState();
        }

        private void BuildUi()
        {
            Text = "Облачные заметки";
            ClientSize = new Size(1040, 660);
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(820, 520);

            BuildMenu();
            BuildToolbar();

            var split = new SplitContainer
            {
                Dock = DockStyle.Fill,
                SplitterDistance = 220,
                FixedPanel = FixedPanel.Panel1
            };

            var nbHeader = new Label
            {
                Text = "Блокноты",
                Dock = DockStyle.Top,
                Height = 28,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(8, 0, 0, 0),
                BackColor = Color.FromArgb(245, 245, 245)
            };
            _notebooksList.Dock = DockStyle.Fill;
            _notebooksList.Font = new Font("Segoe UI", 10);
            _notebooksList.SelectedIndexChanged += (s, e) => RefreshNotes();
            split.Panel1.Controls.Add(_notebooksList);
            split.Panel1.Controls.Add(nbHeader);

            ConfigureNotesGrid();
            split.Panel2.Controls.Add(_notesGrid);

            Controls.Add(split);

            BuildStatusBar();

            _autoSaveTimer.Interval = 30000;
            _autoSaveTimer.Tick += (s, e) => { if (_dirty) SaveAll(); };
            _autoSaveTimer.Start();

            FormClosing += (s, e) => { if (_dirty) SaveAll(); };
        }

        private void BuildMenu()
        {
            var menu = new MenuStrip();

            var fileMenu = new ToolStripMenuItem("Файл");
            fileMenu.DropDownItems.Add(new ToolStripMenuItem("Синхронизировать", null, (s, e) => Synchronize()) { ShortcutKeys = Keys.F5 });
            fileMenu.DropDownItems.Add(new ToolStripMenuItem("Сохранить", null, (s, e) => SaveAll()) { ShortcutKeys = Keys.Control | Keys.S });
            fileMenu.DropDownItems.Add(new ToolStripSeparator());
            fileMenu.DropDownItems.Add(new ToolStripMenuItem("Выход", null, (s, e) => Close()));

            var editMenu = new ToolStripMenuItem("Правка");
            _undoItem = new ToolStripMenuItem("Отменить", null, (s, e) => DoUndo()) { ShortcutKeys = Keys.Control | Keys.Z };
            _redoItem = new ToolStripMenuItem("Повторить", null, (s, e) => DoRedo()) { ShortcutKeys = Keys.Control | Keys.Y };
            editMenu.DropDownItems.Add(_undoItem);
            editMenu.DropDownItems.Add(_redoItem);

            var noteMenu = new ToolStripMenuItem("Заметка");
            noteMenu.DropDownItems.Add(new ToolStripMenuItem("Создать", null, (s, e) => AddNote()) { ShortcutKeys = Keys.Control | Keys.N });
            noteMenu.DropDownItems.Add(new ToolStripMenuItem("Изменить", null, (s, e) => EditNote()));
            noteMenu.DropDownItems.Add(new ToolStripMenuItem("Удалить", null, (s, e) => DeleteNote()));
            noteMenu.DropDownItems.Add(new ToolStripMenuItem("Закрепить/Открепить", null, (s, e) => TogglePin()));
            noteMenu.DropDownItems.Add(new ToolStripSeparator());
            noteMenu.DropDownItems.Add(new ToolStripMenuItem("Блокноты...", null, (s, e) => ManageNotebooks()));

            var reportMenu = new ToolStripMenuItem("Отчёты");
            reportMenu.DropDownItems.Add(new ToolStripMenuItem("Сформировать отчёт...", null, (s, e) => OpenReports()));
            reportMenu.DropDownItems.Add(new ToolStripMenuItem("Статистика", null, (s, e) => OpenStatistics()));

            var helpMenu = new ToolStripMenuItem("Справка");
            helpMenu.DropDownItems.Add(new ToolStripMenuItem("О программе", null, (s, e) => new AboutForm().ShowDialog()));

            menu.Items.AddRange(new ToolStripItem[] { fileMenu, editMenu, noteMenu, reportMenu, helpMenu });
            MainMenuStrip = menu;
            Controls.Add(menu);
        }

        private void BuildToolbar()
        {
            var toolbar = new ToolStrip { GripStyle = ToolStripGripStyle.Hidden };

            toolbar.Items.Add(new ToolStripButton("Создать", null, (s, e) => AddNote()));
            toolbar.Items.Add(new ToolStripButton("Изменить", null, (s, e) => EditNote()));
            toolbar.Items.Add(new ToolStripButton("Удалить", null, (s, e) => DeleteNote()));
            toolbar.Items.Add(new ToolStripButton("Закрепить", null, (s, e) => TogglePin()));
            toolbar.Items.Add(new ToolStripSeparator());
            toolbar.Items.Add(new ToolStripButton("Синхронизировать", null, (s, e) => Synchronize()));
            toolbar.Items.Add(new ToolStripSeparator());

            toolbar.Items.Add(new ToolStripLabel("Поиск:"));
            var host = new ToolStripControlHost(_searchBox) { AutoSize = false, Width = 200 };
            _searchBox.TextChanged += (s, e) => RefreshNotes();
            toolbar.Items.Add(host);

            _pinnedCheck.Text = "Закреплённые";
            _pinnedCheck.BackColor = Color.Transparent;
            _pinnedCheck.CheckedChanged += (s, e) => RefreshNotes();
            toolbar.Items.Add(new ToolStripControlHost(_pinnedCheck) { AutoSize = false, Width = 120 });

            _archiveCheck.Text = "Архив";
            _archiveCheck.BackColor = Color.Transparent;
            _archiveCheck.CheckedChanged += (s, e) => RefreshNotes();
            toolbar.Items.Add(new ToolStripControlHost(_archiveCheck) { AutoSize = false, Width = 80 });

            Controls.Add(toolbar);
        }

        private void ConfigureNotesGrid()
        {
            _notesGrid.Dock = DockStyle.Fill;
            _notesGrid.AllowUserToAddRows = false;
            _notesGrid.AllowUserToDeleteRows = false;
            _notesGrid.ReadOnly = true;
            _notesGrid.RowHeadersVisible = false;
            _notesGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _notesGrid.MultiSelect = false;
            _notesGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _notesGrid.BackgroundColor = Color.White;
            _notesGrid.BorderStyle = BorderStyle.None;
            _notesGrid.RowTemplate.Height = 30;
            _notesGrid.Font = new Font("Segoe UI", 10);
            _notesGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            _notesGrid.EnableHeadersVisualStyles = false;
            _notesGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
            _notesGrid.AutoGenerateColumns = false;

            _notesGrid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Title", HeaderText = "Заголовок", FillWeight = 28 });
            _notesGrid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Preview", HeaderText = "Содержание", FillWeight = 34 });
            _notesGrid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "NotebookName", HeaderText = "Блокнот", FillWeight = 12 });
            _notesGrid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Tags", HeaderText = "Теги", FillWeight = 12 });
            _notesGrid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "IsPinned", HeaderText = "Закр.", FillWeight = 6 });
            _notesGrid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "SyncStatus", HeaderText = "Синхр.", FillWeight = 10 });
            _notesGrid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ModifiedDate", HeaderText = "Изменена", FillWeight = 14 });

            _notesGrid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) EditNote(); };
            _notesGrid.CellFormatting += OnNotesGridFormatting;
        }

        private void OnNotesGridFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            var column = _notesGrid.Columns[e.ColumnIndex].DataPropertyName;
            if (column == "IsPinned" && e.Value is bool pinned)
                e.Value = pinned ? "★" : string.Empty;
            else if (column == "ModifiedDate" && e.Value is DateTime dt)
                e.Value = dt.ToString("dd.MM.yyyy HH:mm");
            else if (column == "SyncStatus" && e.Value is SyncStatus status)
            {
                e.Value = status switch
                {
                    SyncStatus.Synced => "✓ синхр.",
                    SyncStatus.Modified => "● изменено",
                    SyncStatus.New => "+ новое",
                    SyncStatus.Conflict => "⚠ конфликт",
                    _ => status.ToString()
                };
                e.CellStyle.ForeColor = status switch
                {
                    SyncStatus.Synced => Color.Green,
                    SyncStatus.Modified => Color.DarkOrange,
                    SyncStatus.New => Color.RoyalBlue,
                    SyncStatus.Conflict => Color.Red,
                    _ => Color.Black
                };
            }
        }

        private void BuildStatusBar()
        {
            _statusLabel.Spring = true;
            _statusLabel.TextAlign = ContentAlignment.MiddleLeft;
            _statusLabel.Text = $"Пользователь: {_authController.CurrentUser?.Login}";
            _modeLabel.Text = "● В сети";
            _modeLabel.ForeColor = Color.Green;
            _syncLabel.Text = "Синхронизация: —";
            _statusStrip.Items.AddRange(new ToolStripItem[] { _statusLabel, _modeLabel, _syncLabel });
            Controls.Add(_statusStrip);
        }

        private void WireEvents()
        {
            _noteController.DataChanged += (s, e) => { MarkDirty(); RefreshNotes(); RefreshNotebooks(); };
            _noteController.StatusChanged += (s, msg) => SetStatus(msg);
            _notebookController.DataChanged += (s, e) => { MarkDirty(); RefreshNotebooks(); };
            _notebookController.StatusChanged += (s, msg) => SetStatus(msg);
            _undoManager.StateChanged += (s, e) => UpdateUndoRedoState();
            _syncService.SyncProgress += (s, msg) => SetStatus(msg);
        }

        private void RefreshNotebooks()
        {
            _notebookController.RecalculateCounts(_noteController.Notes);
            var selectedId = (_notebooksList.SelectedItem as NotebookListItem)?.Id ?? 0;

            _notebooksList.BeginUpdate();
            _notebooksList.Items.Clear();
            _notebooksList.Items.Add(new NotebookListItem(0, $"Все заметки ({_noteController.Notes.Count(n => !n.IsArchived)})"));
            foreach (var nb in _notebookController.Notebooks)
                _notebooksList.Items.Add(new NotebookListItem(nb.Id, $"{nb.Name} ({nb.NoteCount})"));
            _notebooksList.EndUpdate();

            var restore = _notebooksList.Items.Cast<NotebookListItem>().ToList().FindIndex(i => i.Id == selectedId);
            _notebooksList.SelectedIndex = restore >= 0 ? restore : 0;
        }

        private void RefreshNotes()
        {
            int? notebookId = (_notebooksList.SelectedItem as NotebookListItem)?.Id;
            if (notebookId == 0) notebookId = null;

            var list = _noteController.SearchNotes(
                _searchBox.Text, notebookId, _pinnedCheck.Checked, _archiveCheck.Checked);
            _notesGrid.DataSource = new System.ComponentModel.BindingList<Note>(list);
            _statusLabel.Text = $"Пользователь: {_authController.CurrentUser?.Login}   |   Заметок: {list.Count}";
        }

        private Note SelectedNote()
            => _notesGrid.CurrentRow?.DataBoundItem as Note;

        private void AddNote()
        {
            if (_notebookController.Notebooks.Count == 0)
            {
                MessageBox.Show("Сначала создайте блокнот.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            using var form = new NoteForm(_notebookController.Notebooks.ToList());
            if (form.ShowDialog() == DialogResult.OK)
            {
                _undoManager.SaveState();
                var note = form.Note;
                note.NotebookName = _notebookController.GetById(note.NotebookId)?.Name ?? string.Empty;
                _noteController.AddNote(note);
            }
        }

        private void EditNote()
        {
            var note = SelectedNote();
            if (note == null) return;
            using var form = new NoteForm(_notebookController.Notebooks.ToList(), note.Clone());
            if (form.ShowDialog() == DialogResult.OK)
            {
                _undoManager.SaveState();
                var edited = form.Note;
                edited.NotebookName = _notebookController.GetById(edited.NotebookId)?.Name ?? string.Empty;
                _noteController.UpdateNote(edited);
            }
        }

        private void DeleteNote()
        {
            var note = SelectedNote();
            if (note == null) return;
            if (MessageBox.Show($"Удалить заметку «{note.Title}»?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _undoManager.SaveState();
                _noteController.DeleteNote(note.Id);
            }
        }

        private void TogglePin()
        {
            var note = SelectedNote();
            if (note == null) return;
            _undoManager.SaveState();
            _noteController.TogglePin(note.Id);
        }

        private void ManageNotebooks()
        {
            using var form = new NotebookForm(_notebookController);
            form.ShowDialog();
            RefreshNotebooks();
            RefreshNotes();
        }

        private void Synchronize()
        {
            using var form = new SyncForm(_syncService, _noteController);
            form.ShowDialog();
            _modeLabel.Text = _syncService.Mode == ConnectionMode.Online ? "● В сети" : "● Автономно";
            _modeLabel.ForeColor = _syncService.Mode == ConnectionMode.Online ? Color.Green : Color.Gray;
            if (_syncService.LastSync.HasValue)
                _syncLabel.Text = $"Синхронизация: {_syncService.LastSync:HH:mm:ss}";
            RefreshNotes();
            RefreshNotebooks();
        }

        private void OpenReports()
        {
            using var form = new ReportForm(_noteController, _notebookController, _exportService);
            form.ShowDialog();
        }

        private void OpenStatistics()
        {
            var form = new StatisticsForm(_noteController, _notebookController);
            form.Show();
        }

        private void DoUndo()
        {
            if (_undoManager.Undo()) SetStatus("Действие отменено.");
        }

        private void DoRedo()
        {
            if (_undoManager.Redo()) SetStatus("Действие повторено.");
        }

        private void UpdateUndoRedoState()
        {
            if (_undoItem != null) _undoItem.Enabled = _undoManager.CanUndo;
            if (_redoItem != null) _redoItem.Enabled = _undoManager.CanRedo;
        }

        private void MarkDirty() => _dirty = true;

        private void SaveAll()
        {
            _noteController.Save();
            _notebookController.Save();
            _dirty = false;
            SetStatus("Данные сохранены.");
        }

        private void SetStatus(string message)
            => _statusLabel.Text = $"{message}   |   {DateTime.Now:HH:mm:ss}";

        private sealed class NotebookListItem
        {
            public int Id { get; }
            private readonly string _text;
            public NotebookListItem(int id, string text) { Id = id; _text = text; }
            public override string ToString() => _text;
        }
    }
}
