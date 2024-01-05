using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class PoleSwinging : MonoBehaviour
{
    /// <summary>
    /// Invoked when the player jumps off the pole. Passes in the direction of the jump (as it is different for a vertical/horizontal pole)
    /// </summary>
    public Action<Vector3> OnJumpOffPole;
    private bool jumpedOffPole = false;
    public bool isOnPole { get; private set; } =  false;

    [Header("Attributes")]
    [Tooltip("The layers that count as a pole")]
    [SerializeField] private LayerMask poleLayers;
    [Tooltip("The radius of the pole check.")]
    [SerializeField] private float poleCheckRadius = 0.8f;
    [Tooltip("The force of the jump off the pole. Increase to make the jump larger")]
    [SerializeField] private float poleJumpForce = 15;

    private float rotSpeed = 10;
    private float verticalSpeedOnPole = 5;
    private float rotAcceleration = 20;
    private float _maxRotSpeed = 10;
    private bool setUpPoleDetails = false;
    private float angleOnRope;
    private Vector3 startingPositionOnRope;
    private Transform currentPole;
    //specific directions for jumping off both types of both
    private Vector3 verticalPoleJumpDir = new Vector3(1 / 3, 2.5f, 1 / 3);
    private Vector3 horizontalPoleJumpDir = new Vector3(0, 2.5f, 1 / 3);

    //References for components on the player 
    private MomentumController momentumController;
    private CharacterController characterController;
    private PlayerInputs playerInput; //gets the inputs from the player 
    void Start()
    {
        GetPlayerComponents();
    }
    /// <summary>
    /// Get components from the player game objects
    /// </summary>
    private void GetPlayerComponents()
    {
        characterController = GetComponent<CharacterController>();
        momentumController = GetComponent<MomentumController>();
        playerInput = GetComponent<PlayerInputs>();
    }
    // Update is called once per frame
    void Update()
    {
        CheckForPole();
        SetPlayerRotationAndPositionOnPole();
    }

    /// <summary>
    /// Responsible for moving and rotating the player when on a pole
    /// </summary>
    void SetPlayerRotationAndPositionOnPole()
    {
        if (isOnPole)
        {
            if (!setUpPoleDetails)
            {
                SetUpPoleDetails();
            }
            //Move and rotate based on what type of pole the player is on
            if(currentPole.tag=="Vertical Pole")
            {
                MoveAndRotateOnVerticalPole();
            }
            else
            {
                MoveAndRotateOnHorizontalPole();
            }
        }
        else
        {
            setUpPoleDetails = false;
        }
    }

    /// <summary>
    /// Handle rotation and movement on a vertical pole
    /// Allows the player to spin around the pole as well as move up and down the pole.
    /// The player can also jump off the pole at any direction.
    /// </summary>
    private void MoveAndRotateOnVerticalPole()
    {
        rotSpeed = -playerInput.moveDir.x * _maxRotSpeed;
        angleOnRope = angleOnRope + rotSpeed * Time.deltaTime;
        transform.rotation = Quaternion.Euler(new Vector3(0, angleOnRope * Mathf.Rad2Deg, 0));
        transform.position = startingPositionOnRope + (transform.rotation * new Vector3(characterController.radius, 0, 0));
        //Move the starting position of the player on the rope by a vertical amount, clamped to the top and bottom of the rope with an offset
        //This has the effect of moving the player, as well as the starting point of the rotation around the pole
        startingPositionOnRope = new Vector3(startingPositionOnRope.x, Mathf.Clamp(startingPositionOnRope.y + playerInput.moveDir.y * verticalSpeedOnPole * Time.deltaTime, currentPole.position.y -1.5f, currentPole.position.y + 1.5f), startingPositionOnRope.z);
        if (playerInput.jumpPressed)
        {
            //Jump off rope
            Vector3 playerDirection = new Vector3(playerInput.moveDir.x, 1, playerInput.moveDir.y);
            OnJumpOffPole?.Invoke(Vector3.Scale(verticalPoleJumpDir, playerDirection) * poleJumpForce); //jump off using the player direction and the direction multiplier specified
            //Reset all the variables that indicate the player is on a pole
            currentPole = null;
            isOnPole = false;
            //Set this true to prevent isOnPole from becoming true for a short time (so it doesn't trigger when the player is jumping off the pole)
            jumpedOffPole = true;
            StartCoroutine(SetJumpOffPoleFalse());
        }
    }

    /// <summary>
    /// Handle rotation and movement on a horizontal pole
    /// Allows the player to spin around a pole as well as jump off it at a certain trajectory
    /// </summary>
    private void MoveAndRotateOnHorizontalPole()
    {
        rotSpeed = Mathf.Clamp(rotSpeed + -playerInput.moveDir.y * rotAcceleration * Time.deltaTime, -_maxRotSpeed, _maxRotSpeed); //speed changes over time 
        angleOnRope = angleOnRope + rotSpeed * Time.deltaTime;
        //When the player has stopped moving, mimic a spinning effect by having the rotation slow to 0 
        if (playerInput.moveDir == Vector2.zero)
        {
            float rate = Mathf.Abs(1 - Mathf.Abs(rotSpeed) / 10) + 0.5f * Time.deltaTime; //the rate is calculated proportionally to the difference between the speed and 0
            rotSpeed = Mathf.Lerp(10 * Mathf.Sign(rotSpeed), 0, rate);
        }
        transform.rotation = Quaternion.Euler(new Vector3(Mathf.Rad2Deg * angleOnRope, 0, 0)); //convert into euler angles
        transform.position = startingPositionOnRope + (transform.rotation * new Vector3(0, characterController.radius, 0)); //also move the player around the rope

        if (playerInput.jumpPressed)
        {
            //Jump off rope
            Vector3 playerDirection = new Vector3(playerInput.moveDir.x, 1, playerInput.moveDir.y);
            OnJumpOffPole?.Invoke(Vector3.Scale(horizontalPoleJumpDir, playerDirection) * poleJumpForce); //Move in the direction of the player multiplied by the set direction for this jump
            currentPole = null;
            isOnPole = false;
            //Set this true to prevent isOnPole from becoming true for a short time (so it doesn't trigger when the player is jumping off the pole)
            jumpedOffPole = true;
            StartCoroutine(SetJumpOffPoleFalse());
        }
    }

    /// <summary>
    /// Coroutine to turn off jumpedOffPole after a short period (so isOnPole can be set to true again if the player gets on a pole)
    /// </summary>
    /// <returns></returns>
    IEnumerator SetJumpOffPoleFalse()
    {
        yield return new WaitForSeconds(0.3f);
        jumpedOffPole = false;
    }


    /// <summary>
    /// Initialise variables based on the pole the player has got on
    /// Set the starting position based on offsets from the pole
    /// </summary>
    private void SetUpPoleDetails()
    {
        setUpPoleDetails = true;
        currentPole = GetPole(); //get the pole the player has got on
        //Different starting positions based on if the pole is vertical or horizontal.
        if (currentPole.tag == "Vertical Pole")
        {
            startingPositionOnRope = new Vector3(currentPole.position.x - 0.4f, currentPole.position.y, currentPole.position.z - 0.3f);
        }
        else
        {
            rotSpeed = _maxRotSpeed * -playerInput.moveDir.y; //set rotation speed immediately so the player starts rotating in the direction of their movement
            startingPositionOnRope = new Vector3(Mathf.Clamp(transform.position.x, currentPole.position.x - 1.5f + characterController.radius, currentPole.position.x + 1.5f - characterController.radius), currentPole.position.y - characterController.radius / 2, currentPole.position.z - characterController.radius);
        }
        momentumController.AllowMomentumStoringAgain(); //going on a pole resets the charges so the player can store momentum again
    }

    /// <summary>
    /// Checks if the player is on a pole
    /// </summary>
    private void CheckForPole()
    {
        Vector3 positionToCheck = new Vector3(transform.position.x, transform.position.y, transform.position.z);
        //Don't set true while jumpedOffPole is true (allowing the player to not get stuck to the pole in the process of jumping off it)
        if (Physics.CheckSphere(positionToCheck, poleCheckRadius, poleLayers, QueryTriggerInteraction.Ignore) && !jumpedOffPole)
        {
            isOnPole = true; //don't set it when its false, as the player only leaves the pole when they press to jump off it
        }
    }

    /// <summary>
    /// Return the Transform of the Pole that the player is currently on (this is run when isOnPole is true)
    /// </summary>
    /// <returns>Transform of the pole object</returns>
    private Transform GetPole()
    {
        Vector3 positionToCheck = new Vector3(transform.position.x, transform.position.y, transform.position.z);
        Collider[] colliders = Physics.OverlapSphere(positionToCheck, poleCheckRadius, poleLayers, QueryTriggerInteraction.Ignore);
        return colliders[0].transform;
    }

}
