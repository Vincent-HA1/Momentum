using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Linq;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using System;

public class StageSelect : MonoBehaviour
{
    [Header("References")]
    [SerializeField] UIInputs uiInputs;
    [SerializeField] PlayerInput playerInput;
    [SerializeField] private Transform Player;
    [SerializeField] private Animator sceneFadeAnimator;
    [SerializeField] EventSystem eventSystem;

    [Header("Attributes")]
    [SerializeField] private float playerMoveSpeed = 5;

    InputSystemUIInputModule eventSystemInputs;

    private int stageIndex = 0;

    private int currentWorld = 1;
    private Stage currentStage; 

    private List<Stage> allStages;
    private float moveLerp = 1;
    private Vector3 playerStartPos;
    private Vector3 playerEndPos;

    private PlayerSave loadedSaveFile;

    private bool inTransition = false; 

    /// <summary>
    /// Invoked when the player moves to a stage in another world (meaning the camera needs to be moved)
    /// </summary>
    public Action<int> SwitchWorld;

    // Start is called before the first frame update
    void Start()
    {
        InitialiseStageSelect();
    }

    /// <summary>
    /// Sets up the stage select screen
    /// Gets the save file, and uses it to set the stages that have been cleared or are still closed.
    /// Also moves
    /// </summary>
    private void InitialiseStageSelect()
    {
        eventSystemInputs = eventSystem.GetComponent<InputSystemUIInputModule>();
        LoadSaveFile();
        SetStages();
        SetCurrentStage();
        SetPlayerPositions();
    }

    /// <summary>
    /// Loads the save file using the save file index (which tells us what save file the player is using).
    /// If no save file exists yet, a new save file is created
    /// </summary>
    private void LoadSaveFile()
    {
        //load save file for usage
        loadedSaveFile = SaveManager.LoadGame(SaveManager.loadedFileIndex);
        //If no save file exists, create a new save file
        if (loadedSaveFile == null)
        {
            loadedSaveFile = new PlayerSave(new List<string>(), new DateTime());
        }
    }

    /// <summary>
    /// Goes through each stage in this gameobject's children and sets them to be cleared or not cleared based on if they have been cleared in the save file
    /// </summary>
    private void SetStages()
    {
        //Set clear status for all stages
        bool clearedStageBefore = false;
        allStages = GetComponentsInChildren<Stage>().ToList();
        foreach (Stage stage in allStages)
        {
            if (loadedSaveFile.clearedStages.Contains(stage.stageName))
            {
                stage.ClearStage();
                clearedStageBefore = true;
            }
            else if (loadedSaveFile.clearedStages.Contains(stage.GetParentStage()))
            {
                stage.EnableStage(); //enable the stage if the parent stage has been cleared (as this stage is optional)
            }
            else
            {
                //If the stage before was a cleared stage, we enable this stage as well as it is a new stage for the player to enter
                if (clearedStageBefore)
                {
                    clearedStageBefore = false; //set to false now because only 1 stage should be unlocked at a time
                    stage.EnableStage();
                }
            }
        }
    }

    /// <summary>
    /// Assigns the current stage to the last stage the player entered or to the first stage (if they haven't entered anything).
    /// Makes the event system highlight this stage.
    /// Current world is assigned based on the current stage
    /// </summary>
    private void SetCurrentStage()
    {
        Stage lastStageEntered = allStages.Find(x => x.stageName == loadedSaveFile.lastStageEntered);
        currentStage = lastStageEntered == null ? allStages[0] : lastStageEntered;
        stageIndex = allStages.FindIndex(x => x == currentStage);
        //assign current world based on the current stage
        currentWorld = currentStage.world;
        SwitchWorld?.Invoke(currentWorld); //move camera to the current world
        eventSystem.SetSelectedGameObject(currentStage.gameObject); //highlight the current stage
    }

    /// <summary>
    /// Sets the player position to the current stage to begin with
    /// Also sets the start positions and end positions of the player to use for lerps.
    /// </summary>
    private void SetPlayerPositions()
    {
        //Set positions to begin with
        Player.position = new Vector3(currentStage.transform.position.x, Player.position.y, Player.position.z);
        playerStartPos = Player.transform.position;
        playerEndPos = Player.transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        MovePlayerToStage();
        PressStage();
        /* For use later with pausing
        if (!PauseManager.isPaused)
        {
            if (eventSystemInputs.enabled)
            {
                playerInput.SwitchCurrentActionMap("SimulateUI");
                eventSystemInputs.enabled = false;
                eventSystem.SetSelectedGameObject(currentStage.gameObject);
            }
            MovePlayerIcon();
            PressStage();
        }
        else
        {
            if (!eventSystemInputs.enabled)
            {
                playerInput.SwitchCurrentActionMap("Player");
                eventSystemInputs.enabled = true;
            }

        }
        */

    }

    private void LateUpdate()
    {
        //Reset move dir (so the direction cannot be held)
        uiInputs.moveDir = new Vector2(0, 0);
    }

    /// <summary>
    /// When the player presses on a stage, load the stage
    /// </summary>
    void PressStage()
    {
        if (uiInputs.confirmPressed)
        {
            LoadStage();
        }
    }

    /// <summary>
    /// Moves player to the correct stage every time the player presses a direction.
    /// </summary>
    void MovePlayerToStage()
    {
        //If can input and there is a direction pressed
        if (uiInputs.moveDir.x != 0 && !inTransition)
        {
            var oldStageIndex = stageIndex; //used to check if the player is actually moving to a new stage or if the player cannot move any further
            stageIndex = Mathf.Clamp(stageIndex + (int)uiInputs.moveDir.x, 0, allStages.Count); //move to the previous or next stage depending on direction
            currentStage = allStages[stageIndex]; 
            //check if the current stage can be moved to and if the current stage is not the same as the new stage (so the player is just staying still)
            if (currentStage.isOpen && oldStageIndex!=stageIndex)
            {
                //Update end Position to new stage and the start position to the current position
                playerEndPos = new Vector3(currentStage.transform.position.x, playerEndPos.y, playerEndPos.z);
                eventSystem.SetSelectedGameObject(currentStage.gameObject);
                playerStartPos = Player.transform.position;
                moveLerp = 0;
                //If the stage is in a new world, need to move the camera to the new world.
                if (currentStage.world != currentWorld)
                {
                    StartCoroutine(MoveToNewWorld());
                }
            }
            else
            {
                //Revert changes to stage index and current stage (because the player can't move to wherever they've been directed to)
                stageIndex = oldStageIndex;
                currentStage = allStages[stageIndex];
            }
        }
        //Move the player using a lerp
        if (moveLerp < 1)
        {
            Player.position = Vector3.Lerp(playerStartPos, playerEndPos, moveLerp);
            moveLerp += playerMoveSpeed * Time.deltaTime;
        }

    }

    /// <summary>
    /// Loads the stage selected
    /// </summary>
    private void LoadStage()
    {
        eventSystem.enabled = false; //dont allow buttons to be pressed again
        StartCoroutine(Load());
    }

    /// <summary>
    /// Save the game (and record the stage the player has just entered), fade the screen out and then load the stage selected
    /// </summary>
    /// <returns></returns>
    IEnumerator Load()
    {
        sceneFadeAnimator.SetTrigger("FadeOut");
        loadedSaveFile.lastStageEntered = currentStage.stageName; //update last stage entered and save it
        SaveManager.SaveGame(loadedSaveFile);
        yield return new WaitForSeconds(0.5f);
        SceneManager.LoadScene(currentStage.stageName);
    }

    /// <summary>
    /// Coroutine that is run when the player moves to a new world.
    /// Fades the screen out and moves the camera.
    /// Updates the current world variable and prevents all input during this time (through the inTransition bool)
    /// </summary>
    /// <returns></returns>
    IEnumerator MoveToNewWorld()
    {
        inTransition = true;
        eventSystem.enabled = false;
        sceneFadeAnimator.SetTrigger("FadeOut");
        yield return new WaitForSeconds(0.5f);
        currentWorld = currentStage.world;
        SwitchWorld?.Invoke(currentWorld);
        sceneFadeAnimator.SetTrigger("FadeIn");
        eventSystem.enabled = true;
        inTransition = false;
    }

}
