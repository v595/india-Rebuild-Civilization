using UnityEngine;

public class GameSceneBootstrap : MonoBehaviour
{
    public Vector2 terrainSize = new Vector2(100f, 100f);

    void Awake()
    {
        CreateTerrain();
        CreateLight();
        CreateCamera();
    }

    void CreateTerrain()
    {
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Terrain";
        ground.transform.localScale = new Vector3(terrainSize.x / 10f, 1f, terrainSize.y / 10f);
        ground.GetComponent<Renderer>().material = MaterialUtil.CreateDefault(new Color(0.35f, 0.5f, 0.3f));
    }

    void CreateLight()
    {
        GameObject lightObj = new GameObject("Directional Light");
        Light light = lightObj.AddComponent<Light>();
        light.type = LightType.Directional;
        lightObj.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
    }

    void CreateCamera()
    {
        GameObject camObj = new GameObject("Main Camera");
        camObj.tag = "MainCamera";
        Camera cam = camObj.AddComponent<Camera>();
        camObj.AddComponent<CameraController>();
        camObj.transform.position = new Vector3(0f, 25f, -20f);
        camObj.transform.rotation = Quaternion.Euler(50f, 0f, 0f);
    }
}
