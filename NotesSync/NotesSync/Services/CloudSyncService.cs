using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using NotesSync.Models;

namespace NotesSync.Services
{
    /// <summary>Результат операции синхронизации.</summary>
    public class SyncResult
    {
        public int Uploaded { get; set; }
        public int Downloaded { get; set; }
        public int Conflicts { get; set; }
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
    }

    /// <summary>
    /// Абстракция облачного хранилища. Позволяет заменить файловую эмуляцию
    /// реальным REST-сервисом без изменения логики синхронизации.
    /// </summary>
    public interface ICloudStorage
    {
        bool IsAvailable { get; }
        List<Note> Pull();
        void Push(List<Note> notes);
    }

    /// <summary>
    /// Эмуляция облачного хранилища на основе локального каталога Cloud.
    /// Имитирует удалённый сервер для учебного проекта.
    /// </summary>
    public class LocalFolderCloudStorage : ICloudStorage
    {
        private readonly string _cloudFile;
        private readonly JsonSerializerOptions _options;

        public LocalFolderCloudStorage()
        {
            var dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Cloud");
            Directory.CreateDirectory(dir);
            _cloudFile = Path.Combine(dir, "cloud_notes.json");
            _options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
                Converters = { new JsonStringEnumConverter() }
            };
        }

        public bool IsAvailable => true;

        public List<Note> Pull()
        {
            if (!File.Exists(_cloudFile)) return new List<Note>();
            var json = File.ReadAllText(_cloudFile);
            return JsonSerializer.Deserialize<List<Note>>(json, _options) ?? new List<Note>();
        }

        public void Push(List<Note> notes)
            => File.WriteAllText(_cloudFile, JsonSerializer.Serialize(notes, _options));
    }

    /// <summary>
    /// Сервис двусторонней синхронизации заметок с облаком. Является субъектом
    /// в паттерне «Наблюдатель»: уведомляет подписчиков о ходе и итогах синхронизации.
    /// </summary>
    public class CloudSyncService
    {
        private readonly ICloudStorage _storage;

        public event EventHandler<string> SyncProgress;
        public event EventHandler SyncCompleted;

        public ConnectionMode Mode { get; set; } = ConnectionMode.Online;
        public DateTime? LastSync { get; private set; }

        public CloudSyncService(ICloudStorage storage) => _storage = storage;

        public void ToggleMode()
        {
            Mode = Mode == ConnectionMode.Online ? ConnectionMode.Offline : ConnectionMode.Online;
            OnProgress($"Режим: {(Mode == ConnectionMode.Online ? "В сети" : "Автономно")}");
        }

        /// <summary>
        /// Выполняет двустороннюю синхронизацию: сравнивает локальные и облачные
        /// заметки по дате изменения (стратегия «выигрывает последняя запись») и
        /// помечает конфликты, когда обе стороны были изменены.
        /// </summary>
        public SyncResult Synchronize(List<Note> local)
        {
            if (Mode == ConnectionMode.Offline)
                return new SyncResult { Success = false, Message = "Нет подключения к облаку (автономный режим)." };

            if (!_storage.IsAvailable)
                return new SyncResult { Success = false, Message = "Облачное хранилище недоступно." };

            OnProgress("Получение данных из облака...");
            var remote = _storage.Pull();
            var remoteById = remote.ToDictionary(n => n.Id);
            var localById = local.ToDictionary(n => n.Id);

            var result = new SyncResult { Success = true };
            var merged = new List<Note>();
            var allIds = localById.Keys.Union(remoteById.Keys).ToHashSet();

            foreach (var id in allIds)
            {
                localById.TryGetValue(id, out var l);
                remoteById.TryGetValue(id, out var r);

                if (l != null && r == null)
                {
                    l.SyncStatus = SyncStatus.Synced;
                    merged.Add(l);
                    result.Uploaded++;
                }
                else if (l == null && r != null)
                {
                    r.SyncStatus = SyncStatus.Synced;
                    merged.Add(r);
                    result.Downloaded++;
                }
                else
                {
                    if (l.ModifiedDate > r.ModifiedDate)
                    {
                        l.SyncStatus = SyncStatus.Synced;
                        merged.Add(l);
                        result.Uploaded++;
                    }
                    else if (r.ModifiedDate > l.ModifiedDate)
                    {
                        if (l.SyncStatus == SyncStatus.Modified)
                            result.Conflicts++;
                        r.SyncStatus = SyncStatus.Synced;
                        merged.Add(r);
                        result.Downloaded++;
                    }
                    else
                    {
                        l.SyncStatus = SyncStatus.Synced;
                        merged.Add(l);
                    }
                }
            }

            OnProgress("Отправка данных в облако...");
            _storage.Push(merged);

            local.Clear();
            local.AddRange(merged.OrderBy(n => n.Id));

            LastSync = DateTime.Now;
            result.Message = $"Синхронизация завершена: отправлено {result.Uploaded}, " +
                             $"загружено {result.Downloaded}, конфликтов {result.Conflicts}.";
            OnProgress(result.Message);
            SyncCompleted?.Invoke(this, EventArgs.Empty);
            Logger.LogInfo(result.Message);
            return result;
        }

        private void OnProgress(string message) => SyncProgress?.Invoke(this, message);
    }
}
