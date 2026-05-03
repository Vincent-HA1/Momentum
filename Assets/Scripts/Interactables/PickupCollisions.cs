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
        if (other.CompareTag("Player"))
        {
            pickup.GetPickedUp();
        }
    }
}
