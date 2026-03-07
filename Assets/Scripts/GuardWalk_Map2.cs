using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class GuardWalk_Map2 : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;
    public Transform pointC;
    public float speed = 2f;

    private Transform[] points;
    private int currentIndex = 0;
    private int direction = 1;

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
        points = new Transform[] { pointA, pointB, pointC };
    }

    void FixedUpdate()
    {
        if (points.Length == 0) return;

        if (vision != null && vision.canSeePlayer)
        {
            rb.linearVelocity = Vector2.zero;

            if (anim != null)
                anim.SetBool("IsMoving", false);

            return;
        }

        Transform target = points[currentIndex];
        Vector2 toTarget = (Vector2)target.position - rb.position;

        if (toTarget.magnitude < 0.05f)
        {
            currentIndex += direction;

            if (currentIndex >= points.Length)
            {
                direction = -1;
                currentIndex = points.Length - 2;
            }
            else if (currentIndex < 0)
            {
                direction = 1;
                currentIndex = 1;
            }
        }

        target = points[currentIndex];
        Vector2 dir = ((Vector2)target.position - rb.position).normalized;

        rb.MovePosition(rb.position + dir * speed * Time.fixedDeltaTime);

        if (anim != null)
            anim.SetBool("IsMoving", true);

        if (sr != null && Mathf.Abs(dir.x) > 0.01f)
            sr.flipX = dir.x < 0;
    }
}