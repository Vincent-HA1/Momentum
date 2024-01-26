using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SaveSlot : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TMPro.TextMeshProUGUI filePlaytime;
    [SerializeField] private TMPro.TextMeshProUGUI fileStage;
    [SerializeField] private Button fileButton;
    [SerializeField] private Button fileDeleteButton;
    [SerializeField] private Image completedIcon;

    /// <summary>
    /// Sets the text and icons for the save slot. 
    /// </summary>
    /// <param name="playTime">The save file playtime</param>
    /// <param name="nextStage">The next stage that the player has unlocked</param>
    /// <param name="noSaveFile">Whether there is a save file for this slot or not</param>
    /// <param name="completed">Whether the player has completed the game</param>
    public void SetSaveSlot(string playTime, string nextStage, bool noSaveFile, bool completed = false)
    {
        filePlaytime.text = playTime;
        fileStage.text = nextStage;
        completedIcon.enabled = completed;
        if (noSaveFile)
        {
            DisableDeleteButton();
        }
        else
        {
            fileDeleteButton.interactable = true;
        }
    }

    /// <summary>
    /// Disables the delete button (because there is no save file) and removes navigation to it from the save slot button
    /// </summary>
    private void DisableDeleteButton()
    {
        fileDeleteButton.interactable = false;
        Navigation nav = fileButton.navigation;
        nav.selectOnDown = fileButton;
        fileButton.navigation = nav;
    }
}
