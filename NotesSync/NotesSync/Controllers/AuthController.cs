using NotesSync.Models;
using NotesSync.Services;

namespace NotesSync.Controllers
{
    /// <summary>Контроллер авторизации пользователей.</summary>
    public class AuthController
    {
        private readonly DataService _dataService;
        private List<User> _users;

        public User CurrentUser { get; private set; }

        public AuthController(DataService dataService)
        {
            _dataService = dataService;
            _users = _dataService.LoadUsers();
        }

        public bool Login(string login, string password)
        {
            var user = _users.FirstOrDefault(u =>
                u.Login.Equals(login, StringComparison.OrdinalIgnoreCase) && u.IsActive);

            if (user == null || !AuthService.Verify(password, user.PasswordHash))
            {
                Logger.LogWarning($"Неудачная попытка входа: {login}");
                return false;
            }

            user.LastLogin = DateTime.Now;
            CurrentUser = user;
            _dataService.SaveUsers(_users);
            Logger.LogInfo($"Вход выполнен: {login} ({user.Role})");
            return true;
        }

        public void Logout()
        {
            if (CurrentUser != null) Logger.LogInfo($"Выход: {CurrentUser.Login}");
            CurrentUser = null;
        }

        public bool IsAdmin => CurrentUser?.Role == UserRole.Admin;
    }
}
