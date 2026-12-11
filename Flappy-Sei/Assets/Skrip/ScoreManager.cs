using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    public int Score { get; private set; }
    public int HighScore { get; private set; }

    void Awake()
    {
        Instance = this;
        HighScore = PlayerPrefs.GetInt("HighScore", 0);   // ambil skor terbaik yang tersimpan
    }

    public void AddScore()
    {
        if (GameManager.Instance.IsGameOver) return;
        Score++;
    }

    public void SaveHighScore()
    {
        if (Score > HighScore)
        {
            HighScore = Score;
            PlayerPrefs.SetInt("HighScore", HighScore);
            PlayerPrefs.Save();
        }
    }
}