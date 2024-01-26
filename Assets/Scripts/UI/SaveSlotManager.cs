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
    [SerializeField] private TMPro.TextMeshProUGUI file1Playtime;
    [SerializeField] private TMPro.TextMeshProUGUI file1Stage;
    [SerializeField] private TMPro.TextMeshProUGUI file2Playtime;
    [SerializeField] private TMPro.TextMeshProUGUI file2Stage;
    [SerializeField] private TMPro.TextMeshProUGUI file3Playtime;
    [SerializeField] private TMPro.TextMeshProUGUI file3Stage;
    [Tooltip("The first save file the UI should hover over to begin with (should just be the leftmost save slot)")]
    [SerializeField] private Button file1Button;

    [Header("Other references")]
    [SerializeField] private Animator sceneFadeAnimator;
    [SerializeField] private UIInputs uiInputs;



    private PlayerSave file1Save;
    private PlayerSave file2Save;
    private PlayerSave file3Save;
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
    /// Fills out the information shown on each save slot for each save file loaded. If there is no save file (i.e. it is null), then no information is filled in for that slot.
    /// </summary>
    private void SetEachSaveSlotInformation()
    {
        //Fill out file 1 save slot info
        if (file1Save != null)
        {
            file1Playtime.text = file1Save.playTime.ToShortTimeString();
            if (file1Save.clearedStages.Count > 0)
            {
                file1Stage.text = file1Save.nextStage;//clearedStages[file1Save.clearedStages.Count - 1];
            }
            else
            {
                file1Stage.text = file1Save.lastStageEntered;
            }
        }
        //Fill out file 2 save slot info
        if (file2Save != null)
        {
            file2Playtime.text = file2Save.playTime.ToShortTimeString();
            if (file2Save.clearedStages.Count > 0)
            {
                file2Stage.text = file2Save.nextStage;//clearedStages[file2Save.clearedStages.Count - 1];
            }
            else
            {
                file2Stage.text = file2Save.lastStageEntered;
            }
        }
        //Fill out file 3 save slot info
        if (file3Save != null)
        {
            file3Playtime.text = file3Save.playTime.ToShortTimeString();
            if (file3Save.clearedStages.Count > 0)
            {
                file3Stage.text = file3Save.nextStage;//clearedStages[file3Save.clearedStages.Count - 1];
            }
            else
            {
                file3Stage.text = file3Save.lastStageEntered;
            }
        }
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
