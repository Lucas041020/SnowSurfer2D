using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControler : MonoBehaviour
{
    [SerializeField] private float torqueAmount;
    [SerializeField] private float bootsSpeed;
    [SerializeField] private Collider2D boardCollider;
    [SerializeField] private ParticleSystem snowEffect; // Particle effect to play when the player boosts
    [SerializeField] private ScoreManager scoreManager; // Reference to the ScoreManager script

    SurfaceEffector2D surfaceEffector2D;
    Rigidbody2D rb;

    private float baseSpeed;
    private float originalTorque;
    private float originalInertia;
    private bool isOnFloor = false; 
    private bool isBoosting = false;
    private bool canControlPlayer = true;
    InputAction moveAction;
    Vector2 moveInput;
    float previousRotation; // Variable to store the previous rotation of the player
    float totalRotation; // Variable to store the total rotation of the player
    int flipCount; // Variable to store the number of flips completed by the player

    int activePowerUps;// Variable to track the number of active power-ups

    public bool CanControlPlayer { get => canControlPlayer; set => canControlPlayer = value; }

    void Start()
    {
        transform.GetChild(0).GetChild(PlayerPrefs.GetInt("SelectedCharacter", 0)).gameObject.SetActive(true); // Activate the selected character based on PlayerPrefs
        moveAction = InputSystem.actions.FindAction("Move");
        rb = GetComponent<Rigidbody2D>();
        originalTorque = torqueAmount;
        originalInertia = rb.inertia;
        surfaceEffector2D = FindAnyObjectByType<SurfaceEffector2D>();
        baseSpeed = surfaceEffector2D.speed;
    }

    // Update is called once per frame
    void Update()
    {
        if (!canControlPlayer)
        {
            snowEffect.Stop();
            return;
        }

        moveInput = moveAction.ReadValue<Vector2>();
        SnowEffect();
    }

    void FixedUpdate()
    {
        if (!canControlPlayer) return;

        PlayerTorque();
        BoostPlayer();
        CalculateFlips();
    }

    private void CalculateFlips()
    {
        //Get the current rotation of the player in degrees around the z-axis
        float currentRotation = rb.rotation;
        // Calculate the change in rotation since the last frame and add it to the total rotation
        totalRotation += Mathf.DeltaAngle(previousRotation, currentRotation);
        if (Mathf.Abs(totalRotation) > 340)
        {
            flipCount++;
            scoreManager.AddScore(flipCount*100); // Update the score in the ScoreManager
            totalRotation = 0;
        }

        previousRotation = currentRotation;
    }

/// <summary>
/// This method reads the player's input and applies torque to the Rigidbody2D component based on the horizontal input axis. 
/// If the player moves left (negative x input), it applies positive torque, causing the object to rotate counterclockwise. 
/// If the player moves right (positive x input), it applies negative torque, causing the object to rotate clockwise.
/// </summary>
    void PlayerTorque()
    {

        float adjustedTorque = torqueAmount * originalInertia / rb.inertia; // Adjust torque based on the current inertia of the Rigidbody2D

        if(moveInput.x < 0)
        {
            rb.AddTorque(adjustedTorque);
        }
        else if(moveInput.x > 0)
        {
            rb.AddTorque(-adjustedTorque);
        }
    }

    void BoostPlayer()
    {
        //Increase the player's speed when the up arrow key is pressed.
        //Surface Efector speed os increased to bootsSpeed.
        if (moveInput.y > 0)
        {
            surfaceEffector2D.speed = bootsSpeed;
            isBoosting = true;
        }
        else
        {
            surfaceEffector2D.speed = baseSpeed;
            isBoosting = false;
        }
    }

    void SnowEffect()
    {
        if(isBoosting && isOnFloor)
        {
            if(!snowEffect.isPlaying)
            {
                snowEffect.Play();
            }
        }
        else
        {
            snowEffect.Stop();
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        int layerIndex = LayerMask.NameToLayer("Floor");
        if(collision.otherCollider == boardCollider && collision.gameObject.layer == layerIndex)
        {
            isOnFloor = true;
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        int layerIndex = LayerMask.NameToLayer("Floor");
        if(collision.otherCollider == boardCollider && collision.gameObject.layer == layerIndex)
        {
            isOnFloor = false;
        }
    }

    public void ApplyPowerUp(PowerUpScriptableObject powerUpData)
    {
        activePowerUps++; // Increment the count of active power-ups
        if (powerUpData.PowerUpType == "Speed")
        {
            baseSpeed += powerUpData.PowerUpValue; // Increase the player's speed by the power-up value
            bootsSpeed += powerUpData.PowerUpValue; // Increase the player's speed by the power-up value
        }
    }

    public void DeactivatePowerUp(PowerUpScriptableObject powerUpData)
    {
        activePowerUps--; // Decrement the count of active power-ups
        if(activePowerUps == 0)
        {
            if (powerUpData.PowerUpType == "Speed")
            {
                baseSpeed -= powerUpData.PowerUpValue; // Decrease the player's speed by the power-up value
                bootsSpeed -= powerUpData.PowerUpValue; // Decrease the player's speed by the power-up value
            }
        }
    }
}