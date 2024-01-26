using System.Collections.Generic;
using System;

[System.Serializable]
public class PlayerSave 
{
    public List<string> clearedStages;
    public string lastStageEntered;
    public string nextStage;
    public DateTime playTime;
    public bool shownEndGameMessage;

    public PlayerSave(List<string> newClearedStages, DateTime newPlayTime)
    {
        clearedStages = newClearedStages;
        playTime = newPlayTime;
    }
}
