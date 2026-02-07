// ============================================================================
// ANIMAL MERGE: LEVEL DATABASE
// Central repository for all levels
// AAA-Quality Production Code
// ============================================================================

using System.Collections.Generic;
using UnityEngine;
using AnimalMerge.Core;

namespace AnimalMerge.Levels
{
    /// <summary>
    /// Central database containing all level data.
    /// Provides lookup methods for level progression.
    /// </summary>
    [CreateAssetMenu(fileName = "LevelDatabase", menuName = "AnimalMerge/Level Database")]
    public class LevelDatabase : ScriptableObject
    {
        #region Data
        
        [Header("All Levels")]
        [SerializeField] private List<LevelData> _levels = new List<LevelData>();
        
        [Header("Chapters")]
        [SerializeField] private List<ChapterInfo> _chapters = new List<ChapterInfo>();
        
        #endregion
        
        #region Cached Lookups
        
        private Dictionary<int, LevelData> _levelLookup;
        private Dictionary<ChapterTheme, List<LevelData>> _chapterLevelLookup;
        private bool _isInitialized;
        
        #endregion
        
        #region Initialization
        
        /// <summary>
        /// Initializes lookup dictionaries.
        /// </summary>
        public void Initialize()
        {
            if (_isInitialized) return;
            
            _levelLookup = new Dictionary<int, LevelData>();
            _chapterLevelLookup = new Dictionary<ChapterTheme, List<LevelData>>();
            
            foreach (var level in _levels)
            {
                if (level == null) continue;
                
                // Index lookup
                if (!_levelLookup.ContainsKey(level.LevelIndex))
                {
                    _levelLookup[level.LevelIndex] = level;
                }
                else
                {
                    Debug.LogWarning($"[LevelDatabase] Duplicate level index: {level.LevelIndex}");
                }
                
                // Chapter lookup
                if (!_chapterLevelLookup.ContainsKey(level.Chapter))
                {
                    _chapterLevelLookup[level.Chapter] = new List<LevelData>();
                }
                _chapterLevelLookup[level.Chapter].Add(level);
            }
            
            _isInitialized = true;
            Debug.Log($"[LevelDatabase] Initialized with {_levels.Count} levels.");
        }
        
        private void OnEnable()
        {
            _isInitialized = false;
            Initialize();
        }
        
        #endregion
        
        #region Level Lookup
        
        /// <summary>
        /// Gets a level by index.
        /// </summary>
        public LevelData GetLevel(int index)
        {
            if (!_isInitialized) Initialize();
            
            if (_levelLookup.TryGetValue(index, out LevelData level))
            {
                return level;
            }
            
            Debug.LogWarning($"[LevelDatabase] Level {index} not found.");
            return null;
        }
        
        /// <summary>
        /// Checks if a level exists.
        /// </summary>
        public bool HasLevel(int index)
        {
            if (!_isInitialized) Initialize();
            return _levelLookup.ContainsKey(index);
        }
        
        /// <summary>
        /// Gets all levels in a chapter.
        /// </summary>
        public List<LevelData> GetLevelsByChapter(ChapterTheme chapter)
        {
            if (!_isInitialized) Initialize();
            
            if (_chapterLevelLookup.TryGetValue(chapter, out List<LevelData> levels))
            {
                return new List<LevelData>(levels);
            }
            
            return new List<LevelData>();
        }
        
        /// <summary>
        /// Gets all boss levels.
        /// </summary>
        public List<LevelData> GetBossLevels()
        {
            var result = new List<LevelData>();
            
            foreach (var level in _levels)
            {
                if (level.IsBossLevel)
                {
                    result.Add(level);
                }
            }
            
            return result;
        }
        
        /// <summary>
        /// Gets total number of levels.
        /// </summary>
        public int TotalLevels => _levels.Count;
        
        /// <summary>
        /// Gets the first level index.
        /// </summary>
        public int FirstLevelIndex => _levels.Count > 0 ? _levels[0].LevelIndex : 1;
        
        /// <summary>
        /// Gets the last level index.
        /// </summary>
        public int LastLevelIndex => _levels.Count > 0 ? _levels[_levels.Count - 1].LevelIndex : 1;
        
        #endregion
        
        #region Chapter Lookup
        
        /// <summary>
        /// Gets chapter info.
        /// </summary>
        public ChapterInfo GetChapterInfo(ChapterTheme chapter)
        {
            foreach (var info in _chapters)
            {
                if (info.Theme == chapter)
                {
                    return info;
                }
            }
            
            return null;
        }
        
        /// <summary>
        /// Gets the chapter for a level index.
        /// </summary>
        public ChapterTheme GetChapterForLevel(int levelIndex)
        {
            var level = GetLevel(levelIndex);
            return level?.Chapter ?? ChapterTheme.Forest;
        }
        
        /// <summary>
        /// Gets all chapters.
        /// </summary>
        public List<ChapterInfo> GetAllChapters()
        {
            return new List<ChapterInfo>(_chapters);
        }
        
        /// <summary>
        /// Gets the first level of a chapter.
        /// </summary>
        public LevelData GetFirstLevelOfChapter(ChapterTheme chapter)
        {
            var levels = GetLevelsByChapter(chapter);
            if (levels.Count > 0)
            {
                levels.Sort((a, b) => a.LevelIndex.CompareTo(b.LevelIndex));
                return levels[0];
            }
            return null;
        }
        
        #endregion
        
        #region Progression Queries
        
        /// <summary>
        /// Gets the next level after an index.
        /// </summary>
        public LevelData GetNextLevel(int currentIndex)
        {
            return GetLevel(currentIndex + 1);
        }
        
        /// <summary>
        /// Gets the previous level before an index.
        /// </summary>
        public LevelData GetPreviousLevel(int currentIndex)
        {
            if (currentIndex <= FirstLevelIndex) return null;
            return GetLevel(currentIndex - 1);
        }
        
        /// <summary>
        /// Gets levels within a range.
        /// </summary>
        public List<LevelData> GetLevelsInRange(int startIndex, int endIndex)
        {
            var result = new List<LevelData>();
            
            for (int i = startIndex; i <= endIndex; i++)
            {
                var level = GetLevel(i);
                if (level != null)
                {
                    result.Add(level);
                }
            }
            
            return result;
        }
        
        /// <summary>
        /// Gets completion percentage for a chapter based on stars.
        /// </summary>
        public float GetChapterCompletionPercentage(ChapterTheme chapter, Dictionary<int, int> starRecords)
        {
            var levels = GetLevelsByChapter(chapter);
            if (levels.Count == 0) return 0f;
            
            int totalPossibleStars = levels.Count * 3;
            int earnedStars = 0;
            
            foreach (var level in levels)
            {
                if (starRecords.TryGetValue(level.LevelIndex, out int stars))
                {
                    earnedStars += stars;
                }
            }
            
            return (float)earnedStars / totalPossibleStars;
        }
        
        #endregion
        
        #region Validation
        
#if UNITY_EDITOR
        /// <summary>
        /// Validates the database for integrity.
        /// </summary>
        [ContextMenu("Validate Database")]
        private void ValidateDatabase()
        {
            int issues = 0;
            var indexSet = new HashSet<int>();
            
            foreach (var level in _levels)
            {
                if (level == null)
                {
                    Debug.LogError("[LevelDatabase] Null level entry found!");
                    issues++;
                    continue;
                }
                
                // Check for duplicate indices
                if (indexSet.Contains(level.LevelIndex))
                {
                    Debug.LogError($"[LevelDatabase] Duplicate level index: {level.LevelIndex}");
                    issues++;
                }
                indexSet.Add(level.LevelIndex);
                
                // Check for valid goals
                if (level.Goals.Count == 0)
                {
                    Debug.LogWarning($"[LevelDatabase] Level {level.LevelIndex} has no goals.");
                }
                
                // Check for valid move limit
                if (level.MoveLimit <= 0)
                {
                    Debug.LogWarning($"[LevelDatabase] Level {level.LevelIndex} has invalid move limit.");
                }
            }
            
            // Check for missing level indices
            var sortedIndices = new List<int>(indexSet);
            sortedIndices.Sort();
            
            for (int i = 1; i < sortedIndices.Count; i++)
            {
                if (sortedIndices[i] != sortedIndices[i - 1] + 1)
                {
                    Debug.LogWarning($"[LevelDatabase] Gap in level indices between {sortedIndices[i - 1]} and {sortedIndices[i]}");
                }
            }
            
            if (issues == 0)
            {
                Debug.Log($"[LevelDatabase] Validation passed! {_levels.Count} levels OK.");
            }
            else
            {
                Debug.LogError($"[LevelDatabase] Validation found {issues} issues.");
            }
        }
        
        /// <summary>
        /// Sorts levels by index.
        /// </summary>
        [ContextMenu("Sort By Index")]
        private void SortByIndex()
        {
            _levels.Sort((a, b) => a.LevelIndex.CompareTo(b.LevelIndex));
            Debug.Log("[LevelDatabase] Levels sorted by index.");
        }
#endif
        
        #endregion
    }
    
    /// <summary>
    /// Information about a chapter.
    /// </summary>
    [System.Serializable]
    public class ChapterInfo
    {
        [Tooltip("Chapter theme")]
        public ChapterTheme Theme;
        
        [Tooltip("Display name")]
        public string DisplayName;
        
        [Tooltip("Description")]
        [TextArea(2, 4)]
        public string Description;
        
        [Tooltip("Chapter icon")]
        public Sprite Icon;
        
        [Tooltip("Chapter background")]
        public Sprite Background;
        
        [Tooltip("Music for this chapter")]
        public AudioClip Music;
        
        [Tooltip("Ambient color tint")]
        public Color AmbientColor = Color.white;
        
        [Tooltip("First level index in this chapter")]
        public int StartLevelIndex;
        
        [Tooltip("Last level index in this chapter")]
        public int EndLevelIndex;
        
        [Tooltip("Is this chapter unlocked by default")]
        public bool UnlockedByDefault;
        
        /// <summary>
        /// Gets level count for this chapter.
        /// </summary>
        public int LevelCount => EndLevelIndex - StartLevelIndex + 1;
    }
}
