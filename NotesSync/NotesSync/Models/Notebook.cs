using System.Text.Json.Serialization;

namespace NotesSync.Models
{
    /// <summary>Блокнот (категория) для группировки заметок.</summary>
    public class Notebook
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public NoteColor Color { get; set; }
        public DateTime CreatedDate { get; set; }

        [JsonIgnore]
        public int NoteCount { get; set; }

        public Notebook Clone() => (Notebook)MemberwiseClone();

        public override string ToString() => Name;
    }
}
