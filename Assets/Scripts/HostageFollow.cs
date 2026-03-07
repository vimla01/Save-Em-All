using UnityEngine;

public class HostageFollow : MonoBehaviour
{
    public Transform player;
    public float followSpeed = 2f;
    public float stopDistance = 1.2f;

    private Animator animator;
    private SpriteRenderer sr;

    public bool isRescued = false;

    void Start()
    {
        animator = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (!isRescued || player == null)
        {
            if (animator != null)
                animator.SetFloat("Speed", 0f);
            return;
        }

        Vector2 direction = player.position - transform.position;
        float distance = direction.magnitude;

        if (distance > stopDistance)
        {
            direction = direction.normalized;

            transform.position += (Vector3)(direction * followSpeed * Time.deltaTime);

            if (animator != null)
            {
                animator.SetFloat("Speed", 1f);
                animator.SetFloat("MoveX", direction.x);
                animator.SetFloat("MoveY", direction.y);
            }

            // flip only for left/right
            if (sr != null)
            {
                if (direction.x > 0.1f)
                    sr.flipX = false;
                else if (direction.x < -0.1f)
                    sr.flipX = true;
            }
        }
        else
        {
            if (animator != null)
                animator.SetFloat("Speed", 0f);
        }
    }

    public void EnableFollow()
    {
        isRescued = true;
    }
}