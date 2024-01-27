using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StageSelectCamera : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private StageSelectManager stageSelect;
    [Header("Attributes")]
    [Tooltip("This is the canvas width of the stage select divided by 100. Set this to whatever the canvas width of the stage select canvas is over 100")]
    [SerializeField] private float screenWidth = 19.2f;
    // Start is called before the first frame update
    void Start()
    {
        //bind the switch world event to the move camera function. This means we move the camera when the player moves to a different world
        stageSelect.SwitchWorld += MoveCamera;
    }


    /// <summary>
    /// Moves this camera by setting the horizontal position to be the worldIndex multiplied by the screen width, as for each world, we move the camera across a whole screen
    /// </summary>
    /// <param name="worldIndex">The index of the  world the player is moving to</param>
    private void MoveCamera(int worldIndex)
    {
        transform.position = new Vector3((worldIndex - 1) * screenWidth, transform.position.y, transform.position.z);
    }
}
