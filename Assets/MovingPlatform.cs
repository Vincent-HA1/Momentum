using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    [SerializeField] private Transform startPosition;
    [SerializeField] private Transform endPosition;
    [SerializeField] private float moveSpeed = 2;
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

    private void InitialisePositions()
    {
        currentStartPoint = startPosition.position;
        currentGoal = endPosition.position;
    }
    // Update is called once per frame
    void Update()
    {
        MoveToGoal();
    }

    private void MoveToGoal()
    {
        if (positionLerp > 1)
        {
            //switch positions
            Vector3 oldStartPoint = currentStartPoint;
            currentStartPoint = currentGoal;
            currentGoal = oldStartPoint;
            positionLerp = 0;
            delayTimer = delayTimeBetweenMovement;
            //small delay
        }
        else if(delayTimer<=0)
        {
            transform.position = Vector3.Lerp(currentStartPoint, currentGoal, positionLerp);
            positionLerp += moveSpeed * Time.deltaTime;
        }
        else
        {
            delayTimer -= Time.deltaTime;
        }
    }
}
