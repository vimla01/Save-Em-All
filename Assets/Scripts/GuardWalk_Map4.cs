using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class GuardWalk_Map4 : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;
    public Transform pointC;
    public float speed = 2f;

    private Transform[] patrolNodes;
    private int currentNodeIndex = 0;
    private int patrolDirection = 1;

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
        patrolNodes = new Transform[] { pointA, pointB, pointC };
    }

    void FixedUpdate()
    {
        if (pointA == null || pointB == null || pointC == null) return;

        if (vision != null && vision.canSeePlayer)
        {
            rb.linearVelocity = Vector2.zero;

            if (anim != null)
                anim.SetBool("IsMoving", false);

            return;
        }

        Transform target = patrolNodes[currentNodeIndex];
        Vector2 toTarget = (Vector2)target.position - rb.position;

        if (toTarget.magnitude < 0.05f)
        {
            currentNodeIndex += patrolDirection;

            if (currentNodeIndex >= patrolNodes.Length)
            {
                patrolDirection = -1;
                currentNodeIndex = patrolNodes.Length - 2;
            }
            else if (currentNodeIndex < 0)
            {
                patrolDirection = 1;
                currentNodeIndex = 1;
            }
        }

        target = patrolNodes[currentNodeIndex];
        Vector2 dir = ((Vector2)target.position - rb.position).normalized;

        rb.MovePosition(rb.position + dir * speed * Time.fixedDeltaTime);

        if (anim != null)
            anim.SetBool("IsMoving", true);

        if (sr != null && Mathf.Abs(dir.x) > 0.01f)
            sr.flipX = dir.x < 0;
    }
}