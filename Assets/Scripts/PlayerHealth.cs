using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    public bool isDead { get; private set; }

    public void Die()
    {
        if (isDead) return;
        isDead = true;

        Debug.Log("PLAYER DIED");

        PlayerPrefs.SetString("LastLevel", SceneManager.GetActiveScene().name);
        PlayerPrefs.Save();

        SceneManager.LoadScene("LevelFailed");
    }
}