using UnityEngine;

public class LayerChecks : MonoBehaviour
{
    [Header("References")]
    [SerializeField] PlayerInputs playerInputs;

    [Header("Attributes")]
    [Tooltip("The offset from the player's position to the ground")]
    [SerializeField] private float groundOffset = -0.5f;
    [Tooltip("The radius of any grounded layer check.")]
    [SerializeField] private float groundCheckRadius = 0.1f;
    [Tooltip("Length of time a wall slide direction is valid for (i.e. how long is the direction of the wall saved for wall jumping)")]
    [SerializeField] private float wallSlideBufferDuration = 0.3f;
    [Tooltip("The layers that count as ground")]
    [SerializeField] private LayerMask groundLayers;
    [Tooltip("The layers that count as walls")]
    [SerializeField] private LayerMask wallLayers;
    [Tooltip("The layers that count as a bounce pad")]
    [SerializeField] private LayerMask bounceLayers;
    [Tooltip("The layers that count as a speed ramp")]
    [SerializeField] private LayerMask speedRampLayers;
    [Tooltip("The layers that count as a speed floor")]
    [SerializeField] private LayerMask speedFloorLayers;
    [Tooltip("The layers that count as a damaging obstacle")]
    [SerializeField] private LayerMask damagingObstacleLayers;

    public bool isGrounded { get; private set; }
    public bool groundBelow { get; private set; }
    public bool isOnWall { get; private set; }
    public bool isOnBouncePad { get; private set; }
    public bool isOnSpeedRamp { get; private set; }
    public bool isOnSpeedFloor { get; private set; }
    public bool collideWithObstacle { get; private set; }


    CharacterController characterController;

    private float wallSlideBuffer = 0;
    // Start is called before the first frame update
    void Start()
    {
        characterController = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        CheckForLayers();
    }


    /// <summary>
    /// Runs every layer check
    /// </summary>
    private void CheckForLayers()
    {
        CheckForGround();
        CheckForGroundBelow();
        CheckForWall();
        CheckForBouncePad();
        CheckForSpeedFloor();
        CheckForSpeedRamp();
        CheckForDamagingObstacle();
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
    /// Checks if there is any ground below the player, or that they're free falling
    /// </summary>
    private void CheckForGroundBelow()
    {
        Vector3 positionToCheck = new Vector3(transform.position.x, transform.position.y + groundOffset, transform.position.z);
        groundBelow = Physics.Raycast(positionToCheck, Vector3.down, Mathf.Infinity, groundLayers, QueryTriggerInteraction.Ignore);
    }



    /// <summary>
    /// Checks if the player is on a wall
    /// Checks in a single direction and only if the player is holding 1 direction 
    /// There is a buffer to allow the wall slide to continue a bit after the player has let go of any buttons
    /// </summary>
    private void CheckForWall()
    {
        //If only one direction is held
        if(playerInputs.moveDir.magnitude == 1)
        {
            //Shoot raycast in the correct direction
            if (playerInputs.moveDir.x != 0)
            {
                isOnWall = Physics.Raycast(transform.position, Vector3.right * playerInputs.moveDir.x, characterController.radius, wallLayers, QueryTriggerInteraction.Ignore);
            }
            else
            {
                isOnWall = Physics.Raycast(transform.position, Vector3.forward * playerInputs.moveDir.y, characterController.radius, wallLayers, QueryTriggerInteraction.Ignore);
            }
            wallSlideBuffer = wallSlideBufferDuration;
        }
        else
        {
            //If the buffer has not passed, then don't set onWall to false yet
            if (wallSlideBuffer > 0 && playerInputs.moveDir == Vector2.zero)
            {
                wallSlideBuffer -= Time.deltaTime;
            }
            else
            {
                isOnWall = false;
            }
        }

    }

    /// <summary>
    /// Finds where the wall is in relation to the player (e.g. to the right of the player, to the left of the player).
    /// This is used to determine the direction of the walljump
    /// </summary>
    /// <returns>A normalised vector which shows the direction from the wall to the player</returns>
    public Vector3 GetDirectionFromWallToPlayer()
    {
        Vector3 positionToCheck = new Vector3(transform.position.x, transform.position.y, transform.position.z);
        Collider[] colliders = Physics.OverlapSphere(positionToCheck, characterController.radius, wallLayers, QueryTriggerInteraction.Ignore);
        return (positionToCheck - colliders[0].ClosestPoint(positionToCheck)).normalized;
    }


    /// <summary>
    /// Checks if the player is on a bounce pad
    /// </summary>
    private void CheckForBouncePad()
    {
        Vector3 positionToCheck = new Vector3(transform.position.x, transform.position.y + groundOffset, transform.position.z);
        isOnBouncePad = Physics.CheckSphere(positionToCheck, groundCheckRadius + 0.2f, bounceLayers, QueryTriggerInteraction.Ignore);
    }

    /// <summary>
    /// Checks if the player is on a speed up ramp
    /// </summary>
    private void CheckForSpeedRamp()
    {
        Vector3 positionToCheck = new Vector3(transform.position.x, transform.position.y + groundOffset - 0.3f, transform.position.z);
        isOnSpeedRamp = Physics.CheckSphere(positionToCheck, groundCheckRadius, speedRampLayers, QueryTriggerInteraction.Ignore);
    }

    /// <summary>
    /// Checks if the player is on a speed up floor
    /// </summary>
    private void CheckForSpeedFloor()
    {
        Vector3 positionToCheck = new Vector3(transform.position.x, transform.position.y + groundOffset, transform.position.z);
        isOnSpeedFloor = Physics.CheckSphere(positionToCheck, groundCheckRadius, speedFloorLayers, QueryTriggerInteraction.Ignore);
    }


    /// <summary>
    /// Checks if the player collides with any damaging obstacle
    /// </summary>
    private void CheckForDamagingObstacle()
    {
        Vector3 startPos = new Vector3(transform.position.x, transform.position.y + characterController.height / 2, transform.position.z);
        Vector3 endPos = new Vector3(transform.position.x, transform.position.y - characterController.height / 2, transform.position.z);
        collideWithObstacle = Physics.CheckCapsule(startPos, endPos, characterController.radius - 0.1f, damagingObstacleLayers, QueryTriggerInteraction.Ignore);
    }



}
