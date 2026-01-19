using Microsoft.Data.Sqlite;
using TimeReporting.Data;
using TimeReporting.Services;
using TimeReporting.UI;

namespace TimeReporting;

public class Program
{
    public static void Main()
    {
        string dbPath = Path.Combine(AppContext.BaseDirectory, "timereporting.db");

        var csb = new SqliteConnectionStringBuilder
        {
            DataSource = dbPath,
            ForeignKeys = true
        };

        using var con = new SqliteConnection(csb.ToString());
        con.Open();

        using (var cmd = con.CreateCommand())
        {
            cmd.CommandText = "PRAGMA foreign_keys = ON;";
            cmd.ExecuteNonQuery();
        }

        new DbInitializer(con).EnsureCreated();

        var menu = new ConsoleMenu(
            new UserService(con),
            new ProjectService(con),
            new TaskService(con),
            new TimeEntryService(con),
            new ReportsService(con)
        );

        menu.Run();
    }
}
