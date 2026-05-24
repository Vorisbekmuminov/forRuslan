using UnityEngine;

public class EnergySpawner : MonoBehaviour
{
    public GameObject energyPrefab;
    public Transform player;

    public float spawnDistance = 30f;
    public float spawnInterval = 10f;

    private float nextSpawnZ = 20f;

    void Update()
    {
        // Создаем энергию перед игроком
        if (player.position.z + spawnDistance > nextSpawnZ)
        {
            SpawnEnergy();
        }
    }

    private void SpawnEnergy()
    {
        // Выбираем случайную дорожку
        int lane = Random.Range(0, 3);

        float x = 0;

        if (lane == 0) x = -3;
        if (lane == 2) x = 3;

        Vector3 pos = new Vector3(x, 1, nextSpawnZ);

        // Создаем объект энергии
        Instantiate(energyPrefab, pos, Quaternion.identity);

        // Смещаем точку следующего спавна вперед
        nextSpawnZ += spawnInterval;
    }
}