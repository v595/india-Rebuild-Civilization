using UnityEngine;

public class MainMenuUI : MonoBehaviour
{
    void OnGUI()
    {
        float scale = PlatformInput.UIScale;
        GUI.matrix = Matrix4x4.TRS(Vector2.zero, Quaternion.identity, Vector3.one * scale);
        float screenW = Screen.width / scale;
        float screenH = Screen.height / scale;

        GUI.skin.button.fontSize = 24;
        GUI.skin.label.fontSize = 32;

        float w = 300f, h = 60f;
        float cx = screenW / 2f - w / 2f;
        float cy = screenH / 2f - 100f;

        GUI.Label(new Rect(cx, cy - 120f, w, 60f), "Rebuild India");

        if (GUI.Button(new Rect(cx, cy, w, h), "New Game"))
        {
            GameManager.Instance.StartNewGame();
        }

        // iOS disallows programmatic quit; Application.Quit() is a no-op there.
        if (Application.platform != RuntimePlatform.IPhonePlayer)
        {
            if (GUI.Button(new Rect(cx, cy + h + 20f, w, h), "Quit"))
            {
                GameManager.Instance.QuitGame();
            }
        }

        GUI.matrix = Matrix4x4.identity;
    }
}
