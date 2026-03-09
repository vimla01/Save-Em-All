using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class GuardWalk_Map3 : MonoBehaviour
{
    public Transform point1;
    public Transform point2;
    public Transform point3;
    public float speed = 2f;

    private Transform[] patrolPoints;
    private int currentPointIndex = 0;
    private int moveDirection = 1;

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
        patrolPoints = new Transform[] { point1, point2, point3 };
    }

    void FixedUpdate()
    {
        if (point1 == null || point2 == null || point3 == null) return;

        if (vision != null && vision.canSeePlayer)
        {
            rb.linearVelocity = Vector2.zero;

            if (anim != null)
                anim.SetBool("IsMoving", false);

            return;
        }

        Transform target = patrolPoints[currentPointIndex];
        Vector2 toTarget = (Vector2)target.position - rb.position;

        if (toTarget.magnitude < 0.05f)
        {
            currentPointIndex += moveDirection;

            if (currentPointIndex >= patrolPoints.Length)
            {
                moveDirection = -1;
                currentPointIndex = patrolPoints.Length - 2;
            }
            else if (currentPointIndex < 0)
            {
                moveDirection = 1;
                currentPointIndex = 1;
            }
        }

        target = patrolPoints[currentPointIndex];
        Vector2 dir = ((Vector2)target.position - rb.position).normalized;

        rb.MovePosition(rb.position + dir * speed * Time.fixedDeltaTime);

        if (anim != null)
            anim.SetBool("IsMoving", true);

        if (sr != null && Mathf.Abs(dir.x) > 0.01f)
            sr.flipX = dir.x < 0;
    }
}