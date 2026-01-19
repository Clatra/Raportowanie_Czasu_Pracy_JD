using Microsoft.Data.Sqlite;

namespace TimeReporting.Data;

public class DbInitializer
{
    private readonly SqliteConnection _con;

    public DbInitializer(SqliteConnection con)
    {
        _con = con;
    }

    public void EnsureCreated()
    {
        using var cmd = _con.CreateCommand();
        cmd.CommandText = @"
PRAGMA foreign_keys = ON;

CREATE TABLE IF NOT EXISTS users (
  id            INTEGER PRIMARY KEY AUTOINCREMENT,
  full_name     TEXT NOT NULL,
  email         TEXT UNIQUE,
  is_active     INTEGER NOT NULL DEFAULT 1
);

CREATE TABLE IF NOT EXISTS projects (
  id            INTEGER PRIMARY KEY AUTOINCREMENT,
  name          TEXT NOT NULL UNIQUE,
  description   TEXT,
  is_active     INTEGER NOT NULL DEFAULT 1
);

CREATE TABLE IF NOT EXISTS tasks (
  id            INTEGER PRIMARY KEY AUTOINCREMENT,
  project_id    INTEGER NOT NULL,
  name          TEXT NOT NULL,
  description   TEXT,
  is_active     INTEGER NOT NULL DEFAULT 1,
  FOREIGN KEY(project_id) REFERENCES projects(id) ON DELETE CASCADE,
  UNIQUE(project_id, name)
);

CREATE TABLE IF NOT EXISTS time_entries (
  id            INTEGER PRIMARY KEY AUTOINCREMENT,
  user_id       INTEGER NOT NULL,
  task_id       INTEGER NOT NULL,
  work_date     TEXT NOT NULL, -- YYYY-MM-DD
  minutes       INTEGER NOT NULL CHECK(minutes > 0 AND minutes <= 1440),
  note          TEXT,
  FOREIGN KEY(user_id) REFERENCES users(id) ON DELETE RESTRICT,
  FOREIGN KEY(task_id) REFERENCES tasks(id) ON DELETE RESTRICT
);

CREATE INDEX IF NOT EXISTS idx_te_user_date ON time_entries(user_id, work_date);
CREATE INDEX IF NOT EXISTS idx_te_task_date ON time_entries(task_id, work_date);
";
        cmd.ExecuteNonQuery();
    }
}
