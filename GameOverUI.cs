using UnityEngine;
using TMPro;

/* This script shows the final score and high score
 on the Game Over screen.*/
public class GameOverUI : MonoBehaviour
{
    // Text to display the player's final score
    public TextMeshProUGUI finalScoreText;

    // Text to display the highest score achieved
    public TextMeshProUGUI highScoreText;


    // Start runs once when the Game Over scene loads
    void Start()
    {
        // Get the last score saved before game ended
        int finalScore = PlayerPrefs.GetInt("LastScore", 0);

        // Get the saved high score
        int highScore = PlayerPrefs.GetInt("HighScore", 0);

        // Show the final score on screen
        finalScoreText.text = "Score: " + finalScore.ToString();

        // Show the high score on screen
        highScoreText.text = "High Score: " + highScore.ToString();
    }
}