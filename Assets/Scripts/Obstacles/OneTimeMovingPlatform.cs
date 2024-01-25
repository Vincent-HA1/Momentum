using UnityEngine;

public class OneTimeMovingPlatform : MonoBehaviour, ImpermanentObstacles
{
    [Header("Attributes")]
    [Tooltip("Where the moving platform should begin. When the game starts, the platform will be moved here automatically.")]
    [SerializeField] private Transform startPosition;
    [Tooltip("Where the moving platform should move to")]
    [SerializeField] private Transform endPosition;
    [Tooltip("Speed of the platform")]
    [SerializeField] private float moveSpeed = 2;

    private KeepPlayerOnPlatform playerDetectScript;
    private float positionLerp = 0;

    private bool startMoving = false;
    // Start is called before the first frame update
    void Start()
    {
        playerDetectScript = GetComponent<KeepPlayerOnPlatform>();
        MoveToStart();
    }


    /// <summary>
    /// Moves the platform to the startpoint.
    /// </summary>
    private void MoveToStart()
    {
        transform.position = startPosition.position;
    }
    // Update is called once per frame
    void Update()
    {
        if (startMoving)
        {
            MoveToGoal();
        }
        else
        {
            WaitToStartMoving();
        }
    }

    /// <summary>
    /// Waits for the player to get on the platform to set the startMoving bool to true and start moving the platform
    /// </summary>
    private void WaitToStartMoving()
    {
        if (playerDetectScript.playerOnThePlatform && !startMoving)
        {
            startMoving = true;
        }
    }

    /// <summary>
    /// Moves the platform to the end goal if it hasn't reached it yet
    /// </summary>
    private void MoveToGoal()
    {
        if (positionLerp < 1)
        {
            transform.position = Vector3.Lerp(startPosition.position, endPosition.position, positionLerp);
            positionLerp += moveSpeed * Time.deltaTime;
        }
    }

    /// <summary>
    /// Reset the platform position and lerps, and move back to the start position
    /// </summary>
    public void Reset()
    {
        MoveToStart();
        startMoving = false;
        positionLerp = 0;
    }
}

