using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using NotesSync.Models;

namespace NotesSync.Services
{
    /// <summary>
    /// Сервис локального хранения данных. Сериализует коллекции предметной
    /// области в JSON-файлы каталога Data.
    /// </summary>
    public class DataService
    {
        private readonly string _dataDir;
        private readonly JsonSerializerOptions _options;

        public DataService()
        {
            _dataDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
            Directory.CreateDirectory(_dataDir);

            _options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
                Converters = { new JsonStringEnumConverter() }
            };
        }

        public JsonSerializerOptions Options => _options;

        private string PathFor(string name) => Path.Combine(_dataDir, name);

        public bool HasData() => File.Exists(PathFor("notes.json"));

        public List<Note> LoadNotes() => Load<Note>("notes.json");
        public void SaveNotes(List<Note> notes) => Save("notes.json", notes);

        public List<Notebook> LoadNotebooks() => Load<Notebook>("notebooks.json");
        public void SaveNotebooks(List<Notebook> notebooks) => Save("notebooks.json", notebooks);

        public List<User> LoadUsers() => Load<User>("users.json");
        public void SaveUsers(List<User> users) => Save("users.json", users);

        private List<T> Load<T>(string fileName)
        {
            var path = PathFor(fileName);
            if (!File.Exists(path)) return new List<T>();

            try
            {
                var json = File.ReadAllText(path);
                return JsonSerializer.Deserialize<List<T>>(json, _options) ?? new List<T>();
            }
            catch (Exception ex)
            {
                Logger.LogError($"Ошибка чтения {fileName}", ex);
                return new List<T>();
            }
        }

        private void Save<T>(string fileName, List<T> items)
        {
            try
            {
                var json = JsonSerializer.Serialize(items, _options);
                File.WriteAllText(PathFor(fileName), json);
            }
            catch (Exception ex)
            {
                Logger.LogError($"Ошибка записи {fileName}", ex);
            }
        }

        /// <summary>Создаёт демонстрационный набор данных при первом запуске.</summary>
        public void InitializeSampleData()
        {
            var now = DateTime.Now;
            var notebooks = new List<Notebook>
            {
                new Notebook { Id = 1, Name = "Личное", Description = "Личные заметки и планы", Color = NoteColor.Blue, CreatedDate = now.AddMonths(-3) },
                new Notebook { Id = 2, Name = "Работа", Description = "Рабочие задачи и встречи", Color = NoteColor.Green, CreatedDate = now.AddMonths(-3) },
                new Notebook { Id = 3, Name = "Учёба", Description = "Конспекты и материалы", Color = NoteColor.Orange, CreatedDate = now.AddMonths(-2) },
                new Notebook { Id = 4, Name = "Идеи", Description = "Идеи проектов", Color = NoteColor.Pink, CreatedDate = now.AddMonths(-1) }
            };

            var notes = new List<Note>
            {
                new Note { Id = 1, Title = "Список покупок", Content = "Хлеб, молоко, яйца, кофе, фрукты. Не забыть про батарейки AA.", NotebookId = 1, NotebookName = "Личное", Tags = "покупки, дом", Color = NoteColor.Yellow, IsPinned = true, SyncStatus = SyncStatus.Synced, CreatedDate = now.AddDays(-10), ModifiedDate = now.AddDays(-2) },
                new Note { Id = 2, Title = "План на неделю", Content = "Пн — спортзал; Вт — встреча с командой; Ср — отчёт; Чт — врач; Пт — кино.", NotebookId = 1, NotebookName = "Личное", Tags = "планы", Color = NoteColor.Default, IsPinned = false, SyncStatus = SyncStatus.Synced, CreatedDate = now.AddDays(-9), ModifiedDate = now.AddDays(-5) },
                new Note { Id = 3, Title = "Совещание по проекту", Content = "Обсудить сроки релиза, распределить задачи, согласовать бюджет. Ответственный — Иванов.", NotebookId = 2, NotebookName = "Работа", Tags = "встреча, проект", Color = NoteColor.Green, IsPinned = true, SyncStatus = SyncStatus.Modified, CreatedDate = now.AddDays(-8), ModifiedDate = now.AddHours(-3) },
                new Note { Id = 4, Title = "Идеи для приложения", Content = "Добавить тёмную тему, push-уведомления, экспорт в PDF, синхронизацию между устройствами.", NotebookId = 4, NotebookName = "Идеи", Tags = "идеи, разработка", Color = NoteColor.Pink, IsPinned = false, SyncStatus = SyncStatus.Synced, CreatedDate = now.AddDays(-7), ModifiedDate = now.AddDays(-7) },
                new Note { Id = 5, Title = "Конспект: паттерны проектирования", Content = "Наблюдатель — оповещение подписчиков. Фабрика — создание объектов. Стратегия — взаимозаменяемые алгоритмы. Снимок — сохранение состояния.", NotebookId = 3, NotebookName = "Учёба", Tags = "паттерны, c#", Color = NoteColor.Orange, IsPinned = false, SyncStatus = SyncStatus.Synced, CreatedDate = now.AddDays(-6), ModifiedDate = now.AddDays(-4) },
                new Note { Id = 6, Title = "Книги к прочтению", Content = "Чистый код (Р. Мартин); Паттерны (GoF); Совершенный код (С. Макконнелл).", NotebookId = 3, NotebookName = "Учёба", Tags = "книги", Color = NoteColor.Default, IsPinned = false, SyncStatus = SyncStatus.New, CreatedDate = now.AddDays(-3), ModifiedDate = now.AddDays(-3) },
                new Note { Id = 7, Title = "Черновик письма", Content = "Здравствуйте! Высылаю отчёт по итогам практики. С уважением, ...", NotebookId = 2, NotebookName = "Работа", Tags = "письмо", Color = NoteColor.Default, IsPinned = false, IsArchived = true, SyncStatus = SyncStatus.Synced, CreatedDate = now.AddDays(-15), ModifiedDate = now.AddDays(-15) }
            };

            var users = new List<User>
            {
                new User { Id = 1, Login = "admin", PasswordHash = AuthService.HashPassword("admin"), Email = "admin@notes.local", Role = UserRole.Admin, CreatedAt = now },
                new User { Id = 2, Login = "user", PasswordHash = AuthService.HashPassword("123456"), Email = "user@notes.local", Role = UserRole.User, CreatedAt = now }
            };

            SaveNotebooks(notebooks);
            SaveNotes(notes);
            SaveUsers(users);
            Logger.LogInfo("Демонстрационные данные инициализированы.");
        }
    }
}
