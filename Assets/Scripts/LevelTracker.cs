using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelTracker : MonoBehaviour
{
    void Start()
    {
        string currentLevel = SceneManager.GetActiveScene().name;
        PlayerPrefs.SetString("LastLevel", currentLevel);
    }
}