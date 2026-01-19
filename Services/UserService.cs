using Microsoft.Data.Sqlite;
using TimeReporting.Models;

namespace TimeReporting.Services;

public class UserService
{
    private readonly SqliteConnection _con;

    public UserService(SqliteConnection con) => _con = con;

    public void Add(User u)
    {
        using var cmd = _con.CreateCommand();
        cmd.CommandText = "INSERT INTO users(full_name, email, is_active) VALUES ($n, $e, $a)";
        cmd.Parameters.AddWithValue("$n", u.FullName);
        cmd.Parameters.AddWithValue("$e", (object?)u.Email ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$a", u.IsActive ? 1 : 0);
        cmd.ExecuteNonQuery();
    }

    public List<User> GetAll()
    {
        var result = new List<User>();
        using var cmd = _con.CreateCommand();
        cmd.CommandText = "SELECT id, full_name, email, is_active FROM users ORDER BY id";
        using var r = cmd.ExecuteReader();

        while (r.Read())
        {
            result.Add(new User
            {
                Id = r.GetInt32(0),
                FullName = r.GetString(1),
                Email = r.IsDBNull(2) ? null : r.GetString(2),
                IsActive = r.GetInt32(3) == 1
            });
        }
        return result;
    }

    public User? GetById(int id)
    {
        using var cmd = _con.CreateCommand();
        cmd.CommandText = "SELECT id, full_name, email, is_active FROM users WHERE id=$id";
        cmd.Parameters.AddWithValue("$id", id);
        using var r = cmd.ExecuteReader();
        if (!r.Read()) return null;

        return new User
        {
            Id = r.GetInt32(0),
            FullName = r.GetString(1),
            Email = r.IsDBNull(2) ? null : r.GetString(2),
            IsActive = r.GetInt32(3) == 1
        };
    }

    public void Update(User u)
    {
        using var cmd = _con.CreateCommand();
        cmd.CommandText = "UPDATE users SET full_name=$n, email=$e, is_active=$a WHERE id=$id";
        cmd.Parameters.AddWithValue("$id", u.Id);
        cmd.Parameters.AddWithValue("$n", u.FullName);
        cmd.Parameters.AddWithValue("$e", (object?)u.Email ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$a", u.IsActive ? 1 : 0);
        cmd.ExecuteNonQuery();
    }

    public bool Delete(int id)
    {
        using var cmd = _con.CreateCommand();
        cmd.CommandText = "DELETE FROM users WHERE id=$id";
        cmd.Parameters.AddWithValue("$id", id);
        return cmd.ExecuteNonQuery() > 0;
    }
}
