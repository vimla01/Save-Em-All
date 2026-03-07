using UnityEngine;

public class Bullet : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Bullet touched: " + other.name);

        if (other.CompareTag("Player"))
        {
            Debug.Log("PLAYER HIT");

            PlayerHealth player = other.GetComponent<PlayerHealth>();

            if (player == null)
                player = other.GetComponentInParent<PlayerHealth>();

            if (player != null)
            {
                player.Die();
            }

            Destroy(gameObject);
            return;
        }

        if (!other.isTrigger)
        {
            Destroy(gameObject);
        }
    }
}