using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputs : MonoBehaviour
{
    /// <summary>
    /// Indicates whether the user has pressed the jump button 
    /// </summary>
    public bool jumpPressed;
    /// <summary>
    /// Stores the movement direction the player should move from the input
    /// </summary>
    public Vector2 moveDir { get; private set; }
    private PlayerInput inputHandler;
    // Start is called before the first frame update
    void Start()
    {
        InitialiseInput();
    }
    /// <summary>
    /// Retrieve and turn on the inputHandler
    /// </summary>
    private void InitialiseInput()
    {
        inputHandler = GetComponent<PlayerInput>();
        inputHandler.ActivateInput();
    }

    /// <summary>
    /// Called from Input System
    /// Assigns the move Dir to the input from the player
    /// </summary>
    /// <param name="value"> The input value from the input system for this action</param>
    public void OnMove(InputAction.CallbackContext context)
    {
        moveDir = context.ReadValue<Vector2>();
    }

    /// <summary>
    /// Called from Input System
    /// Assigns the jumpPressed bool to the pressed value from the input (for the jump button)
    /// </summary>
    /// <param name="value">The input value from the input system for this action</param>
    public void OnJump(InputAction.CallbackContext context)
    {
        if(context.started)
        {
            jumpPressed = true;
        }
    }

}
