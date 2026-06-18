using System.Text.RegularExpressions;
using NotesSync.Models;

namespace NotesSync.Services
{
    /// <summary>Проверка корректности данных моделей перед сохранением.</summary>
    public static class ValidationService
    {
        public static List<string> ValidateNote(Note note)
        {
            var errors = new List<string>();
            if (string.IsNullOrWhiteSpace(note.Title))
                errors.Add("Не указан заголовок заметки.");
            if (note.Title != null && note.Title.Length > 120)
                errors.Add("Заголовок не должен превышать 120 символов.");
            if (note.NotebookId <= 0)
                errors.Add("Не выбран блокнот.");
            return errors;
        }

        public static List<string> ValidateNotebook(Notebook notebook)
        {
            var errors = new List<string>();
            if (string.IsNullOrWhiteSpace(notebook.Name))
                errors.Add("Не указано название блокнота.");
            return errors;
        }

        public static bool IsValidEmail(string email)
            => string.IsNullOrWhiteSpace(email) || Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
    }
}
