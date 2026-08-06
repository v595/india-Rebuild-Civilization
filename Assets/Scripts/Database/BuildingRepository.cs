using System.Collections.Generic;
using Microsoft.Data.Sqlite;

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
        using SqliteConnection conn = Db.OpenConnection();
        using SqliteTransaction tx = conn.BeginTransaction();

        int cityId = cityRepo.GetOrCreateCityId(conn, tx, saveId);

        using (SqliteCommand del = conn.CreateCommand())
        {
            del.Transaction = tx;
            del.CommandText = "DELETE FROM Buildings WHERE City_ID = @cityId;";
            del.Parameters.AddWithValue("@cityId", cityId);
            del.ExecuteNonQuery();
        }

        foreach (Building b in buildings)
        {
            if (b == null) continue;
            using SqliteCommand cmd = conn.CreateCommand();
            cmd.Transaction = tx;
            cmd.CommandText = @"INSERT INTO Buildings (City_ID, Building_Type, Position_X, Position_Y, Condition, Is_Constructed)
                VALUES (@cityId, @type, @x, @y, @condition, @constructed);";
            cmd.Parameters.AddWithValue("@cityId", cityId);
            cmd.Parameters.AddWithValue("@type", b.Data.type.ToString());
            cmd.Parameters.AddWithValue("@x", b.transform.position.x);
            cmd.Parameters.AddWithValue("@y", b.transform.position.z);
            cmd.Parameters.AddWithValue("@condition", b.Condition);
            cmd.Parameters.AddWithValue("@constructed", b.IsConstructed ? 1 : 0);
            cmd.ExecuteNonQuery();
        }

        tx.Commit();
    }

    public List<BuildingRecord> LoadBuildings(int saveId)
    {
        var results = new List<BuildingRecord>();
        using SqliteConnection conn = Db.OpenConnection();
        int cityId = cityRepo.GetCityId(conn, saveId);
        if (cityId == -1) return results;

        using SqliteCommand cmd = conn.CreateCommand();
        cmd.CommandText = @"SELECT Building_Type, Position_X, Position_Y, Condition, Is_Constructed
                             FROM Buildings WHERE City_ID = @cityId;";
        cmd.Parameters.AddWithValue("@cityId", cityId);

        using SqliteDataReader reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            results.Add(new BuildingRecord
            {
                type = (BuildingType)System.Enum.Parse(typeof(BuildingType), reader.GetString(0)),
                positionX = (float)reader.GetDouble(1),
                positionZ = (float)reader.GetDouble(2),
                condition = (float)reader.GetDouble(3),
                isConstructed = reader.GetInt32(4) == 1
            });
        }
        return results;
    }
}
