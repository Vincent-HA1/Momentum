using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Runtime.Serialization.Formatters.Binary;
using System.IO;

public static class SaveManager
{
    /// <summary>
    /// The index of the save file that the player is currently using. Saves will be saved and loaded to/from this file
    /// Changes when the player picks a save slot
    /// </summary>
    public static int loadedFileIndex = 1;

    /// <summary>
    /// Saves an instance of PlayerSave into a file using the loadedFileIndex to mark the file
    /// </summary>
    /// <param name="saveFile">The save file that will be saved</param>
    public static void SaveGame(PlayerSave saveFile)
    {
        string path = Application.persistentDataPath + loadedFileIndex + "saveFile.txt";
        FileStream stream = new FileStream(path, FileMode.Create);
        BinaryFormatter formatter = new BinaryFormatter();
        formatter.Serialize(stream, saveFile);
        stream.Close();
    }

    /// <summary>
    /// Returns the PlayerSave instance saved from the save file at the file index given. 
    /// If the file doesn't exist, return a warning
    /// </summary>
    /// <param name="index">The file we want to load</param>
    /// <returns></returns>
    public static PlayerSave LoadGame(int index)
    {
        string path = Application.persistentDataPath + index + "saveFile.txt";
        if (File.Exists(path))
        {
            FileStream stream = new FileStream(path, FileMode.Open);
            BinaryFormatter formatter = new BinaryFormatter();
            PlayerSave saveFile = formatter.Deserialize(stream) as PlayerSave;
            stream.Close();
            return saveFile;
        }
        else
        {
            Debug.LogWarning("No save file exists at this location");
            return null;
        }
    }

    /// <summary>
    /// Deletes the save file at the provided index if it exists
    /// </summary>
    /// <param name="index">The index of the save file to be deleted</param>
    public static void DeleteSaveFile(int index)
    {
        string path = Application.persistentDataPath + index + "saveFile.txt";
        if (File.Exists(path))
        {
            File.Delete(path);
        }
    }
}


