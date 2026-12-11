using UnityEngine;

public class ScoreZone : MonoBehaviour
{
    private bool scored;
    private PipeVariant variant;

    void Awake()
    {
        variant = GetComponentInParent<PipeVariant>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (scored) return;
        if (other.GetComponent<Sui>() == null) return;

        scored = true;
        ScoreManager.Instance.AddScore();

        if (variant != null && variant.givesSpeedBoost)
        {
            DifficultyManager.Instance.StartBoost();
        }
    }
}