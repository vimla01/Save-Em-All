using UnityEngine;

public class HostageFollow : MonoBehaviour
{
    public Transform player;
    public float followSpeed = 2f;
    public float stopDistance = 1.2f;

    private Animator animator;
    private bool isRescued = false;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (!isRescued || player == null)
            return;

        float distance = Vector2.Distance(transform.position, player.position);

        if (distance > stopDistance)
        {
            Vector2 direction = (player.position - transform.position).normalized;
            transform.position += (Vector3)(direction * followSpeed * Time.deltaTime);

            animator.Play("Hostage_walk_down"); // temporary
        }
        else
        {
            animator.Play("Hostage_Idle_Stand");
        }
    }

    public void EnableFollow()
    {
        isRescued = true;
    }
}