using UnityEngine;
using UnityEngine.SceneManagement;

/* This script is used to load different scenes in the game.
 It is usually connected to UI buttons (Play, Menu, Quit).*/
public class SceneLoader : MonoBehaviour
{
    // This function loads the Gameplay scene
    public void LoadGameplay()
    {
        // Make sure time scale is normal (in case it was paused)
        Time.timeScale = 1f;

        // Load the Gameplay scene
        SceneManager.LoadScene("Gameplay");
    }

    // This function loads the Main Menu scene
    public void LoadMainMenu()
    {
        // Reset time scale to normal
        Time.timeScale = 1f;

        // Load the Main Menu scene
        SceneManager.LoadScene("MainMenu");
    }

    // This function closes the game
    public void QuitGame()
    {
        // Quit the application (works in built game)
        Application.Quit();

        // This message shows only in Unity Editor (for testing)
        Debug.Log("Quit Game");
    }
}