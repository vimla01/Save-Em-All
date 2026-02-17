using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;

    private Rigidbody2D rb;
    private Vector2 movement;

    // Animator & SpriteRenderer are on the CHILD (MainPlayer)
    private Animator animator;
    private SpriteRenderer sr;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        // Find components in children
        animator = GetComponentInChildren<Animator>();
        sr = GetComponentInChildren<SpriteRenderer>();
    }

    void Update()
    {
        float inputX = Input.GetAxisRaw("Horizontal");
        float inputY = Input.GetAxisRaw("Vertical");

        // Prevent diagonal flicker (priority system)
        if (Mathf.Abs(inputX) > Mathf.Abs(inputY))
        {
            movement.x = inputX;
            movement.y = 0;
        }
        else
        {
            movement.x = 0;
            movement.y = inputY;
        }

        movement = movement.normalized;

        // Update Animator (on child)
        if (animator != null)
        {
            animator.SetFloat("MoveX", movement.x);
            animator.SetFloat("MoveY", movement.y);
            animator.SetFloat("Speed", movement.sqrMagnitude);
        }

        // Flip sprite (on child)
        if (sr != null && movement.x != 0)
        {
            sr.flipX = movement.x < 0;
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = movement * moveSpeed;
    }
}
