using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float stepDistance = 1f;   // distance of one step

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer sr;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponentInChildren<Animator>(true);
        sr = GetComponentInChildren<SpriteRenderer>(true);
    }

    public void MoveUp()
    {
        Move(Vector2.up);
    }

    public void MoveDown()
    {
        Move(Vector2.down);
    }

    public void MoveLeft()
    {
        Move(Vector2.left);
    }

    public void MoveRight()
    {
        Move(Vector2.right);
    }

    void Move(Vector2 direction)
    {
        Vector2 newPosition = rb.position + direction * stepDistance;
        rb.MovePosition(newPosition);

        if (animator != null)
        {
            animator.SetFloat("MoveX", direction.x);
            animator.SetFloat("MoveY", direction.y);
            animator.SetFloat("Speed", 1);
        }

        if (sr != null)
        {
            if (direction.x > 0)
                sr.flipX = false;
            else if (direction.x < 0)
                sr.flipX = true;
        }
    }
}