using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    [Header("Obstacle Settings")]
    public GameObject obstaclePrefab;

    public float spawnDistance = 30f;
    public float spawnInterval = 2f;

    [Header("Pathway Limits")]
    public float minX = -3.5f;
    public float maxX = 3.5f;

    [Header("Player")]
    public Transform player;

    private void Start()
    {
        InvokeRepeating(nameof(SpawnObstacle), 1f, spawnInterval);
    }

    private void SpawnObstacle()
    {
        if (player == null)
            return;

        float randomX = Random.Range(minX, maxX);

        Vector3 spawnPosition = new Vector3(
            randomX,
            0.75f,
            player.position.z + spawnDistance
        );

        Instantiate(
            obstaclePrefab,
            spawnPosition,
            Quaternion.identity
        );
    }
}