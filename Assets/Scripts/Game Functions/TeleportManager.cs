using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System;

public class TeleportManager : MonoBehaviour
{
    public Action ReachedDestination;
    [SerializeField] private Transform Player;
    [SerializeField] private Transform TeleportPoints;
    private List<Vector3> teleportPositions;
    private int teleportIndex = 0;

    private Vector3 nextPosition;
    private Vector3 startPosition;
    private float lerp = 0;
    private bool movingToDestination = false;
    // Start is called before the first frame update
    void Start()
    {
        var transformList = TeleportPoints.GetComponentsInChildren<Transform>().ToList();
        transformList.Remove(TeleportPoints);
        teleportPositions = transformList.Select(x=>x.position).ToList();
    }

    // Update is called once per frame
    void Update()
    {
        MovePlayerToNextPosition();
    }

    void MovePlayerToNextPosition()
    {
        if (lerp < 1 && movingToDestination)
        {
            Player.position = Vector3.Lerp(startPosition, nextPosition, lerp);
            lerp += Time.deltaTime;
        }
        else if(movingToDestination)
        {
            movingToDestination = false;
            ReachedDestination.Invoke();
        }
    }

    public void MovePlayerToNextSection()
    {
        //set new teleport to t
        nextPosition = teleportPositions[teleportIndex];
        startPosition = Player.transform.position;
        movingToDestination = true;
        lerp = 0;
        teleportIndex += 1;
    }
}
