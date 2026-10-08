using UnityEngine;
using UnityEngine.UI;

public class LevelSelector : MonoBehaviour
{
    void Start()
    {
        int unLockedLevel = PlayerPrefs.GetInt("unlockedLevel", 1); // Get the highest unlocked level from PlayerPrefs, default to 1 if not set
        Transform levels = transform.GetChild(1); // Get the child transform that contains the level buttons
        Debug.Log(unLockedLevel);
        for (int i = 0; i < levels.childCount; i++)
        {
            Debug.Log(i < unLockedLevel);
            Button levelButton = levels.GetChild(i).GetComponent<Button>(); // Get the Button component of each level button
            levelButton.interactable = i < unLockedLevel; // Set the button's interactability based on the unlocked level
        }
    }
}
