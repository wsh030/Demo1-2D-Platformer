
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelSelected : MonoBehaviour
{
    [SerializeField] private LevelCatalog catalog;
    //还能再改，这一步是为了让数据源唯一——来自catalog
    private void SelectLevelById(int id)
    {
        if (!GameProgress.IsLevelUnlocked(id)) return;

        LevelEntry entry = catalog.GetById(id);
        if (entry != null)
        {
            SceneManager.LoadScene(entry.sceneName);
        }
    }

    public void SelectLevel01() { SelectLevelById(1); }
    public void SelectLevel02() { SelectLevelById(2); }
    public void SelectLevel03() { SelectLevelById(3); }
    public void SelectLevel04() { SelectLevelById(4); }

    public void SelectLevelBack()
    {
        SceneManager.LoadScene("Menu");
    }
}
