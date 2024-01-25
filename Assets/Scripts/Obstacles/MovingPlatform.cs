using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.ProBuilder;

public class MovingPlatform : MonoBehaviour
{
    [Header("Attributes")]
    [Tooltip("Where the moving platform should begin. When the game starts, the platform will be moved here automatically.")]
    [SerializeField] private Transform startPosition;
    [Tooltip("Where the moving platform should move to")]
    [SerializeField] private Transform endPosition;
    [Tooltip("Speed of the platform")]
    [SerializeField] private float moveSpeed = 2;
    [Tooltip("How long the platform waits at one end before moving back.")]
    [SerializeField] private float delayTimeBetweenMovement = 2;


    private Vector3 currentStartPoint;
    private Vector3 currentGoal;
    private float positionLerp = 0;
    private float delayTimer = 0;

    // Start is called before the first frame update
    void Start()
    {
        InitialisePositions();
    }


    /// <summary>
    /// Set up the current start points and goals to be the specified start and end points.
    /// Also moves the platform to the startpoint.
    /// </summary>
    private void InitialisePositions()
    {
        currentStartPoint = startPosition.position;
        currentGoal = endPosition.position;
        transform.position = startPosition.position;
    }
    // Update is called once per frame
    void Update()
    {
        MoveToGoal();
    }


    /// <summary>
    /// Moves the platform to its current destination.
    /// When it reaches the destination, it switches the start and end point so it starts moving back
    /// Has a delay before moving back
    /// </summary>
    private void MoveToGoal()
    {
        if (positionLerp > 1)
        {
            //switch start and end points
            Vector3 oldStartPoint = currentStartPoint;
            currentStartPoint = currentGoal;
            currentGoal = oldStartPoint;
            positionLerp = 0;
            //add small delay before moving back
            delayTimer = delayTimeBetweenMovement;
        }
        else if(delayTimer<=0)
        {
            //lerp towards the goal
            transform.position = Vector3.Lerp(currentStartPoint, currentGoal, positionLerp);
            positionLerp += moveSpeed * Time.deltaTime;
        }
        else
        {
            //decrement timer
            delayTimer -= Time.deltaTime;
        }
    }
}
