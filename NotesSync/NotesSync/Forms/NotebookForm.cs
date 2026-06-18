using NotesSync.Controllers;
using NotesSync.Models;
using NotesSync.Services;

namespace NotesSync.Forms
{
    /// <summary>Диалог управления блокнотами (создание, изменение, удаление).</summary>
    public class NotebookForm : Form
    {
        private readonly NotebookController _controller;
        private readonly ListBox _list = new();
        private readonly TextBox _nameBox = new();
        private readonly TextBox _descBox = new();

        public NotebookForm(NotebookController controller)
        {
            _controller = controller;
            BuildUi();
            RefreshList();
        }

        private void BuildUi()
        {
            Text = "Блокноты";
            ClientSize = new Size(520, 340);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.White;

            _list.SetBounds(16, 16, 230, 280);
            _list.Font = new Font("Segoe UI", 10);

            Controls.Add(new Label { Text = "Название:", Location = new Point(266, 20), AutoSize = true });
            _nameBox.SetBounds(266, 42, 234, 27);

            Controls.Add(new Label { Text = "Описание:", Location = new Point(266, 78), AutoSize = true });
            _descBox.SetBounds(266, 100, 234, 70);
            _descBox.Multiline = true;

            var addButton = new Button { Text = "Добавить" };
            addButton.SetBounds(266, 186, 113, 32);
            addButton.Click += (s, e) => AddNotebook();

            var updateButton = new Button { Text = "Изменить" };
            updateButton.SetBounds(387, 186, 113, 32);
            updateButton.Click += (s, e) => UpdateNotebook();

            var deleteButton = new Button { Text = "Удалить" };
            deleteButton.SetBounds(266, 224, 113, 32);
            deleteButton.Click += (s, e) => DeleteNotebook();

            var closeButton = new Button { Text = "Закрыть", DialogResult = DialogResult.OK };
            closeButton.SetBounds(387, 224, 113, 32);

            _list.SelectedIndexChanged += (s, e) =>
            {
                if (_list.SelectedItem is Notebook nb)
                {
                    _nameBox.Text = nb.Name;
                    _descBox.Text = nb.Description;
                }
            };

            CancelButton = closeButton;
            Controls.AddRange(new Control[]
            {
                _list, _nameBox, _descBox, addButton, updateButton, deleteButton, closeButton
            });
        }

        private void RefreshList()
        {
            _list.Items.Clear();
            foreach (var nb in _controller.Notebooks) _list.Items.Add(nb);
        }

        private void AddNotebook()
        {
            var nb = new Notebook { Name = _nameBox.Text.Trim(), Description = _descBox.Text.Trim() };
            var errors = ValidationService.ValidateNotebook(nb);
            if (errors.Any())
            {
                MessageBox.Show(string.Join("\n", errors), "Проверка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            _controller.AddNotebook(nb);
            RefreshList();
            _nameBox.Clear();
            _descBox.Clear();
        }

        private void UpdateNotebook()
        {
            if (_list.SelectedItem is not Notebook selected) return;
            var nb = selected.Clone();
            nb.Name = _nameBox.Text.Trim();
            nb.Description = _descBox.Text.Trim();
            var errors = ValidationService.ValidateNotebook(nb);
            if (errors.Any())
            {
                MessageBox.Show(string.Join("\n", errors), "Проверка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            _controller.UpdateNotebook(nb);
            RefreshList();
        }

        private void DeleteNotebook()
        {
            if (_list.SelectedItem is not Notebook selected) return;
            if (MessageBox.Show($"Удалить блокнот «{selected.Name}»?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _controller.DeleteNotebook(selected.Id);
                RefreshList();
            }
        }
    }
}
