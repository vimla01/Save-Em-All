using UnityEngine;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public GameObject levelFailedPanel;

    public void LevelFailed()
    {
        StartCoroutine(ShowLevelFailed());
    }

    IEnumerator ShowLevelFailed()
    {
        yield return new WaitForSeconds(5f); // wait 5 seconds

        levelFailedPanel.SetActive(true);
        Time.timeScale = 0f; // pause the game
    }
}