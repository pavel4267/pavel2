namespace NotesSync.Models
{
    /// <summary>Учётная запись пользователя системы.</summary>
    public class User
    {
        public int Id { get; set; }
        public string Login { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public UserRole Role { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; }
        public DateTime? LastLogin { get; set; }
        public DateTime? LastSync { get; set; }

        public User Clone() => (User)MemberwiseClone();
    }
}
