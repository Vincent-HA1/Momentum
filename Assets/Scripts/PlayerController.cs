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
    [SerializeField] private float jumpForce = 12;
    [Tooltip("How strong gravity is for the player")]
    [SerializeField] private float gravityForce = -30;
    [Tooltip("The offset from the player's position to the ground")]
    [SerializeField] private float groundOffset = -0.5f;
    [Tooltip("The radius of the grounded check.")]
    [SerializeField] private float groundCheckRadius = 0.1f;
    [Tooltip("The layers that count as ground")]
    [SerializeField] private LayerMask groundLayers;
    [Tooltip("How long the jump input is stored (make larger for more lenient jumping)")]
    [SerializeField] private float jumpBufferSize = 0.15f;
    [Tooltip("How long the player is allowed to jump after going off a ledge")]
    [SerializeField] private float coyoteTime = 0.05f;
    [Tooltip("The strength of the momentum effect. Larger values increase the force")]
    [SerializeField] private float momentumMultiplier = 4;
    [Tooltip("The rate at which the momentum force reduces. Higher values reduce it faster")]
    [SerializeField] private float momentumFallOff = 1.5f;

    [Header("References")]
    [SerializeField] private ParticleSystem particleEffect;
    [SerializeField] private ParticleSystem particleEffect2;

    private CharacterController playerController;
    private PlayerInputs playerInput; //gets the inputs from the player 

    private bool isGrounded = false;
    private bool hasJumped = false;
    private bool isFalling = false;
    private bool storingJump = false;
    private Vector2 lastMovementDir;
    private Vector2 startingMovementDir;
    private Vector2 movementDirection;
    private Vector3 momentumToMove;
    private Vector3 storedMomentum;
    private float momentumLerp;
    private float changingAerialDirLerp = 0;
    private bool changingAerialDir = false;
    private float verticalVelocity = 0;
    private float jumpBuffer = 0;
    private float timeSinceBeingOnLedge = 0;
    private float _maxNegativeVerticalVelocity = -15f;
    private bool usedMomentumCharge = false;
    private Vector2 lastGroundMoveDir;
    private float _groundDirBufferTime = 0.1f;
    private float timeLastGroundDirStored;
    // Start is called before the first frame update
    void Start()
    {
        InitialisePlayer();
    }
    /// <summary>
    /// Initialise the player and get their components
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
        StoreMomentum();
        JumpAndSetVerticalVelocity();
        SetMovementDirection();
        float verticalMovement = verticalVelocity * Time.deltaTime + gravityForce * Time.deltaTime * Time.deltaTime;
        Vector3 nonVerticalMovement = new Vector3(movementDirection.x, 0, movementDirection.y) * movementSpeed * Time.deltaTime;
        //create a new vector that combines vertical and non vertical movement. 
        Vector3 movement = new Vector3(nonVerticalMovement.x, verticalMovement, nonVerticalMovement.z);
        playerController.Move(movement);
        MoveWithMomentum();
    }
    
    /// <summary>
    /// Plays the various effects for storing momentum and enables momentum storing when the player has landed on the ground
    /// When the player has released the momentum button, checks to see if they can release momentum
    /// </summary>
    private void StoreMomentum()
    {
        //Enable charging when back on the ground
        if (isGrounded)
        {
            usedMomentumCharge = false;
            playerInput.EnableStoring();
        }
        if (!usedMomentumCharge)
        {
            //Play the relevant effects for each stage of storing momentum
            if(playerInput.storedMomentum)
            {
                PlayStoredEffect();
            }
            else if(playerInput.startedStoringMomentum)
            {
                PlayStoringEffect();
            }
            else
            {
                StopAllEffects();
            }
            //Release momentum when the player has let go of the button
            if (playerInput.releaseStoredMomentum)
            {
                ReleaseMomentum();
            }
        }

    }

    /// <summary>
    /// Plays the relevant particle effect for storing momentum
    /// </summary>
    private void PlayStoringEffect()
    {
        if (!particleEffect.isPlaying)
        {
            particleEffect.time = 0;
            particleEffect.Play();
        }
    }

    /// <summary>
    /// Plays the relevant particle effect for when momentum stored
    /// </summary>
    private void PlayStoredEffect()
    {
        if (!particleEffect2.isPlaying)
        {
            StopAllEffects();
            particleEffect2.time = 0;
            particleEffect2.Play();
        }
    }

    private void StopAllEffects()
    {
        particleEffect.Clear();
        particleEffect.Stop();
        particleEffect2.Clear();
        particleEffect2.Stop();
    }

    /// <summary>
    /// Release the momentum stored. If in the air, reverse the velocity of the player and use that as the momentum
    /// If on the ground, use the last ground direction to create the momentum force. 
    /// Stored momentum is used to move the player
    /// </summary>
    private void ReleaseMomentum()
    {
        if (isGrounded)
        {
            storedMomentum = new Vector3(-lastGroundMoveDir.x, 0, -lastGroundMoveDir.y) * movementSpeed * momentumMultiplier/1.5f;
        }
        else
        {
            storedMomentum = (-playerController.velocity) * momentumMultiplier;
        }
        //Prevent further storing momentum until the player has landed
        playerInput.releaseStoredMomentum = false;
        usedMomentumCharge = true;
        playerInput.DisableStoring();
    }

    /// <summary>
    /// Moves the player by the momentum vector and sets the momentum Vector to lerp slowly to 0
    /// This is only when there is momentum stored
    /// </summary>
    private void MoveWithMomentum()
    {
        if (storedMomentum != Vector3.zero)
        {
            if (momentumLerp < 1)
            {
                momentumToMove = Vector3.Lerp(storedMomentum, Vector3.zero, momentumLerp);
                playerController.Move(momentumToMove * Time.deltaTime);
                momentumLerp += Time.deltaTime * momentumFallOff;
            }
            else
            {
                momentumLerp = 0;
                storedMomentum = Vector3.zero;
                momentumToMove = Vector3.zero;
            }
        }

    }

    /// <summary>
    /// Sets the movement direction of the player.
    /// Handles setting the movement direction in the air
    /// Makes it so the change in movement direction in the air is gradual, meaning the player cannot instantly switch directions
    /// Also stores the last direction the player has moved on the ground in a buffer to use for momentum
    /// </summary>
    private void SetMovementDirection()
    {
        //if on the ground, set the movement direction instantly.
        if (isGrounded)
        {
            movementDirection = playerInput.moveDir;
            //store the last ground direction that is not 0 in a buffer. This is so that storing momentum on the ground is easier to execute (as on the ground stopping is instant)
            if (playerInput.moveDir != Vector2.zero||playerInput.moveDir == Vector2.zero && Time.time - timeLastGroundDirStored > _groundDirBufferTime)
            {
                lastGroundMoveDir = playerInput.moveDir;
                timeLastGroundDirStored = Time.time;
            }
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
                changingAerialDirLerp += changingAerialDirLerp += aerialDirectionChangeSpeed * Time.deltaTime; 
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
        isGrounded = Physics.CheckSphere(positionToCheck, groundCheckRadius, groundLayers, QueryTriggerInteraction.Ignore);
    }

}
