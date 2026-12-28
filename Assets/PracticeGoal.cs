using UnityEngine;
using UnityEngine.SceneManagement;

public class PracticeGoal : MonoBehaviour
{
    PracticePlayer player;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.name == "Player")
        {
            player = other.GetComponent<PracticePlayer>();
            if (player != null)
            {
                player.won = true;
            }
        }
    }

    void OnGUI()
    {
        if (player == null || !player.won) return;

        GUIStyle titleStyle = new GUIStyle(GUI.skin.label);
        titleStyle.fontSize = 36;
        titleStyle.fontStyle = FontStyle.Bold;
        titleStyle.alignment = TextAnchor.MiddleCenter;
        titleStyle.normal.textColor = Color.white;

        GUIStyle buttonStyle = new GUIStyle(GUI.skin.button);
        buttonStyle.fontSize = 20;
        buttonStyle.fontStyle = FontStyle.Bold;

        float w = 360;
        float h = 150;
        float x = (Screen.width - w) / 2f;
        float y = (Screen.height - h) / 2f;

        GUI.Box(new Rect(x, y, w, h), "");
        GUI.Label(new Rect(x, y + 20, w, 50), "Level completed!", titleStyle);

        if (GUI.Button(new Rect(x + 90, y + 85, 180, 45), "Play again", buttonStyle))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}