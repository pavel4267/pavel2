using NotesSync.Controllers;
using NotesSync.Models;

namespace NotesSync.Services
{
    /// <summary>
    /// Паттерн «Снимок» (Memento). Хранит копию состояния заметок и блокнотов
    /// на момент времени.
    /// </summary>
    public class NotesMemento
    {
        public List<Note> Notes { get; }
        public List<Notebook> Notebooks { get; }
        public DateTime Timestamp { get; }

        public NotesMemento(IEnumerable<Note> notes, IEnumerable<Notebook> notebooks)
        {
            Notes = notes.Select(n => n.Clone()).ToList();
            Notebooks = notebooks.Select(n => n.Clone()).ToList();
            Timestamp = DateTime.Now;
        }
    }

    /// <summary>Хранитель: создаёт и восстанавливает снимки состояния.</summary>
    public class NotesState
    {
        private readonly NoteController _noteController;
        private readonly NotebookController _notebookController;

        public NotesState(NoteController noteController, NotebookController notebookController)
        {
            _noteController = noteController;
            _notebookController = notebookController;
        }

        public NotesMemento Save()
            => new NotesMemento(_noteController.Notes, _notebookController.Notebooks);

        public void Restore(NotesMemento memento)
        {
            _noteController.ReplaceAll(memento.Notes);
            _notebookController.ReplaceAll(memento.Notebooks);
        }
    }

    /// <summary>Распорядитель: управляет стеками отмены и повтора.</summary>
    public class UndoManager
    {
        private readonly Stack<NotesMemento> _undo = new();
        private readonly Stack<NotesMemento> _redo = new();
        private readonly NotesState _state;
        private const int MaxStates = 50;

        public event EventHandler StateChanged;

        public UndoManager(NotesState state) => _state = state;

        public bool CanUndo => _undo.Count > 0;
        public bool CanRedo => _redo.Count > 0;

        public void SaveState()
        {
            _undo.Push(_state.Save());
            if (_undo.Count > MaxStates)
            {
                var items = _undo.ToArray();
                _undo.Clear();
                foreach (var item in items.Take(MaxStates).Reverse()) _undo.Push(item);
            }
            _redo.Clear();
            OnStateChanged();
        }

        public bool Undo()
        {
            if (_undo.Count == 0) return false;
            _redo.Push(_state.Save());
            _state.Restore(_undo.Pop());
            OnStateChanged();
            return true;
        }

        public bool Redo()
        {
            if (_redo.Count == 0) return false;
            _undo.Push(_state.Save());
            _state.Restore(_redo.Pop());
            OnStateChanged();
            return true;
        }

        public void Clear()
        {
            _undo.Clear();
            _redo.Clear();
            OnStateChanged();
        }

        private void OnStateChanged() => StateChanged?.Invoke(this, EventArgs.Empty);
    }
}
