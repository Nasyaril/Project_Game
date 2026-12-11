using UnityEngine;

public class PipaSpawner : MonoBehaviour
{
    [Header("Prefab")]
    public GameObject bluePipePrefab;
    public GameObject greenPipePrefab;
    public GameObject yellowPipePrefab;

    [Header("Peluang muncul (0 sampai 1)")]
    public float greenChance = 0.25f;
    public float yellowChance = 0.15f;   // sisanya = biru

    [Header("Jeda dan posisi")]
    public float minInterval = 1.5f;
    public float maxInterval = 3.5f;
    public float minY = -2f;
    public float maxY = 2f;

    private float timer;

    void Update()
    {
        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            SpawnPipe();
            timer = Random.Range(minInterval, maxInterval);
        }
    }

    GameObject ChoosePrefab()
    {
        float r = Random.value;   // angka acak 0 sampai 1

        if (r < yellowChance) return yellowPipePrefab;
        if (r < yellowChance + greenChance) return greenPipePrefab;
        return bluePipePrefab;
    }

    void SpawnPipe()
    {
        float y = Random.Range(minY, maxY);
        Vector3 pos = new Vector3(transform.position.x, y, 0f);
        Instantiate(ChoosePrefab(), pos, Quaternion.identity);
    }
}