using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishLine : MonoBehaviour
{
    [SerializeField] private float reloadDelay;
    [SerializeField] private ParticleSystem finishEffect;
    
    private int currentLevel = 1;
    private int totalLevels = 2;
    private bool hasFinished;
    private string nextScene;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasFinished) return;

        Rigidbody2D body = other.attachedRigidbody;
        if (body == null || !body.CompareTag("Player")) return;

        PlayerControler player = body.GetComponent<PlayerControler>();
        if (player == null || !player.CanControlPlayer) return;

        if (currentLevel < 1 || currentLevel > totalLevels)
        {
            Debug.LogError("Invalid level configuration.", this);
            return;
        }

        int nextLevel = currentLevel + 1;
        nextScene = nextLevel <= totalLevels
            ? $"Level{nextLevel}"
            : "Menu";

        if (!Application.CanStreamedLevelBeLoaded(nextScene))
        {
            Debug.LogError($"Scene unavailable: {nextScene}", this);
            return;
        }

        hasFinished = true;
        player.CanControlPlayer = false;

        int highestUnlocked = Mathf.Clamp(
            PlayerPrefs.GetInt("unlockedLevel", 1), 1, totalLevels);
        int candidate = Mathf.Min(nextLevel, totalLevels);

        PlayerPrefs.SetInt("unlockedLevel",
            Mathf.Max(highestUnlocked, candidate));
        PlayerPrefs.Save();

        if (finishEffect != null) finishEffect.Play();
        Invoke(nameof(NextLevel), Mathf.Max(0f, reloadDelay));
    }

    private void NextLevel()
    {
        SceneManager.LoadScene(nextScene);
    }
}
