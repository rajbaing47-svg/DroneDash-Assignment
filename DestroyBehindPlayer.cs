using UnityEngine;

// This script destroys obstacles after the player passes them.
public class DestroyBehindPlayer : MonoBehaviour
{
    // Reference to the player object
    private Transform player;

    // How far behind the player the object should be destroyed
    public float destroyDistance = 10f;

    // Start runs once when the object is created
    void Start()
    {
        // Find the object with tag "Player" and store its Transform
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    // Update runs every frame
    void Update()
    {
        // Make sure player exists
        if (player != null)
        {
            // Check if the player has moved far ahead of this object
            if (player.position.z > transform.position.z + destroyDistance)
            {
                // Destroy this obstacle to keep the scene clean
                Destroy(gameObject);
            }
        }
    }
}