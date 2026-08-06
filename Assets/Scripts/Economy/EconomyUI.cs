using UnityEngine;

public class EconomyUI : MonoBehaviour
{
    void OnGUI()
    {
        if (EconomyManager.Instance == null) return;

        float scale = PlatformInput.UIScale;
        GUI.matrix = Matrix4x4.TRS(Vector2.zero, Quaternion.identity, Vector3.one * scale);
        float screenW = Screen.width / scale;

        float x = screenW - 260f;
        GUI.Box(new Rect(x, 10f, 250f, 140f), "");
        GUI.Label(new Rect(x + 10f, 12f, 230f, 20f), "Money: " + EconomyManager.Instance.Get(ResourceType.Money).ToString("F0"));
        GUI.Label(new Rect(x + 10f, 32f, 230f, 20f), "Materials: " + EconomyManager.Instance.Get(ResourceType.Materials).ToString("F0"));
        GUI.Label(new Rect(x + 10f, 52f, 230f, 20f), "Food: " + EconomyManager.Instance.Get(ResourceType.Food).ToString("F0"));
        GUI.Label(new Rect(x + 10f, 72f, 230f, 20f), "Water: " + EconomyManager.Instance.Get(ResourceType.Water).ToString("F0"));
        GUI.Label(new Rect(x + 10f, 92f, 230f, 20f), "Electricity: " + EconomyManager.Instance.Get(ResourceType.Electricity).ToString("F0"));

        GUI.matrix = Matrix4x4.identity;
    }
}
