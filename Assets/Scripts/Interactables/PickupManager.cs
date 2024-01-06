using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System;
using UnityEngine;

public class PickupManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private UIManager uiManager;
    [SerializeField] private GameObject Pickups;
    /// <summary>
    /// Stores the total score of the player
    /// </summary>
    public int totalScore { get; private set; }

    /// <summary>
    /// Stores the total number of pickups collected in the stage
    /// </summary>
    private int pickupsToCollect;

    /// <summary>
    /// When all pickups in the level have been collected
    /// </summary>
    public event Action AllPickupsCollected;

    //When a star is picked up
    public event Action PickedUpStar;
    private void Start()
    {
        StartCoroutine(InitialisePickups());
    }

    /// <summary>
    /// Coroutine that sets up all the pickups that are under this object
    /// Subscribes the add to score function to the pickup's event
    /// Also sets the number of pickups to collect in this stage
    /// </summary>
    /// <returns></returns>
    private IEnumerator InitialisePickups()
    {
        yield return null;
        List<Pickup> allPickups = Pickups.GetComponentsInChildren<Pickup>().ToList();
        pickupsToCollect = allPickups.Count;
        foreach (Pickup pickup in allPickups)
        {
            pickup.OnPickUp += StarPickupEffects; 
        }
    }


    void StarPickupEffects(Pickup pickup)
    {
        AddToScore(pickup); //add the score of the pickup
        //teleport player to the next section
        PickedUpStar?.Invoke();
    }

    /// <summary>
    /// Adds the pickup's score to the total score
    /// Decrement pickups to collect because we have collected a pickup
    /// Update the GUI score text
    /// </summary>
    /// <param name="pickup">The pickup that has been picked up</param>
    void AddToScore(Pickup pickup)
    {
        pickupsToCollect -= 1;
        totalScore += pickup.ScoreValue;
        uiManager.SetScore(totalScore);
        if (pickupsToCollect<=0)
        {
            AllPickupsCollected?.Invoke();
        }
    }
}
