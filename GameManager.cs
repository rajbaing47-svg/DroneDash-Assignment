using UnityEngine;
using UnityEngine.SceneManagement;

/* This script manages the overall game state.
 It handles Game Over and controls important game logic.*/
public class GameManager : MonoBehaviour
{
    // Static reference so other scripts can access GameManager easily
    public static GameManager Instance;

    // This checks if the game is already over
    private bool isGameOver = false;


    /* Awake runs before Start
     It is used here to create a Singleton (only one GameManager allowed)*/
    void Awake()
    {
        // If no instance exists, make this the main instance
        if (Instance == null)
            Instance = this;
        else
            // If another GameManager exists, destroy this one
            Destroy(gameObject);
    }


    // This function is called when the player hits an obstacle
    public void GameOver()
    {
        // If game is already over, do nothing
        if (isGameOver) return;

        // Mark game as over
        isGameOver = true;

        // Freeze the game (stops all movement and physics)
        Time.timeScale = 0f;

        // Stop the score from increasing
        ScoreManager.Instance.StopScore();

        // Load the GameOver scene
        SceneManager.LoadScene("GameOver");
    }


    // This function lets other scripts check if the game is over
    public bool IsGameOver()
    {
        return isGameOver;
    }
}