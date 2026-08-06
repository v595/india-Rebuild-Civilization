using System.Collections.Generic;
using UnityEngine;

public class BuildingPlacer : MonoBehaviour
{
    private List<BuildingData> buildings;
    private BuildingType? selectedType;

    void Start()
    {
        buildings = BuildingDatabase.GetAll();
    }

    void Update()
    {
        if (selectedType.HasValue && Input.GetMouseButtonDown(0) && !IsPointerOverUI())
        {
            TryPlace(selectedType.Value);
        }
    }

    bool IsPointerOverUI()
    {
        return Input.mousePosition.y > Screen.height - 70f;
    }

    bool IsUnlocked(BuildingData data)
    {
        if (string.IsNullOrEmpty(data.requiredTech)) return true;
        return TechManager.Instance != null && TechManager.Instance.IsUnlocked(data.requiredTech);
    }

    void TryPlace(BuildingType type)
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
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
        float startX = 10f;
        float x = startX;
        float y = Screen.height - 115f;
        float w = 140f, h = 50f;
        int perRow = 6;
        int i = 0;

        foreach (BuildingData b in buildings)
        {
            if (!IsUnlocked(b)) continue;

            bool isSelected = selectedType.HasValue && selectedType.Value == b.type;
            GUI.backgroundColor = isSelected ? Color.cyan : Color.white;

            if (GUI.Button(new Rect(x, y, w, h), b.displayName))
            {
                selectedType = b.type;
            }

            i++;
            x += w + 5f;
            if (i % perRow == 0)
            {
                x = startX;
                y += h + 5f;
            }
        }

        GUI.backgroundColor = Color.white;
    }
}
