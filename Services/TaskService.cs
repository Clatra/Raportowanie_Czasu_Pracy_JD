using Microsoft.Data.Sqlite;
using TimeReporting.Models;

namespace TimeReporting.Services;

public class TaskService
{
    private readonly SqliteConnection _con;

    public TaskService(SqliteConnection con) => _con = con;

    public void Add(TaskItem t)
    {
        using var cmd = _con.CreateCommand();
        cmd.CommandText = "INSERT INTO tasks(project_id, name, description, is_active) VALUES ($p, $n, $d, $a)";
        cmd.Parameters.AddWithValue("$p", t.ProjectId);
        cmd.Parameters.AddWithValue("$n", t.Name);
        cmd.Parameters.AddWithValue("$d", (object?)t.Description ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$a", t.IsActive ? 1 : 0);
        cmd.ExecuteNonQuery();
    }

    public TaskItem? GetById(int id)
    {
        using var cmd = _con.CreateCommand();
        cmd.CommandText = "SELECT id, project_id, name, description, is_active FROM tasks WHERE id=$id";
        cmd.Parameters.AddWithValue("$id", id);
        using var r = cmd.ExecuteReader();
        if (!r.Read()) return null;

        return new TaskItem
        {
            Id = r.GetInt32(0),
            ProjectId = r.GetInt32(1),
            Name = r.GetString(2),
            Description = r.IsDBNull(3) ? null : r.GetString(3),
            IsActive = r.GetInt32(4) == 1
        };
    }

    public List<string[]> GetAllForList()
    {
        var rows = new List<string[]>();
        using var cmd = _con.CreateCommand();
        cmd.CommandText = @"
            SELECT t.id, p.name, t.name, COALESCE(t.description,''), t.is_active
            FROM tasks t
            JOIN projects p ON p.id = t.project_id
            ORDER BY p.name, t.name";
        using var r = cmd.ExecuteReader();

        while (r.Read())
        {
            rows.Add(new[]
            {
                r.GetInt32(0).ToString(),
                r.GetString(1),
                r.GetString(2),
                r.GetString(3),
                (r.GetInt32(4) == 1 ? "TAK" : "NIE")
            });
        }
        return rows;
    }

    public List<TaskPick> GetActiveTaskPicks()
    {
        var result = new List<TaskPick>();
        using var cmd = _con.CreateCommand();
        cmd.CommandText = @"
            SELECT t.id, p.name, t.name
            FROM tasks t
            JOIN projects p ON p.id = t.project_id
            WHERE t.is_active=1 AND p.is_active=1
            ORDER BY p.name, t.name";
        using var r = cmd.ExecuteReader();

        while (r.Read())
        {
            result.Add(new TaskPick
            {
                Id = r.GetInt32(0),
                Label = r.GetString(1) + " / " + r.GetString(2)
            });
        }
        return result;
    }

    public void Update(TaskItem t)
    {
        using var cmd = _con.CreateCommand();
        cmd.CommandText = @"
            UPDATE tasks
            SET project_id=$p, name=$n, description=$d, is_active=$a
            WHERE id=$id";
        cmd.Parameters.AddWithValue("$id", t.Id);
        cmd.Parameters.AddWithValue("$p", t.ProjectId);
        cmd.Parameters.AddWithValue("$n", t.Name);
        cmd.Parameters.AddWithValue("$d", (object?)t.Description ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$a", t.IsActive ? 1 : 0);
        cmd.ExecuteNonQuery();
    }

    public bool Delete(int id)
    {
        using var cmd = _con.CreateCommand();
        cmd.CommandText = "DELETE FROM tasks WHERE id=$id";
        cmd.Parameters.AddWithValue("$id", id);
        return cmd.ExecuteNonQuery() > 0;
    }
}
