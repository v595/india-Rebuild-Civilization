using UnityEngine;

public class DisasterManager : MonoBehaviour
{
    public static DisasterManager Instance { get; private set; }

    public float minIntervalSeconds = 45f;
    public float maxIntervalSeconds = 90f;
    public float warningDurationSeconds = 5f;

    private float timer;
    private float nextDisasterAt;
    private DisasterType? warningType;
    private float warningTimer;
    private string lastDisasterMessage = "";
    private float messageTimer;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        ScheduleNext();
    }

    void ScheduleNext()
    {
        nextDisasterAt = Random.Range(minIntervalSeconds, maxIntervalSeconds);
        timer = 0f;
    }

    void Update()
    {
        if (warningType.HasValue)
        {
            warningTimer -= Time.deltaTime;
            if (warningTimer <= 0f)
            {
                TriggerDisaster(warningType.Value);
                warningType = null;
                ScheduleNext();
            }
            return;
        }

        timer += Time.deltaTime;
        if (timer >= nextDisasterAt)
        {
            warningType = (DisasterType)Random.Range(0, 4);
            warningTimer = warningDurationSeconds;
            AudioManager.Instance?.PlayDisasterAlert();
        }

        if (messageTimer > 0f) messageTimer -= Time.deltaTime;
    }

    void TriggerDisaster(DisasterType type)
    {
        float techMult = TechManager.Instance != null ? TechManager.Instance.GetDisasterDamageMultiplier() : 1f;
        float damage = Random.Range(20f, 45f) * techMult;
        float resourceLossPercent = Random.Range(0.1f, 0.25f) * techMult;
        if (ElectionManager.Instance != null && ElectionManager.Instance.IsPolicyActive("Environment"))
            resourceLossPercent *= 0.75f;
        float citizenHealthLoss = Random.Range(5f, 15f) * techMult;

        foreach (Building b in FindObjectsOfType<Building>())
        {
            if (b.IsConstructed) b.ApplyDamage(damage);
        }

        foreach (ResourceType res in new[] { ResourceType.Food, ResourceType.Water, ResourceType.Electricity })
        {
            float current = EconomyManager.Instance.Get(res);
            EconomyManager.Instance.Add(res, -current * resourceLossPercent);
        }

        if (CitizenSpawner.Instance != null)
        {
            foreach (Citizen c in CitizenSpawner.Instance.AllCitizens)
            {
                if (c == null) continue;
                c.Data.health = Mathf.Clamp(c.Data.health - citizenHealthLoss, 0f, 100f);
            }
        }

        lastDisasterMessage = $"{type} struck! Buildings damaged, resources lost, citizens affected.";
        messageTimer = 6f;
    }

    void OnGUI()
    {
        float scale = PlatformInput.UIScale;
        GUI.matrix = Matrix4x4.TRS(Vector2.zero, Quaternion.identity, Vector3.one * scale);
        float screenW = Screen.width / scale;

        if (warningType.HasValue)
        {
            GUI.backgroundColor = Color.red;
            GUI.Box(new Rect(screenW / 2f - 200f, 10f, 400f, 40f),
                $"WARNING: {warningType.Value} incoming in {warningTimer:F0}s!");
            GUI.backgroundColor = Color.white;
        }
        else if (messageTimer > 0f)
        {
            GUI.Box(new Rect(screenW / 2f - 200f, 10f, 400f, 40f), lastDisasterMessage);
        }

        GUI.matrix = Matrix4x4.identity;
    }
}
