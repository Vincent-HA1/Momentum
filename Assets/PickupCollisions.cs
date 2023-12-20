using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickupCollisions : MonoBehaviour
{
    //The pickup on this object
    private Pickup pickup;
    void Start()
    {
        pickup = GetComponent<Pickup>();
    }

    /// <summary>
    /// Handles collision with player
    /// When the player collides, pick this pickup up
    /// </summary>
    /// <param name="other"> The collider that has collided with this one</param>
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            pickup.GetPickedUp();
        }
    }
}
