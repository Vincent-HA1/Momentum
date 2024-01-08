using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PickupManager pickupManager;
    [SerializeField] private UIManager uiManager;
    [SerializeField] private TeleportManager teleportManager;
    [SerializeField] private FallManager fallManager;
    [SerializeField] private FinishZone finishZone;
    [SerializeField] private Transform Player;
    [SerializeField] private GameObject playerTeleportEffect;
    [SerializeField] private Animator screenFadeAnimator;

    //Components retrieved from player transform
    private PlayerInputs playerInputs;
    private PlayerObjectInteractions playerObjectInteractions;

    /// <summary>
    /// Indicates whether all the pickups in the stage are collected
    /// </summary>
    private bool allPickupsCollected = false;
    // Start is called before the first frame update
    void Start()
    {
        GetPlayerReferences();
        InitialiseEventCallbacks();
        StartCoroutine(WaitForScreenFade());
    }

    /// <summary>
    /// Gets the component references from the player transform
    /// </summary>
    private void GetPlayerReferences()
    {
        playerInputs = Player.GetComponent<PlayerInputs>();
        playerObjectInteractions = Player.GetComponent<PlayerObjectInteractions>();
    }

    /// <summary>
    /// Deactivates player input until the screen has faded in
    /// </summary>
    /// <returns></returns>
    IEnumerator WaitForScreenFade()
    {
        yield return null;
        playerInputs.DeactivateInput();
        yield return new WaitForSeconds(0.5f);
        playerInputs.EnableInput();
    }

    /// <summary>
    /// Sets up the Events for Game Manager to handle the game
    /// </summary>
    private void InitialiseEventCallbacks()
    {
        pickupManager.AllPickupsCollected += SetAllPickupsCollected;
        pickupManager.PickedUpStar += StarPickupEffects;
        teleportManager.ReachedDestination += LandedFromTeleport;
        fallManager.FallOffStage += MovePlayerBackToStart;
        finishZone.EnterFinishZone += EndStage;
        playerObjectInteractions.HitBySpikes += MovePlayerBackToStart;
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
    /// When the star is picked up, the teleport manager starts moving the player to the next teleport, and the player cannot move
    /// Their teleport effect is also enabled
    /// </summary>
    private void StarPickupEffects()
    {
        teleportManager.SetNextSectionToMoveTo();
        playerInputs.DeactivateInput();
        playerTeleportEffect.SetActive(true);
    }

    /// <summary>
    /// After reaching the teleport destination, input is enabled again and the effect is disabled
    /// </summary>
    private void LandedFromTeleport()
    {
        playerInputs.EnableInput();
        playerTeleportEffect.SetActive(false);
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
            //Show small cutscene? 
            //Go to stage select scene
            StartCoroutine(GoToStageSelect());
        }

    }

    /// <summary>
    /// Starts the coroutine to move the player back to the start of the stage after a screen fade
    /// </summary>
    private void MovePlayerBackToStart()
    {
        StartCoroutine(MovePlayerBackCoroutine());
    }

    /// <summary>
    /// Fades the screen out and in and moves the player back to the start position
    /// </summary>
    /// <returns></returns>
    IEnumerator MovePlayerBackCoroutine()
    {
        screenFadeAnimator.SetTrigger("FadeOut");
        yield return new WaitForSeconds(0.5f);
        SceneManager.LoadScene("Stage1");
    }

    /// <summary>
    /// Fades the screen out and in and returns to stage select
    /// </summary>
    /// <returns></returns>
    IEnumerator GoToStageSelect()
    {
        playerTeleportEffect.SetActive(true);
        playerInputs.DeactivateInput();
        //Move player and star
        yield return new WaitForSeconds(3);
        screenFadeAnimator.SetTrigger("FadeOut");
        yield return new WaitForSeconds(0.5f);
        SceneManager.LoadScene("StageSelect");
    }
}
