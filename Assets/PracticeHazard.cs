using UnityEngine;

public class PracticeHazard : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.name == "Player")
        {
            PracticePlayer p = other.GetComponent<PracticePlayer>();
            if (p != null)
            {
                p.Respawn();
            }
        }
    }
}