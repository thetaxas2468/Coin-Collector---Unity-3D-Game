using UnityEngine;

public class CoinCollisionController : MonoBehaviour
{



    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            ScoreManager.score++;
            Destroy(gameObject);
            // add coin collection logic here (e.g., increase score, play sound, etc.)

        }
    }

}
