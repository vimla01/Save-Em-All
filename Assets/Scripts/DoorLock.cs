using UnityEngine;

public class DoorLock : MonoBehaviour
{
    public Sprite lockedSprite;
    public Sprite unlockedSprite;

    private SpriteRenderer sr;
    private BoxCollider2D doorCollider;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        doorCollider = GetComponent<BoxCollider2D>();

        sr.sprite = lockedSprite;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player"))
            return;

        PlayerInventory inventory = collision.gameObject.GetComponent<PlayerInventory>();

        if (inventory != null && inventory.hasKey)
        {
            UnlockDoor();
        }
    }

    void UnlockDoor()
    {
        sr.sprite = unlockedSprite;
        doorCollider.enabled = false;   // 🔥 THIS is the key line
        Debug.Log("🔓 Door unlocked");
    }
}