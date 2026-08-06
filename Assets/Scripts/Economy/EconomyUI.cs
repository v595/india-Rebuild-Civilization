using UnityEngine;

public class EconomyUI : MonoBehaviour
{
    void OnGUI()
    {
        if (EconomyManager.Instance == null) return;

        float x = Screen.width - 260f;
        GUI.Box(new Rect(x, 10f, 250f, 140f), "");
        GUI.Label(new Rect(x + 10f, 12f, 230f, 20f), "Money: " + EconomyManager.Instance.Get(ResourceType.Money).ToString("F0"));
        GUI.Label(new Rect(x + 10f, 32f, 230f, 20f), "Materials: " + EconomyManager.Instance.Get(ResourceType.Materials).ToString("F0"));
        GUI.Label(new Rect(x + 10f, 52f, 230f, 20f), "Food: " + EconomyManager.Instance.Get(ResourceType.Food).ToString("F0"));
        GUI.Label(new Rect(x + 10f, 72f, 230f, 20f), "Water: " + EconomyManager.Instance.Get(ResourceType.Water).ToString("F0"));
        GUI.Label(new Rect(x + 10f, 92f, 230f, 20f), "Electricity: " + EconomyManager.Instance.Get(ResourceType.Electricity).ToString("F0"));
    }
}
