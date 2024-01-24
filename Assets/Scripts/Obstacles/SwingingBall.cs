using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwingingBall : MonoBehaviour
{
    [Header("Attributes")]
    [SerializeField] private float maxMoveSpeed = 3f;
    [SerializeField] private float acceleration = 1.5f;
    [Tooltip("The angle the ball will get to on either side before it tries to swing in the other direction. The ball will go over this angle though because the lerp is unclamped")]
    [SerializeField] private float angleOfSwing = 45;
    [Tooltip("The axis in which the ball will swing. Only use values of 1 or 0")]
    [SerializeField] private Vector3 axisOfRotation;
    private float speed = 0;

    //Used to set which rotation the ball is lerping to and from
    private Vector3 currentRotationGoal;
    private Vector3 startingRotation;
    //The two rotations the ball will be lerping towards
    private Vector3 rotation1;
    private Vector3 rotation2;

    private float lerp = 0;
    // Start is called before the first frame update
    void Start()
    {
        InitialiseRotations();
    }

    /// <summary>
    /// Sets up the two rotations the ball will lerp towards based on the input angle of swing, and the axis of rotation, and initially sets the start and end rotation goals
    /// </summary>
    private void InitialiseRotations()
    {
        rotation1 = axisOfRotation * angleOfSwing;
        rotation2 = axisOfRotation * (360 - angleOfSwing);
        startingRotation = rotation1;
        currentRotationGoal = rotation2;
    }

    // Update is called once per frame
    void Update()
    {
        SwingFromSideToSide();
    }


    /// <summary>
    /// Makes the ball lerp towards one end of rotation, and then makes it swing back once it has reached the end
    /// The lerp is unclamped to allow for the swing to be slowed down after the goal has been reached and then build back speed to swing back
    /// </summary>
    private void SwingFromSideToSide()
    {
        //If the rotation goal has been met
        if (lerp > 1)
        {
            //Decelerate the ball
            speed -= 2 * acceleration * Time.deltaTime;
            //When the ball has stopped, set the rotation goal and starting points so that the ball swings back the other way
            if (speed <= 0)
            {
                lerp = 0;
                speed = 0;
                startingRotation = transform.rotation.eulerAngles;
                currentRotationGoal = currentRotationGoal == rotation2 ? rotation1 : rotation2; 
            }
        }
        else
        {
            //If still rotating, then increase speed up to max
            speed = Mathf.Clamp(speed + acceleration * Time.deltaTime, 0, maxMoveSpeed);
        }
        transform.rotation = Quaternion.LerpUnclamped(Quaternion.Euler(startingRotation), Quaternion.Euler(currentRotationGoal), lerp);
        lerp += speed * Time.deltaTime;
    }
}
