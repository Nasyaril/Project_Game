using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public GameObject gameOverPanel;
    public TextMeshProUGUI finalScoreText;
    public TextMeshProUGUI highScoreText;

    void Start()
    {
        gameOverPanel.SetActive(false);   // panel disembunyikan saat mulai
    }

    void Update()
    {
        scoreText.text = ScoreManager.Instance.Score.ToString();

        if (GameManager.Instance.IsGameOver && !gameOverPanel.activeSelf)
        {
            finalScoreText.text = "Score: " + ScoreManager.Instance.Score;
            highScoreText.text = "Best: " + ScoreManager.Instance.HighScore;
            gameOverPanel.SetActive(true);
        }
    }
}