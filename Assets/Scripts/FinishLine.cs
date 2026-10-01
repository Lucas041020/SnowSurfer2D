using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishLine : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player reached the finish line!");
            //TO_DO: Add logic to handle what happens when the player reaches the finish line (e.g., load next level, show UI, etc.)
            Invoke(nameof(ReloadScene), 1f); //Reload the scene after 2 seconds
        }
    }

    private void ReloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetSceneByName("Level1").buildIndex);
    }
}
