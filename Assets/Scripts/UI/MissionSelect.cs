using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Controls the mission selection UI
/// </summary>
public class MissionSelect : MonoBehaviour
{
    [Header("UI References")]
    public Transform missionListContent; // Content panel for mission buttons
    public GameObject missionButtonPrefab; // Prefab for mission buttons
    
    public Button backButton;
    
    private void Start()
    {
        // Initialize back button
        if (backButton != null)
            backButton.onClick.AddListener(GoBackToMainMenu);
        
        // Populate mission list
        PopulateMissionList();
    }
    
    /// <summary>
    /// Populates the mission list with available missions
    /// </option>
    public void PopulateMissionList()
    {
        // Clear existing buttons
        foreach (Transform child in missionListContent)
        {
            Destroy(child.gameObject);
        }
        
        // Add mission buttons
        if (CampaignManager.Instance != null && CampaignManager.Instance.missions != null)
        {
            for (int i = 0; i < CampaignManager.Instance.missions.Count; i++)
            {
                MissionData mission = CampaignManager.Instance.missions[i];
                
                // Instantiate button
                GameObject buttonObj = Instantiate(missionButtonPrefab, missionListContent);
                MissionButton button = buttonObj.GetComponent<MissionButton>();
                
                if (button != null)
                {
                    button.InitializeMissionButton(mission, i);
                }
            }
        }
    }
    
    private void GoBackToMainMenu()
    {
        // This would typically deactivate this panel and activate main menu panel
        // Implementation depends on your UI manager setup
        Debug.Log("Going back to main menu");
        
        // If you have a UIManager, you could call:
        // if (UIManager.Instance != null) UIManager.Instance.ShowMainMenu();
    }
}

/// <summary>
/// Individual mission button component
/// </summary>
public class MissionButton : MonoBehaviour
{
    [Header("UI References")]
    public Text missionNameText;
    public Text factionText;
    public Text locationText;
    public Text objectiveText;
    public Image completionImage; // Checkmark or similar for completed missions
    public Button selectButton;
    
    private MissionData missionData;
    private int missionIndex;
    
    /// <summary>
    /// Initializes the button with mission data
    /// </summary>
    public void InitializeMissionButton(MissionData mission, int index)
    {
        missionData = mission;
        missionIndex = index;
        
        // Set text
        if (missionNameText != null) missionNameText.text = mission.name;
        if (factionText != null) factionText.text = mission.faction;
        if (locationText != null) locationText.text = mission.location;
        if (objectiveText != null) objectiveText.text = mission.objective;
        
        // Set completion status
        UpdateCompletionStatus();
        
        // Set button click listener
        if (selectButton != null)
            selectButton.onClick.AddListener(SelectMission);
    }
    
    /// <summary>
    /// Updates the visual completion status
    /// </summary>
    public void UpdateCompletionStatus()
    {
        if (CampaignManager.Instance != null && 
            missionIndex >= 0 && 
            missionIndex < CampaignManager.Instance.missionCompleted.Length)
        {
            bool isCompleted = CampaignManager.Instance.missionCompleted[missionIndex];
            if (completionImage != null)
                completionImage.enabled = isCompleted;
        }
    }
    
    /// <summary>
    /// Called when the mission button is clicked
    /// </summary>
    private void SelectMission()
    {
        if (CampaignManager.Instance != null)
        {
            CampaignManager.Instance.LoadMission(missionIndex);
            
            // Close mission select panel (implementation depends on your UI system)
            Debug.Log($"Selected mission: {missionData.name}");
            
            // If you have a UIManager, you could call:
            // if (UIManager.Instance != null) UIManager.Instance.ShowMainMenu();
        }
    }
}