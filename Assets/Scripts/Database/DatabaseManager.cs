using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Data.Sqlite;
using UnityEngine;

// Owns the single SQLite connection string, applies pending migrations,
// and provides low-level query helpers. Table-specific repositories
// (SaveGameRepository, etc.) sit on top of this.
public class DatabaseManager
{
    public static DatabaseManager Instance { get; private set; }

    public string DbPath { get; private set; }
    private string ConnectionString => $"Data Source={DbPath};Foreign Keys=True;";

    public static void Init()
    {
        if (Instance != null) return;
        Instance = new DatabaseManager();
        Instance.Setup();
    }

    private void Setup()
    {
        DbPath = Path.Combine(Application.persistentDataPath, "rebuild_india.db");
        using SqliteConnection conn = OpenConnection();
        ExecutePragmas(conn);
        EnsureSchemaVersionTable(conn);
        RunMigrations(conn);
    }

    public SqliteConnection OpenConnection()
    {
        var conn = new SqliteConnection(ConnectionString);
        conn.Open();
        return conn;
    }

    private void ExecutePragmas(SqliteConnection conn)
    {
        Execute(conn, "PRAGMA journal_mode=WAL;");
        Execute(conn, "PRAGMA foreign_keys=ON;");
        Execute(conn, "PRAGMA synchronous=NORMAL;");
    }

    private void EnsureSchemaVersionTable(SqliteConnection conn)
    {
        Execute(conn, @"CREATE TABLE IF NOT EXISTS SchemaVersion (
            Version INTEGER PRIMARY KEY,
            Applied_Date TEXT NOT NULL DEFAULT (datetime('now'))
        );");
    }

    private void RunMigrations(SqliteConnection conn)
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
            using SqliteTransaction tx = conn.BeginTransaction();
            try
            {
                Execute(conn, sql, tx);
                Execute(conn, "INSERT INTO SchemaVersion (Version) VALUES (@v);", tx,
                    ("@v", version));
                tx.Commit();
                Debug.Log($"[Database] Applied migration {version}: {Path.GetFileName(file)}");
            }
            catch (Exception e)
            {
                tx.Rollback();
                Debug.LogError($"[Database] Migration {version} failed, rolled back: {e.Message}");
                throw;
            }
        }
    }

    private int GetCurrentVersion(SqliteConnection conn)
    {
        using SqliteCommand cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT COALESCE(MAX(Version), 0) FROM SchemaVersion;";
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    private int ParseVersion(string fileName)
    {
        string prefix = fileName.Split('_')[0];
        return int.TryParse(prefix, out int v) ? v : 0;
    }

    public void Execute(SqliteConnection conn, string sql, SqliteTransaction tx = null, params (string, object)[] parameters)
    {
        using SqliteCommand cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        if (tx != null) cmd.Transaction = tx;
        foreach (var (name, value) in parameters)
            cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
        cmd.ExecuteNonQuery();
    }

    public bool CheckIntegrity()
    {
        using SqliteConnection conn = OpenConnection();
        using SqliteCommand cmd = conn.CreateCommand();
        cmd.CommandText = "PRAGMA integrity_check;";
        string result = cmd.ExecuteScalar()?.ToString();
        return result == "ok";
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
