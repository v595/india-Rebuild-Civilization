using System.Collections.Generic;
using UnityEngine;

public class BuildingPlacer : MonoBehaviour
{
    private List<BuildingData> buildings;
    private BuildingType? selectedType;

    private const float ButtonW = 140f, ButtonH = 50f, StartX = 10f, Gap = 5f;

    void Start()
    {
        buildings = BuildingDatabase.GetAll();
    }

    void Update()
    {
        if (!selectedType.HasValue) return;

        if (PlatformInput.TryGetTap(out Vector2 screenPos) && !IsOverToolbar(screenPos))
        {
            TryPlace(selectedType.Value, screenPos);
        }
    }

    int PerRow => Application.isMobilePlatform ? 3 : 6;

    float ToolbarHeight()
    {
        int unlockedCount = buildings.FindAll(IsUnlocked).Count;
        int rows = Mathf.Max(1, Mathf.CeilToInt((float)unlockedCount / PerRow));
        return rows * (ButtonH + Gap) * PlatformInput.UIScale + Gap * PlatformInput.UIScale;
    }

    bool IsOverToolbar(Vector2 screenPos)
    {
        return screenPos.y < ToolbarHeight();
    }

    bool IsUnlocked(BuildingData data)
    {
        if (string.IsNullOrEmpty(data.requiredTech)) return true;
        return TechManager.Instance != null && TechManager.Instance.IsUnlocked(data.requiredTech);
    }

    void TryPlace(BuildingType type, Vector2 screenPos)
    {
        Ray ray = Camera.main.ScreenPointToRay(screenPos);
        if (!Physics.Raycast(ray, out RaycastHit hit)) return;

        BuildingData data = BuildingDatabase.Get(type);
        if (!IsUnlocked(data)) return;
        if (!EconomyManager.Instance.CanAfford(data.cost)) return;

        EconomyManager.Instance.Spend(data.cost);

        GameObject obj = new GameObject("Building");
        obj.transform.position = hit.point;

        Building building = obj.AddComponent<Building>();
        building.Setup(data);
    }

    void OnGUI()
    {
        float scale = PlatformInput.UIScale;
        GUI.matrix = Matrix4x4.TRS(Vector2.zero, Quaternion.identity, Vector3.one * scale);
        float screenH = Screen.height / scale;

        float x = StartX;
        float y = screenH - ToolbarHeight() / scale;
        int perRow = PerRow;
        int i = 0;

        foreach (BuildingData b in buildings)
        {
            if (!IsUnlocked(b)) continue;

            bool isSelected = selectedType.HasValue && selectedType.Value == b.type;
            GUI.backgroundColor = isSelected ? Color.cyan : Color.white;

            if (GUI.Button(new Rect(x, y, ButtonW, ButtonH), b.displayName))
            {
                selectedType = b.type;
            }

            i++;
            x += ButtonW + Gap;
            if (i % perRow == 0)
            {
                x = StartX;
                y += ButtonH + Gap;
            }
        }

        GUI.backgroundColor = Color.white;
        GUI.matrix = Matrix4x4.identity;
    }
}
