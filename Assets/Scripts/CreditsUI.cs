using UnityEngine;

public class CreditsUI : MonoBehaviour
{
    [SerializeField] private CanvasGroup backButton;
    [SerializeField] private Animator backButtonAnimator;

    private void Awake()
    {
        if (backButton == null || backButtonAnimator == null)
        {
            Debug.LogError(
                "Asigna el CanvasGroup y el Animator del botón.",
                this
            );

            return;
        }

        SetButtonVisible(false);
        backButtonAnimator.enabled = false;
    }

    public void ShowBackButton()
    {
        if (backButton == null || backButtonAnimator == null)
        {
            return;
        }

        backButtonAnimator.enabled = true;

        backButtonAnimator.Play(
            "Base Layer.BackToMenuAppear",
            0,
            0f
        );

        // Coloca el botón en la primera pose antes de mostrarlo.
        backButtonAnimator.Update(0f);

        SetButtonVisible(true);
    }

    private void SetButtonVisible(bool visible)
    {
        backButton.alpha = visible ? 1f : 0f;
        backButton.interactable = visible;
        backButton.blocksRaycasts = visible;
    }
}