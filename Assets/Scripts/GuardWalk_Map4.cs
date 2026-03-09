using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class GuardWalk_Map4 : MonoBehaviour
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
        target = pointB;
    }

    void FixedUpdate()
    {
        if (pointA == null || pointB == null) return;

        if (vision != null && vision.canSeePlayer)
        {
            rb.linearVelocity = Vector2.zero;

            if (anim != null)
                anim.SetBool("IsMoving", false);

            return;
        }

        Vector2 dir = ((Vector2)target.position - rb.position).normalized;

        rb.MovePosition(rb.position + dir * speed * Time.fixedDeltaTime);

        if (anim != null)
            anim.SetBool("IsMoving", true);

        if (sr != null && Mathf.Abs(dir.x) > 0.01f)
            sr.flipX = dir.x < 0;

        if (Vector2.Distance(rb.position, target.position) < 0.05f)
        {
            target = target == pointA ? pointB : pointA;
        }
    }
}