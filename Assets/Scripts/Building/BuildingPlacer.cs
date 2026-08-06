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

    void TryPlace(BuildingType type)
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (!Physics.Raycast(ray, out RaycastHit hit)) return;

        BuildingData data = BuildingDatabase.Get(type);
        if (!EconomyManager.Instance.CanAfford(data.cost)) return;

        EconomyManager.Instance.Spend(data.cost);

        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obj.transform.position = hit.point + Vector3.up * 0.5f;
        obj.transform.localScale = new Vector3(2f, 1f, 2f);

        Building building = obj.AddComponent<Building>();
        building.Setup(data);
    }

    void OnGUI()
    {
        float x = 10f;
        float y = Screen.height - 60f;
        float w = 140f, h = 50f;

        foreach (BuildingData b in buildings)
        {
            bool isSelected = selectedType.HasValue && selectedType.Value == b.type;
            GUI.backgroundColor = isSelected ? Color.cyan : Color.white;

            if (GUI.Button(new Rect(x, y, w, h), b.displayName))
            {
                selectedType = b.type;
            }
            x += w + 5f;
        }

        GUI.backgroundColor = Color.white;
    }
}
