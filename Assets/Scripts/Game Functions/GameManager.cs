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
        InitialiseEventCallbacks();
    }

    /// <summary>
    /// Sets up the Events for Game Manager to handle the game
    /// </summary>
    private void InitialiseEventCallbacks()
    {
        pickupManager.AllPickupsCollected += SetAllPickupsCollected;
        pickupManager.PickedUpStar += teleportManager.SetNextSectionToMoveTo;
        pickupManager.PickedUpStar += playerInputs.DeactivateInput;
        teleportManager.ReachedDestination += playerInputs.EnableInput;
        finishZone.EnterFinishZone += EndStage;
        playerObjectInteractions.HitBySpikes += GetHit;
    }

    /// <summary>
    /// Run when all pickups have been collected
    /// Sets the boolean to true, and changes the look of the finish zone
    /// </summary>
    private void SetAllPickupsCollected()
    {
        allPickupsCollected = true;
        finishZone.ShowTheFinishZoneIsOpen();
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
