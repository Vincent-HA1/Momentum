using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class FallManager : MonoBehaviour
{
    /// <summary>
    /// When the player falls off the stage
    /// </summary>
    public Action FallOffStage; 
    /// <summary>
    /// If the player falls into the collider below the stage, then run the event
    /// </summary>
    /// <param name="other"></param>
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            FallOffStage?.Invoke();
        }
    }
}
