using UnityEngine;

public class HostageFollow : MonoBehaviour
{
    public Transform player;
    public float followSpeed = 3f;
    public float startFollowDistance = 1.8f;
    public float stopFollowDistance = 1.2f;

    private Animator animator;
    private SpriteRenderer sr;

    public bool isRescued = false;

    private bool isFollowing = false;
    private Vector2 lastMoveDir = Vector2.down;

    void Start()
    {
        animator = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (!isRescued || player == null)
        {
            SetIdle();
            return;
        }

        Vector2 currentPos = transform.position;
        Vector2 targetPos = player.position;
        Vector2 toPlayer = targetPos - currentPos;
        float distance = toPlayer.magnitude;

        if (!isFollowing && distance > startFollowDistance)
            isFollowing = true;

        if (isFollowing && distance < stopFollowDistance)
            isFollowing = false;

        if (isFollowing)
        {
            Vector2 newPos = Vector2.MoveTowards(currentPos, targetPos, followSpeed * Time.deltaTime);
            Vector2 moveDir = newPos - currentPos;

            transform.position = newPos;

            if (moveDir.sqrMagnitude > 0.0001f)
            {
                moveDir.Normalize();
                lastMoveDir = moveDir;

                if (animator != null)
                {
                    animator.SetFloat("Speed", 1f);
                    animator.SetFloat("MoveX", moveDir.x);
                    animator.SetFloat("MoveY", moveDir.y);
                }

                if (sr != null)
                {
                    if (moveDir.x > 0.1f) sr.flipX = false;
                    else if (moveDir.x < -0.1f) sr.flipX = true;
                }
            }
            else
            {
                SetIdle();
            }
        }
        else
        {
            SetIdle();
        }
    }

    void SetIdle()
    {
        if (animator != null)
        {
            animator.SetFloat("Speed", 0f);
            animator.SetFloat("MoveX", lastMoveDir.x);
            animator.SetFloat("MoveY", lastMoveDir.y);
        }
    }

    public void EnableFollow()
    {
        isRescued = true;
    }
}