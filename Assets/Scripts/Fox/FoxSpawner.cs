using UnityEngine;

public class FoxSpawner : MonoBehaviour
{
    // Spawning
    public GameObject foxPrefab;
    public FoxSpawnPoint[] spawnPoints;
    public float spawnInterval = 3f;

    // Difficulty scaling
    public float minSpawnInterval = 0.5f;
    public float difficultyIncreaseInterval = 10f;
    public float spawnIntervalDecrease = 0.25f;

    // References
    public Transform duck;
    public GridPathfinding gridPathfinding;

    private float spawnTimer;
    private float difficultyTimer;

    private void Start()
    {
        spawnTimer = spawnInterval;
        difficultyTimer = difficultyIncreaseInterval;
    }

    private void Update()
    {
        UpdateDifficulty();

        spawnTimer -= Time.deltaTime;
        if (spawnTimer > 0f)
        {
            return;
        }
        SpawnFox();
        spawnTimer = spawnInterval;
    }

    private void UpdateDifficulty()
    {
        difficultyTimer -= Time.deltaTime;
        if (difficultyTimer > 0f)
        {
            return;
        }
        difficultyTimer = difficultyIncreaseInterval;
        spawnInterval = Mathf.Max(minSpawnInterval, spawnInterval - spawnIntervalDecrease);
    }

    private void SpawnFox()
    {
        int randomIndex = Random.Range(0, spawnPoints.Length);
        FoxSpawnPoint selectedSpawnPoint = spawnPoints[randomIndex];
        GameObject fox = Instantiate(
            foxPrefab,
            selectedSpawnPoint.transform.position,
            Quaternion.identity
        );
        FoxController foxController = fox.GetComponent<FoxController>();
        foxController.duck = duck;
        foxController.gridPathfinding = gridPathfinding;
        foxController.waterEntryPoint = selectedSpawnPoint.waterEntryPoint;
    }
}