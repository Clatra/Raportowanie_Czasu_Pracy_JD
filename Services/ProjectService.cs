using Microsoft.Data.Sqlite;
using TimeReporting.Models;

namespace TimeReporting.Services;

public class ProjectService
{
    private readonly SqliteConnection _con;

    public ProjectService(SqliteConnection con) => _con = con;

    public void Add(Project p)
    {
        using var cmd = _con.CreateCommand();
        cmd.CommandText = "INSERT INTO projects(name, description, is_active) VALUES ($n, $d, $a)";
        cmd.Parameters.AddWithValue("$n", p.Name);
        cmd.Parameters.AddWithValue("$d", (object?)p.Description ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$a", p.IsActive ? 1 : 0);
        cmd.ExecuteNonQuery();
    }

    public List<Project> GetAll()
    {
        var result = new List<Project>();
        using var cmd = _con.CreateCommand();
        cmd.CommandText = "SELECT id, name, description, is_active FROM projects ORDER BY id";
        using var r = cmd.ExecuteReader();

        while (r.Read())
        {
            result.Add(new Project
            {
                Id = r.GetInt32(0),
                Name = r.GetString(1),
                Description = r.IsDBNull(2) ? null : r.GetString(2),
                IsActive = r.GetInt32(3) == 1
            });
        }
        return result;
    }

    public Project? GetById(int id)
    {
        using var cmd = _con.CreateCommand();
        cmd.CommandText = "SELECT id, name, description, is_active FROM projects WHERE id=$id";
        cmd.Parameters.AddWithValue("$id", id);
        using var r = cmd.ExecuteReader();
        if (!r.Read()) return null;

        return new Project
        {
            Id = r.GetInt32(0),
            Name = r.GetString(1),
            Description = r.IsDBNull(2) ? null : r.GetString(2),
            IsActive = r.GetInt32(3) == 1
        };
    }

    public void Update(Project p)
    {
        using var cmd = _con.CreateCommand();
        cmd.CommandText = "UPDATE projects SET name=$n, description=$d, is_active=$a WHERE id=$id";
        cmd.Parameters.AddWithValue("$id", p.Id);
        cmd.Parameters.AddWithValue("$n", p.Name);
        cmd.Parameters.AddWithValue("$d", (object?)p.Description ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$a", p.IsActive ? 1 : 0);
        cmd.ExecuteNonQuery();
    }

    public bool Delete(int id)
    {
        using var cmd = _con.CreateCommand();
        cmd.CommandText = "DELETE FROM projects WHERE id=$id";
        cmd.Parameters.AddWithValue("$id", id);
        return cmd.ExecuteNonQuery() > 0;
    }
}
