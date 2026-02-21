using UnityEngine;

public class DoorLock : MonoBehaviour
{
    private BoxCollider2D blockingCollider;

    void Start()
    {
        // Find the NON-trigger collider (the blocker)
        BoxCollider2D[] colliders = GetComponents<BoxCollider2D>();
        foreach (BoxCollider2D col in colliders)
        {
            if (!col.isTrigger)
            {
                blockingCollider = col;
                break;
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        PlayerInventory inventory = other.GetComponent<PlayerInventory>();

        if (inventory != null && inventory.hasKey)
        {
            UnlockDoor();
        }
    }

    void UnlockDoor()
    {
        if (blockingCollider != null)
            blockingCollider.enabled = false;
    }
}