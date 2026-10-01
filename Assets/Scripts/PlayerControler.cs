using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControler : MonoBehaviour
{
    [SerializeField] private float torqueAmount;
    InputAction moveAction;
    Vector2 moveInput;
    Rigidbody2D rb;

    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        PlayerTorque();
    }

/// <summary>
/// This method reads the player's input and applies torque to the Rigidbody2D component based on the horizontal input axis. 
/// If the player moves left (negative x input), it applies positive torque, causing the object to rotate counterclockwise. 
/// If the player moves right (positive x input), it applies negative torque, causing the object to rotate clockwise.
/// </summary>
    void PlayerTorque()
    {
        moveInput = moveAction.ReadValue<Vector2>();
        if(moveInput.x < 0)
        {
            rb.AddTorque(torqueAmount);
        }
        else if(moveInput.x > 0)
        {
            rb.AddTorque(-torqueAmount);
        }
    }
}