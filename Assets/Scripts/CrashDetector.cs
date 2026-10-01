using UnityEngine;
using UnityEngine.SceneManagement;

public class CrashDetector : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        int layerIndex = LayerMask.NameToLayer("Floor");

        if(other.gameObject.layer == layerIndex)
        {
            Debug.Log("Player crashed!");
            //TO_DO: Add logic to handle what happens when the player is crashed (e.g., restart level, show UI, etc.)
            Invoke(nameof(ReloadScene),0); //Reload the scene immediately
        }
    }

    private void ReloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetSceneByName("Level1").buildIndex);
    }
}
