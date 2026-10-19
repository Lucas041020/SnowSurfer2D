using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{

    public void QuitGame()
    {
        // Quit the application when the player clicks the "Quit" button
        Application.Quit();
    }

    public void GoToMenu()
    {
        // Load the main menu scene when the player clicks the "Menu" button
        SceneManager.LoadScene("Menu");
    }

    public void GoToCredits()
    {
        // Load the credits scene when the player clicks the "Credits" button
        SceneManager.LoadScene("Credits");
    }

    public void GoToSelectCharacter()
    {
        SceneManager.LoadScene("SelectCharacter");
    }

    public void GoToSelectLevel()
    {
        SceneManager.LoadScene("SelectLevel");
    }

    public void GoToLevel(int level)
    {
        if (!TryGetComponent<LevelSelector>(out var selector))
        {
            Debug.LogError(
                "GoToLevel necesita LevelSelector en este mismo objeto.",
                this
            );

            return;
        }

        if (!selector.IsLevelUnlocked(level))
        {
            Debug.Log($"El nivel {level} está bloqueado.");
            return;
        }

        string sceneName = $"Level{level}";

        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogWarning(
                $"Añade la escena {sceneName} a la lista de compilación."
            );

            return;
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }

    public void SelectCharacter(int characterIndex)
    {
        // Store the selected character index in PlayerPrefs for later use
        PlayerPrefs.SetInt("SelectedCharacter", characterIndex);
        PlayerPrefs.Save(); // Save the PlayerPrefs to persist the selected character
    }

}
