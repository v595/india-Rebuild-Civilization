using UnityEngine;

public class GameUIManager : MonoBehaviour
{
    private bool paused;
    private bool showCityInfo;
    private bool showCitizenList;
    private Vector2 citizenScroll;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape)) paused = !paused;
        if (Input.GetKeyDown(KeyCode.C)) showCityInfo = !showCityInfo;
        if (Input.GetKeyDown(KeyCode.Z)) showCitizenList = !showCitizenList;

        Time.timeScale = paused ? 0f : 1f;
    }

    void OnGUI()
    {
        DrawHotkeyBar();
        if (showCityInfo) DrawCityInfo();
        if (showCitizenList) DrawCitizenList();
        if (paused) DrawPauseMenu();
    }

    void DrawHotkeyBar()
    {
        GUI.Label(new Rect(10f, Screen.height - 90f, 500f, 20f),
            "C: City Info   Z: Citizens   G: Government   T: Research   Esc: Pause");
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

    void DrawPauseMenu()
    {
        float w = 260f, h = 240f;
        float x = Screen.width / 2f - w / 2f, y = Screen.height / 2f - h / 2f;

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
