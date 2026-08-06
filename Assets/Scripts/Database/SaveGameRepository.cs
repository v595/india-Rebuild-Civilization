using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;

public class SaveGameRecord
{
    public int SaveId;
    public int PlayerId;
    public string SaveName;
    public string SaveType;
    public string SaveDate;
    public int GameYear;
    public string CurrentDate;
    public long PlayTimeSeconds;
}

// CRUD for save slots. Follow this pattern (open conn -> parameterized SqliteCommand
// -> transaction for multi-statement writes) when adding repositories for other tables.
public class SaveGameRepository
{
    private DatabaseManager Db => DatabaseManager.Instance;

    public int CreateSave(int playerId, string saveName, string saveType, int gameYear, string currentDate)
    {
        using SqliteConnection conn = Db.OpenConnection();
        using SqliteCommand cmd = conn.CreateCommand();
        cmd.CommandText = @"INSERT INTO SaveGames
            (Player_ID, Save_Name, Save_Type, Game_Year, Current_Date)
            VALUES (@playerId, @saveName, @saveType, @gameYear, @currentDate);
            SELECT last_insert_rowid();";
        cmd.Parameters.AddWithValue("@playerId", playerId);
        cmd.Parameters.AddWithValue("@saveName", saveName);
        cmd.Parameters.AddWithValue("@saveType", saveType);
        cmd.Parameters.AddWithValue("@gameYear", gameYear);
        cmd.Parameters.AddWithValue("@currentDate", currentDate);
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public List<SaveGameRecord> GetSavesForPlayer(int playerId)
    {
        var results = new List<SaveGameRecord>();
        using SqliteConnection conn = Db.OpenConnection();
        using SqliteCommand cmd = conn.CreateCommand();
        cmd.CommandText = @"SELECT Save_ID, Player_ID, Save_Name, Save_Type, Save_Date,
                                    Game_Year, Current_Date, Play_Time_Seconds
                             FROM SaveGames WHERE Player_ID = @playerId
                             ORDER BY Save_Date DESC;";
        cmd.Parameters.AddWithValue("@playerId", playerId);

        using SqliteDataReader reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            results.Add(new SaveGameRecord
            {
                SaveId = reader.GetInt32(0),
                PlayerId = reader.GetInt32(1),
                SaveName = reader.GetString(2),
                SaveType = reader.GetString(3),
                SaveDate = reader.GetString(4),
                GameYear = reader.GetInt32(5),
                CurrentDate = reader.GetString(6),
                PlayTimeSeconds = reader.GetInt64(7)
            });
        }
        return results;
    }

    public void DeleteSave(int saveId)
    {
        using SqliteConnection conn = Db.OpenConnection();
        Db.Execute(conn, "DELETE FROM SaveGames WHERE Save_ID = @id;", null, ("@id", saveId));
    }

    public string BackupSave()
    {
        return Db.Backup();
    }

    public void RestoreSave(string backupPath)
    {
        Db.RestoreFromBackup(backupPath);
    }

    public bool ValidateSave(int saveId)
    {
        if (!Db.CheckIntegrity()) return false;

        using SqliteConnection conn = Db.OpenConnection();
        using SqliteCommand cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*) FROM SaveGames WHERE Save_ID = @id;";
        cmd.Parameters.AddWithValue("@id", saveId);
        return Convert.ToInt32(cmd.ExecuteScalar()) == 1;
    }
}
