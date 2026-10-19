using UnityEngine;
using TMPro;

public class GameMenu : MonoBehaviour
{
    [SerializeField] private LevelFlow levelFlow;
    [SerializeField] private GameObject darkOverlay;
    [SerializeField] private GameObject continueButton;
    [SerializeField] private TMP_Text menuTitle;

    public void HideMenu()
    {
        darkOverlay.SetActive(false);
    }

    public void ShowPauseMenu()
    {
        menuTitle.text = "PAUSE";
        continueButton.SetActive(true);
        darkOverlay.SetActive(true);
    }

    public void ShowDeathMenu()
    {
        menuTitle.text = "YOU ARE DEAD";
        continueButton.SetActive(false);
        darkOverlay.SetActive(true);
    }
    public void ContinueGame()
    {
        levelFlow.ContinueGame();
    }

    public void RestartLevel()
    {
        levelFlow.RestartLevel();
    }

    public void GoToMainMenu()
    {
        levelFlow.GoToMainMenu();
    }
}
