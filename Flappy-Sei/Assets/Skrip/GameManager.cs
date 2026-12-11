using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;   // akses mudah dari script lain

    public float restartDelay = 0.5f;     // jeda sebelum boleh restart (detik)

    public bool IsGameOver { get; private set; }

    private float gameOverTime;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;   // pastikan game berjalan normal saat mulai
    }

    void Update()
    {
        if (!IsGameOver) return;

        bool pressed = Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0);
        bool delayPassed = Time.unscaledTime - gameOverTime > restartDelay;

        if (pressed && delayPassed)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    public void GameOver()
    {
        if (IsGameOver) return;

        IsGameOver = true;
        gameOverTime = Time.unscaledTime;
        Time.timeScale = 0f;   // bekukan semua gerakan
    }
}