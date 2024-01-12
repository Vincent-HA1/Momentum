using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class UIInputs : MonoBehaviour
{
    public Vector2 moveDir { get; private set; }
    public bool confirmPressed { get; private set; } = false;
    public bool returnPressed { get; private set; }


    private PlayerInput inputHandler;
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
        StartCoroutine(WaitForScreenFade());
    }

    /// <summary>
    /// Waits for the screen to unfade before letting player input
    /// </summary>
    /// <returns></returns>
    IEnumerator WaitForScreenFade()
    {
        DeactivateInput();
        yield return new WaitForSeconds(0.5f);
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


    private void LateUpdate()
    {
        //Turn off the relevant input bools at the end of each frame so they don't stay true
        returnPressed = false;
        confirmPressed = false;
        //Reset move dir (so the direction cannot be held)
        moveDir = new Vector2(0, 0);
    }
}
