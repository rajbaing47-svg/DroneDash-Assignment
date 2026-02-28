using UnityEngine;
using TMPro;

/* This script manages the player's score during gameplay.
 It increases score over time and saves high score.*/
public class ScoreManager : MonoBehaviour
{
    // Static reference so other scripts can access ScoreManager easily
    public static ScoreManager Instance;

    // UI text to display the score on screen
    public TextMeshProUGUI scoreText;

    // Current score value
    private float score;

    // This checks if the game is over
    private bool isGameOver = false;


    // Awake runs before Start
    void Awake()
    {
        // Set this object as the main ScoreManager instance
        Instance = this;
    }


    // Update runs every frame
    void Update()
    {
        // If game is over, stop updating score
        if (isGameOver) return;

        // Increase score over time
        score += Time.deltaTime * 1f;

        // Show score as whole number (no decimals)
        scoreText.text = "Score: " + Mathf.FloorToInt(score).ToString();
    }


    // This function stops the score when the game ends
    public void StopScore()
    {
        // Mark game as over
        isGameOver = true;

        // Convert score to integer
        int finalScore = Mathf.FloorToInt(score);

        // Get saved high score
        int highScore = PlayerPrefs.GetInt("HighScore", 0);

        // If current score is higher than saved high score
        if (finalScore > highScore)
        {
            // Save new high score
            PlayerPrefs.SetInt("HighScore", finalScore);
        }

        // Save last played score
        PlayerPrefs.SetInt("LastScore", finalScore);
    }
}