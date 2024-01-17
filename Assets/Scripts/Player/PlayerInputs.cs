using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputs : MonoBehaviour
{
    [Header("Attributes")]
    [SerializeField] private bool canUseMomentumInThisStage = true;

    public bool storeMomentumPressed { get; private set; }
    public bool jumpPressed { get; private set; }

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

    //Turn off jump pressed at the end of every frame (so it doesnt stay true)
    private void LateUpdate()
    {
        jumpPressed = false;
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
        if (canUseMomentumInThisStage)
        {
            storeMomentumPressed = context.ReadValueAsButton();
        }
    }

}
