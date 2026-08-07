using UnityEngine;

// Builds a distinct multi-primitive shape per building type since no imported 3D
// models are available in this project. Swap this out once real model assets exist.
public static class BuildingVisualFactory
{
    public static GameObject Create(BuildingType type, out Renderer[] renderers)
    {
        GameObject root = new GameObject("BuildingVisual");

        GameObject body = CreateBodyFor(type, root.transform);
        GameObject accent = CreateAccentFor(type, root.transform, body.transform.localScale);

        renderers = accent != null
            ? new[] { body.GetComponent<Renderer>(), accent.GetComponent<Renderer>() }
            : new[] { body.GetComponent<Renderer>() };

        return root;
    }

    static GameObject CreateBodyFor(BuildingType type, Transform parent)
    {
        PrimitiveType shape = (type == BuildingType.WaterFacility || type == BuildingType.PowerGenerator || type == BuildingType.Factory)
            ? PrimitiveType.Cylinder : PrimitiveType.Cube;

        GameObject body = GameObject.CreatePrimitive(shape);
        body.transform.SetParent(parent);
        body.name = "Body";
        body.GetComponent<Renderer>().material = MaterialUtil.CreateDefault(Color.white);

        Vector3 scale = type switch
        {
            BuildingType.House => new Vector3(1.6f, 1.2f, 1.6f),
            BuildingType.Farm => new Vector3(2.2f, 0.2f, 2.2f),
            BuildingType.WaterFacility => new Vector3(1.2f, 1.4f, 1.2f),
            BuildingType.PowerGenerator => new Vector3(1f, 2f, 1f),
            BuildingType.Hospital => new Vector3(2f, 1.6f, 1.6f),
            BuildingType.School => new Vector3(2f, 1.4f, 1.6f),
            BuildingType.Market => new Vector3(1.8f, 1f, 1.8f),
            BuildingType.Factory => new Vector3(1.4f, 1.8f, 1.4f),
            BuildingType.University => new Vector3(2.4f, 1.8f, 2f),
            _ => Vector3.one
        };

        body.transform.localScale = scale;
        body.transform.localPosition = new Vector3(0f, scale.y / 2f, 0f);
        return body;
    }

    static GameObject CreateAccentFor(BuildingType type, Transform parent, Vector3 bodyScale)
    {
        GameObject accent;
        switch (type)
        {
            case BuildingType.House:
                accent = GameObject.CreatePrimitive(PrimitiveType.Cube);
                accent.transform.localScale = new Vector3(bodyScale.x * 0.7f, 0.4f, bodyScale.z * 0.7f);
                accent.transform.localRotation = Quaternion.Euler(0f, 45f, 0f);
                accent.transform.localPosition = new Vector3(0f, bodyScale.y + 0.2f, 0f);
                break;
            case BuildingType.Farm:
                accent = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                accent.transform.localScale = new Vector3(0.15f, 0.4f, 0.15f);
                accent.transform.localPosition = new Vector3(0.5f, 0.5f, 0.5f);
                break;
            case BuildingType.WaterFacility:
                accent = GameObject.CreatePrimitive(PrimitiveType.Cube);
                accent.transform.localScale = new Vector3(1.4f, 0.2f, 1.4f);
                accent.transform.localPosition = new Vector3(0f, 0.1f, 0f);
                break;
            case BuildingType.PowerGenerator:
                accent = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                accent.transform.localScale = Vector3.one * 0.4f;
                accent.transform.localPosition = new Vector3(0f, bodyScale.y + 0.2f, 0f);
                break;
            case BuildingType.Hospital:
                accent = GameObject.CreatePrimitive(PrimitiveType.Cube);
                accent.transform.localScale = new Vector3(0.3f, 1f, 0.3f);
                accent.transform.localPosition = new Vector3(0f, bodyScale.y + 0.3f, 0f);
                break;
            case BuildingType.School:
            case BuildingType.University:
                accent = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                accent.transform.localScale = Vector3.one * (bodyScale.x * 0.4f);
                accent.transform.localPosition = new Vector3(0f, bodyScale.y + 0.3f, 0f);
                break;
            case BuildingType.Market:
                accent = GameObject.CreatePrimitive(PrimitiveType.Cube);
                accent.transform.localScale = new Vector3(bodyScale.x * 1.1f, 0.15f, bodyScale.z * 1.1f);
                accent.transform.localPosition = new Vector3(0f, bodyScale.y + 0.1f, 0f);
                break;
            case BuildingType.Factory:
                accent = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                accent.transform.localScale = new Vector3(0.25f, 0.8f, 0.25f);
                accent.transform.localPosition = new Vector3(0.4f, bodyScale.y + 0.6f, 0.4f);
                break;
            default:
                return null;
        }

        accent.name = "Accent";
        accent.transform.SetParent(parent);
        accent.GetComponent<Renderer>().material = MaterialUtil.CreateDefault(Color.white);
        Object.Destroy(accent.GetComponent<Collider>());
        return accent;
    }
}
