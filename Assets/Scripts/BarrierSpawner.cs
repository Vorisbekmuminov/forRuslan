using UnityEngine;

public class BarrierSpawner : MonoBehaviour
{
    public GameObject barrierPrefab;
    public Transform player;

    public float spawnDistance = 40f;
    public float spawnInterval = 15f;

    private float nextSpawnZ = 30f;

    void Update()
    {
        // Спавним новый барьер, когда игрок приближается к точке спавна
        if (player.position.z + spawnDistance > nextSpawnZ)
        {
            SpawnBarrier();
        }
    }

    private void SpawnBarrier()
    {
        // Выбираем случайную дорожку для препятствия
        int lane = Random.Range(0, 3);

        float x = 0;

        if (lane == 0) x = -3;
        if (lane == 2) x = 3;

        Vector3 pos = new Vector3(x, 1.5f, nextSpawnZ);

        Instantiate(barrierPrefab, pos, Quaternion.identity);

        // Перемещаем точку следующего спавна вперед
        nextSpawnZ += spawnInterval;
    }
}