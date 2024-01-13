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
    [SerializeField] private Animator screenFadeAnimator;

    //Components retrieved from player transform
    private PlayerInputs playerInputs;
    private PlayerObjectInteractions playerObjectInteractions;
    private PlayerEffectsManager playerEffectsManager;

    private PlayerSave loadedSaveFile;

    /// <summary>
    /// Indicates whether all the pickups in the stage are collected
    /// </summary>
    private bool allPickupsCollected = false;
    // Start is called before the first frame update
    void Start()
    {
        GetProgress();
        GetPlayerReferences();
        InitialiseEventCallbacks();
        StartCoroutine(WaitForScreenFade());
    }

    private void Update()
    {
        loadedSaveFile.playTime = loadedSaveFile.playTime.AddSeconds(Time.deltaTime);
    }

    /// <summary>
    /// Gets the component references from the player transform
    /// </summary>
    private void GetPlayerReferences()
    {
        playerInputs = Player.GetComponent<PlayerInputs>();
        playerObjectInteractions = Player.GetComponent<PlayerObjectInteractions>();
        playerEffectsManager = Player.GetComponent<PlayerEffectsManager>();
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
        playerObjectInteractions.HitByObstacle += MovePlayerBackToStart;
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
        playerEffectsManager.ActivateTeleportEffect();//playerTeleportEffect.SetActive(true);
    }

    /// <summary>
    /// After reaching the teleport destination, input is enabled again and the effect is disabled
    /// </summary>
    private void LandedFromTeleport()
    {
        playerInputs.EnableInput();
        playerEffectsManager.DeactivateTeleportEffect();//playerTeleportEffect.SetActive(false);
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
        playerInputs.DeactivateInput();//make sure the player cannot do anything
        playerEffectsManager.RunDeathEffect();
        yield return new WaitForSeconds(0.5f);
        screenFadeAnimator.SetTrigger("FadeOut");
        yield return new WaitForSeconds(0.5f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    /// <summary>
    /// Fades the screen out and in and returns to stage select
    /// </summary>
    /// <returns></returns>
    IEnumerator GoToStageSelect()
    {
        playerEffectsManager.ActivateTeleportEffect();//playerTeleportEffect.SetActive(true);
        playerInputs.DeactivateInput(); //make sure the player cannot do anything
        //Move player and star
        yield return new WaitForSeconds(3);
        screenFadeAnimator.SetTrigger("FadeOut");
        yield return new WaitForSeconds(0.5f);
        //Save Game 
        SaveProgress();
        SceneManager.LoadScene("StageSelect");
    }

    /// <summary>
    /// Save the progress at the end of the level.
    /// Adds this stage to the cleared stages list and saves the game
    /// </summary>
    private void SaveProgress()
    {
        string clearedStage = SceneManager.GetActiveScene().name;
        if (!loadedSaveFile.clearedStages.Contains(clearedStage))
        {
            loadedSaveFile.clearedStages.Add(clearedStage);
        }
        SaveManager.SaveGame(loadedSaveFile);
    }

    /// <summary>
    /// Gets the save file and stores it in loadedSaveFile
    /// </summary>
    private void GetProgress()
    {
        loadedSaveFile = SaveManager.LoadGame(SaveManager.loadedFileIndex);
    }

}
