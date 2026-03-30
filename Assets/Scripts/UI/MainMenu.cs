using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Controls the main menu UI
/// </summary>
public class MainMenu : MonoBehaviour
{
    [Header("UI References")]
    public Button startButton;
    public Button missionSelectButton;
    public Button optionsButton;
    public Button quitButton;
    
    public GameObject mainMenuPanel;
    public GameObject missionSelectPanel;
    public GameObject optionsPanel;
    
    private void Start()
    {
        // Initialize button listeners
        if (startButton != null)
            startButton.onClick.AddListener(StartGame);
        
        if (missionSelectButton != null)
            missionSelectButton.onClick.AddListener(ShowMissionSelect);
        
        if (optionsButton != null)
            optionsButton.onClick.AddListener(ShowOptions);
        
        if (quitButton != null)
            quitButton.onckick.AddListener(QuitGame);
        
        // Show main menu by default
        ShowMainMenu();
    }
    
    private void ShowMainMenu()
    {
        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
        if (missionSelectPanel != null) missionSelectPanel.SetActive(false);
        if (optionsPanel != null) optionsPanel.SetActive(false);
    }
    
    public void ShowMissionSelect()
    {
        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        if (missionSelectPanel != null) missionSelectPanel.SetActive(true);
        if (optionsPanel != null) optionsPanel.SetActive(false);
        
        // Mission select panel will populate itself
        if (missionSelectPanel != null)
        {
            var missionSelect = missionSelectPanel.GetComponent<MissionSelect>();
            if (missionSelect != null)
                missionSelect.PopulateMissionList();
        }
    }
    
    public void ShowOptions()
    {
        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        if (missionSelectPanel != null) missionSelectPanel.SetActive(false);
        if (optionsPanel != null) optionsPanel.SetActive(true);
    }
    
    public void StartGame()
    {
        // Load the first mission or continue from save
        if (CampaignManager.Instance != null)
        {
            CampaignManager.Instance.LoadCampaignProgress();
            CampaignManager.Instance.LoadCurrentMission();
        }
        else
        {
            // Fallback: load first mission scene
            SceneManager.LoadScene("SaintLo");
        }
    }
    
    public void QuitGame()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}