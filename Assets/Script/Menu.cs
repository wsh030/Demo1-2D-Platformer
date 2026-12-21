
using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    [SerializeField] private LevelCatalog catalog;
    public void GameStart()
    {
        LevelEntry target=null;
       // SceneManager.LoadScene("Level01");
       for(int i = catalog.Count - 1; i >= 0; i--)
       {
            LevelEntry entry = catalog.GetByIndex(i);
            if (GameProgress.IsLevelUnlocked(entry.id))
            {
                
                target = entry;
                break;
            }
       }

       //target一定不为空
        SceneManager.LoadScene(target.sceneName);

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
