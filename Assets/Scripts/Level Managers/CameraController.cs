using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform Player;
    [SerializeField] private PlayerInputs playerInputs;
    [SerializeField] private LayerChecks layerChecks;
    [Tooltip("The layer that stop the player (and so should stop the camera)")]
    [SerializeField] private LayerMask wallLayer;
    [Header("Attributes")]
    [Tooltip("The offset of the camera from the player")]
    [SerializeField] private Vector3 offset;
    [Tooltip("The rotation of the camera when looking from above an obstruction. Should be steeper than the initial rotation")]
    [SerializeField] private Vector3 aboveObstructionRotation;

    private float targetZPosition;
    private Quaternion initialRotation;

    private Vector3 startCameraPosition;
    private Vector3 endCameraPosition;
    private float lerp = 0;

    private void Start()
    {
        InitialiseCamera();
    }

    /// <summary>
    /// Sets the initial rotation to be the rotation of the camera to begin with, and set the start position of the camera to be where the player is
    /// </summary>
    private void InitialiseCamera()
    {
        initialRotation = transform.rotation;
        startCameraPosition = Player.position + offset;
    }

    // Update is called once per frame
    void LateUpdate()
    {
        MoveCamera();
    }

    /// <summary>
    /// Checks if there are any objects which are obstructing the camera view.
    /// </summary>
    /// <returns>True if obstructions are present, otherwise returns false</returns>
    private bool CameraObstructionsPresent()
    {
        RaycastHit hit;
        //start raycast above player (so checks stuff behind them that the camera will get blocked by)
        //Have raycast extend for the amount the camera is behind the player (offset.z)
        Physics.Raycast(Player.transform.position + new Vector3(0, 2, 0), Vector3.back, out hit, Mathf.Abs(offset.z), wallLayer, QueryTriggerInteraction.Ignore);
        if (hit.collider != null && layerChecks.groundBelow)
        {
            targetZPosition = hit.point.z;
            return true;
        }
        return false;
    }

    /// <summary>
    /// Move the camera to the player's position + an offset off the ground
    /// If there are obstructions, then move and rotate the camera to make the player visible (and to prevent the camera getting stuck behind obstacles)
    /// </summary>
    void MoveCamera()
    {
        //If there are no camera obstructions
        if (!CameraObstructionsPresent())
        {
            //If the camera has not been moved back to the correct position, move the camera back to the correct z position
            if (lerp<1)
            {
                transform.position = Vector3.Lerp(startCameraPosition, endCameraPosition, lerp);
                lerp += 2 * Time.deltaTime;
                Vector3 targetPosition = Player.transform.position + offset;
                startCameraPosition = new Vector3(targetPosition.x, targetPosition.y, transform.position.z);
                endCameraPosition = Player.transform.position + offset;
                RotateCamera(true);
            }
            else
            {
                //set the position straight to the player's + the offset if there are no issues
                transform.position = Player.transform.position + offset;
            }
        }
        else
        {
            //There are obstructions, so only move the camera in the x and y direction, and set the z position at a certain position to make the player visible
            Vector3 targetPosition = Player.transform.position + offset;
            transform.position = new Vector3(targetPosition.x, targetPosition.y, transform.position.z);
            transform.position = Vector3.MoveTowards(transform.position, new Vector3(transform.position.x, transform.position.y, targetZPosition), 20 * Time.deltaTime);
            startCameraPosition = transform.position;
            RotateCamera();
            lerp = 0;
        }
    }

    /// <summary>
    /// Rotates the camera between the two rotations
    /// </summary>
    /// <param name="turnBack">If true, turn back to the original rotation</param>
    private void RotateCamera(bool turnBack = false)
    {
        if (turnBack)
        {
            transform.rotation = Quaternion.RotateTowards(transform.rotation, initialRotation, 50 * Time.deltaTime);
        }
        else
        {
            transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.Euler(aboveObstructionRotation), 50 * Time.deltaTime);
        }
    }
}
