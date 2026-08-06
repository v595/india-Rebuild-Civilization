using UnityEngine;

public class MainMenuUI : MonoBehaviour
{
    void OnGUI()
    {
        GUI.skin.button.fontSize = 24;
        GUI.skin.label.fontSize = 32;

        float w = 300f, h = 60f;
        float cx = Screen.width / 2f - w / 2f;

        GUI.Label(new Rect(cx, 80f, w, 60f), "Rebuild India");

        if (GUI.Button(new Rect(cx, 200f, w, h), "New Game"))
        {
            GameManager.Instance.StartNewGame();
        }

        if (GUI.Button(new Rect(cx, 280f, w, h), "Quit"))
        {
            GameManager.Instance.QuitGame();
        }
    }
}
