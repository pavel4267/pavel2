using System.ComponentModel;
using NotesSync.Models;
using NotesSync.Services;

namespace NotesSync.Controllers
{
    /// <summary>Контроллер блокнотов (категорий заметок).</summary>
    public class NotebookController
    {
        private readonly BindingList<Notebook> _notebooks = new();
        private readonly DataService _dataService;
        private int _nextId = 1;

        public event EventHandler DataChanged;
        public event EventHandler<string> StatusChanged;

        public NotebookController(DataService dataService)
        {
            _dataService = dataService;
            LoadData();
        }

        public BindingList<Notebook> Notebooks => _notebooks;

        private void LoadData()
        {
            var loaded = _dataService.LoadNotebooks();
            _notebooks.Clear();
            foreach (var nb in loaded) _notebooks.Add(nb);
            _nextId = _notebooks.Any() ? _notebooks.Max(n => n.Id) + 1 : 1;
        }

        public void AddNotebook(Notebook notebook)
        {
            notebook.Id = _nextId++;
            notebook.CreatedDate = DateTime.Now;
            _notebooks.Add(notebook);
            Save();
            OnStatusChanged($"Создан блокнот: {notebook.Name}");
            OnDataChanged();
        }

        public void UpdateNotebook(Notebook notebook)
        {
            var index = _notebooks.ToList().FindIndex(n => n.Id == notebook.Id);
            if (index >= 0)
            {
                _notebooks[index] = notebook;
                Save();
                OnStatusChanged($"Изменён блокнот: {notebook.Name}");
                OnDataChanged();
            }
        }

        public void DeleteNotebook(int id)
        {
            var nb = _notebooks.FirstOrDefault(n => n.Id == id);
            if (nb != null)
            {
                _notebooks.Remove(nb);
                Save();
                OnStatusChanged($"Удалён блокнот: {nb.Name}");
                OnDataChanged();
            }
        }

        public Notebook GetById(int id) => _notebooks.FirstOrDefault(n => n.Id == id);

        public void RecalculateCounts(IEnumerable<Note> notes)
        {
            foreach (var nb in _notebooks)
                nb.NoteCount = notes.Count(n => n.NotebookId == nb.Id && !n.IsArchived);
        }

        public void ReplaceAll(IEnumerable<Notebook> notebooks)
        {
            _notebooks.Clear();
            foreach (var nb in notebooks) _notebooks.Add(nb);
            _nextId = _notebooks.Any() ? _notebooks.Max(n => n.Id) + 1 : 1;
            Save();
            OnDataChanged();
        }

        public void Save() => _dataService.SaveNotebooks(_notebooks.ToList());

        protected virtual void OnDataChanged() => DataChanged?.Invoke(this, EventArgs.Empty);
        protected virtual void OnStatusChanged(string message) => StatusChanged?.Invoke(this, message);
    }
}
