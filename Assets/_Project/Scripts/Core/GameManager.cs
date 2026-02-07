// ============================================================================
// ANIMAL MERGE: GAME MANAGER
// Singleton orchestrating all game systems and state transitions
// AAA-Quality Production Code
// ============================================================================

using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using AnimalMerge.Progression;
using AnimalMerge.Audio;

namespace AnimalMerge.Core
{
    /// <summary>
    /// Central game manager singleton. Orchestrates all game systems.
    /// Implements a state machine for game flow control.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        #region Singleton
        
        private static GameManager _instance;
        private static readonly object _lock = new object();
        private static bool _applicationIsQuitting = false;
        
        public static GameManager Instance
        {
            get
            {
                if (_applicationIsQuitting)
                {
                    Debug.LogWarning("[GameManager] Instance requested after application quit. Returning null.");
                    return null;
                }
                
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = FindObjectOfType<GameManager>();
                        
                        if (_instance == null)
                        {
                            var singletonObject = new GameObject("[GameManager]");
                            _instance = singletonObject.AddComponent<GameManager>();
                            DontDestroyOnLoad(singletonObject);
                        }
                    }
                    return _instance;
                }
            }
        }
        
        #endregion
        
        #region Events
        
        /// <summary>Fired when game state changes.</summary>
        public event Action<GameState, GameState> OnGameStateChanged;
        
        /// <summary>Fired when a level starts.</summary>
        public event Action<int> OnLevelStart;
        
        /// <summary>Fired when a level is completed.</summary>
        public event Action<int, int, int> OnLevelComplete; // levelIndex, stars, gems
        
        /// <summary>Fired when a level fails.</summary>
        public event Action<int> OnLevelFail;
        
        /// <summary>Fired when game is paused.</summary>
        public event Action<bool> OnPauseStateChanged;
        
        /// <summary>Fired when gems change.</summary>
        public event Action<int, int> OnGemsChanged; // oldValue, newValue
        
        /// <summary>Fired when gems change (single param for UI).</summary>
        public event Action<int> OnGemsChanged_Simple;
        
        /// <summary>Fired when lives change.</summary>
        public event Action<int, int> OnLivesChanged; // oldValue, newValue
        
        /// <summary>Fired when lives change (single param for UI).</summary>
        public event Action<int> OnLivesChanged_Simple;
        
        /// <summary>Fired when level is completed (for quest system).</summary>
        public event Action<int, int> OnLevelCompleted; // levelIndex, stars
        
        #endregion
        
        #region Properties
        
        [Header("Current State")]
        [SerializeField] private GameState _currentState = GameState.Loading;
        public GameState CurrentState => _currentState;
        
        [Header("Player Data")]
        [SerializeField] private int _currentLevelIndex = 1;
        public int CurrentLevelIndex => _currentLevelIndex;
        
        [SerializeField] private int _gems;
        public int Gems => _gems;
        public int CurrentGems => _gems; // Alias for compatibility
        
        [SerializeField] private int _lives;
        public int Lives => _lives;
        
        [Header("Session Data")]
        [SerializeField] private int _levelsPlayedThisSession;
        public int LevelsPlayedThisSession => _levelsPlayedThisSession;
        
        [SerializeField] private int _consecutiveWins;
        public int ConsecutiveWins => _consecutiveWins;
        
        [SerializeField] private int _consecutiveLossesOnLevel;
        public int ConsecutiveLossesOnLevel => _consecutiveLossesOnLevel;
        
        [Header("Time Tracking")]
        [SerializeField] private float _sessionStartTime;
        public float SessionDuration => Time.realtimeSinceStartup - _sessionStartTime;
        
        [SerializeField] private DateTime _lastSaveTime;
        
        // Internal flags
        private bool _isInitialized;
        private bool _isPaused;
        public bool IsPaused => _isPaused;
        
        // Settings
        private bool _vibrationEnabled = true;
        public bool VibrationEnabled => _vibrationEnabled;
        
        private bool _leftHandedMode = false;
        public bool LeftHanded
        {
            get => _leftHandedMode;
            set
            {
                _leftHandedMode = value;
                PlayerPrefs.SetInt(Constants.SAVE_KEY_LEFT_HANDED, value ? 1 : 0);
            }
        }
        
        private bool _notificationsEnabled = true;
        public bool NotificationsEnabled => _notificationsEnabled;
        
        // Account (placeholder)
        public bool IsLoggedIn => false; // TODO: Implement login system
        public string PlayerId => PlayerPrefs.GetString("PlayerID", "Guest");
        
        // Convenience accessor
        public bool HasLives => _lives > 0;
        
        #endregion
        
        #region Managers & Systems
        
        private SaveSystem _saveSystem;
        public SaveSystem SaveSystem => _saveSystem;
        
        private LifeSystem _lifeSystem;
        public LifeSystem LifeSystemInstance => _lifeSystem;
        
        #endregion
        
        #region Unity Lifecycle
        
        private void Awake()
        {
            // Singleton enforcement
            if (_instance != null && _instance != this)
            {
                Debug.LogWarning("[GameManager] Duplicate instance detected. Destroying this instance.");
                Destroy(gameObject);
                return;
            }
            
            _instance = this;
            DontDestroyOnLoad(gameObject);
            
            InitializeGame();
        }
        
        private void Start()
        {
            // Begin session tracking
            _sessionStartTime = Time.realtimeSinceStartup;
            
            // Start auto-save coroutine
            StartCoroutine(AutoSaveRoutine());
            
            // Initial state
            ChangeState(GameState.Home);
        }
        
        private void Update()
        {
            // Handle back button on Android
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                HandleBackButton();
            }
        }
        
        private void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus)
            {
                // App going to background - save immediately
                SaveGame();
            }
            else
            {
                // App returning - refresh life system
                _lifeSystem?.RefreshLives();
            }
        }
        
        private void OnApplicationQuit()
        {
            _applicationIsQuitting = true;
            SaveGame();
        }
        
        private void OnDestroy()
        {
            // Clean up events
            OnGameStateChanged = null;
            OnLevelStart = null;
            OnLevelComplete = null;
            OnLevelFail = null;
            OnPauseStateChanged = null;
            OnGemsChanged = null;
            OnLivesChanged = null;
        }
        
        #endregion
        
        #region Initialization
        
        /// <summary>
        /// Initializes all game systems.
        /// </summary>
        private void InitializeGame()
        {
            if (_isInitialized)
            {
                Debug.LogWarning("[GameManager] Already initialized.");
                return;
            }
            
            Debug.Log($"[GameManager] Initializing {Constants.GAME_NAME} v{Constants.GAME_VERSION}");
            
            // Initialize save system
            _saveSystem = new SaveSystem();
            
            // Load saved data
            LoadGame();
            
            // Initialize life system
            _lifeSystem = new LifeSystem(_lives, DateTime.UtcNow);
            _lifeSystem.OnLivesChanged += HandleLivesChanged;
            
            _isInitialized = true;
            Debug.Log("[GameManager] Initialization complete.");
        }
        
        #endregion
        
        #region State Machine
        
        /// <summary>
        /// Changes the game state with proper validation and transitions.
        /// </summary>
        public void ChangeState(GameState newState)
        {
            if (_currentState == newState)
            {
                Debug.LogWarning($"[GameManager] Already in state: {newState}");
                return;
            }
            
            GameState previousState = _currentState;
            
            // Exit current state
            OnExitState(previousState);
            
            // Update state
            _currentState = newState;
            
            // Enter new state
            OnEnterState(newState);
            
            // Fire event
            OnGameStateChanged?.Invoke(previousState, newState);
            
            Debug.Log($"[GameManager] State changed: {previousState} -> {newState}");
        }
        
        /// <summary>
        /// Called when exiting a state.
        /// </summary>
        private void OnExitState(GameState state)
        {
            switch (state)
            {
                case GameState.Playing:
                    // Cleanup gameplay
                    break;
                case GameState.Paused:
                    Time.timeScale = 1f;
                    break;
            }
        }
        
        /// <summary>
        /// Called when entering a state.
        /// </summary>
        private void OnEnterState(GameState state)
        {
            switch (state)
            {
                case GameState.Home:
                    _isPaused = false;
                    Time.timeScale = 1f;
                    break;
                    
                case GameState.Playing:
                    _isPaused = false;
                    Time.timeScale = 1f;
                    break;
                    
                case GameState.Paused:
                    _isPaused = true;
                    break;
                    
                case GameState.LevelComplete:
                    SaveGame();
                    break;
                    
                case GameState.LevelFailed:
                    SaveGame();
                    break;
                    
                case GameState.OutOfLives:
                    // Show out of lives UI
                    break;
            }
        }
        
        #endregion
        
        #region Level Management
        
        /// <summary>
        /// Starts a level by index.
        /// </summary>
        public void StartLevel(int levelIndex)
        {
            // Validate lives
            if (_lives <= 0)
            {
                Debug.Log("[GameManager] Cannot start level - no lives remaining.");
                ChangeState(GameState.OutOfLives);
                return;
            }
            
            // Validate level index
            if (levelIndex < 1)
            {
                Debug.LogError($"[GameManager] Invalid level index: {levelIndex}");
                return;
            }
            
            _currentLevelIndex = levelIndex;
            _levelsPlayedThisSession++;
            
            // Consume a life
            ModifyLives(-1);
            
            // Track analytics
            TrackEvent(Constants.EVENT_LEVEL_START, new System.Collections.Generic.Dictionary<string, object>
            {
                { "level", levelIndex },
                { "lives", _lives }
            });
            
            // Change state and fire event
            ChangeState(GameState.Playing);
            OnLevelStart?.Invoke(levelIndex);
            
            Debug.Log($"[GameManager] Starting level {levelIndex}");
        }
        
        /// <summary>
        /// Called when a level is completed successfully.
        /// </summary>
        public void CompleteLevel(int stars, int gemsEarned)
        {
            // Validate
            if (stars < 1 || stars > 3)
            {
                Debug.LogError($"[GameManager] Invalid star count: {stars}");
                stars = Mathf.Clamp(stars, 1, 3);
            }
            
            // Update progression
            _consecutiveWins++;
            _consecutiveLossesOnLevel = 0;
            
            // Award gems
            int totalGems = gemsEarned;
            if (stars == 3)
            {
                totalGems += Constants.GEM_REWARD_THREE_STAR;
            }
            ModifyGems(totalGems);
            
            // Advance to next level
            if (_currentLevelIndex == GetCurrentLevel())
            {
                SetCurrentLevel(_currentLevelIndex + 1);
            }
            
            // Track analytics
            TrackEvent(Constants.EVENT_LEVEL_COMPLETE, new System.Collections.Generic.Dictionary<string, object>
            {
                { "level", _currentLevelIndex },
                { "stars", stars },
                { "gems_earned", totalGems }
            });
            
            // Change state and fire event
            ChangeState(GameState.LevelComplete);
            OnLevelComplete?.Invoke(_currentLevelIndex, stars, totalGems);
            OnLevelCompleted?.Invoke(_currentLevelIndex, stars); // For QuestSystem
            
            // Save stars
            SetLevelStars(_currentLevelIndex, stars);
            
            Debug.Log($"[GameManager] Level {_currentLevelIndex} complete! Stars: {stars}, Gems: {totalGems}");
        }
        
        /// <summary>
        /// Called when a level fails.
        /// </summary>
        public void FailLevel()
        {
            // Update progression
            _consecutiveWins = 0;
            _consecutiveLossesOnLevel++;
            
            // Track analytics
            TrackEvent(Constants.EVENT_LEVEL_FAIL, new System.Collections.Generic.Dictionary<string, object>
            {
                { "level", _currentLevelIndex },
                { "consecutive_fails", _consecutiveLossesOnLevel }
            });
            
            // Check for out of lives
            if (_lives <= 0)
            {
                ChangeState(GameState.OutOfLives);
            }
            else
            {
                ChangeState(GameState.LevelFailed);
            }
            
            OnLevelFail?.Invoke(_currentLevelIndex);
            
            Debug.Log($"[GameManager] Level {_currentLevelIndex} failed. Consecutive fails: {_consecutiveLossesOnLevel}");
        }
        
        /// <summary>
        /// Pauses the game.
        /// </summary>
        public void PauseGame()
        {
            if (_currentState != GameState.Playing)
            {
                Debug.LogWarning("[GameManager] Can only pause during gameplay.");
                return;
            }
            
            ChangeState(GameState.Paused);
            OnPauseStateChanged?.Invoke(true);
        }
        
        /// <summary>
        /// Resumes the game from pause.
        /// </summary>
        public void ResumeGame()
        {
            if (_currentState != GameState.Paused)
            {
                Debug.LogWarning("[GameManager] Game is not paused.");
                return;
            }
            
            ChangeState(GameState.Playing);
            OnPauseStateChanged?.Invoke(false);
        }
        
        /// <summary>
        /// Quits to home screen.
        /// </summary>
        public void QuitToHome()
        {
            StopAllCoroutines();
            StartCoroutine(AutoSaveRoutine()); // Restart auto-save
            
            ChangeState(GameState.Home);
            
            Debug.Log("[GameManager] Returned to home screen.");
        }
        
        #endregion
        
        #region Currency Management
        
        /// <summary>
        /// Modifies gems by the given amount (can be negative).
        /// </summary>
        public void ModifyGems(int amount)
        {
            int oldGems = _gems;
            _gems = Mathf.Max(0, _gems + amount);
            
            OnGemsChanged?.Invoke(oldGems, _gems);
            OnGemsChanged_Simple?.Invoke(_gems);
            
            Debug.Log($"[GameManager] Gems: {oldGems} -> {_gems} (delta: {amount})");
        }
        
        /// <summary>
        /// Checks if player can afford a gem cost.
        /// </summary>
        public bool CanAfford(int gemCost)
        {
            return _gems >= gemCost;
        }
        
        /// <summary>
        /// Attempts to spend gems. Returns true if successful.
        /// </summary>
        public bool TrySpendGems(int amount)
        {
            if (!CanAfford(amount))
            {
                Debug.Log($"[GameManager] Cannot afford {amount} gems. Current: {_gems}");
                return false;
            }
            
            ModifyGems(-amount);
            return true;
        }
        
        #endregion
        
        #region Life Management
        
        /// <summary>
        /// Modifies lives by the given amount (can be negative).
        /// </summary>
        public void ModifyLives(int amount)
        {
            int oldLives = _lives;
            _lives = Mathf.Clamp(_lives + amount, 0, Constants.MAX_LIVES);
            
            // Sync with life system
            _lifeSystem?.SetLives(_lives);
            
            OnLivesChanged?.Invoke(oldLives, _lives);
            OnLivesChanged_Simple?.Invoke(_lives);
        }
        
        /// <summary>
        /// Handler for life system changes.
        /// </summary>
        private void HandleLivesChanged(int newLives)
        {
            int oldLives = _lives;
            _lives = newLives;
            OnLivesChanged?.Invoke(oldLives, _lives);
        }
        
        /// <summary>
        /// Adds lives from watching an ad.
        /// </summary>
        public void AddLivesFromAd()
        {
            ModifyLives(Constants.LIVES_FROM_AD);
            Debug.Log($"[GameManager] Added {Constants.LIVES_FROM_AD} lives from ad.");
        }
        
        /// <summary>
        /// Refills lives using gems.
        /// </summary>
        public bool RefillLivesWithGems()
        {
            if (!TrySpendGems(Constants.GEMS_COST_FOR_LIVES))
            {
                return false;
            }
            
            ModifyLives(Constants.LIVES_FROM_GEMS);
            Debug.Log($"[GameManager] Refilled lives with gems.");
            return true;
        }
        
        #endregion
        
        #region Save/Load System
        
        /// <summary>
        /// Saves the game state.
        /// </summary>
        public void SaveGame()
        {
            if (_saveSystem == null)
            {
                Debug.LogError("[GameManager] SaveSystem is null!");
                return;
            }
            
            var saveData = new SaveData
            {
                PlayerID = GetPlayerID(),
                CurrentLevel = _currentLevelIndex,
                Gems = _gems,
                Lives = _lives,
                LivesRefillTime = _lifeSystem?.NextLifeTime ?? DateTime.UtcNow,
                DailyRewardStreak = GetDailyRewardStreak(),
                LastLoginDate = DateTime.UtcNow.ToString("yyyy-MM-dd"),
                MusicVolume = AudioManager.Instance?.MusicVolume ?? 0.7f,
                SFXVolume = AudioManager.Instance?.SFXVolume ?? 0.9f,
                NotificationsEnabled = true
            };
            
            _saveSystem.Save(saveData);
            _lastSaveTime = DateTime.UtcNow;
            
            Debug.Log("[GameManager] Game saved successfully.");
        }
        
        /// <summary>
        /// Loads the game state.
        /// </summary>
        public void LoadGame()
        {
            if (_saveSystem == null)
            {
                Debug.LogError("[GameManager] SaveSystem is null!");
                return;
            }
            
            var saveData = _saveSystem.Load();
            
            if (saveData != null)
            {
                _currentLevelIndex = saveData.CurrentLevel;
                _gems = saveData.Gems;
                _lives = saveData.Lives;
                
                Debug.Log($"[GameManager] Game loaded. Level: {_currentLevelIndex}, Gems: {_gems}, Lives: {_lives}");
            }
            else
            {
                // First launch - set defaults
                _currentLevelIndex = 1;
                _gems = Constants.STARTING_GEMS;
                _lives = Constants.STARTING_LIVES;
                
                Debug.Log("[GameManager] No save found. Using defaults.");
            }
        }
        
        /// <summary>
        /// Auto-save coroutine that saves every X minutes.
        /// </summary>
        private IEnumerator AutoSaveRoutine()
        {
            var waitTime = new WaitForSecondsRealtime(Constants.AUTO_SAVE_INTERVAL_MINUTES * 60f);
            
            while (true)
            {
                yield return waitTime;
                SaveGame();
            }
        }
        
        /// <summary>
        /// Resets all game progress and data.
        /// </summary>
        public void ResetAllProgress()
        {
            // Clear PlayerPrefs
            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();
            
            // Clear persistent file save
            _saveSystem?.DeleteSave();
            
            Debug.Log("[GameManager] All progress reset. Reloading scene...");
            
            // Reload the scene
            UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
        }

        #endregion
        
        #region Analytics
        
        /// <summary>
        /// Tracks an analytics event.
        /// </summary>
        public void TrackEvent(string eventName, System.Collections.Generic.Dictionary<string, object> parameters = null)
        {
            // TODO: Integrate with Unity Analytics or Firebase
            Debug.Log($"[Analytics] Event: {eventName}");
            
            if (parameters != null)
            {
                foreach (var param in parameters)
                {
                    Debug.Log($"  - {param.Key}: {param.Value}");
                }
            }
        }
        
        #endregion
        
        #region Helper Methods
        
        /// <summary>
        /// Gets the player's unique ID.
        /// </summary>
        private string GetPlayerID()
        {
            string id = PlayerPrefs.GetString("PlayerID", string.Empty);
            
            if (string.IsNullOrEmpty(id))
            {
                id = Guid.NewGuid().ToString();
                PlayerPrefs.SetString("PlayerID", id);
                PlayerPrefs.Save();
            }
            
            return id;
        }
        
        /// <summary>
        /// Gets the current highest unlocked level.
        /// </summary>
        public int GetCurrentLevel()
        {
            return PlayerPrefs.GetInt("CurrentLevel", 1);
        }
        
        /// <summary>
        /// Sets the current highest unlocked level.
        /// </summary>
        private void SetCurrentLevel(int level)
        {
            PlayerPrefs.SetInt("CurrentLevel", level);
            PlayerPrefs.Save();
        }
        
        /// <summary>
        /// Gets the daily reward streak.
        /// </summary>
        private int GetDailyRewardStreak()
        {
            return PlayerPrefs.GetInt("DailyRewardStreak", 0);
        }
        
        /// <summary>
        /// Handles the back button press.
        /// </summary>
        private void HandleBackButton()
        {
            switch (_currentState)
            {
                case GameState.Playing:
                    PauseGame();
                    break;
                    
                case GameState.Paused:
                    ResumeGame();
                    break;
                    
                case GameState.Settings:
                case GameState.Collection:
                case GameState.Shop:
                case GameState.DailyRewards:
                    ChangeState(GameState.Home);
                    break;
                    
                case GameState.LevelComplete:
                case GameState.LevelFailed:
                    QuitToHome();
                    break;
                    
                case GameState.Home:
                    // Could show quit confirmation
                    break;
            }
        }
        
        /// <summary>
        /// Gets Dynamic Difficulty Adjustment parameters.
        /// </summary>
        public (int extraMoves, float blockerReduction) GetDDAParameters()
        {
            if (_consecutiveLossesOnLevel >= Constants.DDA_FAIL_THRESHOLD)
            {
                return (Constants.DDA_EXTRA_MOVES, Constants.DDA_BLOCKER_REDUCTION);
            }
            return (0, 0f);
        }
        
        /// <summary>
        /// Checks if difficulty spike should be applied.
        /// </summary>
        public bool ShouldApplyDifficultySpike()
        {
            return _consecutiveWins >= Constants.DDA_WIN_STREAK_THRESHOLD;
        }
        
        /// <summary>
        /// Gets the star rating for a level.
        /// </summary>
        public int GetLevelStars(int levelIndex)
        {
            return PlayerPrefs.GetInt($"Level_{levelIndex}_Stars", 0);
        }
        
        /// <summary>
        /// Sets the star rating for a level.
        /// </summary>
        public void SetLevelStars(int levelIndex, int stars)
        {
            int currentStars = GetLevelStars(levelIndex);
            if (stars > currentStars)
            {
                PlayerPrefs.SetInt($"Level_{levelIndex}_Stars", stars);
                PlayerPrefs.Save();
            }
        }
        
        /// <summary>
        /// Adds gems (positive amount).
        /// </summary>
        public void AddGems(int amount)
        {
            if (amount > 0)
            {
                ModifyGems(amount);
            }
        }
        
        /// <summary>
        /// Spends gems if player can afford it.
        /// </summary>
        public bool SpendGems(int amount)
        {
            return TrySpendGems(amount);
        }
        
        /// <summary>
        /// Sets vibration preference.
        /// </summary>
        public void SetVibration(bool enabled)
        {
            _vibrationEnabled = enabled;
            PlayerPrefs.SetInt(Constants.SAVE_KEY_VIBRATION, enabled ? 1 : 0);
            PlayerPrefs.Save();
            
            Core.HapticFeedback.Instance?.SetEnabled(enabled);
        }
        
        /// <summary>
        /// Consumes a life.
        /// </summary>
        public void ConsumeLife()
        {
            if (_lives > 0)
            {
                ModifyLives(-1);
            }
        }
        
        #endregion
        
        #region Debug
        
#if UNITY_EDITOR
        [ContextMenu("Add 1000 Gems (Debug)")]
        private void DebugAddGems()
        {
            ModifyGems(1000);
        }
        
        [ContextMenu("Add 5 Lives (Debug)")]
        private void DebugAddLives()
        {
            ModifyLives(5);
        }
        
        [ContextMenu("Clear Save Data (Debug)")]
        private void DebugClearSave()
        {
            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();
            Debug.Log("[GameManager] Save data cleared.");
        }
#endif
        
        #endregion
    }
}
