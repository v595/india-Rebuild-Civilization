using System.Collections.Generic;
using SQLite;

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
        using SQLiteConnection conn = Db.OpenConnection();
        conn.BeginTransaction();
        try
        {
            int cityId = cityRepo.GetOrCreateCityId(conn, saveId);

            conn.Execute("DELETE FROM Citizens WHERE City_ID = ?;", cityId);

            foreach (Citizen c in citizens)
            {
                if (c == null) continue;
                conn.Execute(@"INSERT INTO Citizens
                    (City_ID, Name, Age, Occupation, Health, Happiness, Hunger)
                    VALUES (?, ?, ?, ?, ?, ?, ?);",
                    cityId, c.Data.citizenName, c.Data.age, c.Data.job, c.Data.health, c.Data.happiness, c.Data.hunger);
            }

            conn.Commit();
        }
        catch
        {
            conn.Rollback();
            throw;
        }
    }

    public List<CitizenRecord> LoadCitizens(int saveId)
    {
        var results = new List<CitizenRecord>();
        using SQLiteConnection conn = Db.OpenConnection();
        int cityId = cityRepo.GetCityId(conn, saveId);
        if (cityId == -1) return results;

        var rows = conn.Query<CitizenRow>(@"SELECT Name AS CitizenName, Age AS AgeValue, Occupation AS Job,
                             Health AS HealthValue, Happiness AS HappinessValue, Hunger AS HungerValue
                             FROM Citizens WHERE City_ID = ?;", cityId);

        foreach (CitizenRow row in rows)
        {
            results.Add(new CitizenRecord
            {
                name = row.CitizenName,
                age = row.AgeValue,
                job = row.Job ?? "Unemployed",
                health = row.HealthValue,
                happiness = row.HappinessValue,
                hunger = row.HungerValue
            });
        }
        return results;
    }

    private class CitizenRow
    {
        public string CitizenName { get; set; }
        public int AgeValue { get; set; }
        public string Job { get; set; }
        public float HealthValue { get; set; }
        public float HappinessValue { get; set; }
        public float HungerValue { get; set; }
    }
}
