using UnityEngine;

public class LaserTrigger : MonoBehaviour
{
    public GuardVision_Level2 targetGuard;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (targetGuard != null)
            {
                targetGuard.laserAlert = true;
            }
        }
    }
}