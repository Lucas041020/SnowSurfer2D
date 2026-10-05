using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scoreText; // Variable to store the player's score

    public void AddScore(int score)
    {
        scoreText.text = score.ToString("00000"); // Update the score text with the new score
    }
}
