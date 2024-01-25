using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeepPlayerOnPlatform : MonoBehaviour
{
    [Header("Attributes")]
    [Tooltip("The layers of the player")]
    [SerializeField] private LayerMask playerLayer;

    private Transform playerTransform;
    public bool playerOnThePlatform { get; private set; }
    private MeshRenderer meshRenderer;
    private Vector3 platformSize;
    // Start is called before the first frame update
    void Start()
    {
        SetPlatformSize();
    }

    /// <summary>
    /// Sets the platform size to be the size of the mesh bounds
    /// </summary>
    void SetPlatformSize()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        platformSize = meshRenderer.bounds.size;
    }

    // Update is called once per frame
    void Update()
    {
        CheckForPlayer();
        SetPlayerTransformParent();

    }

    /// <summary>
    /// Keeps the player on the platform if they are on it by setting the transform parent of the player to this transform.
    /// When the player gets off, it sets their parent to null again.
    /// </summary>
    private void SetPlayerTransformParent()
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
