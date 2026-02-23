using UnityEngine;

public class CCTV : MonoBehaviour
{
    public GameObject visionArea;   // triangle object reference
    public bool isActive = true;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isActive) return;

        if (other.CompareTag("Player"))
        {
            Debug.Log("Player detected by CCTV");
        }
    }

    public void DisableCCTV()
    {
        isActive = false;
        visionArea.SetActive(false);
        Debug.Log("CCTV Disabled");
    }
}
