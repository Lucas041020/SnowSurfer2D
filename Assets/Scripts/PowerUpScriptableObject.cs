using UnityEngine;

[CreateAssetMenu(fileName = "PowerUp", menuName = "PowerUps/PowerUp Data", order = 1)]
public class PowerUpScriptableObject : ScriptableObject
{
    [SerializeField] private string powerUpType; // Variable to store the type of power-up
    [SerializeField] private float powerUpValue; // Variable to store the value of the power-up
    [SerializeField] private float timeLimit; // Variable to store the duration of the power-up effect

    public string PowerUpType { get => powerUpType; set => powerUpType = value; }
    public float PowerUpValue { get => powerUpValue; set => powerUpValue = value; }
    public float TimeLimit { get => timeLimit; set => timeLimit = value; }

}
