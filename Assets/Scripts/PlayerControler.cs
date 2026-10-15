using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControler : MonoBehaviour
{
    [SerializeField] private float bootsSpeed;
    [SerializeField] private Collider2D feetCollider;
    [SerializeField] private ParticleSystem runEffect; // Particle effect to play when the player boosts
    [SerializeField] private ScoreManager scoreManager; // Reference to the ScoreManager script

    SurfaceEffector2D surfaceEffector2D;
    Rigidbody2D rb;

    private float baseSpeed;
    private bool isOnFloor = false; 
    private bool isBoosting = false;
    private bool canControlPlayer = true;
    InputAction moveAction;
    Vector2 moveInput;

    int activePowerUps;// Variable to track the number of active power-ups

    public bool CanControlPlayer { get => canControlPlayer; set => canControlPlayer = value; }

    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        rb = GetComponent<Rigidbody2D>();
        surfaceEffector2D = FindAnyObjectByType<SurfaceEffector2D>();
        baseSpeed = surfaceEffector2D.speed;
    }

    // Update is called once per frame
    void Update()
    {
        if (!canControlPlayer)
        {
            runEffect.Stop();
            return;
        }

        moveInput = moveAction.ReadValue<Vector2>();
        RunEffect();
    }

    void FixedUpdate()
    {
        if (!canControlPlayer) return;

        BoostPlayer();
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

    void JumpPlayer()
    {
        if()
    }

    void RunEffect()
    {
        if(isBoosting && isOnFloor)
        {
            if(!runEffect.isPlaying)
            {
                runEffect.Play();
            }
        }
        else
        {
            runEffect.Stop();
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        int layerIndex = LayerMask.NameToLayer("Floor");
        if(collision.otherCollider == feetCollider && collision.gameObject.layer == layerIndex)
        {
            isOnFloor = true;
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        int layerIndex = LayerMask.NameToLayer("Floor");
        if(collision.otherCollider == feetCollider && collision.gameObject.layer == layerIndex)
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