using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform Player;
    [Header("Attributes")]
    [SerializeField] private float heightFromPlayer = 6;
    private Vector3 offset;
    // Start is called before the first frame update
    void Start()
    {
        InitialiseCamera();
    }

    /// <summary>
    /// Set the offset using the height specified to be a set distance above and behind the player
    /// </summary>
    void InitialiseCamera()
    {
        offset = new Vector3(0, heightFromPlayer, -heightFromPlayer + 1.5f); 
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
