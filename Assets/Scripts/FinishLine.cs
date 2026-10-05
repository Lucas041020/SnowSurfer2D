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
            Invoke(nameof(ReloadScene), reloadDelay);
        }
    }

    private void ReloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetSceneByName("Level1").buildIndex);
    }
}
