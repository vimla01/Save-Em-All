using UnityEngine;

public class HostageTrigger : MonoBehaviour
{
    public HostageRescue hostage;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            hostage.RescueHostage();
        }
    }
}   