using UnityEngine;

// Bridges live gameplay state (EconomyManager, CitizenSpawner) to the SQLite save system.
// NOTE: only resource totals + population are persisted, not individual building/citizen
// placement — full-scene restore is a later pass once the DB layer is proven out.
public class SaveController : MonoBehaviour
{
    public static SaveController Instance { get; private set; }

    private const string DefaultSaveName = "QuickSave";
    private SaveGameRepository saveRepo = new SaveGameRepository();
    private CityStateRepository cityRepo = new CityStateRepository();
    private int playerId = -1;
    private int activeSaveId = -1;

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

    public void SaveGame()
    {
        int pid = EnsurePlayer();

        var existing = saveRepo.GetSavesForPlayer(pid);
        var slot = existing.Find(s => s.SaveName == DefaultSaveName);
        activeSaveId = slot != null ? slot.SaveId
            : saveRepo.CreateSave(pid, DefaultSaveName, "Manual", 1, System.DateTime.UtcNow.ToString("yyyy-MM-dd"));

        if (slot != null) activeSaveId = slot.SaveId;

        var snapshot = new CityStateSnapshot
        {
            Population = CitizenSpawner.Instance != null ? CitizenSpawner.Instance.AllCitizens.Count : 0,
            Money = EconomyManager.Instance.Get(ResourceType.Money),
            Materials = EconomyManager.Instance.Get(ResourceType.Materials),
            Food = EconomyManager.Instance.Get(ResourceType.Food),
            Water = EconomyManager.Instance.Get(ResourceType.Water),
            Electricity = EconomyManager.Instance.Get(ResourceType.Electricity),
            DisasterStatus = "None"
        };
        cityRepo.SaveState(activeSaveId, snapshot);

        LastActionMessage = "Game saved.";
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

        activeSaveId = slot.SaveId;
        LastActionMessage = $"Loaded save (pop was {snapshot.Population}). Resources restored.";
    }
}
