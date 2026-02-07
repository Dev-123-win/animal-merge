// ============================================================================
// ANIMAL MERGE: LEVEL DATA (ScriptableObject)
// Configuration data for individual levels
// AAA-Quality Production Code
// ============================================================================

using System;
using System.Collections.Generic;
using UnityEngine;
using AnimalMerge.Core;

namespace AnimalMerge.Levels
{
    /// <summary>
    /// ScriptableObject defining all properties for a single level.
    /// Create instances via Assets > Create > AnimalMerge > Level Data
    /// </summary>
    [CreateAssetMenu(fileName = "Level_001", menuName = "AnimalMerge/Level Data")]
    public class LevelData : ScriptableObject
    {
        #region Identity
        
        [Header("Level Identity")]
        [Tooltip("Unique level index (1-based)")]
        public int LevelIndex = 1;
        
        [Tooltip("Display name for special levels")]
        public string DisplayName;
        
        [Tooltip("Chapter this level belongs to")]
        public ChapterTheme Chapter = ChapterTheme.Forest;
        
        [Tooltip("Is this a boss/special level")]
        public bool IsBossLevel;
        
        #endregion
        
        #region Grid Configuration
        
        [Header("Grid Settings")]
        [Tooltip("Grid width (columns)")]
        [Range(3, 9)]
        public int GridWidth = Constants.DEFAULT_GRID_WIDTH;
        
        [Tooltip("Grid height (rows)")]
        [Range(4, 12)]
        public int GridHeight = Constants.DEFAULT_GRID_HEIGHT;
        
        [Tooltip("Positions that are blocked")]
        public List<Vector2Int> BlockedPositions = new List<Vector2Int>();
        
        #endregion
        
        #region Move Limit
        
        [Header("Move Limit")]
        [Tooltip("Total moves allowed")]
        public int MoveLimit = 20;
        
        [Tooltip("Moves for 3 stars")]
        public int ThreeStarMoves = 5;
        
        [Tooltip("Moves for 2 stars")]
        public int TwoStarMoves = 10;
        
        #endregion
        
        #region Goals
        
        [Header("Level Goals")]
        [Tooltip("All goals that must be completed")]
        public List<LevelGoal> Goals = new List<LevelGoal>();
        
        #endregion
        
        #region Starting Animals
        
        [Header("Starting Configuration")]
        [Tooltip("Pre-placed animals at specific positions")]
        public List<StartingAnimal> StartingAnimals = new List<StartingAnimal>();
        
        [Tooltip("Number of random animals to spawn")]
        public int RandomAnimalCount = 10;
        
        [Tooltip("Animal IDs available for random spawning")]
        public List<int> AvailableAnimalIDs = new List<int>();
        
        [Tooltip("Maximum tier for randomly spawned animals")]
        [Range(1, 4)]
        public int MaxRandomTier = 2;
        
        #endregion
        
        #region Difficulty
        
        [Header("Difficulty")]
        [Tooltip("Initial difficulty rating (affects algorithm tuning)")]
        [Range(0f, 1f)]
        public float DifficultyRating = 0.3f;
        
        [Tooltip("Probability of spawning matching animals nearby")]
        [Range(0f, 1f)]
        public float MatchProbability = 0.6f;
        
        [Tooltip("Uses procedural generation (vs hand-crafted)")]
        public bool IsProcedural = true;
        
        #endregion
        
        #region Powerups
        
        [Header("Powerups")]
        [Tooltip("Powerups available for this level")]
        public List<PowerupType> AvailablePowerups = new List<PowerupType>
        {
            PowerupType.Hammer,
            PowerupType.Shuffle,
            PowerupType.Undo
        };
        
        #endregion
        
        #region Rewards
        
        [Header("Rewards")]
        [Tooltip("Gems awarded on first completion")]
        public int FirstCompletionGems = 25;
        
        [Tooltip("Gems for replay (per star)")]
        public int ReplayGemsPerStar = 5;
        
        [Tooltip("Unlocks a new animal on completion")]
        public int UnlocksAnimalID = -1;
        
        #endregion
        
        #region Visuals
        
        [Header("Visual Theme")]
        [Tooltip("Background sprite for this level")]
        // MARK: Asset needed - Backgrounds/[Chapter]_[Index].png
        public Sprite BackgroundSprite;
        
        [Tooltip("Override ambient color")]
        public Color AmbientColor = Color.white;
        
        [Tooltip("Custom music track (null = chapter default)")]
        public AudioClip CustomMusic;
        
        #endregion
        
        #region Tutorial
        
        [Header("Tutorial")]
        [Tooltip("Show tutorial for this level")]
        public bool HasTutorial;
        
        [Tooltip("Tutorial dialogue key")]
        public string TutorialKey;
        
        #endregion
        
        #region Helper Properties
        
        /// <summary>
        /// Total number of cells in the grid.
        /// </summary>
        public int TotalCells => GridWidth * GridHeight - BlockedPositions.Count;
        
        /// <summary>
        /// Returns true if level has move limit.
        /// </summary>
        public bool HasMoveLimit => MoveLimit > 0;
        
        /// <summary>
        /// Gets star count based on remaining moves.
        /// </summary>
        public int GetStarRating(int movesRemaining)
        {
            if (movesRemaining >= ThreeStarMoves) return 3;
            if (movesRemaining >= TwoStarMoves) return 2;
            return 1;
        }
        
        /// <summary>
        /// Gets display name with fallback.
        /// </summary>
        public string GetDisplayName()
        {
            if (!string.IsNullOrEmpty(DisplayName))
            {
                return DisplayName;
            }
            return $"Level {LevelIndex}";
        }
        
        #endregion
        
        #region Validation
        
#if UNITY_EDITOR
        private void OnValidate()
        {
            // Auto-calculate move limits based on index
            if (MoveLimit <= 0)
            {
                MoveLimit = Constants.GetMovesForLevel(LevelIndex);
            }
            
            // Ensure star thresholds are valid
            ThreeStarMoves = Mathf.Max(1, ThreeStarMoves);
            TwoStarMoves = Mathf.Max(ThreeStarMoves + 1, TwoStarMoves);
            
            // Validate blocked positions are within grid
            for (int i = BlockedPositions.Count - 1; i >= 0; i--)
            {
                var pos = BlockedPositions[i];
                if (pos.x < 0 || pos.x >= GridWidth || pos.y < 0 || pos.y >= GridHeight)
                {
                    Debug.LogWarning($"[LevelData] Removing invalid blocked position: {pos}");
                    BlockedPositions.RemoveAt(i);
                }
            }
            
            // Validate starting animals positions
            for (int i = StartingAnimals.Count - 1; i >= 0; i--)
            {
                var sa = StartingAnimals[i];
                if (sa.Position.x < 0 || sa.Position.x >= GridWidth || 
                    sa.Position.y < 0 || sa.Position.y >= GridHeight)
                {
                    Debug.LogWarning($"[LevelData] Starting animal at invalid position: {sa.Position}");
                }
            }
        }
#endif
        
        #endregion
    }
    
    /// <summary>
    /// Defines a goal for level completion.
    /// </summary>
    [Serializable]
    public class LevelGoal
    {
        [Tooltip("Type of goal")]
        public GoalType Type = GoalType.CollectAnimal;
        
        [Tooltip("Target animal ID (for animal-based goals)")]
        public int TargetAnimalID;
        
        [Tooltip("Target tier (for tier-based goals)")]
        public int TargetTier = 1;
        
        [Tooltip("Required count")]
        public int RequiredCount = 5;
        
        [Tooltip("Display icon override")]
        public Sprite Icon;
        
        /// <summary>
        /// Gets the goal description.
        /// </summary>
        public string GetDescription()
        {
            return Type switch
            {
                GoalType.CollectAnimal => $"Collect {RequiredCount} animals",
                GoalType.ReachTier => $"Reach Tier {TargetTier}",
                GoalType.MergeCount => $"Merge {RequiredCount} times",
                GoalType.ChainReaction => $"Create {RequiredCount} chain reactions",
                GoalType.ClearGrid => "Clear the grid",
                GoalType.ScoreTarget => $"Score {RequiredCount} points",
                _ => "Complete the goal"
            };
        }
    }
    
    /// <summary>
    /// Defines a pre-placed animal for level start.
    /// </summary>
    [Serializable]
    public class StartingAnimal
    {
        [Tooltip("Grid position")]
        public Vector2Int Position;
        
        [Tooltip("Animal ID to spawn")]
        public int AnimalID;
        
        [Tooltip("Animal tier")]
        public int Tier = 1;
        
        [Tooltip("Is this animal locked in place")]
        public bool IsLocked;
    }
}
