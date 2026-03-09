using UnityEngine;
using UnityEngine.SceneManagement;

public class ResumeGame : MonoBehaviour
{
    public void Resume()
    {
        SceneManager.LoadScene("Resume");
    }
}