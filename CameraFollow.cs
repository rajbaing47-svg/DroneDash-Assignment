using UnityEngine;

/* This script makes the camera follow the player (drone). 
It keeps a fixed distance from the player using an offset.*/

public class CameraFollow : MonoBehaviour 
{
    // The object that the camera will follow (usually the player)
    public Transform target;

    /* The distance between the camera and the player
     X = left/right , Y = up/down ,  Z = forward/backward */

    public Vector3 offset = new Vector3(0f, 3f, -6f);

    /*- LateUpdate runs after all Update functions
     It is good for camera movement to avoid shaking*/
    
    void LateUpdate()
    {
        // If no target is assigned, stop the function
        if (target == null) return;

        // Set camera position to player's position + offset
        transform.position = target.position + offset;
    }
}