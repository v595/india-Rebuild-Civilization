using UnityEngine;

public class GameUIManager : MonoBehaviour
{
    private bool paused;
    private bool showCityInfo;
    private bool showCitizenList;
    private Vector2 citizenScroll;

    void Update()
    {
        if (!Application.isMobilePlatform)
        {
            if (Input.GetKeyDown(KeyCode.Escape)) paused = !paused;
            if (Input.GetKeyDown(KeyCode.C)) showCityInfo = !showCityInfo;
            if (Input.GetKeyDown(KeyCode.Z)) showCitizenList = !showCitizenList;
        }

        Time.timeScale = paused ? 0f : 1f;
    }

    void OnGUI()
    {
        float scale = PlatformInput.UIScale;
        GUI.matrix = Matrix4x4.TRS(Vector2.zero, Quaternion.identity, Vector3.one * scale);
        float screenW = Screen.width / scale;
        float screenH = Screen.height / scale;

        if (Application.isMobilePlatform) DrawMobileTopBar(screenW);
        else DrawHotkeyBar(screenH);

        if (showCityInfo) DrawCityInfo();
        if (showCitizenList) DrawCitizenList();
        if (paused) DrawPauseMenu(screenW, screenH);

        GUI.matrix = Matrix4x4.identity;
    }

    void DrawHotkeyBar(float screenH)
    {
        GUI.Label(new Rect(10f, screenH - 90f, 500f, 20f),
            "C: City Info   Z: Citizens   G: Government   T: Research   Esc: Pause");
    }

    void DrawMobileTopBar(float screenW)
    {
        float w = 70f, h = 40f, gap = 5f;
        float x = screenW - (w + gap) * 4f - gap;

        if (GUI.Button(new Rect(x, 5f, w, h), "City")) showCityInfo = !showCityInfo;
        x += w + gap;
        if (GUI.Button(new Rect(x, 5f, w, h), "Pop")) showCitizenList = !showCitizenList;
        x += w + gap;
        if (GUI.Button(new Rect(x, 5f, w, h), "Gov")) ElectionManager.Instance?.TogglePanel();
        x += w + gap;
        if (GUI.Button(new Rect(x, 5f, w, h), "Tech")) TechManager.Instance?.TogglePanel();

        if (GUI.Button(new Rect(5f, 5f, w, h), "Menu")) paused = !paused;
    }

    void DrawCityInfo()
    {
        float x = 10f, y = 110f, w = 220f, h = 110f;
        GUI.Box(new Rect(x, y, w, h), "");
        int pop = CitizenSpawner.Instance != null ? CitizenSpawner.Instance.AllCitizens.Count : 0;
        GUI.Label(new Rect(x + 10f, y + 5f, w - 20f, 20f), "City Info");
        GUI.Label(new Rect(x + 10f, y + 25f, w - 20f, 20f), $"Population: {pop}");
        GUI.Label(new Rect(x + 10f, y + 45f, w - 20f, 20f), $"Approval: {(ElectionManager.Instance != null ? ElectionManager.Instance.ApprovalRating : 0f):F0}%");
        GUI.Label(new Rect(x + 10f, y + 65f, w - 20f, 20f), $"Money: {EconomyManager.Instance.Get(ResourceType.Money):F0}");
    }

    void DrawCitizenList()
    {
        float x = 10f, y = 230f, w = 320f, h = 220f;
        GUI.Box(new Rect(x, y, w, h), "Citizens");

        if (CitizenSpawner.Instance == null) return;

        citizenScroll = GUI.BeginScrollView(new Rect(x + 5f, y + 25f, w - 10f, h - 30f),
            citizenScroll, new Rect(0f, 0f, w - 30f, CitizenSpawner.Instance.AllCitizens.Count * 22f));

        float row = 0f;
        foreach (Citizen c in CitizenSpawner.Instance.AllCitizens)
        {
            if (c == null) continue;
            CitizenData d = c.Data;
            GUI.Label(new Rect(0f, row, w - 30f, 20f),
                $"{d.citizenName} ({d.age}) - {d.job} - HP:{d.health:F0} Happy:{d.happiness:F0}");
            row += 22f;
        }

        GUI.EndScrollView();
    }

    void DrawPauseMenu(float screenW, float screenH)
    {
        float w = 260f, h = 240f;
        float x = screenW / 2f - w / 2f, y = screenH / 2f - h / 2f;

        GUI.Box(new Rect(x, y, w, h), "Paused");

        if (GUI.Button(new Rect(x + 20f, y + 40f, w - 40f, 35f), "Resume"))
            paused = false;

        if (GUI.Button(new Rect(x + 20f, y + 80f, w - 40f, 35f), "Save Game"))
            SaveController.Instance?.SaveGame();

        if (GUI.Button(new Rect(x + 20f, y + 120f, w - 40f, 35f), "Load Game"))
            SaveController.Instance?.LoadGame();

        if (GUI.Button(new Rect(x + 20f, y + 160f, w - 40f, 35f), "Quit to Menu"))
        {
            Time.timeScale = 1f;
            UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
        }

        if (SaveController.Instance != null && !string.IsNullOrEmpty(SaveController.Instance.LastActionMessage))
        {
            GUI.Label(new Rect(x + 20f, y + 200f, w - 40f, 30f), SaveController.Instance.LastActionMessage);
        }
    }
}
