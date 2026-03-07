using UnityEngine;
using UnityEngine.SceneManagement;

public class FailMenu : MonoBehaviour
{
    public void Replay()
    {
        string lastLevel = PlayerPrefs.GetString("LastLevel", "");

        if (string.IsNullOrEmpty(lastLevel))
        {
            Debug.LogError("LastLevel is empty. Player death did not save the level name.");
            return;
        }

        SceneManager.LoadScene(lastLevel);
    }

    public void QuitGame()
    {
        SceneManager.LoadScene("MainMenu");
    }
}