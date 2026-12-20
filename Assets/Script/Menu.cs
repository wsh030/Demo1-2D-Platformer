using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    public void GameStart()
    {
        SceneManager.LoadScene("Level01");
    }

    public void OpenLevel()
    {
        SceneManager.LoadScene("Level");
    }

    public void GameExit()
    {
        Application.Quit();
    }
}
