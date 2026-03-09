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

                // Detect current level number
                string currentScene = SceneManager.GetActiveScene().name;

                if (currentScene.StartsWith("Level"))
                {
                    int currentLevel = int.Parse(currentScene.Replace("Level", ""));

                    int unlockedLevel = PlayerPrefs.GetInt("UnlockedLevel", 1);

                    if (currentLevel >= unlockedLevel)
                    {
                        PlayerPrefs.SetInt("UnlockedLevel", currentLevel + 1);
                        PlayerPrefs.Save();
                    }
                }

                SceneManager.LoadScene("LevelSuccess");
            }
            else
            {
                Debug.Log("Rescue the hostage first!");
            }
        }
    }
}