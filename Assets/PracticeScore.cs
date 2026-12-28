using UnityEngine;

public class PracticeScore : MonoBehaviour
{
    public static PracticeScore Instance;
    public int score = 0;

    void Awake()
    {
        Instance = this;
    }

    public void AddScore(int amount)
    {
        score += amount;
    }

    void OnGUI()
    {
        GUI.Label(new Rect(20, 10, 250, 30), "Coins: " + score);
    }
}