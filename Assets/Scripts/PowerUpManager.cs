using UnityEngine;

public class PowerUpManager : MonoBehaviour
{
    [SerializeField] private PowerUpScriptableObject powerUpData; // Reference to the PowerUpScriptableObject

    PlayerControler playerController; // Reference to the PlayerController script
    SpriteRenderer powerUpSpriteRenderer; // Reference to the SpriteRenderer component of the power-up

    float timeLeft;

    private void Start()
    {
        playerController = FindAnyObjectByType<PlayerControler>(); // Find the PlayerController script in the scene
        powerUpSpriteRenderer = GetComponentInChildren<SpriteRenderer>(); // Get the SpriteRenderer component of the power-up
        timeLeft = powerUpData.TimeLimit; // Set the initial time left for the power-up effect
    }

    private void Update()
    {
        CountDownPowerUpTime();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Player") && powerUpSpriteRenderer.enabled) // Check if the player collides with the power-up and if the power-up is active
        {
            powerUpSpriteRenderer.enabled = false; // Disable the power-up sprite renderer to hide it
            playerController.ApplyPowerUp(powerUpData); // Activate the power-up effect on the player
        }

    }

    ///<sumary>
    /// Counts down the time left for the power-up effect and deactivates it when time
    /// </sumary>
     private void CountDownPowerUpTime()
    {
        if(!powerUpSpriteRenderer)
        {
            if(timeLeft >0)
            {
                timeLeft -= Time.deltaTime;

                if(timeLeft<=0)
                {
                    playerController.DeactivatePowerUp(powerUpData);
                }
            }
        }
    }


}
