using UnityEngine;

public class CityMapManager : MonoBehaviour
{
    public float markerHeight = 1f;
    public float markerRadius = 1.5f;

    private CityMarker selected;

    void Start()
    {
        SpawnCities();
    }

    void SpawnCities()
    {
        foreach (CityData city in CityDatabase.GetCities())
        {
            GameObject marker = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            marker.transform.position = new Vector3(city.mapPosition.x, markerHeight, city.mapPosition.y);
            marker.transform.localScale = Vector3.one * markerRadius;
            marker.GetComponent<Renderer>().material = MaterialUtil.CreateDefault(Color.white);

            CityMarker cm = marker.AddComponent<CityMarker>();
            cm.Setup(city);
        }
    }

    void Update()
    {
        if (PlatformInput.TryGetTap(out Vector2 screenPos))
        {
            Ray ray = Camera.main.ScreenPointToRay(screenPos);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                CityMarker cm = hit.collider.GetComponent<CityMarker>();
                if (cm != null) selected = cm;
            }
        }
    }

    void OnGUI()
    {
        if (selected == null) return;

        float scale = PlatformInput.UIScale;
        GUI.matrix = Matrix4x4.TRS(Vector2.zero, Quaternion.identity, Vector3.one * scale);

        CityData d = selected.Data;
        float w = 260f, h = 150f;
        GUI.Box(new Rect(20f, 20f, w, h), "");
        GUI.Label(new Rect(30f, 25f, w - 20f, 30f), d.cityName);
        GUI.Label(new Rect(30f, 55f, w - 20f, 20f), "Climate: " + d.climate);
        GUI.Label(new Rect(30f, 75f, w - 20f, 20f), "Disaster Risk: " + d.disasterType);
        GUI.Label(new Rect(30f, 95f, w - 20f, 20f), "Resources: " + string.Join(", ", d.resources));

        GUI.matrix = Matrix4x4.identity;
    }
}
