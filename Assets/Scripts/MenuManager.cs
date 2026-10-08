using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public void PlayGame()
    {
        // Load the level1 scene when the player clicks the "Play" button
        SceneManager.LoadScene("Level1");
    }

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
        // Load the specified level scene when the player clicks the corresponding button
        SceneManager.LoadScene("Level" + level);
    }

    public void SelectCharacter(int characterIndex)
    {
        // Store the selected character index in PlayerPrefs for later use
        PlayerPrefs.SetInt("SelectedCharacter", characterIndex);
        PlayerPrefs.Save(); // Save the PlayerPrefs to persist the selected character
    }

}
