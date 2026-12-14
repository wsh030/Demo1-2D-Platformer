using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;
using UnityEngine.SceneManagement;

public class GameFlow : MonoBehaviour
{
    public static GameFlow Instance;
    [Header("通关面板")]
    [SerializeField] private GameObject winPanel;
    [SerializeField] private TextMeshProUGUI winScoreText;

    private bool cleared;

    private void Awake()
    {
        if (Instance != null) { Destroy(gameObject);return; }
        Instance = this;
        if (winPanel != null) winPanel.SetActive(false);//隐藏
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape ))
        {
            QuitGame();
        }
    }
    public void QuitGame()
    {
        BackToMenu();
    }

    public void Win()
    {
        if (cleared) return;
        cleared = true;

        int apples = CountManager.Instance.score;

        winScoreText.text = "苹果×" + apples;
        winPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void BackToMenu()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(0);
    }
}
