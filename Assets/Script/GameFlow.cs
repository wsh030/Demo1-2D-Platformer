
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameFlow : MonoBehaviour
{
    public static GameFlow Instance;
    [Header("通关面板")]
    [SerializeField] private GameObject winPanel;
    [SerializeField] private TextMeshProUGUI winScoreText;

    [Header("暂停面板")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject nextButton;//通关界面下一关按钮

    [SerializeField] private LevelCatalog catalog;//只读目录

    private bool cleared;
    private bool paused;

    private void Awake()
    {
        if (Instance != null) { Destroy(gameObject);return; }
        Instance = this;
        if (winPanel != null) winPanel.SetActive(false);//隐藏
        if (pausePanel != null) pausePanel.SetActive(false);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape ))
        {
            //QuitGame();
            TogglePause();
        }
    }


    public void TogglePause()
    {
        if (cleared) return;            // 已经通关就不再暂停
        if (paused) ResumeGame();
        else PauseGame();
    }


    public void PauseGame()
    {
        if (cleared || paused) return;
        paused = true;
        Time.timeScale = 0f;            // 暂停游戏
        if (pausePanel != null) pausePanel.SetActive(true);
    }
    public void ResumeGame()
    {
        if (!paused) return;
        paused = false;
        if (pausePanel != null) pausePanel.SetActive(false);
        Time.timeScale = 1f;            // 恢复
    }
    public void Win()
    {
        if (cleared) return;
        cleared = true;
        paused = false;

        StopAmbientMusic();



        int apples = CountManager.Instance.score;
        winScoreText.text = "苹果×" + apples;

        string currentScene = SceneManager.GetActiveScene().name;
        LevelEntry currentLevel = catalog.GetBySceneName(currentScene);
        //最后一关【下一关】按钮失活，变成灰色，通关数据保存。
        if (currentLevel != null)
        {

            LevelEntry next = catalog.GetNext(currentLevel.id);
            GameProgress.MarkLevelCleared(currentLevel.id, apples,next!=null?next.id:0);
            //print(nextButton != null);
            //nextButton.SetActive(next != null);
            if (nextButton.TryGetComponent<Button>(out var button)) button.interactable = (next!=null);
            
        }




        winPanel.SetActive(true);
        if (pausePanel != null) pausePanel.SetActive(false);
        Time.timeScale = 0f;
    }

    public void BackToMenu()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(0);
    }

    public void RestartPlaythisLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    
    public void NextLevel()//下一关按钮引用
    {
        string currentScene = SceneManager.GetActiveScene().name;
        LevelEntry currentLevel = catalog.GetBySceneName(currentScene);
        LevelEntry nextLevel = catalog.GetNext(currentLevel.id);

        if (nextLevel==null)
        {
            return;
        }
        Time.timeScale = 1f;
        SceneManager.LoadScene(nextLevel.sceneName);
    }

    private void StopAmbientMusic()//通关界面，关闭环境声音
    {
        if (Camera.main == null) return;

        AudioSource ambient = Camera.main.GetComponent<AudioSource>();
        if (ambient != null)
        {
            ambient.Stop();
        }

        PlayerSound charater = FindAnyObjectByType<PlayerSound>();
        if (charater != null)
        {
            charater.StopAll();
        }
    }
}
