namespace NotesSync.Models
{
    /// <summary>Цветовая метка заметки.</summary>
    public enum NoteColor
    {
        Default,
        Yellow,
        Green,
        Blue,
        Pink,
        Orange
    }

    /// <summary>Состояние синхронизации заметки с облаком.</summary>
    public enum SyncStatus
    {
        Synced,
        Modified,
        New,
        Conflict
    }

    /// <summary>Роль пользователя системы.</summary>
    public enum UserRole
    {
        Admin,
        User
    }

    /// <summary>Режим работы приложения по отношению к облаку.</summary>
    public enum ConnectionMode
    {
        Online,
        Offline
    }
}
