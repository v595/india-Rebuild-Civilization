using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using SQLite;
using UnityEngine;

// Owns the single SQLite connection path, applies pending migrations,
// and provides low-level query helpers. Table-specific repositories
// (SaveGameRepository, etc.) sit on top of this.
public class DatabaseManager
{
    public static DatabaseManager Instance { get; private set; }

    public string DbPath { get; private set; }

    public static void Init()
    {
        if (Instance != null) return;
        Instance = new DatabaseManager();
        Instance.Setup();
    }

    private void Setup()
    {
        DbPath = Path.Combine(Application.persistentDataPath, "rebuild_india.db");
        using SQLiteConnection conn = OpenConnection();
        conn.Execute("PRAGMA journal_mode=WAL;");
        conn.Execute("PRAGMA synchronous=NORMAL;");
        EnsureSchemaVersionTable(conn);
        RunMigrations(conn);
    }

    // foreign_keys is a per-connection pragma (unlike journal_mode, it isn't persisted
    // in the database file), so every new connection needs it re-applied.
    public SQLiteConnection OpenConnection()
    {
        var conn = new SQLiteConnection(DbPath);
        conn.Execute("PRAGMA foreign_keys=ON;");
        return conn;
    }

    private void EnsureSchemaVersionTable(SQLiteConnection conn)
    {
        conn.Execute(@"CREATE TABLE IF NOT EXISTS SchemaVersion (
            Version INTEGER PRIMARY KEY,
            Applied_Date TEXT NOT NULL DEFAULT (datetime('now'))
        );");
    }

    private void RunMigrations(SQLiteConnection conn)
    {
        int currentVersion = GetCurrentVersion(conn);
        string migrationsDir = Path.Combine(Application.streamingAssetsPath, "Migrations");
        if (!Directory.Exists(migrationsDir)) return;

        var files = Directory.GetFiles(migrationsDir, "*.sql")
            .OrderBy(f => f)
            .ToList();

        foreach (string file in files)
        {
            int version = ParseVersion(Path.GetFileName(file));
            if (version <= currentVersion) continue;

            string sql = File.ReadAllText(file);
            conn.BeginTransaction();
            try
            {
                foreach (string statement in SplitStatements(sql))
                    conn.Execute(statement);

                conn.Execute("INSERT INTO SchemaVersion (Version) VALUES (?);", version);
                conn.Commit();
                Debug.Log($"[Database] Applied migration {version}: {Path.GetFileName(file)}");
            }
            catch (Exception e)
            {
                conn.Rollback();
                Debug.LogError($"[Database] Migration {version} failed, rolled back: {e.Message}");
                throw;
            }
        }
    }

    private int GetCurrentVersion(SQLiteConnection conn)
    {
        return conn.ExecuteScalar<int>("SELECT COALESCE(MAX(Version), 0) FROM SchemaVersion;");
    }

    private int ParseVersion(string fileName)
    {
        string prefix = fileName.Split('_')[0];
        return int.TryParse(prefix, out int v) ? v : 0;
    }

    // sqlite-net's Execute() only prepares a single statement per call, so multi-statement
    // migration scripts need splitting on top-level semicolons (ignoring ones inside string literals).
    public static IEnumerable<string> SplitStatements(string sql)
    {
        var statements = new List<string>();
        var current = new StringBuilder();
        bool inString = false;

        foreach (char c in sql)
        {
            current.Append(c);

            if (c == '\'') inString = !inString;
            else if (c == ';' && !inString)
            {
                string stmt = current.ToString().Trim();
                if (stmt.Length > 1) statements.Add(stmt);
                current.Clear();
            }
        }

        string tail = current.ToString().Trim();
        if (tail.Length > 0) statements.Add(tail);

        return statements;
    }

    public bool CheckIntegrity()
    {
        using SQLiteConnection conn = OpenConnection();
        return conn.ExecuteScalar<string>("PRAGMA integrity_check;") == "ok";
    }

    public string Backup(string suffix = null)
    {
        string stamp = suffix ?? DateTime.UtcNow.ToString("yyyyMMdd_HHmmss");
        string backupPath = Path.Combine(Application.persistentDataPath, $"backup_{stamp}.db");
        File.Copy(DbPath, backupPath, overwrite: true);
        return backupPath;
    }

    public void RestoreFromBackup(string backupPath)
    {
        if (!File.Exists(backupPath))
            throw new FileNotFoundException("Backup file not found", backupPath);

        Backup("pre_restore");
        File.Copy(backupPath, DbPath, overwrite: true);
    }
}
