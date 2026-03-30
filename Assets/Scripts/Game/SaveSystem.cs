using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

/// <summary>
/// Handles saving and loading game progress
/// </summary>
public static class SaveSystem
{
    private static string savePath => Path.Combine(Application.persistentDataPath, "game.save");

    /// <summary>
    /// Saves the game data
    /// </summary>
    public static void SaveGame(GameData data)
    {
        BinaryFormatter formatter = new BinaryFormatter();
        FileStream stream = new FileStream(savePath, FileMode.Create);

        formatter.Serialize(stream, data);
        stream.Close();
        
        Debug.Log("Game saved to: " + savePath);
    }

    /// <summary>
    /// Loads the game data
    /// </summary>
    public static GameData LoadGame()
    {
        if (File.Exists(savePath))
        {
            BinaryFormatter formatter = new BinaryFormatter();
            FileStream stream = new FileStream(savePath, FileMode.Open);
            
            GameData data = formatter.Deserialize(stream) as GameData;
            stream.Close();
            
            Debug.Log("Game loaded from: " + savePath);
            return data;
        }
        else
        {
            Debug.Log("No save file found at: " + savePath);
            return null;
        }
    }

    /// <summary>
    /// Deletes the save file
    /// </summary>
    public static void DeleteSave()
    {
        if (File.Exists(savePath))
        {
            File.Delete(savePath);
            Debug.Log("Save file deleted");
        }
    }

    /// <summary>
    /// Checks if a save file exists
    /// </summary>
    public static bool SaveExists()
    {
        return File.Exists(savePath);
    }
}

/// <summary>
/// Data class for storing game save information
/// </summary>
[System.Serializable]
public class GameData
{
    // Player data
    public float playerHealth;
    public float playerStamina;
    public Vector3 playerPosition;
    public Quaternion playerRotation;
    public int currentWeaponIndex;
    public int ammoCount;
    
    // Game progress
    public int currentMissionIndex;
    public bool[] missionCompleted;
    public int difficultyLevel;
    
    // Player inventory/weapons unlocked
    public bool[] weaponsUnlocked;
    
    // Game settings
    public float masterVolume;
    public float musicVolume;
    public float sfxVolume;
    
    // Constructor
    public GameData()
    {
        // Default values
        playerHealth = 100f;
        playerStamina = 100f;
        playerPosition = new Vector3(0, 0, 0);
        playerRotation = Quaternion.identity;
        currentWeaponIndex = 0;
        ammoCount = 30;
        currentMissionIndex = 0;
        difficultyLevel = 1; // 1=Easy, 2=Normal, 3=Hard
        masterVolume = 1f;
        musicVolume = 1f;
        sfxVolume = 1f;
    }
}