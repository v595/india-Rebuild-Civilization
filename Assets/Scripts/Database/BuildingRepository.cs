using System.Collections.Generic;
using SQLite;

public class BuildingRecord
{
    public BuildingType type;
    public float positionX;
    public float positionZ;
    public float condition;
    public bool isConstructed;
}

public class BuildingRepository
{
    private DatabaseManager Db => DatabaseManager.Instance;
    private CityStateRepository cityRepo = new CityStateRepository();

    public void SaveBuildings(int saveId, List<Building> buildings)
    {
        using SQLiteConnection conn = Db.OpenConnection();
        conn.BeginTransaction();
        try
        {
            int cityId = cityRepo.GetOrCreateCityId(conn, saveId);

            conn.Execute("DELETE FROM Buildings WHERE City_ID = ?;", cityId);

            foreach (Building b in buildings)
            {
                if (b == null) continue;
                conn.Execute(@"INSERT INTO Buildings (City_ID, Building_Type, Position_X, Position_Y, Condition, Is_Constructed)
                    VALUES (?, ?, ?, ?, ?, ?);",
                    cityId, b.Data.type.ToString(), b.transform.position.x, b.transform.position.z,
                    b.Condition, b.IsConstructed ? 1 : 0);
            }

            conn.Commit();
        }
        catch
        {
            conn.Rollback();
            throw;
        }
    }

    public List<BuildingRecord> LoadBuildings(int saveId)
    {
        var results = new List<BuildingRecord>();
        using SQLiteConnection conn = Db.OpenConnection();
        int cityId = cityRepo.GetCityId(conn, saveId);
        if (cityId == -1) return results;

        var rows = conn.Query<BuildingRow>(@"SELECT Building_Type AS TypeName, Position_X AS PositionX, Position_Y AS PositionZ,
                             Condition AS ConditionValue, Is_Constructed AS IsConstructedValue
                             FROM Buildings WHERE City_ID = ?;", cityId);

        foreach (BuildingRow row in rows)
        {
            results.Add(new BuildingRecord
            {
                type = (BuildingType)System.Enum.Parse(typeof(BuildingType), row.TypeName),
                positionX = row.PositionX,
                positionZ = row.PositionZ,
                condition = row.ConditionValue,
                isConstructed = row.IsConstructedValue == 1
            });
        }
        return results;
    }

    private class BuildingRow
    {
        public string TypeName { get; set; }
        public float PositionX { get; set; }
        public float PositionZ { get; set; }
        public float ConditionValue { get; set; }
        public int IsConstructedValue { get; set; }
    }
}
