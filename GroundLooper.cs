using UnityEngine;

/* This script makes the ground repeat endlessly. When the player moves forward,
 the ground piece moves ahead to create an infinite effect.*/
public class GroundLooper : MonoBehaviour
{
    // Reference to the player (drone)
    public Transform player;

    // Length of one ground piece
    public float groundLength = 50f;


    // Update runs every frame
    void Update()
    {
        // Check if the player has moved far enough ahead
        if (player.position.z - transform.position.z > groundLength)
        {
            // If yes, move the ground forward
            RepositionGround();
        }
    }


    // This function moves the ground ahead
    void RepositionGround()
    {
        // Get current position
        Vector3 newPosition = transform.position;

        /*Move it forward by 3 ground lengths
         (Used when you have 3 ground pieces rotating)*/
        newPosition.z += groundLength * 3f;

        // Apply new position
        transform.position = newPosition;
    }
}