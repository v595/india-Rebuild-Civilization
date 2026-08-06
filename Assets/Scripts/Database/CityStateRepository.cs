using System;
using Microsoft.Data.Sqlite;

public class CityStateSnapshot
{
    public int Population;
    public float Money;
    public float Materials;
    public float Food;
    public float Water;
    public float Electricity;
    public string DisasterStatus;
}

// Persists one city's state (population + resources) per save file.
// Follows the same connection/parameterized-query pattern as SaveGameRepository.
public class CityStateRepository
{
    private DatabaseManager Db => DatabaseManager.Instance;

    public void SaveState(int saveId, CityStateSnapshot snapshot)
    {
        using SqliteConnection conn = Db.OpenConnection();
        using SqliteTransaction tx = conn.BeginTransaction();

        int cityId = GetOrCreateCityId(conn, tx, saveId);

        using (SqliteCommand cmd = conn.CreateCommand())
        {
            cmd.Transaction = tx;
            cmd.CommandText = @"UPDATE Cities SET Population = @pop, Disaster_Status = @status WHERE City_ID = @cityId;";
            cmd.Parameters.AddWithValue("@pop", snapshot.Population);
            cmd.Parameters.AddWithValue("@status", snapshot.DisasterStatus ?? "None");
            cmd.Parameters.AddWithValue("@cityId", cityId);
            cmd.ExecuteNonQuery();
        }

        using (SqliteCommand cmd = conn.CreateCommand())
        {
            cmd.Transaction = tx;
            cmd.CommandText = @"INSERT INTO Resources (City_ID, Food, Water, Energy, Money, Steel)
                VALUES (@cityId, @food, @water, @energy, @money, @materials)
                ON CONFLICT(City_ID) DO UPDATE SET
                    Food = excluded.Food, Water = excluded.Water, Energy = excluded.Energy,
                    Money = excluded.Money, Steel = excluded.Steel;";
            cmd.Parameters.AddWithValue("@cityId", cityId);
            cmd.Parameters.AddWithValue("@food", snapshot.Food);
            cmd.Parameters.AddWithValue("@water", snapshot.Water);
            cmd.Parameters.AddWithValue("@energy", snapshot.Electricity);
            cmd.Parameters.AddWithValue("@money", snapshot.Money);
            cmd.Parameters.AddWithValue("@materials", snapshot.Materials);
            cmd.ExecuteNonQuery();
        }

        tx.Commit();
    }

    public CityStateSnapshot LoadState(int saveId)
    {
        using SqliteConnection conn = Db.OpenConnection();
        using SqliteCommand cmd = conn.CreateCommand();
        cmd.CommandText = @"SELECT c.Population, c.Disaster_Status, r.Food, r.Water, r.Energy, r.Money, r.Steel
                             FROM Cities c
                             LEFT JOIN Resources r ON r.City_ID = c.City_ID
                             WHERE c.Save_ID = @saveId
                             LIMIT 1;";
        cmd.Parameters.AddWithValue("@saveId", saveId);

        using SqliteDataReader reader = cmd.ExecuteReader();
        if (!reader.Read()) return null;

        return new CityStateSnapshot
        {
            Population = reader.GetInt32(0),
            DisasterStatus = reader.IsDBNull(1) ? "None" : reader.GetString(1),
            Food = reader.IsDBNull(2) ? 0 : (float)reader.GetDouble(2),
            Water = reader.IsDBNull(3) ? 0 : (float)reader.GetDouble(3),
            Electricity = reader.IsDBNull(4) ? 0 : (float)reader.GetDouble(4),
            Money = reader.IsDBNull(5) ? 0 : (float)reader.GetDouble(5),
            Materials = reader.IsDBNull(6) ? 0 : (float)reader.GetDouble(6),
        };
    }

    public int GetCityId(SqliteConnection conn, int saveId)
    {
        using SqliteCommand cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT City_ID FROM Cities WHERE Save_ID = @saveId LIMIT 1;";
        cmd.Parameters.AddWithValue("@saveId", saveId);
        object result = cmd.ExecuteScalar();
        return result != null ? Convert.ToInt32(result) : -1;
    }

    public int GetOrCreateCityId(SqliteConnection conn, SqliteTransaction tx, int saveId)
    {
        using (SqliteCommand check = conn.CreateCommand())
        {
            check.Transaction = tx;
            check.CommandText = "SELECT City_ID FROM Cities WHERE Save_ID = @saveId LIMIT 1;";
            check.Parameters.AddWithValue("@saveId", saveId);
            object result = check.ExecuteScalar();
            if (result != null) return Convert.ToInt32(result);
        }

        using SqliteCommand insert = conn.CreateCommand();
        insert.Transaction = tx;
        insert.CommandText = @"INSERT INTO Cities (Save_ID, City_Name, State_Name, Climate_Type)
            VALUES (@saveId, 'Player City', 'India', 'Mixed');
            SELECT last_insert_rowid();";
        insert.Parameters.AddWithValue("@saveId", saveId);
        return Convert.ToInt32(insert.ExecuteScalar());
    }
}
