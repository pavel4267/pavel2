using System.ComponentModel;
using NotesSync.Models;
using NotesSync.Services;

namespace NotesSync.Controllers
{
    /// <summary>
    /// Контроллер заметок. Реализует CRUD-операции и выступает субъектом в
    /// паттерне «Наблюдатель»: уведомляет представление через события.
    /// </summary>
    public class NoteController
    {
        private readonly BindingList<Note> _notes = new();
        private readonly DataService _dataService;
        private int _nextId = 1;

        public event EventHandler DataChanged;
        public event EventHandler<string> StatusChanged;

        public NoteController(DataService dataService)
        {
            _dataService = dataService;
            LoadData();
        }

        public BindingList<Note> Notes => _notes;

        private void LoadData()
        {
            var loaded = _dataService.LoadNotes();
            _notes.Clear();
            foreach (var note in loaded) _notes.Add(note);
            _nextId = _notes.Any() ? _notes.Max(n => n.Id) + 1 : 1;
        }

        public void AddNote(Note note)
        {
            note.Id = _nextId++;
            note.CreatedDate = DateTime.Now;
            note.ModifiedDate = DateTime.Now;
            note.SyncStatus = SyncStatus.New;
            _notes.Add(note);
            Save();
            OnStatusChanged($"Создана заметка: {note.Title}");
            OnDataChanged();
        }

        public void UpdateNote(Note note)
        {
            var index = _notes.ToList().FindIndex(n => n.Id == note.Id);
            if (index >= 0)
            {
                note.ModifiedDate = DateTime.Now;
                if (note.SyncStatus == SyncStatus.Synced) note.SyncStatus = SyncStatus.Modified;
                _notes[index] = note;
                Save();
                OnStatusChanged($"Изменена заметка: {note.Title}");
                OnDataChanged();
            }
        }

        public void DeleteNote(int id)
        {
            var note = _notes.FirstOrDefault(n => n.Id == id);
            if (note != null)
            {
                _notes.Remove(note);
                Save();
                OnStatusChanged($"Удалена заметка: {note.Title}");
                OnDataChanged();
            }
        }

        public void TogglePin(int id)
        {
            var note = GetById(id);
            if (note != null)
            {
                note.IsPinned = !note.IsPinned;
                note.ModifiedDate = DateTime.Now;
                if (note.SyncStatus == SyncStatus.Synced) note.SyncStatus = SyncStatus.Modified;
                Save();
                OnStatusChanged(note.IsPinned ? $"Закреплена: {note.Title}" : $"Откреплена: {note.Title}");
                OnDataChanged();
            }
        }

        public Note GetById(int id) => _notes.FirstOrDefault(n => n.Id == id);

        public List<Note> SearchNotes(string searchText, int? notebookId = null, bool pinnedOnly = false, bool archived = false)
        {
            var context = new NoteFilterContext();
            context.AddFilter(new ArchivedFilter(archived));
            if (!string.IsNullOrWhiteSpace(searchText)) context.AddFilter(new SearchTextFilter(searchText));
            if (notebookId.HasValue) context.AddFilter(new NotebookFilter(notebookId.Value));
            if (pinnedOnly) context.AddFilter(new PinnedFilter());
            return context.ApplyFilters(_notes)
                .OrderByDescending(n => n.IsPinned)
                .ThenByDescending(n => n.ModifiedDate)
                .ToList();
        }

        /// <summary>Полностью заменяет коллекцию (используется при отмене и синхронизации).</summary>
        public void ReplaceAll(IEnumerable<Note> notes)
        {
            _notes.Clear();
            foreach (var note in notes) _notes.Add(note);
            _nextId = _notes.Any() ? _notes.Max(n => n.Id) + 1 : 1;
            Save();
            OnDataChanged();
        }

        public void Save() => _dataService.SaveNotes(_notes.ToList());

        protected virtual void OnDataChanged() => DataChanged?.Invoke(this, EventArgs.Empty);
        protected virtual void OnStatusChanged(string message) => StatusChanged?.Invoke(this, message);
    }
}
