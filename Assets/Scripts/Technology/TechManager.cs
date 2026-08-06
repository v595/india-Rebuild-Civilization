using System.Collections.Generic;
using UnityEngine;

public class TechManager : MonoBehaviour
{
    public static TechManager Instance { get; private set; }

    private List<TechData> techs;
    private bool showPanel;
    public void TogglePanel() => showPanel = !showPanel;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        techs = TechDatabase.GetAll();
    }

    void Update()
    {
        if (IsUnlocked("Better Hospitals") && CitizenSpawner.Instance != null)
        {
            foreach (Citizen c in CitizenSpawner.Instance.AllCitizens)
            {
                if (c == null) continue;
                c.Data.health = Mathf.Clamp(c.Data.health + 0.5f * Time.deltaTime, 0f, 100f);
            }
        }

        if (!Application.isMobilePlatform && Input.GetKeyDown(KeyCode.T)) TogglePanel();
    }

    public bool IsUnlocked(string name)
    {
        return techs.Exists(t => t.techName == name && t.isUnlocked);
    }

    bool IsTierAvailable(int tier)
    {
        if (tier == 1) return true;
        return techs.Exists(t => t.tier == tier - 1 && t.isUnlocked);
    }

    public float GetProductionMultiplier(BuildingType type)
    {
        float mult = 1f;
        if (type == BuildingType.Farm && IsUnlocked("Better Farming")) mult *= 1.2f;
        if (type == BuildingType.WaterFacility && IsUnlocked("Water Purification")) mult *= 1.2f;
        if (type == BuildingType.PowerGenerator && IsUnlocked("Solar Energy")) mult *= 1.2f;
        if (IsUnlocked("AI Systems")) mult *= 1.1f;
        return mult;
    }

    public float GetDisasterDamageMultiplier()
    {
        return IsUnlocked("Smart Cities") ? 0.8f : 1f;
    }

    void TryUnlock(TechData t)
    {
        if (t.isUnlocked || !IsTierAvailable(t.tier)) return;

        var cost = new Dictionary<ResourceType, float> { { ResourceType.Money, t.cost }, { ResourceType.Materials, t.cost * 0.3f } };
        if (EconomyManager.Instance.CanAfford(cost))
        {
            EconomyManager.Instance.Spend(cost);
            t.isUnlocked = true;
        }
    }

    void OnGUI()
    {
        float scale = PlatformInput.UIScale;
        GUI.matrix = Matrix4x4.TRS(Vector2.zero, Quaternion.identity, Vector3.one * scale);

        float x = 240f, y = 70f;
        if (!Application.isMobilePlatform)
            GUI.Box(new Rect(x, y, 160f, 30f), "T: Research");

        if (!showPanel) { GUI.matrix = Matrix4x4.identity; return; }

        float w = 340f, h = 260f;
        GUI.Box(new Rect(x, y + 35f, w, h), "");

        float py = y + 40f;
        int lastTier = 0;
        foreach (TechData t in techs)
        {
            if (t.tier != lastTier)
            {
                GUI.Label(new Rect(x + 10f, py, w - 20f, 20f), $"-- Tier {t.tier} --");
                py += 22f;
                lastTier = t.tier;
            }

            bool available = IsTierAvailable(t.tier);
            string status = t.isUnlocked ? "UNLOCKED" : (available ? $"{t.cost}g" : "LOCKED");
            string label = $"{t.techName} [{status}] - {t.effectDescription}";

            GUI.enabled = !t.isUnlocked && available;
            if (GUI.Button(new Rect(x + 10f, py, w - 20f, 26f), label))
            {
                TryUnlock(t);
            }
            GUI.enabled = true;
            py += 30f;
        }

        GUI.matrix = Matrix4x4.identity;
    }
}
