using UnityEngine;

public class Building : MonoBehaviour
{
    public BuildingData Data { get; private set; }
    public bool IsConstructed { get; private set; }
    public float Condition { get; private set; } = 100f;

    private float constructionTimer;
    private Renderer[] renderers;

    public void ApplyDamage(float amount)
    {
        Condition = Mathf.Clamp(Condition - amount, 0f, 100f);
        if (IsConstructed) Tint(Color.Lerp(Color.black, Data.color, Condition / 100f));
    }

    public void Setup(BuildingData data)
    {
        Data = data;
        BuildVisual();
        Tint(data.color * 0.4f);
        EconomyManager.Instance.RegisterBuilding(this);
        AudioManager.Instance?.PlayBuildSound();
    }

    // Used when reconstructing a building from a save file — skips cost, construction
    // timer, and the House->SpawnCitizens side effect (citizens are restored separately).
    public void SetupFromSave(BuildingData data, float condition, bool constructed)
    {
        Data = data;
        Condition = condition;
        BuildVisual();
        IsConstructed = constructed;
        Tint(constructed ? Color.Lerp(Color.black, data.color, condition / 100f) : data.color * 0.4f);
        EconomyManager.Instance.RegisterBuilding(this);
    }

    void BuildVisual()
    {
        GameObject visual = BuildingVisualFactory.Create(Data.type, out renderers);
        visual.transform.SetParent(transform, false);
        gameObject.name = Data.displayName;
    }

    void Tint(Color color)
    {
        if (renderers == null) return;
        foreach (Renderer r in renderers)
        {
            if (r != null) r.material.color = color;
        }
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
        Tint(Data.color);

        if (Data.type == BuildingType.House)
        {
            CitizenSpawner.Instance?.SpawnCitizensAt(transform.position, 2);
        }
    }

    public void RunResourceTick()
    {
        float efficiency = Condition / 100f;
        float techMult = TechManager.Instance != null ? TechManager.Instance.GetProductionMultiplier(Data.type) : 1f;

        if (Data.producedType.HasValue)
            EconomyManager.Instance.Add(Data.producedType.Value, Data.producedAmount * efficiency * techMult);

        if (Data.consumedType.HasValue)
            EconomyManager.Instance.Add(Data.consumedType.Value, -Data.consumedAmount);
    }

    void OnDestroy()
    {
        if (EconomyManager.Instance != null)
            EconomyManager.Instance.UnregisterBuilding(this);
    }
}
