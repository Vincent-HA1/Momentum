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
    [Tooltip("The offset from the player's position to the ground")]
    [SerializeField] private float groundOffset = -0.5f;
    [Tooltip("The radius of the grounded check. Should match the radius of the CharacterController on the Player")]
    [SerializeField] private float playerRadius = 0.1f;
    [Tooltip("The layers that count as ground")]
    [SerializeField] private LayerMask groundLayers;
    [Tooltip("How high the player's jump goes")]
    [SerializeField] private float jumpForce = 12;
    [Tooltip("How strong gravity is for the player")]
    [SerializeField] private float gravityForce = -30;
    [Tooltip("How long the jump input is stored (make larger for more lenient jumping)")]
    [SerializeField] private float jumpBufferSize = 0.15f;
    [Tooltip("How long the player is allowed to jump after going off a ledge")]
    [SerializeField] private float coyoteTime = 0.05f;

    private CharacterController playerController;
    private PlayerInputs playerInput; //gets the inputs from the player 

    private bool isGrounded = false;
    private bool hasJumped = false;
    private bool isFalling = false;
    private bool storingJump = false;
    private Vector2 lastMovementDir;
    private Vector2 startingMovementDir;
    private Vector2 movementDirection;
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
    /// Initialise the player and get the components of the player
    /// </summary>
    private void InitialisePlayer()
    {
        playerController = GetComponent<CharacterController>();
        playerInput = GetComponent<PlayerInputs>();
    }

    // Update is called once per frame
    void Update()
    {
        CheckForGround();
        Move();
    }

    /// <summary>
    /// Moves the player using the character controller based on the move direction from the player input
    /// Also applies the vertical velocity from the JumpAndSetVerticalVelocity function to the player
    /// </summary>
    private void Move()
    {
        JumpAndSetVerticalVelocity();
        SetMovementDirection();
        Vector3 movement = new Vector3(movementDirection.x, 0, movementDirection.y);
        playerController.Move(movement * movementSpeed * Time.deltaTime); 
        //move player vertically
        float verticalMovement = verticalVelocity * Time.deltaTime + gravityForce * Time.deltaTime * Time.deltaTime;
        playerController.Move(new Vector3(0, verticalMovement, 0));
    }

    /// <summary>
    /// Sets the movement direction of the player.
    /// Handles setting the movement direction specifically when the player is in the air
    /// Makes it so the change in movement direction in the air is gradual, meaning the player cannot instantly switch directions
    /// </summary>
    private void SetMovementDirection()
    {
        //if on the ground, set the movement direction instantly.
        if (isGrounded)
        {
            movementDirection = playerInput.moveDir;
            changingAerialDirLerp = 0;
            changingAerialDir = false;
        }
        else if(playerInput.moveDir!= movementDirection)
        {
            if (changingAerialDir && playerInput.moveDir==lastMovementDir)
            {
                //if we have finished changing direction, stop lerping
                if(changingAerialDirLerp >= 1)
                {
                    changingAerialDir = false;
                    changingAerialDirLerp = 0;
                }
                else
                {
                    //if the direction has changed, the moveDir should slowly transition to the new one 
                    movementDirection = Vector3.Lerp(startingMovementDir, playerInput.moveDir, changingAerialDirLerp);
                    changingAerialDirLerp += aerialDirectionChangeSpeed * Time.deltaTime;
                }

            }
            else
            {
                changingAerialDirLerp = 0;
                //if the direction has changed, the moveDir should slowly transition to the new one 
                startingMovementDir = movementDirection;
                movementDirection = Vector3.Lerp(startingMovementDir, playerInput.moveDir, changingAerialDirLerp);
                lastMovementDir = playerInput.moveDir;
                changingAerialDirLerp += aerialDirectionChangeSpeed * Time.deltaTime;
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
            verticalVelocity = Mathf.Max(_maxNegativeVerticalVelocity, verticalVelocity + gravityForce * Time.deltaTime);
        }
        //If the jump buffer has run out, no longer store the jump input
        if(jumpBuffer<=0)
        {
            storingJump = false;
        }
        playerInput.jumpPressed = false;
    }

    /// <summary>
    /// Check that the player is on the ground
    /// </summary>
    private void CheckForGround()
    {
        Vector3 positionToCheck = new Vector3(transform.position.x, transform.position.y + groundOffset, transform.position.z);
        isGrounded = Physics.CheckSphere(positionToCheck, playerRadius, groundLayers, QueryTriggerInteraction.Ignore);
    }
}
