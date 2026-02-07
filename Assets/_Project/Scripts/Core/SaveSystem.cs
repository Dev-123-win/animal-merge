// ============================================================================
// ANIMAL MERGE: SAVE SYSTEM
// JSON-based persistence with cloud sync preparation
// AAA-Quality Production Code
// ============================================================================

using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace AnimalMerge.Core
{
    /// <summary>
    /// Complete save data structure matching GDD Section 10.3 specification.
    /// </summary>
    [Serializable]
    public class SaveData
    {
        // Player Identity
        public string PlayerID;
        
        // Progression
        public int CurrentLevel = 1;
        public int Gems = Constants.STARTING_GEMS;
        public int Lives = Constants.STARTING_LIVES;
        public DateTime LivesRefillTime = DateTime.UtcNow;
        
        // Collection
        public List<int> UnlockedAnimals = new List<int>();
        
        // Powerups Inventory
        public Dictionary<string, int> Powerups = new Dictionary<string, int>
        {
            { "ExtraMoves", 0 },
            { "ShuffleBoard", 0 },
            { "RevealHint", 0 },
            { "AnimalBomb", 0 },
            { "TierSkip", 0 },
            { "GoldenMerge", 0 },
            { "PhoenixRebirth", 0 },
            { "TimeFreeze", 0 },
            { "ChainReactor", 0 }
        };
        
        // Daily Rewards
        public int DailyRewardStreak;
        public string LastLoginDate;
        
        // Settings
        public float MusicVolume = 0.7f;
        public float SFXVolume = 0.9f;
        public bool NotificationsEnabled = true;
        public bool HapticsEnabled = true;
        
        // Statistics
        public int TotalLevelsCompleted;
        public int TotalMergesPerformed;
        public int TotalGemsEarned;
        public int TotalAdsWatched;
        public float TotalPlayTimeMinutes;
        
        // Level Star Records
        public Dictionary<int, int> LevelStars = new Dictionary<int, int>();
        
        // Timestamps
        public string CreatedAt;
        public string LastSavedAt;
    }
    
    /// <summary>
    /// Handles all save/load operations.
    /// Uses PlayerPrefs for simple data and JSON file for complex data.
    /// </summary>
    public class SaveSystem
    {
        #region Private Fields
        
        private readonly string _savePath;
        private SaveData _cachedData;
        private readonly object _lock = new object();
        
        #endregion
        
        #region Constructor
        
        public SaveSystem()
        {
            _savePath = Path.Combine(Application.persistentDataPath, Constants.SAVE_FILE_NAME);
            Debug.Log($"[SaveSystem] Save path: {_savePath}");
        }
        
        #endregion
        
        #region Public Methods
        
        /// <summary>
        /// Saves the game data to disk.
        /// </summary>
        public void Save(SaveData data)
        {
            if (data == null)
            {
                Debug.LogError("[SaveSystem] Cannot save null data!");
                return;
            }
            
            lock (_lock)
            {
                try
                {
                    // Update timestamps
                    if (string.IsNullOrEmpty(data.CreatedAt))
                    {
                        data.CreatedAt = DateTime.UtcNow.ToString("o");
                    }
                    data.LastSavedAt = DateTime.UtcNow.ToString("o");
                    
                    // Serialize to JSON
                    string json = JsonUtility.ToJson(new SaveDataWrapper(data), prettyPrint: true);
                    
                    // Write to file
                    File.WriteAllText(_savePath, json);
                    
                    // Also store in PlayerPrefs as backup
                    PlayerPrefs.SetString(Constants.PLAYER_PREFS_SAVE_KEY, json);
                    PlayerPrefs.Save();
                    
                    // Update cache
                    _cachedData = data;
                    
                    Debug.Log("[SaveSystem] Game saved successfully.");
                }
                catch (Exception ex)
                {
                    Debug.LogError($"[SaveSystem] Save failed: {ex.Message}");
                    
                    // Attempt PlayerPrefs-only save as fallback
                    try
                    {
                        string json = JsonUtility.ToJson(new SaveDataWrapper(data), prettyPrint: true);
                        PlayerPrefs.SetString(Constants.PLAYER_PREFS_SAVE_KEY, json);
                        PlayerPrefs.Save();
                        Debug.Log("[SaveSystem] Fallback save to PlayerPrefs successful.");
                    }
                    catch (Exception fallbackEx)
                    {
                        Debug.LogError($"[SaveSystem] Fallback save also failed: {fallbackEx.Message}");
                    }
                }
            }
        }
        
        /// <summary>
        /// Loads saved game data from disk.
        /// </summary>
        public SaveData Load()
        {
            lock (_lock)
            {
                try
                {
                    string json = null;
                    
                    // Try loading from file first
                    if (File.Exists(_savePath))
                    {
                        json = File.ReadAllText(_savePath);
                        Debug.Log("[SaveSystem] Loaded from file.");
                    }
                    // Fallback to PlayerPrefs
                    else if (PlayerPrefs.HasKey(Constants.PLAYER_PREFS_SAVE_KEY))
                    {
                        json = PlayerPrefs.GetString(Constants.PLAYER_PREFS_SAVE_KEY);
                        Debug.Log("[SaveSystem] Loaded from PlayerPrefs.");
                    }
                    
                    if (!string.IsNullOrEmpty(json))
                    {
                        var wrapper = JsonUtility.FromJson<SaveDataWrapper>(json);
                        _cachedData = wrapper.ToSaveData();
                        return _cachedData;
                    }
                    
                    Debug.Log("[SaveSystem] No save data found. Starting fresh.");
                    return null;
                }
                catch (Exception ex)
                {
                    Debug.LogError($"[SaveSystem] Load failed: {ex.Message}");
                    return null;
                }
            }
        }
        
        /// <summary>
        /// Gets the cached save data without loading from disk.
        /// </summary>
        public SaveData GetCached()
        {
            return _cachedData;
        }
        
        /// <summary>
        /// Checks if save data exists.
        /// </summary>
        public bool HasSaveData()
        {
            return File.Exists(_savePath) || PlayerPrefs.HasKey(Constants.PLAYER_PREFS_SAVE_KEY);
        }
        
        /// <summary>
        /// Deletes all save data (for debug/reset).
        /// </summary>
        public void DeleteSave()
        {
            lock (_lock)
            {
                try
                {
                    if (File.Exists(_savePath))
                    {
                        File.Delete(_savePath);
                    }
                    
                    if (PlayerPrefs.HasKey(Constants.PLAYER_PREFS_SAVE_KEY))
                    {
                        PlayerPrefs.DeleteKey(Constants.PLAYER_PREFS_SAVE_KEY);
                        PlayerPrefs.Save();
                    }
                    
                    _cachedData = null;
                    
                    Debug.Log("[SaveSystem] Save data deleted.");
                }
                catch (Exception ex)
                {
                    Debug.LogError($"[SaveSystem] Delete failed: {ex.Message}");
                }
            }
        }
        
        /// <summary>
        /// Creates a backup of the current save.
        /// </summary>
        public void CreateBackup()
        {
            if (!File.Exists(_savePath)) return;
            
            try
            {
                string backupPath = _savePath + ".backup";
                File.Copy(_savePath, backupPath, overwrite: true);
                Debug.Log($"[SaveSystem] Backup created: {backupPath}");
            }
            catch (Exception ex)
            {
                Debug.LogError($"[SaveSystem] Backup failed: {ex.Message}");
            }
        }
        
        /// <summary>
        /// Restores from backup.
        /// </summary>
        public bool RestoreFromBackup()
        {
            string backupPath = _savePath + ".backup";
            
            if (!File.Exists(backupPath))
            {
                Debug.LogWarning("[SaveSystem] No backup found.");
                return false;
            }
            
            try
            {
                File.Copy(backupPath, _savePath, overwrite: true);
                Debug.Log("[SaveSystem] Restored from backup.");
                return true;
            }
            catch (Exception ex)
            {
                Debug.LogError($"[SaveSystem] Restore failed: {ex.Message}");
                return false;
            }
        }
        
        #endregion
        
        #region Star Records
        
        /// <summary>
        /// Records stars for a level. Only updates if new score is higher.
        /// </summary>
        public void RecordLevelStars(int levelIndex, int stars)
        {
            if (_cachedData == null)
            {
                _cachedData = new SaveData();
            }
            
            if (_cachedData.LevelStars == null)
            {
                _cachedData.LevelStars = new Dictionary<int, int>();
            }
            
            if (!_cachedData.LevelStars.TryGetValue(levelIndex, out int existingStars) || stars > existingStars)
            {
                _cachedData.LevelStars[levelIndex] = stars;
            }
        }
        
        /// <summary>
        /// Gets the star rating for a level.
        /// </summary>
        public int GetLevelStars(int levelIndex)
        {
            if (_cachedData?.LevelStars != null && 
                _cachedData.LevelStars.TryGetValue(levelIndex, out int stars))
            {
                return stars;
            }
            return 0;
        }
        
        /// <summary>
        /// Gets total stars earned across all levels.
        /// </summary>
        public int GetTotalStars()
        {
            if (_cachedData?.LevelStars == null) return 0;
            
            int total = 0;
            foreach (var star in _cachedData.LevelStars.Values)
            {
                total += star;
            }
            return total;
        }
        
        #endregion
    }
    
    /// <summary>
    /// Wrapper class to handle Dictionary serialization with JsonUtility.
    /// JsonUtility doesn't directly support Dictionary, so we convert to lists.
    /// </summary>
    [Serializable]
    public class SaveDataWrapper
    {
        public string PlayerID;
        public int CurrentLevel;
        public int Gems;
        public int Lives;
        public long LivesRefillTimeTicks;
        
        public List<int> UnlockedAnimals;
        
        public List<string> PowerupKeys;
        public List<int> PowerupValues;
        
        public int DailyRewardStreak;
        public string LastLoginDate;
        
        public float MusicVolume;
        public float SFXVolume;
        public bool NotificationsEnabled;
        public bool HapticsEnabled;
        
        public int TotalLevelsCompleted;
        public int TotalMergesPerformed;
        public int TotalGemsEarned;
        public int TotalAdsWatched;
        public float TotalPlayTimeMinutes;
        
        public List<int> LevelStarKeys;
        public List<int> LevelStarValues;
        
        public string CreatedAt;
        public string LastSavedAt;
        
        public SaveDataWrapper() { }
        
        public SaveDataWrapper(SaveData data)
        {
            PlayerID = data.PlayerID;
            CurrentLevel = data.CurrentLevel;
            Gems = data.Gems;
            Lives = data.Lives;
            LivesRefillTimeTicks = data.LivesRefillTime.Ticks;
            
            UnlockedAnimals = data.UnlockedAnimals ?? new List<int>();
            
            // Convert powerups dictionary
            PowerupKeys = new List<string>();
            PowerupValues = new List<int>();
            if (data.Powerups != null)
            {
                foreach (var kvp in data.Powerups)
                {
                    PowerupKeys.Add(kvp.Key);
                    PowerupValues.Add(kvp.Value);
                }
            }
            
            DailyRewardStreak = data.DailyRewardStreak;
            LastLoginDate = data.LastLoginDate;
            
            MusicVolume = data.MusicVolume;
            SFXVolume = data.SFXVolume;
            NotificationsEnabled = data.NotificationsEnabled;
            HapticsEnabled = data.HapticsEnabled;
            
            TotalLevelsCompleted = data.TotalLevelsCompleted;
            TotalMergesPerformed = data.TotalMergesPerformed;
            TotalGemsEarned = data.TotalGemsEarned;
            TotalAdsWatched = data.TotalAdsWatched;
            TotalPlayTimeMinutes = data.TotalPlayTimeMinutes;
            
            // Convert level stars dictionary
            LevelStarKeys = new List<int>();
            LevelStarValues = new List<int>();
            if (data.LevelStars != null)
            {
                foreach (var kvp in data.LevelStars)
                {
                    LevelStarKeys.Add(kvp.Key);
                    LevelStarValues.Add(kvp.Value);
                }
            }
            
            CreatedAt = data.CreatedAt;
            LastSavedAt = data.LastSavedAt;
        }
        
        public SaveData ToSaveData()
        {
            var data = new SaveData
            {
                PlayerID = PlayerID,
                CurrentLevel = CurrentLevel,
                Gems = Gems,
                Lives = Lives,
                LivesRefillTime = new DateTime(LivesRefillTimeTicks),
                UnlockedAnimals = UnlockedAnimals ?? new List<int>(),
                DailyRewardStreak = DailyRewardStreak,
                LastLoginDate = LastLoginDate,
                MusicVolume = MusicVolume,
                SFXVolume = SFXVolume,
                NotificationsEnabled = NotificationsEnabled,
                HapticsEnabled = HapticsEnabled,
                TotalLevelsCompleted = TotalLevelsCompleted,
                TotalMergesPerformed = TotalMergesPerformed,
                TotalGemsEarned = TotalGemsEarned,
                TotalAdsWatched = TotalAdsWatched,
                TotalPlayTimeMinutes = TotalPlayTimeMinutes,
                CreatedAt = CreatedAt,
                LastSavedAt = LastSavedAt
            };
            
            // Convert powerups
            data.Powerups = new Dictionary<string, int>();
            if (PowerupKeys != null && PowerupValues != null)
            {
                int count = Mathf.Min(PowerupKeys.Count, PowerupValues.Count);
                for (int i = 0; i < count; i++)
                {
                    data.Powerups[PowerupKeys[i]] = PowerupValues[i];
                }
            }
            
            // Convert level stars
            data.LevelStars = new Dictionary<int, int>();
            if (LevelStarKeys != null && LevelStarValues != null)
            {
                int count = Mathf.Min(LevelStarKeys.Count, LevelStarValues.Count);
                for (int i = 0; i < count; i++)
                {
                    data.LevelStars[LevelStarKeys[i]] = LevelStarValues[i];
                }
            }
            
            return data;
        }
    }
}
