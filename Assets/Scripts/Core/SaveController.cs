using UnityEngine;

// Bridges live gameplay state (EconomyManager, buildings, citizens) to the SQLite save
// system. Full fidelity: building positions/condition and individual citizens are
// persisted and reconstructed, not just resource totals.
public class SaveController : MonoBehaviour
{
    public static SaveController Instance { get; private set; }

    private const string DefaultSaveName = "QuickSave";
    private SaveGameRepository saveRepo = new SaveGameRepository();
    private CityStateRepository cityRepo = new CityStateRepository();
    private BuildingRepository buildingRepo = new BuildingRepository();
    private CitizenRepository citizenRepo = new CitizenRepository();
    private int playerId = -1;

    public string LastActionMessage { get; private set; } = "";

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    int EnsurePlayer()
    {
        if (playerId != -1) return playerId;

        using var conn = DatabaseManager.Instance.OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT Player_ID FROM Players LIMIT 1;";
        object existing = cmd.ExecuteScalar();
        if (existing != null)
        {
            playerId = System.Convert.ToInt32(existing);
            return playerId;
        }

        using var insert = conn.CreateCommand();
        insert.CommandText = "INSERT INTO Players (Player_Name) VALUES ('Player'); SELECT last_insert_rowid();";
        playerId = System.Convert.ToInt32(insert.ExecuteScalar());
        return playerId;
    }

    int GetOrCreateSaveSlot(int pid)
    {
        var existing = saveRepo.GetSavesForPlayer(pid);
        var slot = existing.Find(s => s.SaveName == DefaultSaveName);
        if (slot != null) return slot.SaveId;

        return saveRepo.CreateSave(pid, DefaultSaveName, "Manual", 1, System.DateTime.UtcNow.ToString("yyyy-MM-dd"));
    }

    public void SaveGame()
    {
        int pid = EnsurePlayer();
        int saveId = GetOrCreateSaveSlot(pid);

        int population = CitizenSpawner.Instance != null ? CitizenSpawner.Instance.AllCitizens.Count : 0;
        var snapshot = new CityStateSnapshot
        {
            Population = population,
            Money = EconomyManager.Instance.Get(ResourceType.Money),
            Materials = EconomyManager.Instance.Get(ResourceType.Materials),
            Food = EconomyManager.Instance.Get(ResourceType.Food),
            Water = EconomyManager.Instance.Get(ResourceType.Water),
            Electricity = EconomyManager.Instance.Get(ResourceType.Electricity),
            DisasterStatus = "None"
        };
        cityRepo.SaveState(saveId, snapshot);

        var buildings = new System.Collections.Generic.List<Building>(FindObjectsOfType<Building>());
        buildingRepo.SaveBuildings(saveId, buildings);

        if (CitizenSpawner.Instance != null)
            citizenRepo.SaveCitizens(saveId, CitizenSpawner.Instance.AllCitizens);

        LastActionMessage = $"Game saved ({buildings.Count} buildings, {population} citizens).";
    }

    public void LoadGame()
    {
        int pid = EnsurePlayer();
        var existing = saveRepo.GetSavesForPlayer(pid);
        var slot = existing.Find(s => s.SaveName == DefaultSaveName);
        if (slot == null)
        {
            LastActionMessage = "No save found.";
            return;
        }

        var snapshot = cityRepo.LoadState(slot.SaveId);
        if (snapshot == null)
        {
            LastActionMessage = "Save data empty.";
            return;
        }

        EconomyManager.Instance.Add(ResourceType.Money, snapshot.Money - EconomyManager.Instance.Get(ResourceType.Money));
        EconomyManager.Instance.Add(ResourceType.Materials, snapshot.Materials - EconomyManager.Instance.Get(ResourceType.Materials));
        EconomyManager.Instance.Add(ResourceType.Food, snapshot.Food - EconomyManager.Instance.Get(ResourceType.Food));
        EconomyManager.Instance.Add(ResourceType.Water, snapshot.Water - EconomyManager.Instance.Get(ResourceType.Water));
        EconomyManager.Instance.Add(ResourceType.Electricity, snapshot.Electricity - EconomyManager.Instance.Get(ResourceType.Electricity));

        foreach (Building b in FindObjectsOfType<Building>()) Destroy(b.gameObject);
        CitizenSpawner.Instance?.ClearAll();

        var buildingRecords = buildingRepo.LoadBuildings(slot.SaveId);
        foreach (BuildingRecord rec in buildingRecords)
        {
            GameObject obj = new GameObject("Building");
            obj.transform.position = new Vector3(rec.positionX, 0f, rec.positionZ);
            Building building = obj.AddComponent<Building>();
            building.SetupFromSave(BuildingDatabase.Get(rec.type), rec.condition, rec.isConstructed);
        }

        Vector3 spawnAnchor = buildingRecords.Count > 0
            ? new Vector3(buildingRecords[0].positionX, 0f, buildingRecords[0].positionZ)
            : Vector3.zero;

        var citizenRecords = citizenRepo.LoadCitizens(slot.SaveId);
        foreach (CitizenRecord rec in citizenRecords)
        {
            CitizenSpawner.Instance?.SpawnFromRecord(rec, spawnAnchor);
        }

        LastActionMessage = $"Loaded save: {buildingRecords.Count} buildings, {citizenRecords.Count} citizens.";
    }
}
