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
    [SerializeField] private ObstacleManager obstacleManager;
    [SerializeField] private FallManager fallManager;
    [SerializeField] private TimerManager timerManager;
    [SerializeField] private FinishZone finishZone;
    [SerializeField] private Transform Player;
    [SerializeField] private Animator screenFadeAnimator;

    //Components retrieved from player transform
    private PlayerInputs playerInputs;
    private PlayerController playerController;
    private PlayerObjectInteractions playerObjectInteractions;
    private PlayerEffectsManager playerEffectsManager;

    private PlayerSave loadedSaveFile;

    private Vector3 playerStartPos;
    /// <summary>
    /// Indicates whether all the pickups in the stage are collected
    /// </summary>
    private bool allPickupsCollected = false;

    private bool inCoroutine = false;
    // Start is called before the first frame update
    void Start()
    {
        //set player start position
        playerStartPos = Player.transform.position;
        GetProgress();
        GetPlayerReferences();
        InitialiseEventCallbacks();
        StartCoroutine(WaitForScreenFade());
    }

    private void Update()
    {
        AddPlayTime();
    }

    /// <summary>
    /// Add playtime to the current save file
    /// </summary>
    private void AddPlayTime()
    {
        loadedSaveFile.playTime = loadedSaveFile.playTime.AddSeconds(Time.deltaTime);
    }

    /// <summary>
    /// Gets the component references from the player transform
    /// </summary>
    private void GetPlayerReferences()
    {
        playerInputs = Player.GetComponent<PlayerInputs>();
        playerController = Player.GetComponent<PlayerController>();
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
        fallManager.FallOffStage += PlayerDeath;
        finishZone.EnterFinishZone += EndStage;
        timerManager.TimerEnded += FailedStage;
        playerObjectInteractions.HitByObstacle += PlayerDeath;
    }

    /// <summary>
    /// Run when all pickups have been collected
    /// Sets the boolean to true, and changes the look of the finish zone
    /// Moves the player back to the start position
    /// </summary>
    private void SetAllPickupsCollected()
    {
        allPickupsCollected = true;
        finishZone.ShowTheFinishZoneIsOpen();
        //fade screen and teleport back to start
        StartCoroutine(MovePlayerToStartPosition());
    }

    /// <summary>
    /// Coroutine that fades the screen and then returns the player to the starting position
    /// During this time, disable player input and player controller (so they do not move or do anything)
    /// </summary>
    /// <returns></returns>
    IEnumerator MovePlayerToStartPosition()
    {
        playerInputs.DeactivateInput();
        screenFadeAnimator.SetTrigger("FadeOut");
        playerController.enabled = false;
        yield return new WaitForSeconds(0.5f);
        Player.transform.position = playerStartPos;
        screenFadeAnimator.SetTrigger("FadeIn");
        yield return new WaitForSeconds(0.5f);
        playerController.enabled = true; 
        playerInputs.EnableInput();

    }

    /// <summary>
    /// When the star is picked up, the teleport manager starts moving the player to the next teleport, and the player cannot move
    /// Their teleport effect is also enabled
    /// </summary>
    private void StarPickupEffects()
    {
        teleportManager.SetNextSectionToMoveTo();
        playerInputs.DeactivateInput();
        playerController.enabled = false;
        playerEffectsManager.ActivateTeleportEffect();
    }


    /// <summary>
    /// After reaching the teleport destination, input is enabled again and the effect is disabled
    /// </summary>
    private void LandedFromTeleport()
    {
        playerInputs.EnableInput();
        playerController.enabled = true;
        playerEffectsManager.DeactivateTeleportEffect();
    }

    /// <summary>
    /// The timer has ended so the stage has been failed, so return back to stage select
    /// </summary>
    private void FailedStage()
    {
        //save playtime, but don't add stage to cleared stages
        SaveProgress();
        playerEffectsManager.RunDeathEffect();
        StartCoroutine(GoToStageSelect());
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
            timerManager.SetStageCompleted(); //stop the timer because the stage is over
            AddStageToClearedStages();
            SaveProgress();
            //Go to stage select scene
            StartCoroutine(GoToStageSelect());
        }

    }

    /// <summary>
    /// Starts the coroutine to move the player back to the start of the stage after a screen fade
    /// </summary>
    private void PlayerDeath()
    {
        if (!inCoroutine)
        {
            StartCoroutine(GoBackToStartOfSection());
        }
    }


    /// <summary>
    /// Coroutine to make the player return to the start of the current sections.
    /// Waits for fade in and fade out and deactivates inputs and the player controller during this time
    /// </summary>
    /// <returns></returns>
    IEnumerator GoBackToStartOfSection()
    {
        inCoroutine = true;
        playerInputs.DeactivateInput();//make sure the player cannot do anything
        playerEffectsManager.RunDeathEffect();
        playerController.enabled = false;
        Player.parent = null;
        yield return new WaitForSeconds(0.5f);
        screenFadeAnimator.SetTrigger("FadeOut");
        yield return new WaitForSeconds(0.5f);
        playerEffectsManager.DeactivateDeathEffect();
        teleportManager.MoveBackToSectionStart(allPickupsCollected); //pass in all pickups collected to teleport manager
        obstacleManager.ResetAllObstacles(); // resets all obstacles
        screenFadeAnimator.SetTrigger("FadeIn");
        yield return new WaitForSeconds(0.3f);
        playerController.enabled = true;
        playerInputs.EnableInput();
        inCoroutine = false;
    }

    /// <summary>
    /// Fades the screen out and in and returns to stage select
    /// </summary>
    /// <returns></returns>
    IEnumerator GoToStageSelect()
    {
        playerInputs.DeactivateInput(); //make sure the player cannot do anything
        Player.parent = null;
        yield return new WaitForSeconds(3);
        screenFadeAnimator.SetTrigger("FadeOut");
        yield return new WaitForSeconds(0.5f);
        SceneManager.LoadScene("StageSelect");
    }

    /// <summary>
    /// Saves the save file 
    /// </summary>
    private void SaveProgress()
    {
        SaveManager.SaveGame(loadedSaveFile);
    }

    /// <summary>
    /// Adds this stage to the cleared stages list of the save file
    /// </summary>
    private void AddStageToClearedStages()
    {
        string clearedStage = SceneManager.GetActiveScene().name;
        if (!loadedSaveFile.clearedStages.Contains(clearedStage))
        {
            loadedSaveFile.clearedStages.Add(clearedStage);
        }
    }
    /// <summary>
    /// Gets the save file and stores it in loadedSaveFile
    /// </summary>
    private void GetProgress()
    {
        loadedSaveFile = SaveManager.LoadGame(SaveManager.loadedFileIndex);
    }

}
