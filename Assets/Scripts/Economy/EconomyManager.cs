using System.Collections.Generic;
using UnityEngine;

public class EconomyManager : MonoBehaviour
{
    public static EconomyManager Instance { get; private set; }

    private Dictionary<ResourceType, float> amounts = new Dictionary<ResourceType, float>();
    private const float StorageCap = 2000f;
    private float tickTimer = 0f;
    private const float TickInterval = 1f;

    private List<Building> producers = new List<Building>();

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        amounts[ResourceType.Money] = 500f;
        amounts[ResourceType.Materials] = 200f;
        amounts[ResourceType.Food] = 100f;
        amounts[ResourceType.Water] = 100f;
        amounts[ResourceType.Electricity] = 0f;
    }

    void Update()
    {
        tickTimer += Time.deltaTime;
        if (tickTimer >= TickInterval)
        {
            tickTimer = 0f;
            RunTick();
        }
    }

    void RunTick()
    {
        foreach (Building b in producers)
        {
            if (b == null || !b.IsConstructed) continue;
            b.RunResourceTick();
        }
    }

    public void RegisterBuilding(Building b)
    {
        if (!producers.Contains(b)) producers.Add(b);
    }

    public void UnregisterBuilding(Building b)
    {
        producers.Remove(b);
    }

    public float Get(ResourceType type)
    {
        return amounts.ContainsKey(type) ? amounts[type] : 0f;
    }

    public void Add(ResourceType type, float amount)
    {
        if (!amounts.ContainsKey(type)) amounts[type] = 0f;
        amounts[type] = Mathf.Clamp(amounts[type] + amount, 0f, StorageCap);
    }

    public bool CanAfford(Dictionary<ResourceType, float> cost)
    {
        foreach (var kv in cost)
        {
            if (Get(kv.Key) < kv.Value) return false;
        }
        return true;
    }

    public void Spend(Dictionary<ResourceType, float> cost)
    {
        foreach (var kv in cost)
        {
            Add(kv.Key, -kv.Value);
        }
    }
}
