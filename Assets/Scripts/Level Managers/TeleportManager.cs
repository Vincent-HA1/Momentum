using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System;

public class TeleportManager : MonoBehaviour
{
    /// <summary>
    /// Called when the player has reached the next teleport destination (so they should be free to move now)
    /// </summary>
    public Action ReachedDestination;
    [Header("References")]
    [SerializeField] private Transform Player;
    [SerializeField] private Transform TeleportPoints;

    [Header("Attributes")]
    [SerializeField] private float teleportSpeed = 0.5f;
    private List<Vector3> teleportPositions;
    private int teleportIndex = 0;

    private Vector3 playerStartingPosition;
    private Vector3 nextPosition;
    private Vector3 startPosition;
    private float lerp = 0;
    private bool movingToDestination = false;
    // Start is called before the first frame update
    void Start()
    {
        playerStartingPosition = Player.transform.position;
        SetTeleportPositions();
    }

    /// <summary>
    /// Populates the teleport positions list by getting the transform positions of the children of the teleport points parent object.
    /// </summary>
    private void SetTeleportPositions()
    {
        var transformList = TeleportPoints.GetComponentsInChildren<Transform>().ToList();
        transformList.Remove(TeleportPoints); //remove the parent from this list 
        teleportPositions = transformList.Select(x => x.position).ToList();
    }

    // Update is called once per frame
    void Update()
    {
        MovePlayerToNextPosition();
    }

    /// <summary>
    /// Moves the player to the next teleport position using a lerp
    /// </summary>
    void MovePlayerToNextPosition()
    {
        if (lerp < 1 && movingToDestination)
        {
            Player.position = Vector3.Lerp(startPosition, nextPosition, lerp);
            lerp += teleportSpeed * Time.deltaTime;
        }
        else if(movingToDestination)
        {
            movingToDestination = false;
            ReachedDestination?.Invoke();
        }
    }

    /// <summary>
    /// Sets the next destination for the player to move to when the player has reached the end of a section
    /// </summary>
    public void SetNextSectionToMoveTo()
    {
        //set next teleport destination
        nextPosition = teleportPositions[teleportIndex];
        startPosition = Player.transform.position;
        movingToDestination = true;
        lerp = 0;
        teleportIndex += 1;
    }


    /// <summary>
    /// Moves the player back to the start of the current section. (Teleport Index shows the next section, so minus 1 from that to get the current section)
    /// If at the start or at the end of the level, then move the player to the start position instead
    /// </summary>
    public void MoveBackToSectionStart(bool allPickupsCollected = false)
    {
        if (teleportIndex > 0 && !allPickupsCollected)
        {
            Player.transform.position = teleportPositions[teleportIndex - 1];
        }
        else
        {
            Player.transform.position = playerStartingPosition;
        }

    }
}
