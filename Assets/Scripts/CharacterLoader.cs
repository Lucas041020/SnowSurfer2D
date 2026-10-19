using UnityEngine;

public class CharacterLoader : MonoBehaviour
{
    [SerializeField] private GameObject character0;
    [SerializeField] private GameObject character1;

    void Awake()
    {
        int selectedCharacter = PlayerPrefs.GetInt("SelectedCharacter", 0);

        character0.SetActive(selectedCharacter == 0);
        character1.SetActive(selectedCharacter == 1);
    }
}
