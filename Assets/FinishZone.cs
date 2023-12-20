using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;

public class FinishZone : MonoBehaviour
{
    public event Action EnterFinishZone;

    /// <summary>
    /// Handles collision with player
    /// When the player collides with the finish zone, invoke the event (to check if the stage should end)
    /// </summary>
    /// <param name="other">The collider this object is colliding with</param>
    private void OnTriggerEnter(Collider other)
    {
        if(other.tag=="Player")
        {
            EnterFinishZone?.Invoke();
        }
    }
}
