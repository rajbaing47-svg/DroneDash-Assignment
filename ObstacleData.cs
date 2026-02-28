using UnityEngine;

// This script stores extra data for each obstacle.
// Right now, it only stores the height (Y position)
// where the obstacle should spawn.
public class ObstacleData : MonoBehaviour
{
    // The height at which this obstacle will be spawned.
    // Different obstacles can have different spawn heights.
    public float spawnY = 0f;
}