using System.Text.Json.Serialization;

namespace NotesSync.Models
{
    /// <summary>Заметка пользователя.</summary>
    public class Note
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public int NotebookId { get; set; }
        public string Tags { get; set; } = string.Empty;
        public NoteColor Color { get; set; }
        public bool IsPinned { get; set; }
        public bool IsArchived { get; set; }
        public SyncStatus SyncStatus { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }

        public string NotebookName { get; set; } = string.Empty;

        [JsonIgnore]
        public string Preview => Content.Length <= 60 ? Content : Content.Substring(0, 60) + "…";

        [JsonIgnore]
        public int WordCount => string.IsNullOrWhiteSpace(Content)
            ? 0
            : Content.Split(new[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries).Length;

        public Note Clone() => (Note)MemberwiseClone();

        public override string ToString() => Title;
    }
}
