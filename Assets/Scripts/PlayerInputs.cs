using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputs : MonoBehaviour
{
    /// <summary>
    /// The below three bools are used to indicate at what stage of charging the momentum charge is at. 
    /// </summary>
    public bool releaseStoredMomentum;
    public bool startedStoringMomentum;
    public bool storedMomentum;

    public bool jumpPressed;
    public Vector2 moveDir { get; private set; }
    private PlayerInput inputHandler;
    private float momentumTimer = 0; //stores how long the momentum store button has been held
    private bool canStore = false;
    // Start is called before the first frame update
    void Start()
    {
        InitialiseInput();
    }

    private void Update()
    {
        if (startedStoringMomentum && canStore)
        {
            AddToChargeTimer();
        }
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
    /// <param name="context"></param>
    public void OnMove(InputAction.CallbackContext context)
    {
        moveDir = context.ReadValue<Vector2>();
    }

    /// <summary>
    /// Called from Input System
    /// Assigns the jumpPressed bool to the pressed value from the input (for the jump button)
    /// </summary>
    /// <param name="context"></param>
    public void OnJump(InputAction.CallbackContext context)
    {
        if(context.performed)
        {
            jumpPressed = true;
        }
    }

    /// <summary>
    /// Called from Input System
    /// Checks whether the store momentum button is held, and checks if the button has been held long enough when it is released.
    /// </summary>
    /// <param name="context"></param>
    public void OnStoreMomentum(InputAction.CallbackContext context)
    {
        //If the button has been pressed
        if (context.ReadValueAsButton())
        {
            startedStoringMomentum = true;
        }
        //If the button has been released
        else if (!context.ReadValueAsButton())
        {
            CheckIfTimerHasPassed();
        }
    }

    /// <summary>
    /// Allows momentum charging again and resets the timer
    /// </summary>
    public void EnableStoring()
    {
        if (!canStore)
        {
            canStore = true;
            momentumTimer = 0;
        }
    }

    public void DisableStoring()
    {
        canStore = false;
    }

    /// <summary>
    /// Adds to the charge timer and checks if it has been held for 2 seconds. If so, momentum has been charged
    /// </summary>
    private void AddToChargeTimer()
    {
        //add time
        momentumTimer += Time.deltaTime;
        if (momentumTimer >= 2)
        {
            storedMomentum = true;
        }
    }
    /// <summary>
    /// Checks whether momentum has been charged. If it has, set the bool true. Reset the timers and the other bools as well because the button has been released.
    /// </summary>
    private void CheckIfTimerHasPassed()
    {
        if (storedMomentum && canStore)
        {
            releaseStoredMomentum = true;
        }
        momentumTimer = 0;
        storedMomentum = false;
        startedStoringMomentum = false;
    }

}
