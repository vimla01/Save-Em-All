using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    public bool isDead { get; private set; }

    public void Die()
    {
        if (isDead) return;
        isDead = true;

        // stop movement scripts
        var move = GetComponent<PlayerMovement>();   // rename if yours is different
        if (move != null) move.enabled = false;

        var rb = GetComponent<Rigidbody2D>();
        if (rb != null) rb.linearVelocity = Vector2.zero;

        // hide player or play death anim later
        gameObject.SetActive(false);

        // quick restart (optional)
        // SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}