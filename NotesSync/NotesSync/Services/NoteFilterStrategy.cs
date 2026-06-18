using NotesSync.Models;

namespace NotesSync.Services
{
    /// <summary>
    /// Паттерн «Стратегия». Каждый фильтр инкапсулирует один алгоритм отбора
    /// заметок; контекст <see cref="NoteFilterContext"/> комбинирует их.
    /// </summary>
    public interface INoteFilter
    {
        IEnumerable<Note> Filter(IEnumerable<Note> notes);
        string Description { get; }
    }

    /// <summary>Поиск по заголовку, содержимому и тегам.</summary>
    public class SearchTextFilter : INoteFilter
    {
        private readonly string _text;
        public SearchTextFilter(string text) => _text = (text ?? string.Empty).ToLowerInvariant();

        public IEnumerable<Note> Filter(IEnumerable<Note> notes)
        {
            if (string.IsNullOrWhiteSpace(_text)) return notes;
            return notes.Where(n =>
                n.Title.ToLowerInvariant().Contains(_text) ||
                n.Content.ToLowerInvariant().Contains(_text) ||
                n.Tags.ToLowerInvariant().Contains(_text));
        }

        public string Description => $"Поиск: \"{_text}\"";
    }

    /// <summary>Фильтр по блокноту.</summary>
    public class NotebookFilter : INoteFilter
    {
        private readonly int _notebookId;
        public NotebookFilter(int notebookId) => _notebookId = notebookId;

        public IEnumerable<Note> Filter(IEnumerable<Note> notes)
            => notes.Where(n => n.NotebookId == _notebookId);

        public string Description => "Блокнот";
    }

    /// <summary>Фильтр только закреплённых заметок.</summary>
    public class PinnedFilter : INoteFilter
    {
        public IEnumerable<Note> Filter(IEnumerable<Note> notes)
            => notes.Where(n => n.IsPinned);

        public string Description => "Только закреплённые";
    }

    /// <summary>Фильтр по архивному состоянию.</summary>
    public class ArchivedFilter : INoteFilter
    {
        private readonly bool _archived;
        public ArchivedFilter(bool archived) => _archived = archived;

        public IEnumerable<Note> Filter(IEnumerable<Note> notes)
            => notes.Where(n => n.IsArchived == _archived);

        public string Description => _archived ? "Архив" : "Активные";
    }

    /// <summary>Контекст стратегии: последовательно применяет набор фильтров.</summary>
    public class NoteFilterContext
    {
        private readonly List<INoteFilter> _filters = new();

        public void AddFilter(INoteFilter filter) => _filters.Add(filter);

        public void ClearFilters() => _filters.Clear();

        public IEnumerable<Note> ApplyFilters(IEnumerable<Note> notes)
        {
            var result = notes;
            foreach (var filter in _filters)
                result = filter.Filter(result);
            return result;
        }

        public string GetFilterDescription()
            => _filters.Count == 0 ? "Без фильтров" : string.Join(" + ", _filters.Select(f => f.Description));
    }
}
