using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] private Transform Player;
    private Vector3 offset;
    // Start is called before the first frame update
    void Start()
    {
        InitialiseCamera();
    }

    /// <summary>
    /// Set offset to be the position of the camera at the start 
    /// </summary>
    void InitialiseCamera()
    {
        offset = transform.position;
    }

    // Update is called once per frame
    void LateUpdate()
    {
        SetCameraToPlayer();
    }

    /// <summary>
    /// Move the camera to the player's position + an offset off the ground
    /// </summary>
    void SetCameraToPlayer()
    {
        transform.position = Player.transform.position + offset;
    }
}
