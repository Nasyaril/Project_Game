using UnityEngine;

public class PipeVariant : MonoBehaviour
{
    [Header("Referensi (drag dari anak prefab)")]
    public Transform topPipe;
    public Transform bottomPipe;
    public BoxCollider2D scoreZone;

    [Header("Ukuran")]
    public float pipeHalfHeight = 2.84f;   // setengah tinggi satu pipa (unit dunia)

    [Header("Sifat tipe pipa")]
    public float gapMultiplier = 1f;       // celah pipa ini dibanding celah dasar
    public bool growsOverTime = false;     // celah membesar bertahap setelah muncul
    public float growMultiplier = 1.6f;
    public float growDuration = 3f;

    [Header("Efek setelah dilewati")]
    public bool givesSpeedBoost = false;   // kuning: centang (kecepatan naik + celah semua pipa melebar)
    public bool slowsFall = false;         // hijau: centang
    public float fallGravityMultiplier = 0.4f;
    public float slowFallDuration = 4f;

    private float startGap;
    private float growTimer;

    void Start()
    {
        startGap = DifficultyManager.Instance.CurrentGap * gapMultiplier;
    }

    void Update()
    {
        float gap = startGap;

        if (growsOverTime)
        {
            growTimer += Time.deltaTime;
            float t = Mathf.Clamp01(growTimer / growDuration);
            gap = Mathf.Lerp(startGap, startGap * growMultiplier, t);
        }

        // Efek global dari pipa kuning (1 = tidak ada efek)
        gap *= DifficultyManager.Instance.GapEffectMultiplier;

        ApplyGap(gap);
    }

    void ApplyGap(float gap)
    {
        float offset = gap / 2f + pipeHalfHeight;
        topPipe.localPosition = new Vector3(0f, offset, 0f);
        bottomPipe.localPosition = new Vector3(0f, -offset, 0f);
        scoreZone.size = new Vector2(scoreZone.size.x, gap);
    }
}