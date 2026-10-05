using UnityEngine;
using UnityEngine.SceneManagement;

public class CrashDetector : MonoBehaviour
{
    [SerializeField] private ParticleSystem crashEffect; // Particle effect to play when the player crashes
    [SerializeField] private Collider2D headCollider;

    PlayerControler playerControler;

    void Start()
    {
        playerControler = FindAnyObjectByType<PlayerControler>();
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        if(other.otherCollider == headCollider)
        {
            playerControler.CanControlPlayer = false; // Disable player control
            crashEffect.Play(); // Play the crash effect
            Invoke(nameof(ReloadScene),1f); //Reload the scene immediately
        }
    }

    private void ReloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetSceneByName("Level1").buildIndex);
    }
}
