using NotesSync.Models;
using NotesSync.Services;

namespace NotesSync.Forms
{
    /// <summary>Диалог создания и редактирования заметки.</summary>
    public class NoteForm : Form
    {
        private readonly TextBox _titleBox = new();
        private readonly TextBox _contentBox = new();
        private readonly ComboBox _notebookBox = new();
        private readonly TextBox _tagsBox = new();
        private readonly ComboBox _colorBox = new();
        private readonly CheckBox _pinnedCheck = new();
        private readonly CheckBox _archiveCheck = new();
        private readonly Note _note;

        public Note Note { get; private set; }

        public NoteForm(List<Notebook> notebooks, Note note = null)
        {
            _note = note;
            BuildUi(notebooks);
            if (note != null) Fill(note);
        }

        private void BuildUi(List<Notebook> notebooks)
        {
            Text = _note == null ? "Новая заметка" : "Изменение заметки";
            ClientSize = new Size(520, 480);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.White;

            int y = 16;
            AddLabel("Заголовок:", y);
            _titleBox.SetBounds(20, y + 20, 480, 27);
            y += 56;

            AddLabel("Блокнот:", y);
            _notebookBox.SetBounds(20, y + 20, 230, 27);
            _notebookBox.DropDownStyle = ComboBoxStyle.DropDownList;
            foreach (var nb in notebooks) _notebookBox.Items.Add(nb);
            if (_notebookBox.Items.Count > 0) _notebookBox.SelectedIndex = 0;

            var colorLabel = new Label { Text = "Цвет:", Location = new Point(270, y), AutoSize = true };
            _colorBox.SetBounds(270, y + 20, 230, 27);
            _colorBox.DropDownStyle = ComboBoxStyle.DropDownList;
            _colorBox.Items.AddRange(new object[] { "Обычный", "Жёлтый", "Зелёный", "Синий", "Розовый", "Оранжевый" });
            _colorBox.SelectedIndex = 0;
            Controls.Add(colorLabel);
            y += 56;

            AddLabel("Теги (через запятую):", y);
            _tagsBox.SetBounds(20, y + 20, 480, 27);
            y += 56;

            AddLabel("Содержание:", y);
            _contentBox.SetBounds(20, y + 20, 480, 160);
            _contentBox.Multiline = true;
            _contentBox.ScrollBars = ScrollBars.Vertical;
            y += 196;

            _pinnedCheck.Text = "Закрепить";
            _pinnedCheck.SetBounds(20, y, 120, 24);
            _archiveCheck.Text = "В архив";
            _archiveCheck.SetBounds(150, y, 120, 24);
            y += 36;

            var okButton = new Button { Text = "Сохранить" };
            okButton.SetBounds(280, y, 105, 34);
            okButton.BackColor = Color.FromArgb(0, 120, 215);
            okButton.ForeColor = Color.White;
            okButton.FlatStyle = FlatStyle.Flat;
            okButton.Click += OnSave;

            var cancelButton = new Button { Text = "Отмена", DialogResult = DialogResult.Cancel };
            cancelButton.SetBounds(395, y, 105, 34);

            AcceptButton = okButton;
            CancelButton = cancelButton;

            Controls.AddRange(new Control[]
            {
                _titleBox, _notebookBox, _colorBox, _tagsBox, _contentBox,
                _pinnedCheck, _archiveCheck, okButton, cancelButton
            });
        }

        private void AddLabel(string text, int y)
            => Controls.Add(new Label { Text = text, Location = new Point(20, y), AutoSize = true });

        private void Fill(Note note)
        {
            _titleBox.Text = note.Title;
            _contentBox.Text = note.Content;
            _tagsBox.Text = note.Tags;
            _colorBox.SelectedIndex = (int)note.Color;
            _pinnedCheck.Checked = note.IsPinned;
            _archiveCheck.Checked = note.IsArchived;
            for (int i = 0; i < _notebookBox.Items.Count; i++)
                if (_notebookBox.Items[i] is Notebook nb && nb.Id == note.NotebookId)
                    _notebookBox.SelectedIndex = i;
        }

        private void OnSave(object sender, EventArgs e)
        {
            var note = _note?.Clone() ?? new Note();
            note.Title = _titleBox.Text.Trim();
            note.Content = _contentBox.Text;
            note.Tags = _tagsBox.Text.Trim();
            note.Color = (NoteColor)_colorBox.SelectedIndex;
            note.IsPinned = _pinnedCheck.Checked;
            note.IsArchived = _archiveCheck.Checked;
            note.NotebookId = (_notebookBox.SelectedItem as Notebook)?.Id ?? 0;

            var errors = ValidationService.ValidateNote(note);
            if (errors.Any())
            {
                MessageBox.Show(string.Join("\n", errors), "Проверка данных",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Note = note;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
