using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;

    private Rigidbody2D rb;
    private Vector2 movement;

    private Animator animator;
    private SpriteRenderer sr;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        animator = GetComponentInChildren<Animator>(true);
        sr = GetComponentInChildren<SpriteRenderer>(true);

        if (rb == null) Debug.LogError("PlayerRoot needs Rigidbody2D!");
        if (animator == null) Debug.LogError("MainPlayer needs Animator!");
        if (sr == null) Debug.LogError("MainPlayer needs SpriteRenderer!");
    }

    void Update()
    {
        float inputX = Input.GetAxisRaw("Horizontal");
        float inputY = Input.GetAxisRaw("Vertical");

        if (Mathf.Abs(inputX) > Mathf.Abs(inputY))
            movement = new Vector2(inputX, 0);
        else
            movement = new Vector2(0, inputY);

        movement = movement.normalized;

        if (animator != null)
        {
            animator.SetFloat("MoveX", movement.x);
            animator.SetFloat("MoveY", movement.y);
            animator.SetFloat("Speed", movement.sqrMagnitude);
        }

        // flip only when moving left/right
        if (sr != null)
        {
            if (movement.x > 0) sr.flipX = false;
            else if (movement.x < 0) sr.flipX = true;
        }
    }

    void FixedUpdate()
    {
        if (rb != null)
            rb.linearVelocity = movement * moveSpeed;
    }
}
