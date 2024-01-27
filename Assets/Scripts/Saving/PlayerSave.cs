using System.Collections.Generic;
using System;

/// <summary>
/// This class is used to represent a save file. It is serialized into a file to store the player's progress
/// </summary>
[System.Serializable]
public class PlayerSave 
{
    public List<string> clearedStages;
    public string lastStageEntered;
    public string nextStage;
    public DateTime playTime;
    public bool shownEndGameMessage;

    /// <summary>
    /// Create new Player Save iinstance 
    /// </summary>
    /// <param name="newClearedStages">The list of stages the player has cleared</param>
    /// <param name="newPlayTime">The playtime of this save file</param>
    public PlayerSave(List<string> newClearedStages, DateTime newPlayTime)
    {
        clearedStages = newClearedStages;
        playTime = newPlayTime;
    }
}
