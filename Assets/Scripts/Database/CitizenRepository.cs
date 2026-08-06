using System.Collections.Generic;
using Microsoft.Data.Sqlite;

public class CitizenRecord
{
    public string name;
    public int age;
    public string job;
    public float health;
    public float happiness;
    public float hunger;
}

public class CitizenRepository
{
    private DatabaseManager Db => DatabaseManager.Instance;
    private CityStateRepository cityRepo = new CityStateRepository();

    public void SaveCitizens(int saveId, List<Citizen> citizens)
    {
        using SqliteConnection conn = Db.OpenConnection();
        using SqliteTransaction tx = conn.BeginTransaction();

        int cityId = cityRepo.GetOrCreateCityId(conn, tx, saveId);

        using (SqliteCommand del = conn.CreateCommand())
        {
            del.Transaction = tx;
            del.CommandText = "DELETE FROM Citizens WHERE City_ID = @cityId;";
            del.Parameters.AddWithValue("@cityId", cityId);
            del.ExecuteNonQuery();
        }

        foreach (Citizen c in citizens)
        {
            if (c == null) continue;
            using SqliteCommand cmd = conn.CreateCommand();
            cmd.Transaction = tx;
            cmd.CommandText = @"INSERT INTO Citizens
                (City_ID, Name, Age, Occupation, Health, Happiness, Hunger)
                VALUES (@cityId, @name, @age, @job, @health, @happiness, @hunger);";
            cmd.Parameters.AddWithValue("@cityId", cityId);
            cmd.Parameters.AddWithValue("@name", c.Data.citizenName);
            cmd.Parameters.AddWithValue("@age", c.Data.age);
            cmd.Parameters.AddWithValue("@job", c.Data.job);
            cmd.Parameters.AddWithValue("@health", c.Data.health);
            cmd.Parameters.AddWithValue("@happiness", c.Data.happiness);
            cmd.Parameters.AddWithValue("@hunger", c.Data.hunger);
            cmd.ExecuteNonQuery();
        }

        tx.Commit();
    }

    public List<CitizenRecord> LoadCitizens(int saveId)
    {
        var results = new List<CitizenRecord>();
        using SqliteConnection conn = Db.OpenConnection();
        int cityId = cityRepo.GetCityId(conn, saveId);
        if (cityId == -1) return results;

        using SqliteCommand cmd = conn.CreateCommand();
        cmd.CommandText = @"SELECT Name, Age, Occupation, Health, Happiness, Hunger
                             FROM Citizens WHERE City_ID = @cityId;";
        cmd.Parameters.AddWithValue("@cityId", cityId);

        using SqliteDataReader reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            results.Add(new CitizenRecord
            {
                name = reader.GetString(0),
                age = reader.GetInt32(1),
                job = reader.IsDBNull(2) ? "Unemployed" : reader.GetString(2),
                health = (float)reader.GetDouble(3),
                happiness = (float)reader.GetDouble(4),
                hunger = (float)reader.GetDouble(5)
            });
        }
        return results;
    }
}
