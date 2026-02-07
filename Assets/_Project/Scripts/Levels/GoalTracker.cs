// ============================================================================
// ANIMAL MERGE: GOAL TRACKER
// Tracks and validates level goal completion
// AAA-Quality Production Code
// ============================================================================

using System;
using System.Collections.Generic;
using UnityEngine;
using AnimalMerge.Core;
using AnimalMerge.Merge;

namespace AnimalMerge.Levels
{
    /// <summary>
    /// Tracks progress toward level goals.
    /// Fires events when goals are completed.
    /// </summary>
    public class GoalTracker : MonoBehaviour
    {
        #region Events
        
        /// <summary>Fired when any goal progresses.</summary>
        public event Action<int, int, int> OnGoalProgress; // goalIndex, current, required
        
        /// <summary>Fired when a single goal is completed.</summary>
        public event Action<int> OnGoalCompleted; // goalIndex
        
        /// <summary>Fired when ALL goals are completed.</summary>
        public event Action OnAllGoalsCompleted;
        
        #endregion
        
        #region State
        
        [Header("Current Goals")]
        [SerializeField] private List<GoalState> _goalStates = new List<GoalState>();
        
        [Header("Status")]
        [SerializeField] private bool _isTracking;
        [SerializeField] private int _completedGoalCount;
        
        private LevelData _currentLevelData;
        
        #endregion
        
        #region Properties
        
        /// <summary>
        /// Returns true if all goals are completed.
        /// </summary>
        public bool AllGoalsCompleted => _completedGoalCount >= _goalStates.Count && _goalStates.Count > 0;
        
        /// <summary>
        /// Gets the current goal states.
        /// </summary>
        public IReadOnlyList<GoalState> GoalStates => _goalStates;
        
        /// <summary>
        /// Gets goal completion percentage (0-1).
        /// </summary>
        public float CompletionPercentage
        {
            get
            {
                if (_goalStates.Count == 0) return 0f;
                
                float total = 0f;
                foreach (var state in _goalStates)
                {
                    total += Mathf.Clamp01((float)state.CurrentCount / state.RequiredCount);
                }
                return total / _goalStates.Count;
            }
        }
        
        #endregion
        
        #region Initialization
        
        /// <summary>
        /// Initializes tracking for a level.
        /// </summary>
        public void Initialize(LevelData levelData)
        {
            if (levelData == null)
            {
                Debug.LogError("[GoalTracker] Cannot initialize with null level data!");
                return;
            }
            
            _currentLevelData = levelData;
            _goalStates.Clear();
            _completedGoalCount = 0;
            
            // Create state for each goal
            foreach (var goal in levelData.Goals)
            {
                _goalStates.Add(new GoalState
                {
                    Goal = goal,
                    CurrentCount = 0,
                    RequiredCount = goal.RequiredCount,
                    IsCompleted = false
                });
            }
            
            // Subscribe to events
            SubscribeToEvents();
            
            _isTracking = true;
            
            Debug.Log($"[GoalTracker] Initialized with {_goalStates.Count} goals.");
        }
        
        /// <summary>
        /// Stops tracking and cleans up.
        /// </summary>
        public void StopTracking()
        {
            UnsubscribeFromEvents();
            _isTracking = false;
        }
        
        #endregion
        
        #region Event Subscriptions
        
        private void SubscribeToEvents()
        {
            // Subscribe to merge events
            if (MergeController.Instance != null)
            {
                MergeController.Instance.OnMergeComplete += HandleMergeComplete;
                MergeController.Instance.OnChainReaction += HandleChainReaction;
            }
        }
        
        private void UnsubscribeFromEvents()
        {
            if (MergeController.Instance != null)
            {
                MergeController.Instance.OnMergeComplete -= HandleMergeComplete;
                MergeController.Instance.OnChainReaction -= HandleChainReaction;
            }
        }
        
        private void OnDestroy()
        {
            UnsubscribeFromEvents();
        }
        
        #endregion
        
        #region Event Handlers
        
        /// <summary>
        /// Handles merge completion for goal tracking.
        /// </summary>
        private void HandleMergeComplete(Animal newAnimal, int chainCount)
        {
            if (!_isTracking || newAnimal == null) return;
            
            for (int i = 0; i < _goalStates.Count; i++)
            {
                var state = _goalStates[i];
                if (state.IsCompleted) continue;
                
                bool progressed = false;
                
                switch (state.Goal.Type)
                {
                    case GoalType.CollectAnimal:
                        // Any merge counts toward collection
                        progressed = true;
                        break;
                        
                    case GoalType.ReachTier:
                        // Check if new animal reached target tier
                        if (newAnimal.GetTier() >= state.Goal.TargetTier)
                        {
                            progressed = true;
                        }
                        break;
                        
                    case GoalType.MergeCount:
                        // Any merge counts
                        progressed = true;
                        break;
                        
                    case GoalType.ScoreTarget:
                        // Score is tracked separately
                        break;
                }
                
                if (progressed)
                {
                    IncrementGoal(i);
                }
            }
        }
        
        /// <summary>
        /// Handles chain reaction for goal tracking.
        /// </summary>
        private void HandleChainReaction(int chainCount)
        {
            if (!_isTracking) return;
            
            for (int i = 0; i < _goalStates.Count; i++)
            {
                var state = _goalStates[i];
                if (state.IsCompleted) continue;
                
                if (state.Goal.Type == GoalType.ChainReaction)
                {
                    IncrementGoal(i);
                }
            }
        }
        
        #endregion
        
        #region Goal Progress
        
        /// <summary>
        /// Increments a goal's progress.
        /// </summary>
        public void IncrementGoal(int goalIndex, int amount = 1)
        {
            if (goalIndex < 0 || goalIndex >= _goalStates.Count) return;
            
            var state = _goalStates[goalIndex];
            if (state.IsCompleted) return;
            
            state.CurrentCount = Mathf.Min(state.CurrentCount + amount, state.RequiredCount);
            _goalStates[goalIndex] = state;
            
            OnGoalProgress?.Invoke(goalIndex, state.CurrentCount, state.RequiredCount);
            
            // Check completion
            if (state.CurrentCount >= state.RequiredCount)
            {
                CompleteGoal(goalIndex);
            }
        }
        
        /// <summary>
        /// Sets a goal's progress directly.
        /// </summary>
        public void SetGoalProgress(int goalIndex, int count)
        {
            if (goalIndex < 0 || goalIndex >= _goalStates.Count) return;
            
            var state = _goalStates[goalIndex];
            if (state.IsCompleted) return;
            
            state.CurrentCount = Mathf.Clamp(count, 0, state.RequiredCount);
            _goalStates[goalIndex] = state;
            
            OnGoalProgress?.Invoke(goalIndex, state.CurrentCount, state.RequiredCount);
            
            if (state.CurrentCount >= state.RequiredCount)
            {
                CompleteGoal(goalIndex);
            }
        }
        
        /// <summary>
        /// Marks a goal as completed.
        /// </summary>
        private void CompleteGoal(int goalIndex)
        {
            if (goalIndex < 0 || goalIndex >= _goalStates.Count) return;
            
            var state = _goalStates[goalIndex];
            if (state.IsCompleted) return;
            
            state.IsCompleted = true;
            state.CurrentCount = state.RequiredCount;
            _goalStates[goalIndex] = state;
            
            _completedGoalCount++;
            
            OnGoalCompleted?.Invoke(goalIndex);
            
            Debug.Log($"[GoalTracker] Goal {goalIndex} completed! ({_completedGoalCount}/{_goalStates.Count})");
            
            // Check if ALL goals are complete
            if (AllGoalsCompleted)
            {
                OnAllGoalsCompleted?.Invoke();
                Debug.Log("[GoalTracker] ALL GOALS COMPLETED!");
            }
        }
        
        #endregion
        
        #region Special Goal Tracking
        
        /// <summary>
        /// Call when an animal is collected (special goal type).
        /// </summary>
        public void TrackAnimalCollected(int animalID, int tier)
        {
            if (!_isTracking) return;
            
            for (int i = 0; i < _goalStates.Count; i++)
            {
                var state = _goalStates[i];
                if (state.IsCompleted) continue;
                
                if (state.Goal.Type == GoalType.CollectAnimal &&
                    (state.Goal.TargetAnimalID == -1 || state.Goal.TargetAnimalID == animalID))
                {
                    IncrementGoal(i);
                }
            }
        }
        
        /// <summary>
        /// Call when score is updated.
        /// </summary>
        public void TrackScore(int totalScore)
        {
            if (!_isTracking) return;
            
            for (int i = 0; i < _goalStates.Count; i++)
            {
                var state = _goalStates[i];
                if (state.IsCompleted) continue;
                
                if (state.Goal.Type == GoalType.ScoreTarget)
                {
                    SetGoalProgress(i, totalScore);
                }
            }
        }
        
        /// <summary>
        /// Check if grid is clear (special goal type).
        /// </summary>
        public void CheckGridClear()
        {
            if (!_isTracking) return;
            
            var occupiedCells = GridManager.Instance?.GetAllOccupiedCells();
            bool gridIsClear = occupiedCells == null || occupiedCells.Count == 0;
            
            if (gridIsClear)
            {
                for (int i = 0; i < _goalStates.Count; i++)
                {
                    var state = _goalStates[i];
                    if (state.IsCompleted) continue;
                    
                    if (state.Goal.Type == GoalType.ClearGrid)
                    {
                        SetGoalProgress(i, 1);
                    }
                }
            }
        }
        
        #endregion
        
        #region Queries
        
        /// <summary>
        /// Gets the state of a specific goal.
        /// </summary>
        public GoalState GetGoalState(int index)
        {
            if (index < 0 || index >= _goalStates.Count)
            {
                return default;
            }
            return _goalStates[index];
        }
        
        /// <summary>
        /// Gets progress text for a goal.
        /// </summary>
        public string GetGoalProgressText(int index)
        {
            if (index < 0 || index >= _goalStates.Count) return "";
            
            var state = _goalStates[index];
            return $"{state.CurrentCount}/{state.RequiredCount}";
        }
        
        #endregion
    }
    
    /// <summary>
    /// Runtime state for a goal.
    /// </summary>
    [Serializable]
    public struct GoalState
    {
        public LevelGoal Goal;
        public int CurrentCount;
        public int RequiredCount;
        public bool IsCompleted;
        
        public float Progress => RequiredCount > 0 ? (float)CurrentCount / RequiredCount : 0f;
    }
}
