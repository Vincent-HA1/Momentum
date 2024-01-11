using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class UIInputs : MonoBehaviour
{
    public Vector2 moveDir;
    public bool confirmPressed { get; private set; }
    public bool returnPressed { get; private set; }
    public bool pausePressed { get; private set; }



    /// <summary>
    /// Called from Input System
    /// Gets movement vector from WASD
    /// </summary>
    /// <param name="context"></param>
    public void OnMove(InputAction.CallbackContext context) 
    {
        moveDir = context.ReadValue<Vector2>();

    }
    /// <summary>
    /// Called from Input System
    /// Assigns confirm pressed bool to whether the confirm button is pressed
    /// </summary>
    /// <param name="context"></param>
    public void OnConfirm(InputAction.CallbackContext context)
    {
        if (!PauseManager.isPaused)
        {
            confirmPressed = context.ReadValueAsButton();
        }
        confirmPressed = context.ReadValueAsButton();
    }

    /// <summary>
    /// Called from Input System
    /// Assigns return pressed bool to whether the return button is pressed
    /// </summary>
    /// <param name="context"></param>
    public void OnReturn(InputAction.CallbackContext context)
    {
        returnPressed = context.ReadValueAsButton();
    }

    /// <summary>
    /// Called from Input System
    /// Assigns pause pressed bool to whether the pause button is pressed
    /// </summary>
    /// <param name="context"></param>
    public void OnPause(InputAction.CallbackContext context)
    {
        pausePressed = context.ReadValueAsButton();
    }
}
