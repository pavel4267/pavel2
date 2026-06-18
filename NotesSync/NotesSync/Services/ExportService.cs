using System.Data;
using NotesSync.Models;

namespace NotesSync.Services
{
    /// <summary>Формирует наборы данных (DataTable) для отчётов.</summary>
    public class ExportService
    {
        public DataTable BuildNotesTable(IEnumerable<Note> notes)
        {
            var table = new DataTable("Заметки");
            table.Columns.Add("№", typeof(int));
            table.Columns.Add("Заголовок");
            table.Columns.Add("Блокнот");
            table.Columns.Add("Теги");
            table.Columns.Add("Слов", typeof(int));
            table.Columns.Add("Закреплена");
            table.Columns.Add("Синхронизация");
            table.Columns.Add("Изменена");

            foreach (var n in notes)
                table.Rows.Add(n.Id, n.Title, n.NotebookName, n.Tags, n.WordCount,
                    n.IsPinned ? "Да" : "Нет", SyncText(n.SyncStatus), n.ModifiedDate.ToString("dd.MM.yyyy HH:mm"));
            return table;
        }

        public DataTable BuildNotebooksTable(IEnumerable<Notebook> notebooks)
        {
            var table = new DataTable("Блокноты");
            table.Columns.Add("№", typeof(int));
            table.Columns.Add("Название");
            table.Columns.Add("Описание");
            table.Columns.Add("Заметок", typeof(int));
            table.Columns.Add("Создан");

            foreach (var nb in notebooks)
                table.Rows.Add(nb.Id, nb.Name, nb.Description, nb.NoteCount, nb.CreatedDate.ToString("dd.MM.yyyy"));
            return table;
        }

        public DataTable BuildSyncStatusTable(IEnumerable<Note> notes)
        {
            var table = new DataTable("Состояние синхронизации");
            table.Columns.Add("Состояние");
            table.Columns.Add("Количество", typeof(int));

            foreach (var group in notes.GroupBy(n => n.SyncStatus))
                table.Rows.Add(SyncText(group.Key), group.Count());
            return table;
        }

        private static string SyncText(SyncStatus status) => status switch
        {
            SyncStatus.Synced => "Синхронизировано",
            SyncStatus.Modified => "Изменено",
            SyncStatus.New => "Новое",
            SyncStatus.Conflict => "Конфликт",
            _ => status.ToString()
        };
    }
}
