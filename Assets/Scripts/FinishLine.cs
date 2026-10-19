using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishLine : MonoBehaviour
{
    [SerializeField, Min(0f)]
    private float reloadDelay = 1f;

    [SerializeField] private ParticleSystem finishEffect;
    [SerializeField] private LevelFlow levelFlow;
    [SerializeField] private CoinManager coinManager;

    [SerializeField]
    private string levelSelectionScene = "SelectLevel";

    private bool hasFinished;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasFinished)
        {
            return;
        }

        Rigidbody2D body = other.attachedRigidbody;

        if (body == null ||
            !body.CompareTag("Player") ||
            !body.TryGetComponent<PlayerControler>(out _))
        {
            return;
        }

        if (levelFlow == null ||
            coinManager == null ||
            !coinManager.IsReady)
        {
            Debug.LogError(
                "Revisa LevelFlow y CoinManager en la meta.",
                this
            );

            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(
            levelSelectionScene))
        {
            Debug.LogError(
                $"La escena {levelSelectionScene} no está disponible.",
                this
            );

            return;
        }

        if (!levelFlow.TryCompleteLevel())
        {
            return;
        }

        hasFinished = true;
        coinManager.SaveCompletedRun();

        if (finishEffect != null)
        {
            finishEffect.Play();
        }

        Invoke(nameof(ReturnToLevelSelection), reloadDelay);
    }

    private void ReturnToLevelSelection()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(levelSelectionScene);
    }
}