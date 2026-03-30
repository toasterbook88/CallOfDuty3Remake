using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Manages game difficulty settings and scaling
/// </summary>
public class DifficultyManager : MonoBehaviour
{
    public enum DifficultyLevel { Easy, Normal, Hard, Veteran }
    
    public static DifficultyManager Instance { get; private set; }
    
    [Header("Difficulty Settings")]
    public DifficultyLevel currentDifficulty = DifficultyLevel.Normal;
    
    // Enemy settings
    [Header("Enemy Settings")]
    public float enemyDamageMultiplier = 1f;
    public float enemyHealthMultiplier = 1f;
    public float enemyAccuracyMultiplier = 1f;
    public float enemyVisionRangeMultiplier = 1f;
    public float enemyAttackRateMultiplier = 1f;
    
    // Player settings
    [Header("Player Settings")]
    public float playerDamageMultiplier = 1f;
    public float playerHealthMultiplier = 1f;
    public float playerStaminaMultiplier = 1f;
    
    // Game settings
    [Header("Game Settings")]
    public int saveCheckpointFrequency = 2; // Save every X missions
    public bool enableHints = true;
    public float hintDuration = 5f;
    
    private void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        
        ApplyDifficultySettings();
    }
    
    /// <summary>
    /// Applies the current difficulty settings to gameplay variables
    /// </summary>
    public void ApplyDifficultySettings()
    {
        switch (currentDifficulty)
        {
            case DifficultyLevel.Easy:
                enemyDamageMultiplier = 0.7f;
                enemyHealthMultiplier = 0.7f;
                enemyAccuracyMultiplier = 0.7f;
                enemyVisionRangeMultiplier = 0.8f;
                enemyAttackRateMultiplier = 0.8f;
                
                playerDamageMultiplier = 1.2f;
                playerHealthMultiplier = 1.2f;
                playerStaminaMultiplier = 1.2f;
                
                enableHints = true;
                hintDuration = 8f;
                break;
                
            case DifficultyLevel.Normal:
                enemyDamageMultiplier = 1f;
                enemyHealthMultiplier = 1f;
                enemyAccuracyMultiplier = 1f;
                enemyVisionRangeMultiplier = 1f;
                enemyAttackRateMultiplier = 1f;
                
                playerDamageMultiplier = 1f;
                playerHealthMultiplier = 1f;
                playerStaminaMultiplier = 1f;
                
                enableHints = true;
                hintDuration = 5f;
                break;
                
            case DifficultyLevel.Hard:
                enemyDamageMultiplier = 1.3f;
                enemyHealthMultiplier = 1.3f;
                enemyAccuracyMultiplier = 1.2f;
                enemyVisionRangeMultiplier = 1.1f;
                enemyAttackRateMultiplier = 1.1f;
                
                playerDamageMultiplier = 0.9f;
                playerHealthMultiplier = 0.9f;
                playerStaminaMultiplier = 0.9f;
                
                enableHints = true;
                hintDuration = 3f;
                break;
                
            case DifficultyLevel.Veteran:
                enemyDamageMultiplier = 1.6f;
                enemyHealthMultiplier = 1.6f;
                enemyAccuracyMultiplier = 1.4f;
                enemyVisionRangeMultiplier = 1.3f;
                enemyAttackRateMultiplier = 1.3f;
                
                playerDamageMultiplier = 0.8f;
                playerHealthMultiplier = 0.8f;
                playerStaminaMultiplier = 0.8f;
                
                enableHints = false;
                hintDuration = 0f;
                break;
        }
        
        // Notify other systems of difficulty change
        OnDifficultyChanged();
    }
    
    /// <summary>
    /// Called when difficulty settings are changed
    /// </summary>
    private void OnDifficultyChanged()
    {
        // This can be extended to notify other systems
        Debug.Log($"Difficulty changed to: {currentDifficulty}");
    }
    
    /// <summary>
    /// Sets the difficulty level
    /// </summary>
    public void SetDifficulty(DifficultyLevel level)
    {
        currentDifficulty = level;
        ApplyDifficultySettings();
    }
    
    /// <summary>
    /// Gets the difficulty level as integer (for saving)
    /// </summary>
    public int GetDifficultyAsInt()
    {
        return (int)currentDifficulty;
    }
    
    /// <summary>
    /// Sets the difficulty level from integer (for loading)
    /// </summary>
    public void SetDifficultyFromInt(int levelInt)
    {
        if (System.Enum.IsDefined(typeof(DifficultyLevel), levelInt))
        {
            currentDifficulty = (DifficultyLevel)levelInt;
            ApplyDifficultySettings();
        }
        else
        {
            Debug.LogWarning($"Invalid difficulty level integer: {levelInt}. Defaulting to Normal.");
            currentDifficulty = DifficultyLevel.Normal;
            ApplyDifficultySettings();
        }
    }
    
    /// <summary>
    /// Gets a multiplier for experience points based on difficulty
    /// </summary>
    public float GetExperienceMultiplier()
    {
        switch (currentDifficulty)
        {
            case DifficultyLevel.Easy: return 0.8f;
            case DifficultyLevel.Normal: return 1f;
            case DifficultyLevel.Hard: return 1.2f;
            case DifficultyLevel.Veteran: return 1.5f;
            default: return 1f;
        }
    }
    
    /// <summary>
    /// Gets a multiplier for currency/rewards based on difficulty
    /// </summary>
    public float GetRewardMultiplier()
    {
        switch (currentDifficulty)
        {
            case DifficultyLevel.Easy: return 0.8f;
            case DifficultyLevel.Normal: return 1f;
            case DifficultyLevel.Hard: return 1.2f;
            case DifficultyLevel.Veteran: return 1.5f;
            default: return 1f;
        }
    }
}