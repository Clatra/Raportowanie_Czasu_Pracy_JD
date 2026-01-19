using Microsoft.Data.Sqlite;
using TimeReporting.Models;

namespace TimeReporting.Services;

public class TimeEntryService
{
    private readonly SqliteConnection _con;

    public TimeEntryService(SqliteConnection con) => _con = con;

    public void Add(TimeEntry e)
    {
        using var cmd = _con.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO time_entries(user_id, task_id, work_date, minutes, note)
            VALUES ($u, $t, $d, $m, $n)";
        cmd.Parameters.AddWithValue("$u", e.UserId);
        cmd.Parameters.AddWithValue("$t", e.TaskId);
        cmd.Parameters.AddWithValue("$d", e.WorkDate);
        cmd.Parameters.AddWithValue("$m", e.Minutes);
        cmd.Parameters.AddWithValue("$n", (object?)e.Note ?? DBNull.Value);
        cmd.ExecuteNonQuery();
    }

    public List<TimeEntryView> GetLatest(int limit)
    {
        var result = new List<TimeEntryView>();
        using var cmd = _con.CreateCommand();
        cmd.CommandText = @"
            SELECT
              te.id, te.user_id, te.task_id, te.work_date, te.minutes, te.note,
              u.full_name,
              p.name AS project_name,
              t.name AS task_name
            FROM time_entries te
            JOIN users u ON u.id = te.user_id
            JOIN tasks t ON t.id = te.task_id
            JOIN projects p ON p.id = t.project_id
            ORDER BY te.work_date DESC, te.id DESC
            LIMIT $lim";
        cmd.Parameters.AddWithValue("$lim", limit);

        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            result.Add(new TimeEntryView
            {
                Id = r.GetInt32(0),
                UserId = r.GetInt32(1),
                TaskId = r.GetInt32(2),
                WorkDate = r.GetString(3),
                Minutes = r.GetInt32(4),
                Note = r.IsDBNull(5) ? null : r.GetString(5),
                UserName = r.GetString(6),
                ProjectName = r.GetString(7),
                TaskName = r.GetString(8)
            });
        }
        return result;
    }

    public TimeEntryView? GetById(int id)
    {
        using var cmd = _con.CreateCommand();
        cmd.CommandText = @"
            SELECT
              te.id, te.user_id, te.task_id, te.work_date, te.minutes, te.note,
              u.full_name,
              p.name AS project_name,
              t.name AS task_name
            FROM time_entries te
            JOIN users u ON u.id = te.user_id
            JOIN tasks t ON t.id = te.task_id
            JOIN projects p ON p.id = t.project_id
            WHERE te.id=$id";
        cmd.Parameters.AddWithValue("$id", id);

        using var r = cmd.ExecuteReader();
        if (!r.Read()) return null;

        return new TimeEntryView
        {
            Id = r.GetInt32(0),
            UserId = r.GetInt32(1),
            TaskId = r.GetInt32(2),
            WorkDate = r.GetString(3),
            Minutes = r.GetInt32(4),
            Note = r.IsDBNull(5) ? null : r.GetString(5),
            UserName = r.GetString(6),
            ProjectName = r.GetString(7),
            TaskName = r.GetString(8)
        };
    }

    public void Update(TimeEntry e)
    {
        using var cmd = _con.CreateCommand();
        cmd.CommandText = @"
            UPDATE time_entries
            SET user_id=$u, task_id=$t, work_date=$d, minutes=$m, note=$n
            WHERE id=$id";
        cmd.Parameters.AddWithValue("$id", e.Id);
        cmd.Parameters.AddWithValue("$u", e.UserId);
        cmd.Parameters.AddWithValue("$t", e.TaskId);
        cmd.Parameters.AddWithValue("$d", e.WorkDate);
        cmd.Parameters.AddWithValue("$m", e.Minutes);
        cmd.Parameters.AddWithValue("$n", (object?)e.Note ?? DBNull.Value);
        cmd.ExecuteNonQuery();
    }

    public bool Delete(int id)
    {
        using var cmd = _con.CreateCommand();
        cmd.CommandText = "DELETE FROM time_entries WHERE id=$id";
        cmd.Parameters.AddWithValue("$id", id);
        return cmd.ExecuteNonQuery() > 0;
    }
}
