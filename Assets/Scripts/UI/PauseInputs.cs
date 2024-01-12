using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PauseInputs : MonoBehaviour
{
    public bool pausePressed { get; private set; }
    public bool unPausePressed { get; private set; }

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
    /// Assigns pause pressed bool to whether the pause button is pressed
    /// </summary>
    /// <param name="context"></param>
    public void OnPause(InputAction.CallbackContext context)
    {
        pausePressed = context.ReadValueAsButton();
    }


    /// <summary>
    /// Called from Input System
    /// Assigns unPausePressed bool to whether the back button is pressed
    /// </summary>
    /// <param name="context"></param>
    public void OnUnPause(InputAction.CallbackContext context)
    {
        unPausePressed = context.ReadValueAsButton();
    }

    private void LateUpdate()
    {
        //Turn off the relevant input bools at the end of each frame so they don't stay true
        pausePressed = false;
        unPausePressed = false;
    }
}
