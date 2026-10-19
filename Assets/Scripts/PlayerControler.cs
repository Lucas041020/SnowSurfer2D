using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControler : MonoBehaviour
{
    [SerializeField] private float bootsSpeed;
    [SerializeField] private float jumpSpeed = 10f;
    [SerializeField] private BoxCollider2D feetCollider;
    [SerializeField] private BoxCollider2D bodyCollider;
    [SerializeField] private float crouchHeightRatio = 0.55f;
    [SerializeField] private ParticleSystem runEffect; // Particle effect to play when the player boosts
    [SerializeField] private float coyoteTime = 0.15f;

    private enum HitboxState
    {
        Normal,
        Crouching,
        Jumping
    }

    private HitboxState currentHitboxState = HitboxState.Normal;
    private SurfaceEffector2D surfaceEffector2D;
    private Rigidbody2D rb;
    private InputAction moveAction;
    private InputAction jumpAction;
    private InputAction crouchAction;
    private Vector2 moveInput;
    private Vector2 normalBodySize;
    private Vector2 normalBodyOffset;
    private Vector2 normalFeetSize;
    private Vector2 normalFeetOffset;
    private Vector2 jumpBodyOffset;
    private Vector2 jumpFeetOffset;
    private Vector2 crouchBodySize;
    private Vector2 crouchBodyOffset;
    private Animator animator;
    private PlayerDeath playerDeath;

    private float baseSpeed;
    private float coyoteTimeCounter;
    private bool isOnFloor = false; 
    private bool isBoosting = false;
    private bool canControlPlayer = true;
    private bool hasJumped;

    public bool CanControlPlayer => canControlPlayer;

    void Start()
    {
        jumpAction = InputSystem.actions.FindAction("Jump");
        moveAction = InputSystem.actions.FindAction("Move");
        crouchAction = InputSystem.actions.FindAction("Crouch");

        rb = GetComponent<Rigidbody2D>();
        surfaceEffector2D = FindAnyObjectByType<SurfaceEffector2D>();
        animator = GetComponentInChildren<Animator>();
        playerDeath = GetComponent<PlayerDeath>();

        baseSpeed = surfaceEffector2D.speed;

        normalBodySize = bodyCollider.size;
        normalBodyOffset = bodyCollider.offset;
        normalFeetSize = feetCollider.size;
        normalFeetOffset = feetCollider.offset;

        jumpBodyOffset = new Vector2(0f,0.12f);
        jumpFeetOffset = new Vector2(0f,0.12f);

        crouchBodySize = new Vector2(
            normalBodySize.x,normalBodySize.y * crouchHeightRatio
        );
        crouchBodyOffset = normalBodyOffset - new Vector2(
            0f,
        (normalBodySize.y - crouchBodySize.y) / 2f
        );

    }

    // Update is called once per frame
    void Update()
    {
        if (!canControlPlayer) return;

        animator.SetBool("IsGrounded", isOnFloor);

        if (isOnFloor && playerDeath != null)
        {
            playerDeath.RegisterGroundHeight(transform.position.y);
        }

        moveInput = moveAction.ReadValue<Vector2>();

        RunEffect();
        UpdateCoyoteTime();
        UpdateHitbox();
        JumpPlayer();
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

    void UpdateHitbox()
    {
        HitboxState newState;

        if (!isOnFloor)
        {
            newState = HitboxState.Jumping;
        }
        else if (crouchAction.IsPressed())
        {
            newState = HitboxState.Crouching;
        }
        else
        {
            newState = HitboxState.Normal;
        }

        if (newState != currentHitboxState)
        {
            SetHitbox(newState);
        }
    }

    void SetHitbox(HitboxState newState)
    {
        if (currentHitboxState == HitboxState.Jumping &&
            newState != HitboxState.Jumping)
        {
            float previousBottom =
                feetCollider.offset.y - feetCollider.size.y / 2f;

            float restoredBottom =
                normalFeetOffset.y - normalFeetSize.y / 2f;

            float compensationY =
                (previousBottom - restoredBottom) * feetCollider.transform.lossyScale.y;

            rb.position += Vector2.up * compensationY;
        }
        currentHitboxState = newState;

        switch (newState)
        {
            case HitboxState.Normal:

                bodyCollider.size = normalBodySize;
                bodyCollider.offset = normalBodyOffset;

                feetCollider.size = normalFeetSize;
                feetCollider.offset = normalFeetOffset;

                break;

            case HitboxState.Crouching:

                bodyCollider.size = crouchBodySize;
                bodyCollider.offset = crouchBodyOffset;

                feetCollider.size = normalFeetSize;
                feetCollider.offset = normalFeetOffset;

                break;

            case HitboxState.Jumping:

                bodyCollider.size = normalBodySize;
                bodyCollider.offset = normalBodyOffset + jumpBodyOffset;
                feetCollider.size = normalFeetSize;
                feetCollider.offset = normalFeetOffset + jumpFeetOffset;
                break;
        }

        animator.SetBool("IsCrouching", newState == HitboxState.Crouching);
    }

    void JumpPlayer()
    {
        if (jumpAction.WasPressedThisFrame() &&
            coyoteTimeCounter > 0f &&
            !hasJumped)
            {
                rb.linearVelocityY = jumpSpeed;
                coyoteTimeCounter = 0f;
                hasJumped = true;
            }
    }
    void UpdateCoyoteTime()
    {
       coyoteTimeCounter = (isOnFloor && !hasJumped)? coyoteTime : coyoteTimeCounter-Time.deltaTime;
    }

    

    private void RunEffect()
    {
        if (runEffect == null)
        {
            return;
        }

        bool shouldPlay = isBoosting && isOnFloor;

        if (shouldPlay && !runEffect.isPlaying)
        {
            runEffect.Play();
        }
        else if (!shouldPlay && runEffect.isPlaying)
        {
            runEffect.Stop();
        }
    }

    public void SetControlEnabled(bool allowControl)
    {
        if (canControlPlayer == allowControl) return;

        canControlPlayer = allowControl;

        moveInput = Vector2.zero;
        isBoosting = false;

        if (!allowControl)
        {
            if (runEffect != null)
            {
                runEffect.Stop(
                    true,
                    ParticleSystemStopBehavior.StopEmittingAndClear
                );
            }

            if (surfaceEffector2D != null)
            {
                surfaceEffector2D.speed = baseSpeed;
            }
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        int layerIndex = LayerMask.NameToLayer("Floor");
        if(collision.otherCollider == feetCollider && collision.gameObject.layer == layerIndex)
        {
            isOnFloor = true;
            hasJumped = false;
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
}
