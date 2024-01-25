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

    //All Player References
    private CharacterController characterController;
    private CapsuleCollider capsuleCollider;
    private PlayerInputs playerInput; //gets the inputs from the player 
    private MomentumController momentumController;
    private PoleSwinging poleSwingController;
    private PlayerObjectInteractions playerObjectInteractions;
    private LayerChecks layerChecks;

    private bool hasJumped = false;
    private bool isFalling = false;
    private bool storingJump = false;
    private bool onWall = false;
    private bool wallJumping = false;
    private bool inAirFromWallJump = false;
    private bool applyingMomentum = false; //whether the player is applying momentum right now 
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

    /// <summary>
    /// Reset all movement variables when disabled and reenabled (as to not preserve any of the movement)
    /// Also renable capsule collider
    /// </summary>
    private void OnEnable()
    {
        //enable collider if not null
        if (capsuleCollider)
        {
            capsuleCollider.enabled = true;
        }
        verticalVelocity = 0;
        jumpBuffer = 0;
        timeSinceBeingOnLedge = 0;
        movementDirection = Vector2.zero;
        ApplyForceToPlayer(Vector3.zero);
    }

    /// <summary>
    /// Disable the player's collider so they cannot collide with things
    /// </summary>
    private void OnDisable()
    {
        capsuleCollider.enabled = false;
    }
    // Start is called before the first frame update
    void Start()
    {
        InitialisePlayer();
    }
    /// <summary>
    /// Initialise the player and get their components
    /// Binds all necessary events to their callbacks
    /// </summary>
    private void InitialisePlayer()
    {
        GetReferences();
        SetUpEvents();
    }

    /// <summary>
    /// Gets all references needed from this object
    /// </summary>
    private void GetReferences()
    {
        //Get All References
        characterController = GetComponent<CharacterController>();
        capsuleCollider = GetComponent<CapsuleCollider>();
        playerInput = GetComponent<PlayerInputs>();
        momentumController = GetComponent<MomentumController>();
        poleSwingController = GetComponent<PoleSwinging>();
        playerObjectInteractions = GetComponent<PlayerObjectInteractions>();
        layerChecks = GetComponent<LayerChecks>();
    }

    /// <summary>
    /// Sets up all events
    /// </summary>
    private void SetUpEvents()
    {
        momentumController.OnMomentumReleased += AddMomentumToPlayer;
        poleSwingController.OnJumpOffPole += JumpOffPole;
        //object interaction events
        playerObjectInteractions.SpeedBoost += ApplySpeedUpForce;
        playerObjectInteractions.OnBouncePad += BounceUp;
    }

    // Update is called once per frame
    void Update()
    {
        Move();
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
        if (poleSwingController.isOnPole)
        {
            PreventMovement();
            verticalMovement = 0;
        }
        Vector3 nonVerticalMovement = new Vector3(movementDirection.x, 0, movementDirection.y) * movementSpeed * Time.deltaTime;
        //Reduce horizontal movement while in the wall jump
        if (inAirFromWallJump)
        {
            nonVerticalMovement /= 3;
        }
        //create a new vector that combines vertical and non vertical movement. 
        Vector3 movement = new Vector3(nonVerticalMovement.x, verticalMovement, nonVerticalMovement.z);
        characterController.Move(movement);
        MoveWithOtherForces();
    }

    /// <summary>
    /// Resets movement direction turns changing aerial dir to false (so the direction doesnt change through lerping).
    /// These ensure that the move direction does not change
    /// Also removes all force applied to the player
    /// </summary>
    private void PreventMovement()
    {
        movementDirection = new Vector2(0, 0);
        changingAerialDir = false;
        forceAppliedToPlayer = Vector3.zero;
    }

    /// <summary>
    /// Moves the player by any other forces applied to them. For example, the momentum forces, or a wall jump
    /// This force reduces over time through a lerp until it reaches zero. 
    /// </summary>
    private void MoveWithOtherForces()
    {
        if (forceAppliedToPlayer != Vector3.zero)
        {
            //new code
            if (layerChecks.isGrounded)
            {
                forceAppliedToPlayer.y = 0;
            }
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
                //if momentum was being applied, the force is now 0, so this is now false
                if (applyingMomentum)
                {
                    applyingMomentum = false;
                }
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
        if (layerChecks.isGrounded || poleSwingController.isOnPole)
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
        //If on the ground or the ledge buffer time has not passed. Also if the player is on a speed floor or ramp (as these are also technically ground (but not actually))
        if (layerChecks.isGrounded|| timeSinceBeingOnLedge>0 || (layerChecks.isOnSpeedRamp||layerChecks.isOnSpeedFloor))
        {
            //reset bools and the vertical velocity when on ground
            if(layerChecks.isGrounded)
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
            //Only wall slide if the player isn't wall jumping and if the player is not applying any momentum (if they are, wait for it to run out)
            if (layerChecks.isOnWall && !wallJumping && (!applyingMomentum||forceToMoveBy==Vector3.zero))
            {
                verticalVelocity = Mathf.Max(-wallSlideSpeed, verticalVelocity + gravityForce * Time.deltaTime);
                //If just got on the wall (and not wall jumping (so the player hasn't just left the wall)), then cancel any forces as the player starts the wall sliding
                if (!onWall && playerInput.moveDir!=Vector2.zero)
                {
                    ApplyForceToPlayer(Vector3.zero);//cancel all forces
                    onWall = true;
                }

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
        if(!layerChecks.isGrounded && layerChecks.isOnWall)
        {
            if (playerInput.jumpPressed)
            {
                onWall = false;
                Vector3 force = layerChecks.GetDirectionFromWallToPlayer() * wallJumpForce + new Vector3(0, wallJumpForce * 1.5f, 0);
                ApplyForceToPlayer(force);
                //Make the player have no movement direction when they wall jump to prevent previous movement directions messing with the wall jump
                //Sets the changingAerialDir to false because the player is moving in a new direction (so ignore any old transitions to other directions)
                movementDirection = new Vector2(0, 0);
                verticalVelocity = 0;
                changingAerialDir = false;
                StartCoroutine(WaitForEndOfWallJump());
            }
        }
    }
    /// <summary>
    /// Coroutine to turn on and off walljumping bool and the inAirFromWallJump bool after a bit
    /// Wall jumping bool is to ensure that the wall jumping force is not cancelled when the wall jump takes place
    /// InAirFrom Wall jump is to reduce the horizontal movement of the player during a wall jump
    /// </summary>
    /// <returns></returns>
    IEnumerator WaitForEndOfWallJump()
    {
        wallJumping = true;
        inAirFromWallJump = true;
        yield return new WaitForSeconds(0.2f);
        wallJumping = false;
        yield return new WaitForSeconds(0.3f);
        inAirFromWallJump = false;
    }


    //All event callbacks
    /// <summary>
    /// Adds an upward force to the player when the player is falling onto the bounce pad (this is to prevent them walking into it)
    /// Also allows momentum to be stored again
    /// </summary>
    /// <param name="bounceForce">The bounce force upwards</param>
    private void BounceUp(Vector3 bounceForce)
    {
        if (verticalVelocity < 0)
        {
            ApplyForceToPlayer(bounceForce);
            momentumController.AllowMomentumStoringAgain();
        }
    }

    /// <summary>
    /// Add the force provided to the player, and allow momentum Storing
    /// </summary>
    /// <param name="force">The force that is applied to the player</param>
    private void ApplySpeedUpForce(Vector3 force)
    {
        ApplyForceToPlayer(force);
        momentumController.AllowMomentumStoringAgain();
    }


    /// <summary>
    /// Sets a new force that moves the player from the momentum stored
    /// Receives an initial vector and multiplies it by the multiplier.
    /// If on the ground, also multiply it by the movement speed (to make the force larger)
    /// </summary>
    /// <param name="momentum">Momentum direction passed in from the MomentumController</param>
    private void AddMomentumToPlayer(Vector3 momentum)
    {
        //forceLerp = 0;
        Vector3 force = momentum * momentumMultiplier;
        if (layerChecks.isGrounded)
        {
            forceAppliedToPlayer *= movementSpeed / 1.5f;
        }
        ApplyForceToPlayer(force);
        applyingMomentum = true; //the player is now applying momentum to themselves
    }

    /// <summary>
    /// Apply a jump force from the pole using the dir passed in
    /// Also reset rotation
    /// </summary>
    /// <param name="dir">Direction of jump</param>
    private void JumpOffPole(Vector3 dir)
    {
        ApplyForceToPlayer(dir);
        transform.rotation = Quaternion.identity;
    }

    /// <summary>
    /// Apply the force provided to the player
    /// </summary>
    private void ApplyForceToPlayer(Vector3 force)
    {
        forceLerp = 0;
        forceAppliedToPlayer = force;
        //if applying a new force, this should be false
        if (applyingMomentum)
        {
            applyingMomentum = false;
        }
    }
}
