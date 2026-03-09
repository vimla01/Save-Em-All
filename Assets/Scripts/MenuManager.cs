using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour

{
    public void PlayGame()
{
    SceneManager.LoadScene("Levels");
}


    public void OpenSettings()
    {
        SceneManager.LoadScene("Instruction");
    }

    public void LoadLevel1()
{
        SceneManager.LoadScene("Level1");
}

  public void LoadLevel2()
{
    SceneManager.LoadScene("Level2");
}

 public void LoadLevel3()
{
    SceneManager.LoadScene("Level3");
}

 public void LoadLevel4()
{
    SceneManager.LoadScene("Level4");
}


}
