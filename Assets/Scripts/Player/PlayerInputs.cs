using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputs : MonoBehaviour
{
    public bool storeMomentumPressed { get; private set; }
    public bool jumpPressed;
    public bool pausePressed { get; private set; }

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
        EnableInput();
    }


    /// <summary>
    /// Turn off inputs
    /// </summary>
    public void DeactivateInput()
    {
        inputHandler.DeactivateInput();
    }

    /// <summary>
    /// Turn on inputs
    /// </summary>
    public void EnableInput()
    {
        inputHandler.ActivateInput();
    }

    public void SwitchToUIScheme()
    {
        inputHandler.SwitchCurrentActionMap("SimulateUI");
    }

    public void SwitchToPlayerScheme()
    {
        inputHandler.SwitchCurrentActionMap("Player");
    }

    /// <summary>
    /// Called from Input System
    /// Assigns the move Dir to the input from the player
    /// </summary>
    /// <param name="context"></param>
    public void OnMove(InputAction.CallbackContext context)
    {
        moveDir = context.ReadValue<Vector2>();
    }

    /// <summary>
    /// Called from Input System
    /// Assigns the jumpPressed bool to whether the jump button is pressed
    /// </summary>
    /// <param name="context"></param>
    public void OnJump(InputAction.CallbackContext context)
    {
        jumpPressed = context.ReadValueAsButton();
    }

    /// <summary>
    /// Called from Input System
    /// Assigns the storeMomentumPressed bool to whether the store button is pressed 
    /// </summary>
    /// <param name="context"></param>
    public void OnStoreMomentum(InputAction.CallbackContext context)
    {
        storeMomentumPressed = context.ReadValueAsButton();
    }

    /// <summary>
    /// Called from Input System
    /// Assigns the pausePressed bool to whether the pause button is pressed 
    /// </summary>
    /// <param name="context"></param>
    public void OnPause(InputAction.CallbackContext context)
    {
        pausePressed = context.ReadValueAsButton();
    }
}
