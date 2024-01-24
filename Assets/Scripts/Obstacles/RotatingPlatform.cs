using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotatingPlatform : MonoBehaviour
{
    [Header("Attributes")]
    [Tooltip("The layers of the player")]
    [SerializeField] private LayerMask playerLayer;
    [Tooltip("The axis which the platform will rotate around")]
    [SerializeField] private Vector3 axis;
    [Tooltip("The speed of rotation")]
    [SerializeField] private float rotationSpeed = 200;
    [Tooltip("Set to true if the platform needs to move the player (e.g. if the platform is rotating circularly). Set to false if this should not happen")]
    [SerializeField] private bool makePlayerAChildOfThePlatform = false;

    private Transform playerTransform;
    private bool playerOnThePlatform;
    private MeshRenderer meshRenderer;
    private Vector3 platformSize;
    // Start is called before the first frame update
    void Start()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        platformSize = meshRenderer.bounds.size;
    }

    // Update is called once per frame
    void Update()
    {
        RotatePlatform();
        if (makePlayerAChildOfThePlatform)
        {
            CheckForPlayer();
            KeepPlayerOnPlatform();
        }

    }

    /// <summary>
    /// Rotate the platform around the specified axis with the set rotation speed
    /// </summary>
    void RotatePlatform()
    {
        transform.RotateAround(meshRenderer.bounds.center, axis, rotationSpeed * Time.deltaTime);
    }

    /// <summary>
    /// Keeps the player on the platform if they are on it by setting the transform parent of the player to this transform.
    /// When the player gets off, it sets their parent to null again.
    /// </summary>
    private void KeepPlayerOnPlatform()
    {
        if (playerOnThePlatform)
        {
            playerTransform.parent = transform;
        }
        else
        {
            if (playerTransform)
            {
                playerTransform.parent = null;
                playerTransform = null;
            }
        }
    }

    /// <summary>
    /// Checks if the player is standing on the platform
    /// If so, stores the player's transform (to make them a child)
    /// </summary>
    private void CheckForPlayer()
    {
        var halfBoxSize = platformSize / 2; //get the halfExtents by dividing by two. 
        Collider[] colliders = Physics.OverlapBox(meshRenderer.bounds.center + new Vector3(0, 0.1f, 0), halfBoxSize, Quaternion.identity, playerLayer, QueryTriggerInteraction.Ignore); //have the box start slightly above the center to check a bit above the platform
        if (colliders.Length > 0)
        {
            playerTransform = colliders[0].transform;
            playerOnThePlatform = true;
        }
        else
        {
            playerOnThePlatform = false;
        }
    }

}
