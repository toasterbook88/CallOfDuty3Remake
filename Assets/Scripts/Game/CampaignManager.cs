using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Manages the overall campaign progression and mission flow
/// </summary>
public class CampaignManager : MonoBehaviour
{
    public static CampaignManager Instance { get; private set; }
    
    [Header("Mission References")]
    public List<MissionData> missions = new List<MissionData>();
    
    [Header("Current Progress")]
    public int currentMissionIndex = 0;
    public bool[] missionCompleted;
    
    private void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeCampaign();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    /// <summary>
    /// Initializes the campaign data
    /// </summary>
    private void InitializeCampaign()
    {
        // Initialize mission completed array
        missionCompleted = new bool[missions.Count];
        
        // Load saved progress if exists
        LoadCampaignProgress();
        
        // Set up initial mission data if none configured
        if (missions.Count == 0)
        {
            SetupDefaultMissions();
        }
    }
    
    /// <summary>
    /// Sets up default missions based on the project plan
    /// </summary>
    private void SetupDefaultMissions()
    {
        missions.Clear();
        
        // Mission data: (name, faction, location, objective, sceneName)
        missions.Add(new MissionData("Saint-Lo", "American", "Normandy, France", "Liberate city", "SaintLo"));
        missions.Add(new MissionData("The Island", "American", "Brittany", "Secure crossing", "TheIsland"));
        missions.Add(new MissionData("Night Drop", "British", "Behind enemy lines", "Destroy communications", "NightDrop"));
        missions.Add(new MissionData("Mayenne Bridge", "American", "Mayenne", "Capture bridge", "MayenneBridge"));
        missions.Add(new MissionData("Falaise Road", "Canadian", "Falaise Pocket", "Close the trap", "FalaiseRoad"));
        missions.Add(new MissionData("Fuel Plant", "British", "Brittany", "Destroy fuel depot", "FuelPlant"));
        missions.Add(new MissionData("The Forest", "Polish", "Ardennes", "Fight through forest", "TheForest"));
        missions.Add(new MissionData("Chambois", "American", "Final assault", "Capture town", "Chambois"));
        
        // Reset completion status
        missionCompleted = new bool[missions.Count];
    }
    
    /// <summary>
    /// Gets the current mission data
    /// </summary>
    public MissionData GetCurrentMission()
    {
        if (missions.Count > 0 && currentMissionIndex >= 0 && currentMissionIndex < missions.Count)
        {
            return missions[currentMissionIndex];
        }
        return null;
    }
    
    /// <summary>
    /// Completes the current mission and moves to the next
    /// </summary>
    public void CompleteCurrentMission()
    {
        if (currentMissionIndex >= 0 && currentMissionIndex < missions.Count)
        {
            missionCompleted[currentMissionIndex] = true;
            Debug.Log($"Mission completed: {missions[currentMissionIndex].name}");
            
            // Save progress
            SaveCampaignProgress();
            
            // Move to next mission
            currentMissionIndex++;
            
            // If we've completed all missions, loop back to first or show completion
            if (currentMissionIndex >= missions.Count)
            {
                currentMissionIndex = 0; // Loop for replayability
                Debug.Log("All missions completed! Campaign reset.");
            }
        }
    }
    
    /// <summary>
    /// Attempts to load the current mission scene
    /// </summary>
    public bool LoadCurrentMission()
    {
        MissionData current = GetCurrentMission();
        if (current != null && !string.IsNullOrEmpty(current.sceneName))
        {
            Debug.Log($"Loading mission: {current.name}");
            SceneManager.LoadScene(current.sceneName);
            return true;
        }
        Debug.LogError("Could not load current mission - invalid data");
        return false;
    }
    
    /// <summary>
    /// Loads a specific mission by index
    /// </summary>
    public bool LoadMission(int index)
    {
        if (index >= 0 && index < missions.Count)
        {
            currentMissionIndex = index;
            return LoadCurrentMission();
        }
        return false;
    }
    
    /// <summary>
    /// Saves campaign progress
    /// </summary>
    public void SaveCampaignProgress()
    {
        // Create game data for saving
        GameData data = new GameData();
        data.currentMissionIndex = currentMissionIndex;
        data.missionCompleted = missionCompleted;
        data.difficultyLevel = DifficultyManager.Instance.GetDifficultyAsInt();
        
        // Save other relevant data (player stats, etc.) would go here
        
        SaveSystem.SaveGame(data);
    }
    
    /// <summary>
    /// Loads campaign progress
    /// </summary>
    public void LoadCampaignProgress()
    {
        GameData data = SaveSystem.LoadGame();
        if (data != null)
        {
            currentMissionIndex = data.currentMissionIndex;
            if (data.missionCompleted != null && data.missionCompleted.Length == missionCompleted.Length)
            {
                missionCompleted = data.missionCompleted;
            }
            
            // Apply difficulty
            if (DifficultyManager.Instance != null)
            {
                DifficultyManager.Instance.SetDifficultyFromInt(data.difficultyLevel);
            }
            
            Debug.Log("Campaign progress loaded");
        }
        else
        {
            Debug.Log("No campaign progress found, starting fresh");
            InitializeCampaign();
        }
    }
    
    /// <summary>
    /// Resets the campaign to initial state
    /// </summary>
    public void ResetCampaign()
    {
        currentMissionIndex = 0;
        missionCompleted = new bool[missions.Count];
        SaveCampaignProgress();
        Debug.Log("Campaign reset");
    }
}

/// <summary>
/// Data class for storing mission information
/// </summary>
[System.Serializable]
public class MissionData
{
    public string name;
    public string faction;
    public string location;
    public string objective;
    public string sceneName; // Name of the Unity scene to load
    
    public MissionData() { }
    
    public MissionData(string name, string faction, string location, string objective, string sceneName)
    {
        this.name = name;
        this.faction = faction;
        this.location = location;
        this.objective = objective;
        this.sceneName = sceneName;
    }
}