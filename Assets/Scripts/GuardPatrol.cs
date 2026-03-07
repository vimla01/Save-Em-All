using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class GuardPatrol : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;
    public float speed = 2f;

    private Transform target;
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private GuardVision vision;
    private Animator anim;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        vision = GetComponent<GuardVision>();
        anim = GetComponent<Animator>();
    }

    void Start()
    {
        target = pointB != null ? pointB : pointA;

        // Start idle until it begins moving
        if (anim != null) anim.SetBool("IsMoving", false);
    }

    void FixedUpdate()
    {
        if (pointA == null || pointB == null) return;

        // STOP patrol if guard sees player
        if (vision != null && vision.canSeePlayer)
        {
            rb.linearVelocity = Vector2.zero;

            if (anim != null)
                anim.SetBool("IsMoving", false);

            return;
        }

        Vector2 toTarget = (Vector2)target.position - rb.position;

        // If basically at target, switch
        if (toTarget.magnitude < 0.05f)
        {
            target = (target == pointA) ? pointB : pointA;
            toTarget = (Vector2)target.position - rb.position;
        }

        Vector2 dir = toTarget.normalized;

        rb.MovePosition(rb.position + dir * speed * Time.fixedDeltaTime);

        // Walking anim ON
        if (anim != null)
            anim.SetBool("IsMoving", true);

        // Flip left/right
        if (sr != null && Mathf.Abs(dir.x) > 0.01f)
            sr.flipX = dir.x < 0;
    }
}