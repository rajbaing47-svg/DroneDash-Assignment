using UnityEngine;

// This script controls the drone movement, tilt effect,
// and detects collision with obstacles.
public class DroneController : MonoBehaviour
{
    // Forward Movement setting 
    // Starting forward speed of the drone
    public float forwardSpeed = 15f;

    // How much the speed increases over time (to increase difficulty)
    public float speedIncreaseRate = 0.2f;

    //  side and height movement setting 
    // Speed for moving left/right and up/down
    public float moveSpeed = 8f;

    // Limit for left and right movement
    public float horizontalLimit = 5f;

    // Minimum height drone can go
    public float minHeight = 1f;

    // Maximum height drone can go
    public float maxHeight = 20f;


    //  TILT SETTINGS 
    // How much the drone tilts when moving left/right
    public float tiltAmount = 20f;

    //  smooth tilt transition is
    public float tiltSmoothSpeed = 5f;


    // Updating  runs every frame
    void Update()
    {
        // Move drone forward automatically
        HandleForwardMovement();

        // Handle left/right and up/down movement
        HandleSideMovement();

        // Add tilt effect when moving sideways
        HandleTilt();
    }


    // This function moves the drone forward continuously
    void HandleForwardMovement()
    {
        // Move drone forward based on current speed
        transform.position += Vector3.forward * forwardSpeed * Time.deltaTime;

        // Slowly increase speed over time to make the game harder
        forwardSpeed += speedIncreaseRate * Time.deltaTime;
    }


    // This function handles player input for movement
    void HandleSideMovement()
    {
        // Get keyboard input (A/D or Arrow keys for horizontal)
        float horizontal = Input.GetAxis("Horizontal");

        // Get keyboard input (W/S or Arrow keys for vertical)
        float vertical = Input.GetAxis("Vertical");

        // Store current position
        Vector3 newPosition = transform.position;

        // Move left and right
        newPosition.x += horizontal * moveSpeed * Time.deltaTime;

        // Move up and down
        newPosition.y += vertical * moveSpeed * Time.deltaTime;

        // Prevent drone from going outside horizontal limits
        newPosition.x = Mathf.Clamp(newPosition.x, -horizontalLimit, horizontalLimit);

        // Prevent drone from going too low or too high
        newPosition.y = Mathf.Clamp(newPosition.y, minHeight, maxHeight);

        // Apply the final position to the drone
        transform.position = newPosition;
    }


    // This function adds a tilt effect when moving left or right
    void HandleTilt()
    {
        // Get horizontal input again
        float horizontal = Input.GetAxis("Horizontal");

        // Calculate how much the drone should tilt
        float targetTilt = -horizontal * tiltAmount;

        // Create a rotation based on tilt
        Quaternion targetRotation = Quaternion.Euler(0, 0, targetTilt);

        // Smoothly rotate the drone toward that tilt
        transform.rotation = Quaternion.Lerp(
            transform.rotation,
            targetRotation,
            tiltSmoothSpeed * Time.deltaTime
        );
    }


    // This function detects collision with obstacles
    void OnTriggerEnter(Collider other)
    {
        // Check if the object we hit has the tag "Obstacle"
        if (other.CompareTag("Obstacle"))
        {
            // Call Game Over from GameManager
            GameManager.Instance.GameOver();
        }
    }
}