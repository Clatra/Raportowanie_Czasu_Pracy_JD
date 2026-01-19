using Microsoft.Data.Sqlite;
using TimeReporting.Models;

namespace TimeReporting.Services;

public class ReportsService
{
    private readonly SqliteConnection _con;

    public ReportsService(SqliteConnection con) => _con = con;

    public List<ReportRow> TotalByProject(string from, string to)
    {
        var result = new List<ReportRow>();

        using var cmd = _con.CreateCommand();
        cmd.CommandText = @"
            SELECT p.name, COALESCE(SUM(te.minutes), 0) AS total_minutes
            FROM projects p
            LEFT JOIN tasks t ON t.project_id = p.id
            LEFT JOIN time_entries te ON te.task_id = t.id AND te.work_date BETWEEN $from AND $to
            GROUP BY p.id, p.name
            ORDER BY total_minutes DESC, p.name";
        cmd.Parameters.AddWithValue("$from", from);
        cmd.Parameters.AddWithValue("$to", to);

        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            result.Add(new ReportRow
            {
                A = r.GetString(0),
                B = "",
                TotalMinutes = r.GetInt32(1)
            });
        }
        return result;
    }

    public List<ReportRow> TotalByUser(string from, string to)
    {
        var result = new List<ReportRow>();

        using var cmd = _con.CreateCommand();
        cmd.CommandText = @"
            SELECT u.full_name, COALESCE(SUM(te.minutes), 0) AS total_minutes
            FROM users u
            LEFT JOIN time_entries te ON te.user_id = u.id AND te.work_date BETWEEN $from AND $to
            GROUP BY u.id, u.full_name
            ORDER BY total_minutes DESC, u.full_name";
        cmd.Parameters.AddWithValue("$from", from);
        cmd.Parameters.AddWithValue("$to", to);

        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            result.Add(new ReportRow
            {
                A = r.GetString(0),
                B = "",
                TotalMinutes = r.GetInt32(1)
            });
        }
        return result;
    }

    public List<ReportRow> TotalByUserAndProject(string from, string to)
    {
        var result = new List<ReportRow>();

        using var cmd = _con.CreateCommand();
        cmd.CommandText = @"
            SELECT u.full_name, p.name, SUM(te.minutes) AS total_minutes
            FROM time_entries te
            JOIN users u ON u.id = te.user_id
            JOIN tasks t ON t.id = te.task_id
            JOIN projects p ON p.id = t.project_id
            WHERE te.work_date BETWEEN $from AND $to
            GROUP BY u.full_name, p.name
            ORDER BY u.full_name, total_minutes DESC";
        cmd.Parameters.AddWithValue("$from", from);
        cmd.Parameters.AddWithValue("$to", to);

        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            result.Add(new ReportRow
            {
                A = r.GetString(0),
                B = r.GetString(1),
                TotalMinutes = r.GetInt32(2)
            });
        }
        return result;
    }
}
