// ============================================================================
// ANIMAL MERGE: LEVEL MANAGER
// Central level lifecycle management
// AAA-Quality Production Code
// ============================================================================

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using AnimalMerge.Core;
using AnimalMerge.Merge;

namespace AnimalMerge.Levels
{
    /// <summary>
    /// Manages level lifecycle - loading, playing, completing, failing.
    /// Orchestrates all level-specific systems.
    /// </summary>
    public class LevelManager : MonoBehaviour
    {
        #region Singleton
        
        private static LevelManager _instance;
        public static LevelManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<LevelManager>();
                }
                return _instance;
            }
        }
        
        #endregion
        
        #region Events
        
        /// <summary>Fired when level starts loading.</summary>
        public event Action<int> OnLevelLoading;
        
        /// <summary>Fired when level is ready to play.</summary>
        public event Action<LevelData> OnLevelReady;
        
        /// <summary>Fired when level starts (after intro animation).</summary>
        public event Action<LevelData> OnLevelStarted;
        
        /// <summary>Fired when a move is made.</summary>
        public event Action<int, int> OnMoveUsed; // movesUsed, movesRemaining
        
        /// <summary>Fired when level is completed successfully.</summary>
        public event Action<LevelResult> OnLevelCompleted;
        
        /// <summary>Fired when level is failed.</summary>
        public event Action<LevelResult> OnLevelFailed;
        
        /// <summary>Fired when level is exited/quit.</summary>
        public event Action OnLevelExited;
        
        #endregion
        
        #region Dependencies
        
        [Header("Dependencies")]
        [SerializeField] private LevelDatabase _levelDatabase;
        [SerializeField] private AnimalDatabase _animalDatabase;
        [SerializeField] private GoalTracker _goalTracker;
        [SerializeField] private LevelGenerator _levelGenerator;
        
        #endregion
        
        #region Current Level State
        
        [Header("Current Level")]
        [SerializeField] private LevelData _currentLevel;
        public LevelData CurrentLevel => _currentLevel;
        
        [SerializeField] private LevelState _levelState = LevelState.None;
        public LevelState State => _levelState;
        
        [SerializeField] private int _movesUsed;
        public int MovesUsed => _movesUsed;
        
        [SerializeField] private int _movesRemaining;
        public int MovesRemaining => _movesRemaining;
        
        [SerializeField] private int _currentScore;
        public int CurrentScore => _currentScore;
        
        [SerializeField] private float _levelStartTime;
        public float LevelDuration => Time.time - _levelStartTime;
        
        #endregion
        
        #region Unity Lifecycle
        
        private void Awake()
        {
            _instance = this;
            
            // Find dependencies
            if (_goalTracker == null) _goalTracker = GetComponent<GoalTracker>();
            if (_levelGenerator == null) _levelGenerator = GetComponent<LevelGenerator>();
        }
        
        private void Start()
        {
            // Subscribe to game events
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnGameStateChanged += HandleGameStateChanged;
            }
            
            // Subscribe to merge events
            if (MergeController.Instance != null)
            {
                MergeController.Instance.OnMergeComplete += HandleMergeComplete;
            }
            
            // Subscribe to goal completion
            if (_goalTracker != null)
            {
                _goalTracker.OnAllGoalsCompleted += HandleAllGoalsCompleted;
            }
        }
        
        private void OnDestroy()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnGameStateChanged -= HandleGameStateChanged;
            }
            
            if (MergeController.Instance != null)
            {
                MergeController.Instance.OnMergeComplete -= HandleMergeComplete;
            }
            
            if (_goalTracker != null)
            {
                _goalTracker.OnAllGoalsCompleted -= HandleAllGoalsCompleted;
            }
        }
        
        #endregion
        
        #region Level Loading
        
        /// <summary>
        /// Loads a level by index.
        /// </summary>
        public void LoadLevel(int levelIndex)
        {
            if (_levelDatabase == null)
            {
                Debug.LogError("[LevelManager] No level database assigned!");
                return;
            }
            
            LevelData levelData = _levelDatabase.GetLevel(levelIndex);
            
            if (levelData == null)
            {
                Debug.LogError($"[LevelManager] Level {levelIndex} not found in database!");
                return;
            }
            
            LoadLevel(levelData);
        }
        
        /// <summary>
        /// Loads a specific level.
        /// </summary>
        public void LoadLevel(LevelData levelData)
        {
            if (levelData == null)
            {
                Debug.LogError("[LevelManager] Cannot load null level!");
                return;
            }
            
            StartCoroutine(LoadLevelRoutine(levelData));
        }
        
        /// <summary>
        /// Level loading sequence.
        /// </summary>
        private IEnumerator LoadLevelRoutine(LevelData levelData)
        {
            _levelState = LevelState.Loading;
            _currentLevel = levelData;
            
            OnLevelLoading?.Invoke(levelData.LevelIndex);
            
            Debug.Log($"[LevelManager] Loading Level {levelData.LevelIndex}...");
            
            // =====================================================
            // Step 1: Reset State
            // =====================================================
            
            _movesUsed = 0;
            _movesRemaining = levelData.MoveLimit;
            _currentScore = 0;
            
            // =====================================================
            // Step 2: Create Grid
            // =====================================================
            
            GridManager.Instance?.CreateGrid(levelData.GridWidth, levelData.GridHeight);
            GridManager.Instance?.SetBlockers(levelData.BlockedPositions);
            
            yield return null; // Allow frame to process
            
            // =====================================================
            // Step 3: Generate/Place Animals
            // =====================================================
            
            if (levelData.IsProcedural && _levelGenerator != null)
            {
                yield return _levelGenerator.GenerateLevel(levelData);
            }
            else
            {
                yield return SpawnStartingAnimals(levelData);
            }
            
            // =====================================================
            // Step 4: Initialize Goal Tracking
            // =====================================================
            
            _goalTracker?.Initialize(levelData);
            
            // =====================================================
            // Step 5: Level Ready
            // =====================================================
            
            _levelState = LevelState.Ready;
            OnLevelReady?.Invoke(levelData);
            
            Debug.Log($"[LevelManager] Level {levelData.LevelIndex} ready!");
            
            // Wait for intro animation
            yield return new WaitForSeconds(Constants.LEVEL_START_DELAY);
            
            // =====================================================
            // Step 6: Start Level
            // =====================================================
            
            StartLevel();
        }
        
        /// <summary>
        /// Spawns starting animals for non-procedural levels.
        /// </summary>
        private IEnumerator SpawnStartingAnimals(LevelData levelData)
        {
            // Spawn pre-placed animals
            foreach (var startingAnimal in levelData.StartingAnimals)
            {
                SpawnAnimalAt(startingAnimal.AnimalID, startingAnimal.Tier, startingAnimal.Position);
                yield return new WaitForSeconds(0.05f); // Stagger spawns
            }
            
            // Spawn random animals
            for (int i = 0; i < levelData.RandomAnimalCount; i++)
            {
                SpawnRandomAnimal(levelData);
                yield return new WaitForSeconds(0.03f);
            }
        }
        
        /// <summary>
        /// Spawns an animal at a specific grid position.
        /// </summary>
        private Animal SpawnAnimalAt(int animalID, int tier, Vector2Int gridPos)
        {
            if (_animalDatabase == null) return null;
            
            var cell = GridManager.Instance?.GetCell(gridPos);
            if (cell == null || !cell.CanAcceptAnimal) return null;
            
            AnimalData data = _animalDatabase.GetAnimalByTier(animalID, tier);
            if (data == null) return null;
            
            GameObject animalObj = ObjectPooler.Instance?.Spawn("Animal", cell.WorldPosition);
            if (animalObj == null)
            {
                if (data.Prefab != null)
                {
                    animalObj = Instantiate(data.Prefab, cell.WorldPosition, Quaternion.identity);
                }
                else
                {
                    return null;
                }
            }
            
            var animal = animalObj.GetComponent<Animal>();
            if (animal != null)
            {
                animal.Initialize(data, gridPos);
                cell.PlaceAnimal(animal);
            }
            
            return animal;
        }
        
        /// <summary>
        /// Spawns a random animal on an empty cell.
        /// </summary>
        private Animal SpawnRandomAnimal(LevelData levelData)
        {
            var emptyCell = GridManager.Instance?.GetRandomEmptyCell();
            if (emptyCell == null) return null;
            
            // Pick random animal ID
            int animalID = 0;
            if (levelData.AvailableAnimalIDs.Count > 0)
            {
                animalID = levelData.AvailableAnimalIDs[UnityEngine.Random.Range(0, levelData.AvailableAnimalIDs.Count)];
            }
            
            // Pick random tier (lower tiers more common)
            int tier = 1;
            float tierRoll = UnityEngine.Random.value;
            if (tierRoll > 0.9f && levelData.MaxRandomTier >= 3) tier = 3;
            else if (tierRoll > 0.7f && levelData.MaxRandomTier >= 2) tier = 2;
            
            return SpawnAnimalAt(animalID, tier, emptyCell.GridPosition);
        }
        
        #endregion
        
        #region Level Lifecycle
        
        /// <summary>
        /// Starts the level (after intro).
        /// </summary>
        private void StartLevel()
        {
            _levelState = LevelState.Playing;
            _levelStartTime = Time.time;
            
            // Play grid build animation
            GridManager.Instance?.PlayBuildAnimation();
            
            // Enable input
            InputManager.Instance?.EnableInput();
            
            OnLevelStarted?.Invoke(_currentLevel);
            
            Debug.Log($"[LevelManager] Level {_currentLevel.LevelIndex} STARTED!");
            
            // Notify GameManager
            GameManager.Instance?.ChangeState(GameState.Playing);
        }
        
        /// <summary>
        /// Pauses the level.
        /// </summary>
        public void PauseLevel()
        {
            if (_levelState != LevelState.Playing) return;
            
            _levelState = LevelState.Paused;
            Time.timeScale = 0f;
            InputManager.Instance?.DisableInput();
        }
        
        /// <summary>
        /// Resumes the level.
        /// </summary>
        public void ResumeLevel()
        {
            if (_levelState != LevelState.Paused) return;
            
            _levelState = LevelState.Playing;
            Time.timeScale = 1f;
            InputManager.Instance?.EnableInput();
        }
        
        /// <summary>
        /// Records a move being used.
        /// </summary>
        public void UseMoves(int count = 1)
        {
            if (_levelState != LevelState.Playing) return;
            
            _movesUsed += count;
            _movesRemaining = Mathf.Max(0, _currentLevel.MoveLimit - _movesUsed);
            
            OnMoveUsed?.Invoke(_movesUsed, _movesRemaining);
            
            // Check for failure
            if (_movesRemaining <= 0 && !_goalTracker.AllGoalsCompleted)
            {
                FailLevel(FailReason.NoMovesLeft);
            }
        }
        
        /// <summary>
        /// Adds score.
        /// </summary>
        public void AddScore(int amount)
        {
            _currentScore += amount;
            _goalTracker?.TrackScore(_currentScore);
        }
        
        #endregion
        
        #region Level Completion
        
        /// <summary>
        /// Completes the level successfully.
        /// </summary>
        public void CompleteLevel()
        {
            if (_levelState == LevelState.Completed || _levelState == LevelState.Failed)
            {
                return; // Already ended
            }
            
            _levelState = LevelState.Completed;
            InputManager.Instance?.DisableInput();
            
            // Calculate result
            var result = new LevelResult
            {
                LevelIndex = _currentLevel.LevelIndex,
                IsSuccess = true,
                MovesUsed = _movesUsed,
                MovesRemaining = _movesRemaining,
                StarRating = _currentLevel.GetStarRating(_movesRemaining),
                Score = _currentScore,
                Duration = LevelDuration,
                GemsEarned = CalculateGemsEarned()
            };
            
            OnLevelCompleted?.Invoke(result);
            
            // Update GameManager
            GameManager.Instance?.CompleteLevel(result.StarRating);
            
            Debug.Log($"[LevelManager] Level {_currentLevel.LevelIndex} COMPLETED! Stars: {result.StarRating}");
        }
        
        /// <summary>
        /// Fails the level.
        /// </summary>
        public void FailLevel(FailReason reason)
        {
            if (_levelState == LevelState.Completed || _levelState == LevelState.Failed)
            {
                return;
            }
            
            _levelState = LevelState.Failed;
            InputManager.Instance?.DisableInput();
            
            var result = new LevelResult
            {
                LevelIndex = _currentLevel.LevelIndex,
                IsSuccess = false,
                MovesUsed = _movesUsed,
                MovesRemaining = _movesRemaining,
                StarRating = 0,
                Score = _currentScore,
                Duration = LevelDuration,
                FailReason = reason
            };
            
            OnLevelFailed?.Invoke(result);
            
            // Consume life
            GameManager.Instance?.ConsumeLife();
            GameManager.Instance?.FailLevel();
            
            Debug.Log($"[LevelManager] Level {_currentLevel.LevelIndex} FAILED! Reason: {reason}");
        }
        
        /// <summary>
        /// Restarts the current level.
        /// </summary>
        public void RestartLevel()
        {
            if (_currentLevel == null) return;
            
            _goalTracker?.StopTracking();
            ExitLevel();
            
            LoadLevel(_currentLevel);
        }
        
        /// <summary>
        /// Exits the level without completing/failing.
        /// </summary>
        public void ExitLevel()
        {
            _levelState = LevelState.None;
            _goalTracker?.StopTracking();
            GridManager.Instance?.ClearGrid();
            
            Time.timeScale = 1f;
            
            OnLevelExited?.Invoke();
        }
        
        /// <summary>
        /// Loads the next level.
        /// </summary>
        public void LoadNextLevel()
        {
            if (_currentLevel == null) return;
            
            int nextIndex = _currentLevel.LevelIndex + 1;
            
            if (_levelDatabase.HasLevel(nextIndex))
            {
                ExitLevel();
                LoadLevel(nextIndex);
            }
            else
            {
                Debug.Log("[LevelManager] No more levels!");
                // Could show end game / coming soon screen
            }
        }
        
        #endregion
        
        #region Event Handlers
        
        private void HandleGameStateChanged(GameState oldState, GameState newState)
        {
            if (newState == GameState.Paused && _levelState == LevelState.Playing)
            {
                PauseLevel();
            }
            else if (oldState == GameState.Paused && newState == GameState.Playing && _levelState == LevelState.Paused)
            {
                ResumeLevel();
            }
        }
        
        private void HandleMergeComplete(Animal newAnimal, int chainCount)
        {
            if (_levelState != LevelState.Playing) return;
            
            // Use a move
            UseMoves(1);
            
            // Add score
            int scoreValue = newAnimal?.Data?.ScoreValue ?? 100;
            scoreValue *= (1 + chainCount); // Chain bonus
            AddScore(scoreValue);
            
            // Check grid clear goal
            _goalTracker?.CheckGridClear();
        }
        
        private void HandleAllGoalsCompleted()
        {
            CompleteLevel();
        }
        
        #endregion
        
        #region Helpers
        
        /// <summary>
        /// Calculates gems earned for level completion.
        /// </summary>
        private int CalculateGemsEarned()
        {
            if (_currentLevel == null) return 0;
            
            bool isFirstCompletion = GameManager.Instance?.GetLevelStars(_currentLevel.LevelIndex) == 0;
            int stars = _currentLevel.GetStarRating(_movesRemaining);
            
            if (isFirstCompletion)
            {
                return _currentLevel.FirstCompletionGems;
            }
            else
            {
                return _currentLevel.ReplayGemsPerStar * stars;
            }
        }
        
        #endregion
    }
    
    /// <summary>
    /// Current state of the level.
    /// </summary>
    public enum LevelState
    {
        None,
        Loading,
        Ready,
        Playing,
        Paused,
        Completed,
        Failed
    }
    
    /// <summary>
    /// Reason for level failure.
    /// </summary>
    public enum FailReason
    {
        None,
        NoMovesLeft,
        TimedOut,
        PlayerQuit
    }
    
    /// <summary>
    /// Result data for level completion/failure.
    /// </summary>
    [Serializable]
    public struct LevelResult
    {
        public int LevelIndex;
        public bool IsSuccess;
        public int MovesUsed;
        public int MovesRemaining;
        public int StarRating;
        public int Score;
        public float Duration;
        public int GemsEarned;
        public FailReason FailReason;
    }
}
