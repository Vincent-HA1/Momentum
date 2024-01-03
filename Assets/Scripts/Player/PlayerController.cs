using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Attributes")]
    [Tooltip("The player's speed when moving on the ground")]
    [SerializeField] private float movementSpeed = 8;
    [Tooltip("How fast the player can change direction in the air")]
    [SerializeField] private float aerialDirectionChangeSpeed = 3;
    [Tooltip("How high the player's jump goes")]
    [SerializeField] private float jumpForce = 15;
    [Tooltip("How strong gravity is for the player")]
    [SerializeField] private float gravityForce = -40;
    [Tooltip("The offset from the player's position to the ground")]
    [SerializeField] private float groundOffset = -0.5f;
    [Tooltip("The radius of the grounded check.")]
    [SerializeField] private float groundCheckRadius = 0.1f;
    [Tooltip("The radius of the pole check.")]
    public float poleCheckRadius = 0.8f;
    [Tooltip("The layers that count as ground")]
    [SerializeField] private LayerMask groundLayers;
    [Tooltip("The layers that count as walls")]
    [SerializeField] private LayerMask wallLayers;
    [Tooltip("The layers that count as a pole")]
    [SerializeField] private LayerMask poleLayers;
    [Tooltip("The layers that count as a bounce pad")]
    [SerializeField] private LayerMask bounceLayers;
    [Tooltip("How long the jump input is stored (make larger for more lenient jumping timing)")]
    [SerializeField] private float jumpBufferSize = 0.15f;
    [Tooltip("How long the player is allowed to jump after going off a ledge. Increase for more leniency")]
    [SerializeField] private float coyoteTime = 0.05f;
    [Tooltip("The strength of the momentum effect. Larger values increase the force")]
    [SerializeField] private float momentumMultiplier = 4;
    [Tooltip("The rate at which forces reduce on the player. Higher values reduce it faster")]
    [SerializeField] private float forceFallOffSpeed = 1.5f;
    [Tooltip("The speed at which the player slides down the wall. Larger values make the player slide down faster")]
    [SerializeField] private float wallSlideSpeed = 3;
    [Tooltip("The strength of the player wall jump. Increase to make the wall jump larger")]
    [SerializeField] private float wallJumpForce = 13;

    private CharacterController characterController;
    private PlayerInputs playerInput; //gets the inputs from the player 
    private MomentumController momentumController;
    private PoleSwinging poleSwingController;

    public bool isGrounded { get; private set; } = false;
    private bool isOnWall = false;
    public bool isOnPole { get; private set; } = false;
    private bool jumpedOffPole = false;
    private bool hasJumped = false;
    private bool isFalling = false;
    private bool storingJump = false;
    private Vector2 lastMovementDir;
    private Vector2 oldMovementDirection;
    private Vector2 movementDirection;
    private Vector3 forceToMoveBy;
    private Vector3 forceAppliedToPlayer;
    private float forceLerp;
    private float changingAerialDirLerp = 0;
    private bool changingAerialDir = false;
    private float verticalVelocity = 0;
    private float jumpBuffer = 0;
    private float timeSinceBeingOnLedge = 0;
    private float _maxNegativeVerticalVelocity = -15f;
    // Start is called before the first frame update
    void Start()
    {
        InitialisePlayer();
    }
    /// <summary>
    /// Initialise the player and get their components
    /// Binds AddMomentumToPlayer function to momentum released event to receive the momentum force when the momentum button is released
    /// Binds the JumpOffPole function to the jump off pole event to make the player jump off a pole when jump is pressed
    /// </summary>
    private void InitialisePlayer()
    {
        characterController = GetComponent<CharacterController>();
        playerInput = GetComponent<PlayerInputs>();
        momentumController = GetComponent<MomentumController>();
        poleSwingController = GetComponent<PoleSwinging>();
        momentumController.OnMomentumReleased += AddMomentumToPlayer;
        poleSwingController.OnJumpOffPole += JumpOffPole;
    }

    // Update is called once per frame
    void Update()
    {
        Move();
        CheckForGround();
        CheckForWall();
        CheckForPole();
        CheckForBouncePad();
        if (isOnBouncePad)
        {
            print("ON BOUNCE PAD");
            //verticalVelocity = 30;
            forceLerp = 0;
            forceAppliedToPlayer = new Vector3(0, 60, 0);
            momentumController.AllowMomentumStoringAgain();
        }
    }

    //do it in late update (maybe other stuff in late update as well)
    private void LateUpdate()
    {
        
        playerInput.jumpPressed = false;
    }

    /// <summary>
    /// Moves the player using the character controller based on the move direction from the player input
    /// Also applies all other forces stored to the player such as the vertical velocity and momentum forces
    /// </summary>
    private void Move()
    {

        JumpAndSetVerticalVelocity();
        SetMovementDirection();
        WallJump();
        float verticalMovement = verticalVelocity * Time.deltaTime + gravityForce * Time.deltaTime * Time.deltaTime;
        if (isOnPole)
        {
            //maybe create a function to set movementDirection ot 0, because the below code is kind of unclear
            movementDirection = new Vector2(0, 0);
            changingAerialDir = false;
            verticalMovement = 0;

        }
        Vector3 nonVerticalMovement = new Vector3(movementDirection.x, 0, movementDirection.y) * movementSpeed * Time.deltaTime;
        //create a new vector that combines vertical and non vertical movement. 
        Vector3 movement = new Vector3(nonVerticalMovement.x, verticalMovement, nonVerticalMovement.z);
        characterController.Move(movement);
        MoveWithOtherForces();
    }


    
    /// <summary>
    /// Sets a new force that moves the player from the momentum stored
    /// Receives an initial vector and multiplies it by the multiplier.
    /// If on the ground, also multiply it by the movement speed (to make the force larger)
    /// </summary>
    /// <param name="momentum">Momentum direction passed in from the MomentumController</param>
    private void AddMomentumToPlayer(Vector3 momentum)
    {
        forceLerp = 0;
        forceAppliedToPlayer = momentum * momentumMultiplier;
        if (isGrounded)
        {
            forceAppliedToPlayer *= movementSpeed / 1.5f;
        }
    }

    /// <summary>
    /// Apply a jump force from the pole using the dir passed in
    /// Also reset rotation
    /// </summary>
    /// <param name="dir">Direction of jump</param>
    private void JumpOffPole(Vector3 dir)
    {
        forceLerp = 0;
        forceAppliedToPlayer = dir;
        isOnPole = false;
        jumpedOffPole = true;
        StartCoroutine(SetJumpOffPoleFalse());
        transform.rotation = Quaternion.identity;
    }

    /// <summary>
    /// Coroutine to set the jump off pole
    /// </summary>
    /// <returns></returns>
    IEnumerator SetJumpOffPoleFalse()
    {
        yield return new WaitForSeconds(0.3f);
        jumpedOffPole = false;
    }

    /// <summary>
    /// Moves the player by any other forces applied to them. For example, the momentum forces, or a wall jump
    /// This force reduces over time through a lerp until it reaches zero. 
    /// </summary>
    private void MoveWithOtherForces()
    {
        if (forceAppliedToPlayer != Vector3.zero)
        {
            if (forceLerp < 1)
            {
                forceToMoveBy = Vector3.Lerp(forceAppliedToPlayer, Vector3.zero, forceLerp);
                characterController.Move(forceToMoveBy * Time.deltaTime);
                forceLerp += Time.deltaTime * forceFallOffSpeed; 
            }
            else
            {
                forceLerp = 0; 
                forceAppliedToPlayer = Vector3.zero; 
                forceToMoveBy = Vector3.zero;
            }
        }

    }

    /// <summary>
    /// Sets the movement direction of the player.
    /// Handles setting the movement direction in the air
    /// Makes it so the change in movement direction in the air is gradual, meaning the player cannot instantly switch directions
    /// </summary>
    private void SetMovementDirection()
    {
        //if on the ground (or on a pole), set the movement direction instantly.
        if (isGrounded || isOnPole)
        {
            movementDirection = playerInput.moveDir;
            changingAerialDirLerp = 0;
            changingAerialDir = false;
        }
        else if (playerInput.moveDir != movementDirection)
        {
            if (changingAerialDir && playerInput.moveDir == lastMovementDir)
            {
                //if we have finished changing direction, stop lerping
                if (changingAerialDirLerp >= 1)
                {
                    changingAerialDir = false;
                    changingAerialDirLerp = 0;
                }
                else
                {
                    //if the direction has changed, the moveDir should slowly transition to the new one 
                    movementDirection = Vector3.Lerp(oldMovementDirection, playerInput.moveDir, changingAerialDirLerp);
                    changingAerialDirLerp += aerialDirectionChangeSpeed * Time.deltaTime;
                }

            }
            else
            {
                changingAerialDirLerp = 0;
                //if the direction has changed, the moveDir should slowly transition to the new one 
                oldMovementDirection = movementDirection;
                lastMovementDir = playerInput.moveDir;
                changingAerialDir = true;
            }

        }

    }

    /// <summary>
    /// Handles Jumping and applying vertical velocity to the player
    /// Also gives the player a jump buffer as well as ledge buffer so that they have more leniency with jumps
    /// </summary>
    private void JumpAndSetVerticalVelocity()
    {
        //Reduce the timer for both the jump buffer and the ledge buffer 
        jumpBuffer = Mathf.Max(0, jumpBuffer - Time.deltaTime);
        timeSinceBeingOnLedge = Mathf.Max(0, timeSinceBeingOnLedge - Time.deltaTime);
        //Store the jump input 
        if (playerInput.jumpPressed)
        {
            jumpBuffer = jumpBufferSize;
            storingJump = true;
        }
        //If on the ground or the ledge buffer time has not passed
        if (isGrounded|| timeSinceBeingOnLedge>0)
        {
            //reset bools and the vertical velocity when on ground
            if(isGrounded)
            {
                verticalVelocity = 0;
                isFalling = false;
                hasJumped = false;
            }
            //if the player has pressed jump or the jump input is being stored
            if (playerInput.jumpPressed|| storingJump)
            {
                //jump
                verticalVelocity = jumpForce;
                hasJumped = true;
                storingJump = false;
                timeSinceBeingOnLedge = 0;
            }
        }
        else
        {
            //At the beginning of falling off a ledge, give the player a window to input jump 
            if (!hasJumped && !isFalling)
            {
                timeSinceBeingOnLedge = coyoteTime;
                isFalling = true;
            }
            //if on a wall, limits the negative vertical velocity to the wallslide speed, otherwise use the maxNegative vertical velocity constant
            if (isOnWall)
            {
                verticalVelocity = Mathf.Max(-wallSlideSpeed, verticalVelocity + gravityForce * Time.deltaTime); 

            }
            else
            {
                verticalVelocity = Mathf.Max(_maxNegativeVerticalVelocity, verticalVelocity + gravityForce * Time.deltaTime);
            }
        }
        //If the jump buffer has run out, no longer store the jump input
        if(jumpBuffer<=0)
        {
            storingJump = false;
        }
    }
    /// <summary>
    /// If the player is on a wall and they have pressed jump, make the player walljump
    /// Applies a force to the player opposite to the wall they are touching
    /// </summary>
    private void WallJump()
    {
        //Check if the player is in the air and on a wall
        if(!isGrounded && isOnWall)
        {
            if (playerInput.jumpPressed)
            {
                verticalVelocity = wallJumpForce;
                forceAppliedToPlayer = GetDirectionFromWallToPlayer() * wallJumpForce;
                forceLerp = 0; //reset forceLerp because we're applying a new force to the player
                //Make the player have no movement direction when they wall jump to prevent previous movement directions messing with the wall jump
                //Sets the changingAerialDir to false because the player is moving in a new direction (so ignore any old transitions to other directions)
                movementDirection = new Vector2(0, 0);
                changingAerialDir = false;
            }
        }
    }

    /// <summary>
    /// Check that the player is on the ground
    /// </summary>
    private void CheckForGround()
    {
        Vector3 positionToCheck = new Vector3(transform.position.x, transform.position.y + groundOffset, transform.position.z);
        isGrounded = Physics.CheckSphere(positionToCheck, groundCheckRadius, groundLayers, QueryTriggerInteraction.Ignore);
    }

    /// <summary>
    /// Checks if the player is on a wall
    /// </summary>
    private void CheckForWall()
    {
        Vector3 positionToCheck = new Vector3(transform.position.x, transform.position.y, transform.position.z);
        isOnWall = Physics.CheckSphere(positionToCheck, characterController.radius, wallLayers, QueryTriggerInteraction.Ignore);
    }

    /// <summary>
    /// Finds where the wall is in relation to the player (e.g. to the right of the player, to the left of the player).
    /// This is used to determine the direction of the walljump
    /// </summary>
    /// <returns>A normalised vector which shows the direction from the wall to the player</returns>
    private Vector3 GetDirectionFromWallToPlayer()
    {
        Vector3 positionToCheck = new Vector3(transform.position.x, transform.position.y, transform.position.z);
        Collider[] colliders = Physics.OverlapSphere(positionToCheck, characterController.radius, wallLayers, QueryTriggerInteraction.Ignore);
        return (positionToCheck - colliders[0].ClosestPoint(positionToCheck)).normalized;
    }

    /// <summary>
    /// Checks if the player is on a pole
    /// </summary>
    private void CheckForPole()
    {
        Vector3 positionToCheck = new Vector3(transform.position.x, transform.position.y, transform.position.z);
        //Don't set true while jumpedOffPole is true (allowing the player to not get stuck to the pole in the process of jumping off it)
        if(Physics.CheckSphere(positionToCheck, poleCheckRadius, poleLayers, QueryTriggerInteraction.Ignore) && !jumpedOffPole)
        {
            isOnPole = true; //don't set it when its false, as the player only leaves the pole when they press to jump off it
        }
    }

    private bool isOnBouncePad = false;
    /// <summary>
    /// Checks if the player is on a bounce pad
    /// </summary>
    private void CheckForBouncePad()
    {
        Vector3 positionToCheck = new Vector3(transform.position.x, transform.position.y + groundOffset, transform.position.z);
        isOnBouncePad = Physics.CheckSphere(positionToCheck, groundCheckRadius, bounceLayers, QueryTriggerInteraction.Ignore);
    }

}
