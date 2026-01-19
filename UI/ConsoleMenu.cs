using System.Globalization;
using Microsoft.Data.Sqlite;
using TimeReporting.Models;
using TimeReporting.Services;

namespace TimeReporting.UI;

public class ConsoleMenu
{
    private readonly UserService _users;
    private readonly ProjectService _projects;
    private readonly TaskService _tasks;
    private readonly TimeEntryService _entries;
    private readonly ReportsService _reports;

    public ConsoleMenu(UserService users, ProjectService projects, TaskService tasks, TimeEntryService entries, ReportsService reports)
    {
        _users = users;
        _projects = projects;
        _tasks = tasks;
        _entries = entries;
        _reports = reports;
    }

    public void Run()
    {
        while (true)
        {
            Console.WriteLine("\n=== System raportowania czasu (SQLite) ===");
            Console.WriteLine("1) Użytkownicy (CRUD)");
            Console.WriteLine("2) Projekty (CRUD)");
            Console.WriteLine("3) Zadania (CRUD)");
            Console.WriteLine("4) Wpisy czasu (CRUD)");
            Console.WriteLine("5) Raporty");
            Console.WriteLine("0) Wyjście");

            var ch = ConsoleHelpers.Prompt("Wybór: ");
            switch (ch)
            {
                case "1": UsersMenu(); break;
                case "2": ProjectsMenu(); break;
                case "3": TasksMenu(); break;
                case "4": TimeEntriesMenu(); break;
                case "5": ReportsMenu(); break;
                case "0": return;
                default: Console.WriteLine("Nieznana opcja."); break;
            }
        }
    }

    private void UsersMenu()
    {
        while (true)
        {
            Console.WriteLine("\n--- Użytkownicy ---");
            Console.WriteLine("1) Dodaj");
            Console.WriteLine("2) Lista");
            Console.WriteLine("3) Edytuj");
            Console.WriteLine("4) Usuń");
            Console.WriteLine("0) Wróć");

            var ch = ConsoleHelpers.Prompt("Wybór: ");
            if (ch == "0") return;

            try
            {
                if (ch == "1")
                {
                    var u = new User
                    {
                        FullName = ConsoleHelpers.ReadRequired("Imię i nazwisko: "),
                        Email = ConsoleHelpers.ReadOptional("Email (opcjonalnie): "),
                        IsActive = true
                    };
                    _users.Add(u);
                    Console.WriteLine("Dodano.");
                }
                else if (ch == "2")
                {
                    var list = _users.GetAll();
                    var rows = list.Select(x => new[] { x.Id.ToString(), x.FullName, x.Email ?? "", x.IsActive ? "TAK" : "NIE" }).ToList();
                    ConsoleHelpers.PrintTable(new[] { "ID", "Nazwa", "Email", "Aktywny" }, rows);
                }
                else if (ch == "3")
                {
                    int id = ConsoleHelpers.ReadInt("ID użytkownika: ", 1, int.MaxValue);
                    var u = _users.GetById(id);
                    if (u == null) { Console.WriteLine("Nie znaleziono."); continue; }

                    Console.WriteLine($"Aktualnie: {u.FullName} | {u.Email} | {(u.IsActive ? "TAK" : "NIE")}");

                    var name = ConsoleHelpers.Prompt("Nowa nazwa (ENTER=bez zmian): ").Trim();
                    if (!string.IsNullOrWhiteSpace(name)) u.FullName = name;

                    u.Email = ConsoleHelpers.ReadOptionalEdit("Nowy email (ENTER=bez zmian, '-'=usuń): ", u.Email);
                    u.IsActive = ConsoleHelpers.ReadYesNo("Aktywny? (t/n, ENTER=bez zmian): ", u.IsActive);

                    _users.Update(u);
                    Console.WriteLine("Zapisano.");
                }
                else if (ch == "4")
                {
                    int id = ConsoleHelpers.ReadInt("ID użytkownika do usunięcia: ", 1, int.MaxValue);
                    bool ok = _users.Delete(id);
                    Console.WriteLine(ok ? "Usunięto." : "Nie znaleziono.");
                }
                else Console.WriteLine("Nieznana opcja.");
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
            {
                Console.WriteLine("Błąd bazy: constraint (np. unikalny email albo FK przy usuwaniu).");
            }
        }
    }

    private void ProjectsMenu()
    {
        while (true)
        {
            Console.WriteLine("\n--- Projekty ---");
            Console.WriteLine("1) Dodaj");
            Console.WriteLine("2) Lista");
            Console.WriteLine("3) Edytuj");
            Console.WriteLine("4) Usuń");
            Console.WriteLine("0) Wróć");

            var ch = ConsoleHelpers.Prompt("Wybór: ");
            if (ch == "0") return;

            try
            {
                if (ch == "1")
                {
                    var p = new Project
                    {
                        Name = ConsoleHelpers.ReadRequired("Nazwa projektu: "),
                        Description = ConsoleHelpers.ReadOptional("Opis (opcjonalnie): "),
                        IsActive = true
                    };
                    _projects.Add(p);
                    Console.WriteLine("Dodano.");
                }
                else if (ch == "2")
                {
                    var list = _projects.GetAll();
                    var rows = list.Select(x => new[] { x.Id.ToString(), x.Name, x.Description ?? "", x.IsActive ? "TAK" : "NIE" }).ToList();
                    ConsoleHelpers.PrintTable(new[] { "ID", "Projekt", "Opis", "Aktywny" }, rows);
                }
                else if (ch == "3")
                {
                    int id = ConsoleHelpers.ReadInt("ID projektu: ", 1, int.MaxValue);
                    var p = _projects.GetById(id);
                    if (p == null) { Console.WriteLine("Nie znaleziono."); continue; }

                    Console.WriteLine($"Aktualnie: {p.Name} | {p.Description} | {(p.IsActive ? "TAK" : "NIE")}");

                    var name = ConsoleHelpers.Prompt("Nowa nazwa (ENTER=bez zmian): ").Trim();
                    if (!string.IsNullOrWhiteSpace(name)) p.Name = name;

                    p.Description = ConsoleHelpers.ReadOptionalEdit("Nowy opis (ENTER=bez zmian, '-'=usuń): ", p.Description);
                    p.IsActive = ConsoleHelpers.ReadYesNo("Aktywny? (t/n, ENTER=bez zmian): ", p.IsActive);

                    _projects.Update(p);
                    Console.WriteLine("Zapisano.");
                }
                else if (ch == "4")
                {
                    int id = ConsoleHelpers.ReadInt("ID projektu do usunięcia: ", 1, int.MaxValue);
                    bool ok = _projects.Delete(id);
                    Console.WriteLine(ok ? "Usunięto." : "Nie znaleziono.");
                }
                else Console.WriteLine("Nieznana opcja.");
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
            {
                Console.WriteLine("Błąd bazy: constraint (np. unikalna nazwa projektu albo FK przy usuwaniu).");
            }
        }
    }

    private void TasksMenu()
    {
        while (true)
        {
            Console.WriteLine("\n--- Zadania ---");
            Console.WriteLine("1) Dodaj");
            Console.WriteLine("2) Lista");
            Console.WriteLine("3) Edytuj");
            Console.WriteLine("4) Usuń");
            Console.WriteLine("0) Wróć");

            var ch = ConsoleHelpers.Prompt("Wybór: ");
            if (ch == "0") return;

            try
            {
                if (ch == "1")
                {
                    var projectId = PickProjectId();
                    if (projectId == null) continue;

                    var t = new TaskItem
                    {
                        ProjectId = projectId.Value,
                        Name = ConsoleHelpers.ReadRequired("Nazwa zadania: "),
                        Description = ConsoleHelpers.ReadOptional("Opis (opcjonalnie): "),
                        IsActive = true
                    };

                    _tasks.Add(t);
                    Console.WriteLine("Dodano.");
                }
                else if (ch == "2")
                {
                    var rows = _tasks.GetAllForList();
                    ConsoleHelpers.PrintTable(new[] { "TaskID", "Projekt", "Zadanie", "Opis", "Aktywne" }, rows);
                }
                else if (ch == "3")
                {
                    int id = ConsoleHelpers.ReadInt("ID zadania: ", 1, int.MaxValue);
                    var t = _tasks.GetById(id);
                    if (t == null) { Console.WriteLine("Nie znaleziono."); continue; }

                    Console.WriteLine($"Aktualnie: ProjectId={t.ProjectId} | {t.Name} | {t.Description} | {(t.IsActive ? "TAK" : "NIE")}");

                    bool changeProject = ConsoleHelpers.ReadYesNo("Zmienić projekt? (t/n): ", false);
                    if (changeProject)
                    {
                        var projectId = PickProjectId();
                        if (projectId == null) continue;
                        t.ProjectId = projectId.Value;
                    }

                    var name = ConsoleHelpers.Prompt("Nowa nazwa (ENTER=bez zmian): ").Trim();
                    if (!string.IsNullOrWhiteSpace(name)) t.Name = name;

                    t.Description = ConsoleHelpers.ReadOptionalEdit("Nowy opis (ENTER=bez zmian, '-'=usuń): ", t.Description);
                    t.IsActive = ConsoleHelpers.ReadYesNo("Aktywne? (t/n, ENTER=bez zmian): ", t.IsActive);

                    _tasks.Update(t);
                    Console.WriteLine("Zapisano.");
                }
                else if (ch == "4")
                {
                    int id = ConsoleHelpers.ReadInt("ID zadania do usunięcia: ", 1, int.MaxValue);
                    bool ok = _tasks.Delete(id);
                    Console.WriteLine(ok ? "Usunięto." : "Nie znaleziono.");
                }
                else Console.WriteLine("Nieznana opcja.");
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
            {
                Console.WriteLine("Błąd bazy: constraint (np. unikalna nazwa zadania w projekcie albo FK przy usuwaniu).");
            }
        }
    }

    private void TimeEntriesMenu()
    {
        while (true)
        {
            Console.WriteLine("\n--- Wpisy czasu ---");
            Console.WriteLine("1) Dodaj");
            Console.WriteLine("2) Lista (ostatnie 50)");
            Console.WriteLine("3) Edytuj");
            Console.WriteLine("4) Usuń");
            Console.WriteLine("0) Wróć");

            var ch = ConsoleHelpers.Prompt("Wybór: ");
            if (ch == "0") return;

            try
            {
                if (ch == "1")
                {
                    var userId = PickUserId();
                    if (userId == null) continue;

                    var taskId = PickTaskId();
                    if (taskId == null) continue;

                    var e = new TimeEntry
                    {
                        UserId = userId.Value,
                        TaskId = taskId.Value,
                        WorkDate = ConsoleHelpers.ReadDateIso("Data (YYYY-MM-DD): "),
                        Minutes = ConsoleHelpers.ReadInt("Minuty (1..1440): ", 1, 1440),
                        Note = ConsoleHelpers.ReadOptional("Opis (opcjonalnie): ")
                    };

                    _entries.Add(e);
                    Console.WriteLine("Dodano.");
                }
                else if (ch == "2")
                {
                    var list = _entries.GetLatest(50);
                    var rows = list.Select(x => new[]
                    {
                        x.Id.ToString(),
                        x.WorkDate,
                        x.UserName,
                        x.ProjectName,
                        x.TaskName,
                        x.Minutes.ToString(),
                        x.Note ?? ""
                    }).ToList();

                    ConsoleHelpers.PrintTable(new[] { "ID", "Data", "Użytkownik", "Projekt", "Zadanie", "Min", "Opis" }, rows);
                }
                else if (ch == "3")
                {
                    int id = ConsoleHelpers.ReadInt("ID wpisu: ", 1, int.MaxValue);
                    var view = _entries.GetById(id);
                    if (view == null) { Console.WriteLine("Nie znaleziono."); continue; }

                    Console.WriteLine($"Aktualnie: {view.WorkDate} | {view.UserName} | {view.ProjectName}/{view.TaskName} | {view.Minutes} | {view.Note}");

                    bool changeUser = ConsoleHelpers.ReadYesNo("Zmienić użytkownika? (t/n): ", false);
                    bool changeTask = ConsoleHelpers.ReadYesNo("Zmienić zadanie? (t/n): ", false);

                    int userId = view.UserId;
                    int taskId = view.TaskId;

                    if (changeUser)
                    {
                        var uid = PickUserId();
                        if (uid == null) continue;
                        userId = uid.Value;
                    }

                    if (changeTask)
                    {
                        var tid = PickTaskId();
                        if (tid == null) continue;
                        taskId = tid.Value;
                    }

                    string dateStr = ConsoleHelpers.Prompt("Nowa data (YYYY-MM-DD, ENTER=bez zmian): ").Trim();
                    string minutesStr = ConsoleHelpers.Prompt("Nowe minuty (ENTER=bez zmian): ").Trim();
                    string? note = ConsoleHelpers.ReadOptionalEdit("Nowy opis (ENTER=bez zmian, '-'=usuń): ", view.Note);

                    string workDate = view.WorkDate;
                    if (!string.IsNullOrWhiteSpace(dateStr))
                    {
                        if (!ConsoleHelpers.TryParseDateIso(dateStr, out var iso))
                        {
                            Console.WriteLine("Zły format daty.");
                            continue;
                        }
                        workDate = iso;
                    }

                    int minutes = view.Minutes;
                    if (!string.IsNullOrWhiteSpace(minutesStr))
                    {
                        if (!int.TryParse(minutesStr, out var m) || m < 1 || m > 1440)
                        {
                            Console.WriteLine("Minuty muszą być w zakresie 1..1440.");
                            continue;
                        }
                        minutes = m;
                    }

                    var e = new TimeEntry
                    {
                        Id = view.Id,
                        UserId = userId,
                        TaskId = taskId,
                        WorkDate = workDate,
                        Minutes = minutes,
                        Note = note
                    };

                    _entries.Update(e);
                    Console.WriteLine("Zapisano.");
                }
                else if (ch == "4")
                {
                    int id = ConsoleHelpers.ReadInt("ID wpisu do usunięcia: ", 1, int.MaxValue);
                    bool ok = _entries.Delete(id);
                    Console.WriteLine(ok ? "Usunięto." : "Nie znaleziono.");
                }
                else Console.WriteLine("Nieznana opcja.");
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
            {
                Console.WriteLine("Błąd bazy: constraint (np. FK).");
            }
        }
    }

    private void ReportsMenu()
    {
        while (true)
        {
            Console.WriteLine("\n--- Raporty ---");
            Console.WriteLine("1) Suma czasu na projekt (zakres dat)");
            Console.WriteLine("2) Suma czasu na użytkownika (zakres dat)");
            Console.WriteLine("3) Użytkownik x Projekt (zakres dat)");
            Console.WriteLine("0) Wróć");

            var ch = ConsoleHelpers.Prompt("Wybór: ");
            if (ch == "0") return;

            string from = ConsoleHelpers.ReadDateIso("Od (YYYY-MM-DD): ");
            string to = ConsoleHelpers.ReadDateIso("Do (YYYY-MM-DD): ");
            if (string.CompareOrdinal(from, to) > 0)
            {
                Console.WriteLine("Błędny zakres (Od > Do).");
                continue;
            }

            if (ch == "1")
            {
                var list = _reports.TotalByProject(from, to);
                var rows = list.Select(x => new[]
                {
                    x.A,
                    x.TotalMinutes.ToString(),
                    x.TotalHours.ToString("0.00", CultureInfo.InvariantCulture)
                }).ToList();

                ConsoleHelpers.PrintTable(new[] { "Projekt", "Minuty", "Godziny" }, rows);
            }
            else if (ch == "2")
            {
                var list = _reports.TotalByUser(from, to);
                var rows = list.Select(x => new[]
                {
                    x.A,
                    x.TotalMinutes.ToString(),
                    x.TotalHours.ToString("0.00", CultureInfo.InvariantCulture)
                }).ToList();

                ConsoleHelpers.PrintTable(new[] { "Użytkownik", "Minuty", "Godziny" }, rows);
            }
            else if (ch == "3")
            {
                var list = _reports.TotalByUserAndProject(from, to);
                var rows = list.Select(x => new[]
                {
                    x.A,
                    x.B,
                    x.TotalMinutes.ToString(),
                    x.TotalHours.ToString("0.00", CultureInfo.InvariantCulture)
                }).ToList();

                ConsoleHelpers.PrintTable(new[] { "Użytkownik", "Projekt", "Minuty", "Godziny" }, rows);
            }
            else Console.WriteLine("Nieznana opcja.");
        }
    }

    private int? PickUserId()
    {
        var users = _users.GetAll();
        var items = users.Select(u => (u.Id, $"{u.FullName} {(u.IsActive ? "" : "[NIEAKTYWNY]")}")).ToList();
        return ConsoleHelpers.PickId("Wybierz użytkownika:", items);
    }

    private int? PickProjectId()
    {
        var projects = _projects.GetAll();
        var items = projects.Select(p => (p.Id, $"{p.Name} {(p.IsActive ? "" : "[NIEAKTYWNY]")}")).ToList();
        return ConsoleHelpers.PickId("Wybierz projekt:", items);
    }

    private int? PickTaskId()
    {
        var tasks = _tasks.GetActiveTaskPicks();
        var items = tasks.Select(t => (t.Id, t.Label)).ToList();
        return ConsoleHelpers.PickId("Wybierz zadanie:", items);
    }
}
