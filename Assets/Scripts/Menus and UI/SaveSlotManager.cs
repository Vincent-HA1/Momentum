using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System;

//Change the text of every save slot based on the saves.
//Loads the correct save file (i.e. sets the file Index)
public class SaveSlotManager : MonoBehaviour
{
    [Header("Save Slot References")]
    [SerializeField] private SaveSlot saveSlot1;
    [SerializeField] private SaveSlot saveSlot2;
    [SerializeField] private SaveSlot saveSlot3;


    [Tooltip("The first save file the UI should hover over to begin with (should just be the leftmost save slot)")]
    [SerializeField] private Button file1Button;

    [Header("Other references")]
    [SerializeField] private Animator sceneFadeAnimator;
    [SerializeField] private UIInputs uiInputs;
    [SerializeField] private GameObject prompt;
    [SerializeField] private EventSystem eventSystem;

    private bool openPrompt = false;
    public bool promptOpen { get; private set; } = false;



    private PlayerSave file1Save;
    private PlayerSave file2Save;
    private PlayerSave file3Save;

    private int fileToDelete;
    // Start is called before the first frame update
    void Start()
    {
        GetSaveFiles();
        SetEachSaveSlotInformation();
        SelectFileToBeginWith();
    }

    /// <summary>
    /// When enabled, select the first (leftmost) save file to begin with
    /// </summary>
    private void OnEnable()
    {
        SelectFileToBeginWith();
    }
    /// <summary>
    /// Hover over the first save file at the start
    /// </summary>
    private void SelectFileToBeginWith()
    {
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(file1Button.gameObject);
    }

    /// <summary>
    /// Load each save file into the relevant variable
    /// </summary>
    private void GetSaveFiles()
    {
        //load each save file
        file1Save = SaveManager.LoadGame(1);
        file2Save = SaveManager.LoadGame(2);
        file3Save = SaveManager.LoadGame(3);
    }

    /// <summary>
    /// Fills out the information shown on each save slot for each save file loaded. If there is no save file (i.e. it is null), then no information is filled in for that slot
    /// and delete button is not enabled (because there is no save to delete)
    /// </summary>
    private void SetEachSaveSlotInformation()
    {
        //Fill out file 1 save slot info
        if (file1Save != null)
        {
            saveSlot1.SetSaveSlot(file1Save.playTime.ToShortTimeString(), file1Save.nextStage, false, file1Save.shownEndGameMessage);
        }
        else
        {
            saveSlot1.SetSaveSlot(new DateTime().ToShortTimeString(), "----", true);
        }
        //Fill out file 2 save slot info
        if (file2Save != null)
        {
            saveSlot2.SetSaveSlot(file2Save.playTime.ToShortTimeString(), file2Save.nextStage, false, file2Save.shownEndGameMessage);

        }
        else
        {
            saveSlot2.SetSaveSlot(new DateTime().ToShortTimeString(), "----", true);
        }
        //Fill out file 3 save slot info
        if (file3Save != null)
        {
            saveSlot3.SetSaveSlot(file3Save.playTime.ToShortTimeString(), file3Save.nextStage, false, file3Save.shownEndGameMessage);
        }
        else
        {
            saveSlot3.SetSaveSlot(new DateTime().ToShortTimeString(), "----", true);
        }
    }

    private void Update()
    {
        HandleDeletingSaveSlots();
    }

    /// <summary>
    /// Checks if the delete menu is open, and if it is, deletes or cancels the delete depending on player input
    /// </summary>
    private void HandleDeletingSaveSlots()
    {
        if (promptOpen)
        {
            if (uiInputs.confirmPressed || uiInputs.returnPressed)
            {
                CloseDeletePrompt();
                if (uiInputs.confirmPressed)
                {
                    DeleteSaveSlot();
                }
            }
        }
        if (openPrompt)
        {
            ShowDeletePrompt();
        }
    }

    /// <summary>
    /// Deletes the save slot selected, and retrieves save files and slot information again to update the UI
    /// </summary>
    private void DeleteSaveSlot()
    {
        //delete file
        SaveManager.DeleteSaveFile(fileToDelete);
        //fill out stage slots again.
        GetSaveFiles();
        SetEachSaveSlotInformation();
    }

    /// <summary>
    /// Deactivates the delete prompt and allows UI navigation again
    /// </summary>
    private void CloseDeletePrompt()
    {
        prompt.SetActive(false);
        promptOpen = false;
        eventSystem.enabled = true;
    }

    /// <summary>
    /// Activates the delete prompt
    /// Set open prompt to false because the prompt has now been opened
    /// </summary>
    private void ShowDeletePrompt()
    {
        prompt.SetActive(true);
        promptOpen = true;
        openPrompt = false;
    }

    /// <summary>
    /// Sets the fileToDelete to the file index given and disables UI navigation.
    /// Sets openPrompt to true so that next frame the delete prompt will be activated
    /// </summary>
    /// <param name="fileIndex"></param>
    public void PrepareToDeleteFile(int fileIndex)
    {
        fileToDelete = fileIndex;
        openPrompt = true;
        eventSystem.enabled = false;
    }

    /// <summary>
    /// Run when a saveslot is chosen.
    /// Sets the loaded file index of the save manager to the file index of the save slot provided (so that this file is used to load information from)
    /// Goes to stage select scene
    /// </summary>
    /// <param name="fileIndex">The file index of the save slot the player has selected</param>
    public void LoadSaveSlot(int fileIndex)
    {
        SaveManager.loadedFileIndex = fileIndex;
        StartCoroutine(FadeToStageSelect());

    }

    /// <summary>
    /// Coroutine to fade the screen out and then load the stage select scene
    /// </summary>
    /// <returns></returns>
    IEnumerator FadeToStageSelect()
    {
        uiInputs.DeactivateInput();
        sceneFadeAnimator.SetTrigger("FadeOut");
        yield return new WaitForSeconds(0.5f);
        SceneManager.LoadScene("StageSelect");
    }
}
