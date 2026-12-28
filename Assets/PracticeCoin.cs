using UnityEngine;

public class PracticeCoin : MonoBehaviour
{
    bool collected = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!collected && other.gameObject.name == "Player")
        {
            collected = true;
            PracticeScore.Instance?.AddScore(1);
            Destroy(gameObject);
        }
    }
}