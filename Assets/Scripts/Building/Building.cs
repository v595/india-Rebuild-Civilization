using UnityEngine;

public class Building : MonoBehaviour
{
    public BuildingData Data { get; private set; }
    public bool IsConstructed { get; private set; }
    public float Condition { get; private set; } = 100f;

    private float constructionTimer;
    private Renderer rend;

    public void ApplyDamage(float amount)
    {
        Condition = Mathf.Clamp(Condition - amount, 0f, 100f);
        if (rend != null && IsConstructed)
        {
            float t = Condition / 100f;
            rend.material.color = Color.Lerp(Color.black, Data.color, t);
        }
    }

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
