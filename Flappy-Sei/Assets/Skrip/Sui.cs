using UnityEngine;

public class Sui : MonoBehaviour
{
    public float jumpForce = 6f;   // kekuatan lompat

    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (GameManager.Instance.IsGameOver) return;   // tidak bisa lompat saat game over

        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            Jump();
        }
    }

    void Jump()
    {
        rb.linearVelocity = new Vector2(0f, jumpForce);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        GameManager.Instance.GameOver();   // nabrak apa pun = game over
    }
}