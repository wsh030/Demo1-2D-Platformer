
using TMPro;
using UnityEngine;

using UnityEngine.SceneManagement;

public class GameFlow : MonoBehaviour
{
    public static GameFlow Instance;
    [Header("通关面板")]
    [SerializeField] private GameObject winPanel;
    [SerializeField] private TextMeshProUGUI winScoreText;

    [Header("暂停面板")]
    [SerializeField] private GameObject pausePanel;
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

        int apples = CountManager.Instance.score;

        winScoreText.text = "苹果×" + apples;
        winPanel.SetActive(true);
        if (pausePanel != null) pausePanel.SetActive(false);
        Time.timeScale = 0f;
    }

    public void BackToMenu()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(0);
    }
}
