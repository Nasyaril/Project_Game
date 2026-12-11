using UnityEngine;

public class DifficultyManager : MonoBehaviour
{
    public static DifficultyManager Instance;

    [Header("Kecepatan pipa")]
    public float baseSpeed = 3f;
    public float speedPerScore = 0.15f;     // tambahan kecepatan tiap 1 skor
    public float maxSpeed = 8f;

    [Header("Celah pipa")]
    public float baseGap = 3.2f;            // celah awal
    public float gapShrinkPerScore = 0.03f; // celah menyempit tiap 1 skor
    public float minGap = 2.6f;             // batas tersempit

    [Header("Efek pipa kuning")]
    public float boostMultiplier = 1.6f;    // kecepatan x ini selama efek
    public float boostDuration = 4f;        // lama efek (detik)
    public float boostGapMultiplier = 1.5f; // celah SEMUA pipa x ini selama efek
    public float gapBlendSpeed = 1.5f;      // kecepatan celah melebar/menyempit kembali

    private float boostTimer;

    public float GapEffectMultiplier { get; private set; } = 1f;

    void Awake()
    {
        Instance = this;
    }

    void Update()
    {
        if (boostTimer > 0f) boostTimer -= Time.deltaTime;

        // Pengali celah bergerak pelan menuju target, bukan loncat tiba-tiba
        float target = boostTimer > 0f ? boostGapMultiplier : 1f;
        GapEffectMultiplier = Mathf.MoveTowards(GapEffectMultiplier, target, gapBlendSpeed * Time.deltaTime);
    }

    public float CurrentSpeed
    {
        get
        {
            float speed = baseSpeed + ScoreManager.Instance.Score * speedPerScore;
            speed = Mathf.Min(speed, maxSpeed);
            if (boostTimer > 0f) speed *= boostMultiplier;
            return speed;
        }
    }

    public float CurrentGap
    {
        get
        {
            float gap = baseGap - ScoreManager.Instance.Score * gapShrinkPerScore;
            return Mathf.Max(gap, minGap);
        }
    }

    public void StartBoost()
    {
        boostTimer = boostDuration;
    }
}