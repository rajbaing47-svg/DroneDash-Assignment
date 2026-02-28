using UnityEngine;

/*This script is responsible for spawning obstacles in front of the player.
 It also increases difficulty over time by: Spawning obstacles faster ,
 Making gaps tighter*/
public class ObstacleSpawner : MonoBehaviour
{
    // List of obstacle prefabs that can be spawned
    public GameObject[] obstaclePrefabs;

    // Reference to the player
    public Transform player;

    //  SPAWN SETTINGS 
    // How far in front of the player the obstacle should spawn
    public float spawnDistance = 30f;

    // Time between each spawn
    public float spawnInterval = 2f;

    // Minimum allowed spawn interval (to limit difficulty)
    public float minSpawnInterval = 0.7f;

    // Horizontal range for spawning (left and right area)
    public float spawnRangeX = 4f;

    // Minimum horizontal range (makes gaps tighter over time)
    public float minSpawnRangeX = 1.5f;


  
    // How fast the difficulty increases over time
    public float difficultyIncreaseRate = 0.05f;



    //Spawn Control
    // Minimum distance required between two obstacles (to prevent overlapping)
    public float minZDistanceBetweenObstacles = 15f;


    // Timer to track when to spawn next obstacle
    private float spawnTimer;

    // Stores the Z position of the last spawned obstacle
    private float lastSpawnZ;


    // Start runs once when the game begins
    void Start()
    {
        // Set the initial last spawn position to player's position
        lastSpawnZ = player.position.z;
    }


    // Update runs every frame
    void Update()
    {
        // Increase timer based on time passed
        spawnTimer += Time.deltaTime;

        // Gradually increase game difficulty
        IncreaseDifficulty();

        // Check if it's time to spawn a new obstacle
        if (spawnTimer >= spawnInterval)
        {
            TrySpawnObstacle();
            spawnTimer = 0f; // Reset timer
        }
    }


    // This function gradually increases the difficulty
    void IncreaseDifficulty()
    {
        // Reduce spawn interval over time (more frequent obstacles)
        spawnInterval -= difficultyIncreaseRate * Time.deltaTime;

        // Make sure it does not go below minimum value
        spawnInterval = Mathf.Clamp(spawnInterval, minSpawnInterval, 5f);

        // Reduce horizontal spawn range (makes gaps tighter)
        spawnRangeX -= difficultyIncreaseRate * Time.deltaTime;

        // Make sure it does not go below minimum range
        spawnRangeX = Mathf.Clamp(spawnRangeX, minSpawnRangeX, 10f);
    }


    // This function checks if we can spawn an obstacle
    void TrySpawnObstacle()
    {
        // Calculate spawn position in front of player
        float spawnZ = player.position.z + spawnDistance;

        // Prevent obstacles from spawning too close to each other
        if (spawnZ - lastSpawnZ < minZDistanceBetweenObstacles)
            return;

        // If distance is safe, spawn obstacle
        SpawnObstacle(spawnZ);

        // Save this position as last spawned position
        lastSpawnZ = spawnZ;
    }


    // This function actually creates the obstacle
    void SpawnObstacle(float spawnZ)
    {
        // Pick a random obstacle from the list
        int randomIndex = Random.Range(0, obstaclePrefabs.Length);
        GameObject obstaclePrefab = obstaclePrefabs[randomIndex];

        // Pick a random X position within allowed range
        float randomX = Random.Range(-spawnRangeX, spawnRangeX);

        // Default Y position
        float spawnY = 0f;

        // Check if this obstacle has custom spawn height
        ObstacleData data = obstaclePrefab.GetComponent<ObstacleData>();
        if (data != null)
        {
            spawnY = data.spawnY;
        }

        // Final spawn position
        Vector3 spawnPosition = new Vector3(
            randomX,spawnY,spawnZ
        );

        // Create the obstacle in the scene
        Instantiate(
            obstaclePrefab,
            spawnPosition,
            obstaclePrefab.transform.rotation
        );
    }
}