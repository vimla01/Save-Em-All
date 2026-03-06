using UnityEngine;

public class GuardKillZone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerHealth player = other.GetComponent<PlayerHealth>();

            if (player == null)
                player = other.GetComponentInParent<PlayerHealth>();

            if (player != null)
            {
                player.Die();
            }
        }
    }
}