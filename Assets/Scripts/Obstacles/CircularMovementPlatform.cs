using UnityEngine;

public class CircularMovementPlatform : MonoBehaviour
{
    [Header("References")]
    [Tooltip("The center position that this platform revolves around")]
    [SerializeField] private Transform center;
    [Header("Attributes")]
    [Tooltip("The starting angle on the circle of this platform. In degrees. For example, starting at 90 degrees means that the platform starts on the right")]
    [SerializeField] private float startingAngle;
    [Tooltip("Speed of the movement")]
    [SerializeField] private float angularSpeed = 2;
    [Tooltip("The radius of the circle the platform follows")]
    [SerializeField] private float circleRad = 4;

    private float currentAngle = 0;
    // Start is called before the first frame update
    void Start()
    {
        SetStartingAngle();
    }
    
    /// <summary>
    /// Sets current angle to be the starting angle to start with (in radians)
    /// </summary>
    void SetStartingAngle()
    {
        currentAngle = Mathf.Deg2Rad * startingAngle;
    }

    // Update is called once per frame
    void Update()
    {
        MovePlatformAroundCenter();
    }

    /// <summary>
    /// Moves the platform in a circle around the center position
    /// </summary>
    void MovePlatformAroundCenter()
    {
        currentAngle += angularSpeed * Time.deltaTime;
        Vector2 offset = new Vector2(Mathf.Sin(currentAngle), Mathf.Cos(currentAngle)) * circleRad;
        transform.position = center.position + (Vector3)offset;
    }
}
