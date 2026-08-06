using System.Collections.Generic;
using UnityEngine;

public class CitizenSpawner : MonoBehaviour
{
    public static CitizenSpawner Instance { get; private set; }

    private static readonly string[] NamePool = { "Aarav", "Vihaan", "Ishaan", "Diya", "Ananya", "Kabir", "Meera", "Rohan", "Sara", "Aditi" };
    private static readonly string[] JobPool = { "Farmer", "Technician", "Trader", "Teacher", "Healer", "Laborer" };

    public List<Citizen> AllCitizens { get; private set; } = new List<Citizen>();

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void SpawnCitizensAt(Vector3 position, int count)
    {
        for (int i = 0; i < count; i++)
        {
            GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            obj.transform.position = position + Vector3.up * 1f;
            obj.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);

            CitizenData data = new CitizenData
            {
                citizenName = NamePool[Random.Range(0, NamePool.Length)],
                age = Random.Range(18, 60),
                job = AssignJob()
            };

            Citizen citizen = obj.AddComponent<Citizen>();
            citizen.Setup(data, position);
            AllCitizens.Add(citizen);
        }
    }

    string AssignJob()
    {
        Building[] buildings = FindObjectsOfType<Building>();
        foreach (Building b in buildings)
        {
            if (b.IsConstructed && b.Data.type != BuildingType.House)
                return JobPool[Random.Range(0, JobPool.Length)];
        }
        return "Unemployed";
    }
}
