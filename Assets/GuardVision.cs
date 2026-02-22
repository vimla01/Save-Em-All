using UnityEngine;

public class GuardVision : MonoBehaviour
{
    public Transform player;
    public float viewDistance = 6f;

    public bool canSeePlayer;

    void Update()
    {
        if (player == null)
        {
            canSeePlayer = false;
            return;
        }

        float distance = Vector2.Distance(transform.position, player.position);
        canSeePlayer = distance <= viewDistance;
    }

    // Only draws in Scene view when guard is selected
    void OnDrawGizmosSelected()
    {
        Gizmos.color = canSeePlayer ? Color.red : Color.yellow;
        Gizmos.DrawWireSphere(transform.position, viewDistance);
    }
}