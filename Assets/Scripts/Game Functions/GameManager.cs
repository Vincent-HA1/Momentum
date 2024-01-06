using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PickupManager pickupManager;
    [SerializeField] private UIManager uiManager;
    [SerializeField] private TeleportManager teleportManager;
    [SerializeField] private FinishZone finishZone;
    [SerializeField] private PlayerInputs playerInputs;
    [SerializeField] private PlayerObjectInteractions playerObjectInteractions;

    /// <summary>
    /// Indicates whether all the pickups in the stage are collected
    /// </summary>
    private bool allPickupsCollected = false;
    // Start is called before the first frame update
    void Start()
    {
        Initialise();
    }

    /// <summary>
    /// Sets up the Events for Game Manager to handle the game
    /// Pickup manager event indicates when all pickups are collected, so we set the boolean to true
    /// Finish zone event triggers when the player enters the zone, so we run end stage to end the level if the pickups have been collected
    /// </summary>
    private void Initialise()
    {
        pickupManager.AllPickupsCollected += SetAllPickupsCollected;
        pickupManager.PickedUpStar += teleportManager.MovePlayerToNextSection;
        pickupManager.PickedUpStar += playerInputs.DeactivateInput;
        teleportManager.ReachedDestination += playerInputs.EnableInput;
        finishZone.EnterFinishZone += EndStage;
        playerObjectInteractions.HitBySpikes += GetHit;
    }

    /// <summary>
    /// Run when all pickups have been collected
    /// Sets the boolean to true
    /// </summary>
    private void SetAllPickupsCollected()
    {
        allPickupsCollected = true;
    }

    /// <summary>
    /// Ends the level if all pickups have been collected
    /// Run when the player enters the finish zone
    /// </summary>
    private void EndStage()
    {
        if(allPickupsCollected)
        {
            //the level has been completed, so show the UI
            uiManager.ShowEndLevelText();
        }

    }

    private void GetHit()
    {
        print("Get Hit");
    }
}
