using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishLine : MonoBehaviour
{
    [SerializeField] private float reloadDelay; // Delay before reloading the scene after reaching the finish line
    [SerializeField] private ParticleSystem finishEffect; // Particle effect to play when the player reaches the finish line

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player reached the finish line!");
            finishEffect.Play(); // Play the celebration effect
            int UnlockedLevel = PlayerPrefs.GetInt("unlockedLevel", 1);
            PlayerPrefs.SetInt("unlockedLevel", UnlockedLevel + 1);
            Invoke(nameof(NextLevel), reloadDelay);
        }
    }

    private void NextLevel()
    {
        int unlockedlevel = PlayerPrefs.GetInt("unlockedLevel", 1);
        PlayerPrefs.SetInt("unlockedLevel", unlockedlevel);
        PlayerPrefs.Save();
        if(unlockedlevel > 4)
        {
            SceneManager.LoadScene("Menu"); //TODO: Go to win scene
            return;
        }
        else
        {
            SceneManager.LoadScene($"Level{unlockedlevel+1}");
        }
    }
}
