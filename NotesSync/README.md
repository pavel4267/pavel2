# Облачные заметки (NotesSync)

Настольное приложение для ведения заметок с облачной синхронизацией.
Итоговый проект по ПМ.02 (специальность 09.02.07).

## Технологии

- C# 12 / .NET 9 (Windows Forms)
- System.Text.Json — хранение данных
- QuestPDF — экспорт отчётов в PDF
- Архитектура MVC + принципы SOLID

## Паттерны проектирования

- **Наблюдатель** — события контроллеров и сервиса синхронизации обновляют интерфейс
- **Стратегия** — фильтрация заметок (`INoteFilter`, `NoteFilterContext`)
- **Фабрика** — генерация отчётов (`ReportFactory`: PDF / Excel / CSV)
- **Снимок (Memento)** — отмена и повтор действий (`UndoManager`, `NotesState`)

## Структура

```
NotesSync/
├─ Models/        — Note, Notebook, User, Enums
├─ Controllers/   — NoteController, NotebookController, AuthController
├─ Services/      — DataService, CloudSyncService, ReportFactory,
│                   NoteFilterStrategy, UndoManager, ExportService,
│                   ValidationService, AuthService, Logger
├─ Forms/         — LoginForm, MainForm, NoteForm, NotebookForm,
│                   SyncForm, ReportForm, StatisticsForm, AboutForm
└─ Program.cs
```

## Запуск

1. Открыть `NotesSync.sln` в Visual Studio 2022 (нагрузка «.NET Desktop Development»).
2. Нажать F5.

При первом запуске создаётся демонстрационный набор данных.

## Учётные записи

| Логин | Пароль | Роль |
|-------|--------|------|
| admin | admin | Администратор |
| user  | 123456 | Пользователь |

## Облачная синхронизация

Облако эмулируется каталогом `Cloud/` (файл `cloud_notes.json`).
Синхронизация двусторонняя: сравнение по дате изменения, разрешение
конфликтов по принципу «выигрывает последняя запись», поддержка режимов
онлайн/офлайн. Абстракция `ICloudStorage` позволяет заменить файловую
эмуляцию реальным REST-сервисом без изменения логики синхронизации.
