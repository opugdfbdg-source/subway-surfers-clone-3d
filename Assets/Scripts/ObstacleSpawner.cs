using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    public GameObject obstaclePrefab;
    public GameObject coinPrefab;
    public float spawnInterval = 1.5f;
    public float spawnZ = 20f;
    public float obstacleLength = 10f;

    private float nextSpawnTime = 0f;

    void Update()
    {
        if (GameManager.Instance.IsGameOver) return;

        if (Time.time >= nextSpawnTime)
        {
            Spawn();
            nextSpawnTime = Time.time + spawnInterval;
        }
    }

    void Spawn()
    {
        int lane = Random.Range(0, 3);
        float x = lane == 0 ? -2f : lane == 1 ? 0f : 2f;
        Vector3 spawnPos = new Vector3(x, 0, spawnZ);

        Instantiate(obstaclePrefab, spawnPos, Quaternion.identity);

        if (Random.value > 0.5f)
            Instantiate(coinPrefab, spawnPos + new Vector3(0, 1f, 0), Quaternion.identity);

        spawnZ += obstacleLength;
    }
}