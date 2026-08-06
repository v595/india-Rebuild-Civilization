using UnityEngine;

public class Building : MonoBehaviour
{
    public BuildingData Data { get; private set; }
    public bool IsConstructed { get; private set; }

    private float constructionTimer;
    private Renderer rend;

    public void Setup(BuildingData data)
    {
        Data = data;
        gameObject.name = data.displayName;
        rend = GetComponent<Renderer>();
        if (rend != null)
        {
            rend.material.color = data.color * 0.4f;
        }

        EconomyManager.Instance.RegisterBuilding(this);
    }

    void Update()
    {
        if (IsConstructed) return;

        constructionTimer += Time.deltaTime;
        if (constructionTimer >= Data.buildTimeSeconds)
        {
            CompleteConstruction();
        }
    }

    void CompleteConstruction()
    {
        IsConstructed = true;
        if (rend != null) rend.material.color = Data.color;

        if (Data.type == BuildingType.House)
        {
            CitizenSpawner.Instance?.SpawnCitizensAt(transform.position, 2);
        }
    }

    public void RunResourceTick()
    {
        if (Data.producedType.HasValue)
            EconomyManager.Instance.Add(Data.producedType.Value, Data.producedAmount);

        if (Data.consumedType.HasValue)
            EconomyManager.Instance.Add(Data.consumedType.Value, -Data.consumedAmount);
    }

    void OnDestroy()
    {
        if (EconomyManager.Instance != null)
            EconomyManager.Instance.UnregisterBuilding(this);
    }
}
