using System.Collections.Generic;
using UnityEngine;

public class RoadSpawner : MonoBehaviour
{
    public GameObject roadPrefab;

    public Transform player;

    public int roadsOnScreen = 5;

    private List<GameObject> activeRoads = new List<GameObject>();

    private float roadLength = 50f;

    void Start()
    {
        for (int i = 0; i < roadsOnScreen; i++)
        {
            SpawnRoad(i * roadLength);
        }
    }

    void Update()
    {
        if (player.position.z > activeRoads[1].transform.position.z)
        {
            SpawnRoad(activeRoads[activeRoads.Count - 1].transform.position.z + roadLength);

            DeleteRoad();
        }
    }

    void SpawnRoad(float zPosition)
    {
        GameObject road = Instantiate(
            roadPrefab,
            new Vector3(0, 0, zPosition),
            Quaternion.identity
        );

        activeRoads.Add(road);
    }

    void DeleteRoad()
    {
        Destroy(activeRoads[0]);

        activeRoads.RemoveAt(0);
    }
}