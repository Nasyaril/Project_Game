using UnityEngine;

public class Pipa : MonoBehaviour
{
    public float destroyX = -12f;   // batas kiri, setelah itu pipa dihapus

    void Update()
    {
        float speed = DifficultyManager.Instance.CurrentSpeed;
        transform.position += Vector3.left * speed * Time.deltaTime;

        if (transform.position.x < destroyX)
        {
            Destroy(gameObject);
        }
    }
}