using UnityEngine;

public class FlyingPowerUpSpawner : MonoBehaviour
{
    public GameObject powerUpPrefab;
    public Transform player;

    public float spawnDistance = 50f;
    public float spawnInterval = 100f;

    private float nextSpawnZ = 100f;

    void Update()
    {
        // Создаем усиление перед игроком
        if (player.position.z + spawnDistance > nextSpawnZ)
        {
            SpawnPowerUp();
        }
    }

    void SpawnPowerUp()
    {
        // Выбираем случайную дорожку
        int lane = Random.Range(0, 3);

        float x = 0;

        if (lane == 0) x = -3;
        if (lane == 2) x = 3;

        Vector3 spawnPos = new Vector3(
            x,
            1.5f,
            nextSpawnZ
        );

        // Создаем усиление полета
        Instantiate(
            powerUpPrefab,
            spawnPos,
            Quaternion.identity
        );

        // Смещаем точку следующего спавна вперед
        nextSpawnZ += spawnInterval;
    }
}