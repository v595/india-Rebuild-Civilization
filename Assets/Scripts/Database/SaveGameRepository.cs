using System.Collections.Generic;
using SQLite;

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

// CRUD for save slots. Follow this pattern (open conn -> parameterized Execute/Query
// -> BeginTransaction/Commit for multi-statement writes) when adding repositories for other tables.
public class SaveGameRepository
{
    private DatabaseManager Db => DatabaseManager.Instance;

    public int CreateSave(int playerId, string saveName, string saveType, int gameYear, string currentDate)
    {
        using SQLiteConnection conn = Db.OpenConnection();
        conn.Execute(@"INSERT INTO SaveGames
            (Player_ID, Save_Name, Save_Type, Game_Year, Current_Date)
            VALUES (?, ?, ?, ?, ?);",
            playerId, saveName, saveType, gameYear, currentDate);
        return conn.ExecuteScalar<int>("SELECT last_insert_rowid();");
    }

    public List<SaveGameRecord> GetSavesForPlayer(int playerId)
    {
        using SQLiteConnection conn = Db.OpenConnection();
        var rows = conn.Query<SaveGameRow>(@"SELECT Save_ID AS SaveIdValue, Player_ID AS PlayerIdValue, Save_Name AS SaveNameValue,
                                    Save_Type AS SaveTypeValue, Save_Date AS SaveDateValue,
                                    Game_Year AS GameYearValue, Current_Date AS CurrentDateValue, Play_Time_Seconds AS PlayTimeSecondsValue
                             FROM SaveGames WHERE Player_ID = ?
                             ORDER BY Save_Date DESC;", playerId);

        var results = new List<SaveGameRecord>();
        foreach (SaveGameRow row in rows)
        {
            results.Add(new SaveGameRecord
            {
                SaveId = row.SaveIdValue,
                PlayerId = row.PlayerIdValue,
                SaveName = row.SaveNameValue,
                SaveType = row.SaveTypeValue,
                SaveDate = row.SaveDateValue,
                GameYear = row.GameYearValue,
                CurrentDate = row.CurrentDateValue,
                PlayTimeSeconds = row.PlayTimeSecondsValue
            });
        }
        return results;
    }

    private class SaveGameRow
    {
        public int SaveIdValue { get; set; }
        public int PlayerIdValue { get; set; }
        public string SaveNameValue { get; set; }
        public string SaveTypeValue { get; set; }
        public string SaveDateValue { get; set; }
        public int GameYearValue { get; set; }
        public string CurrentDateValue { get; set; }
        public long PlayTimeSecondsValue { get; set; }
    }

    public void DeleteSave(int saveId)
    {
        using SQLiteConnection conn = Db.OpenConnection();
        conn.Execute("DELETE FROM SaveGames WHERE Save_ID = ?;", saveId);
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

        using SQLiteConnection conn = Db.OpenConnection();
        return conn.ExecuteScalar<int>("SELECT COUNT(*) FROM SaveGames WHERE Save_ID = ?;", saveId) == 1;
    }
}
