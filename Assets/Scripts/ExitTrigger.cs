using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitTrigger : MonoBehaviour
{
public HostageFollow hostageFollow;


private void OnTriggerEnter2D(Collider2D other)
{
    if (other.CompareTag("Player"))
    {
        if (hostageFollow != null && hostageFollow.isRescued)
        {
            Debug.Log("Hostage rescued, exiting level!");

            SceneManager.LoadScene("LevelSuccess");
        }
        else
        {
            Debug.Log("Rescue the hostage first!");
        }
    }
}


}
