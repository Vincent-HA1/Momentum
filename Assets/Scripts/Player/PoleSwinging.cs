using System.Collections;
using UnityEngine;
using System;

public class PoleSwinging : MonoBehaviour
{
    /// <summary>
    /// Invoked when the player jumps off the pole. Passes in the direction of the jump (as it is different for a vertical/horizontal pole)
    /// </summary>
    public Action<Vector3> OnJumpOffPole;
    public bool isOnPole { get; private set; } =  false;

    [Header("Pole Swinging Attributes")]
    [Tooltip("The layers that count as a pole")]
    [SerializeField] private LayerMask poleLayers;
    [Tooltip("The radius of the pole check.")]
    [SerializeField] private float poleCheckRadius = 0.8f;
    [Tooltip("The force of the jump off the pole. Increase to make the jump larger")]
    [SerializeField] private float poleJumpForce = 15;
    [SerializeField] private float rotSpeed = 10;
    [SerializeField] private float verticalSpeedOnPole = 5;
    [SerializeField] private float rotAcceleration = 20;
    [SerializeField] private float _maxRotSpeed = 10;
    [SerializeField] private Vector3 poleJumpDir = new Vector3(0.3f, 2.5f, 0.3f);


    //These two variables are used to restrict the movement of the player on the respective poles
    private float horizontalPoleHalfWidth;
    private float verticalPoleHalfHeight; 


    private bool setUpPoleDetails = false;
    private float angleOnPole;
    private Vector3 startingPositionOnPole;
    private Transform currentPole;
    private float playerDir;
    private bool jumpedOffPole = false;
    private Vector3 poleDirectionOfRotation;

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
        GetPlayerInput();
        SetPlayerRotationAndPositionOnPole();
        JumpOffPole();
    }

    /// <summary>
    /// Gets the player's input direction. This is only used for horizontal poles
    /// </summary>
    private void GetPlayerInput()
    {
        Vector3 playerDirection = new Vector3(-playerInput.moveDir.y, 0, playerInput.moveDir.x);
        playerDir = Vector3.Dot(playerDirection, poleDirectionOfRotation);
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
            if(currentPole.CompareTag("Vertical Pole"))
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
    /// Initialise variables based on the pole the player has got on
    /// Set the starting position based on offsets from the pole
    /// Also sets the direction of rotation, which determines the direction that the player spins around the pole
    /// </summary>
    private void SetUpPoleDetails()
    {
        setUpPoleDetails = true;
        currentPole = GetPole(); //get the pole the player has got on
        MeshRenderer poleMesh = currentPole.GetComponent<MeshRenderer>(); //get the mesh
        //Different starting positions based on if the pole is vertical or horizontal.
        if (currentPole.CompareTag("Vertical Pole"))
        {
            verticalPoleHalfHeight = poleMesh.bounds.size.y / 2; //set the halfHeight
            startingPositionOnPole = new Vector3(currentPole.position.x - 0.4f, Mathf.Clamp(transform.position.y, currentPole.position.y - verticalPoleHalfHeight + characterController.radius, currentPole.position.y + verticalPoleHalfHeight - characterController.radius), currentPole.position.z - 0.3f);
            poleDirectionOfRotation = Vector3.right;
        }
        else
        {
            horizontalPoleHalfWidth = poleMesh.bounds.size.x / 2; //set the halfWidtg
            rotSpeed = _maxRotSpeed * -playerInput.moveDir.y; //set rotation speed immediately so the player starts rotating in the direction of their movement
            //Set the different starting positions on the pole depending on the orientation of the pole (i.e. whether it faces forward or sideways)
            if (currentPole.rotation.eulerAngles.y == 90)
            {
                startingPositionOnPole = new Vector3(currentPole.position.x - characterController.radius, currentPole.position.y - characterController.radius / 2, Mathf.Clamp(transform.position.z, currentPole.position.z - horizontalPoleHalfWidth + characterController.radius, currentPole.position.z + horizontalPoleHalfWidth - characterController.radius));
            }
            else if (currentPole.rotation.eulerAngles.y == 0)
            {
                startingPositionOnPole = new Vector3(Mathf.Clamp(transform.position.x, currentPole.position.x - horizontalPoleHalfWidth + characterController.radius, currentPole.position.x + horizontalPoleHalfWidth - characterController.radius), currentPole.position.y - characterController.radius / 2, currentPole.position.z - characterController.radius);
            }
            //set the direction of rotation. If facing forward, then the player needs to rotate one way, if they are facing sideways, they need to rotate another way
            poleDirectionOfRotation = currentPole.rotation.eulerAngles.y == 90 ? Vector3.forward : Vector3.right;
        }
        momentumController.AllowMomentumStoringAgain(); //going on a pole resets the charges so the player can store momentum again
    }

    /// <summary>
    /// Handle rotation and movement on a vertical pole
    /// Allows the player to spin around the pole as well as move up and down the pole.
    /// The player can also jump off the pole at any direction.
    /// </summary>
    private void MoveAndRotateOnVerticalPole()
    {
        rotSpeed = playerInput.moveDir.x * _maxRotSpeed;
        angleOnPole = angleOnPole + rotSpeed * Time.deltaTime;
        transform.rotation = Quaternion.Euler(new Vector3(0, angleOnPole * Mathf.Rad2Deg, 0));
        transform.position = startingPositionOnPole + (transform.rotation * new Vector3(characterController.radius, 0, 0));
        //Move the starting position of the player on the rope by a vertical amount, clamped to the top and bottom of the rope with an offset
        //This has the effect of moving the player, as well as the starting point of the rotation around the pole
        startingPositionOnPole = new Vector3(startingPositionOnPole.x, Mathf.Clamp(startingPositionOnPole.y + playerInput.moveDir.y * verticalSpeedOnPole * Time.deltaTime, currentPole.position.y - verticalPoleHalfHeight + characterController.radius, currentPole.position.y + verticalPoleHalfHeight - characterController.radius), startingPositionOnPole.z);
    }

    /// <summary>
    /// Handle rotation and movement on a horizontal pole
    /// Allows the player to spin around a pole as well as jump off it at a certain trajectory
    /// </summary>
    private void MoveAndRotateOnHorizontalPole()
    {
        rotSpeed = Mathf.Clamp(rotSpeed + playerDir * rotAcceleration * Time.deltaTime, -_maxRotSpeed, _maxRotSpeed);//speed changes over time 
        angleOnPole = angleOnPole + rotSpeed * Time.deltaTime;
        //When the player has stopped moving, mimic a spinning effect by having the rotation slow to 0 
        if (playerDir==0)
        {
            float rate = Mathf.Abs(1 - Mathf.Abs(rotSpeed) / 10) + 0.5f * Time.deltaTime; //the rate is calculated proportionally to the difference between the speed and 0
            rotSpeed = Mathf.Lerp(10 * Mathf.Sign(rotSpeed), 0, rate);
        }
        transform.rotation = Quaternion.Euler(Mathf.Rad2Deg * angleOnPole * poleDirectionOfRotation);
        transform.position = startingPositionOnPole + (transform.rotation * new Vector3(0, characterController.radius, 0)); //also move the player around the rope
    }

    /// <summary>
    /// Jumps off the pole at a set direction
    /// </summary>
    private void JumpOffPole()
    {
        if (playerInput.jumpPressed && isOnPole)
        {
            //Jump off pole
            Vector3 playerDirection = new Vector3(playerInput.moveDir.x, 1, playerInput.moveDir.y);
            OnJumpOffPole?.Invoke(Vector3.Scale(poleJumpDir, playerDirection) * poleJumpForce); //Move in the direction of the player multiplied by the set direction for this jump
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
    /// Checks if the player is on a pole
    /// </summary>
    private void CheckForPole()
    {
        Vector3 positionToCheck = new Vector3(transform.position.x, transform.position.y, transform.position.z);
        //Don't set true while jumpedOffPole is true (allowing the player to not get stuck to the pole in the process of jumping off it)
        if (Physics.CheckSphere(positionToCheck, poleCheckRadius, poleLayers, QueryTriggerInteraction.Collide) && !jumpedOffPole)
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
        Collider[] colliders = Physics.OverlapSphere(positionToCheck, poleCheckRadius, poleLayers, QueryTriggerInteraction.Collide);
        return colliders[0].transform;
    }

}
