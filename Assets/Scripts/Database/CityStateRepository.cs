using SQLite;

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
        using SQLiteConnection conn = Db.OpenConnection();
        conn.BeginTransaction();
        try
        {
            int cityId = GetOrCreateCityId(conn, saveId);

            conn.Execute(
                "UPDATE Cities SET Population = ?, Disaster_Status = ? WHERE City_ID = ?;",
                snapshot.Population, snapshot.DisasterStatus ?? "None", cityId);

            conn.Execute(@"INSERT INTO Resources (City_ID, Food, Water, Energy, Money, Steel)
                VALUES (?, ?, ?, ?, ?, ?)
                ON CONFLICT(City_ID) DO UPDATE SET
                    Food = excluded.Food, Water = excluded.Water, Energy = excluded.Energy,
                    Money = excluded.Money, Steel = excluded.Steel;",
                cityId, snapshot.Food, snapshot.Water, snapshot.Electricity, snapshot.Money, snapshot.Materials);

            conn.Commit();
        }
        catch
        {
            conn.Rollback();
            throw;
        }
    }

    public CityStateSnapshot LoadState(int saveId)
    {
        using SQLiteConnection conn = Db.OpenConnection();
        var rows = conn.Query<CityStateRow>(@"SELECT c.Population AS Population, c.Disaster_Status AS DisasterStatus,
                             r.Food AS Food, r.Water AS Water, r.Energy AS Electricity, r.Money AS Money, r.Steel AS Materials
                             FROM Cities c
                             LEFT JOIN Resources r ON r.City_ID = c.City_ID
                             WHERE c.Save_ID = ?
                             LIMIT 1;", saveId);

        if (rows.Count == 0) return null;
        CityStateRow row = rows[0];

        return new CityStateSnapshot
        {
            Population = row.Population,
            DisasterStatus = row.DisasterStatus ?? "None",
            Food = row.Food,
            Water = row.Water,
            Electricity = row.Electricity,
            Money = row.Money,
            Materials = row.Materials,
        };
    }

    private class CityStateRow
    {
        public int Population { get; set; }
        public string DisasterStatus { get; set; }
        public float Food { get; set; }
        public float Water { get; set; }
        public float Electricity { get; set; }
        public float Money { get; set; }
        public float Materials { get; set; }
    }

    public int GetCityId(SQLiteConnection conn, int saveId)
    {
        return conn.ExecuteScalar<int?>("SELECT City_ID FROM Cities WHERE Save_ID = ? LIMIT 1;", saveId) ?? -1;
    }

    public int GetOrCreateCityId(SQLiteConnection conn, int saveId)
    {
        int? existing = conn.ExecuteScalar<int?>("SELECT City_ID FROM Cities WHERE Save_ID = ? LIMIT 1;", saveId);
        if (existing.HasValue) return existing.Value;

        conn.Execute(@"INSERT INTO Cities (Save_ID, City_Name, State_Name, Climate_Type)
            VALUES (?, 'Player City', 'India', 'Mixed');", saveId);
        return conn.ExecuteScalar<int>("SELECT last_insert_rowid();");
    }
}
