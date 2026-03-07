using UnityEngine;

public class GuardVision_Level2 : MonoBehaviour
{
    public Transform player;
    public float viewDistance = 6f;

    public bool canSeePlayer;
    public bool laserAlert = false;

    void Update()
    {
        if (player == null)
        {
            canSeePlayer = false;
            return;
        }

        float distance = Vector2.Distance(transform.position, player.position);
        canSeePlayer = distance <= viewDistance || laserAlert;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = canSeePlayer ? Color.red : Color.yellow;
        Gizmos.DrawWireSphere(transform.position, viewDistance);
    }
}