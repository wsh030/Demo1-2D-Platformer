
using TMPro;
using UnityEngine;

public class CountManager : MonoBehaviour//金币分数管理
{
    public static CountManager Instance;//全局单例
    public TextMeshProUGUI scoreText;
    private int currentScore = 0;
    public int score => currentScore;
    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void AddScore(int amount)
    {
        currentScore += amount;
        scoreText.text = "：" + currentScore.ToString();
    }

    
}
