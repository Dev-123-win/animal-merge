// ============================================================================
// ANIMAL MERGE: ANIMAL DATABASE
// Central repository for all animal data
// AAA-Quality Production Code
// ============================================================================

using System.Collections.Generic;
using UnityEngine;
using AnimalMerge.Core;

namespace AnimalMerge.Merge
{
    /// <summary>
    /// Central database containing all animal data.
    /// Provides lookup methods for animal progression.
    /// </summary>
    [CreateAssetMenu(fileName = "AnimalDatabase", menuName = "AnimalMerge/Animal Database")]
    public class AnimalDatabase : ScriptableObject
    {
        #region Data
        
        [Header("All Animals")]
        [SerializeField] private List<AnimalData> _allAnimals = new List<AnimalData>();
        
        #endregion
        
        #region Cached Lookups
        
        private Dictionary<int, AnimalData> _idLookup;
        private Dictionary<(int id, int tier), AnimalData> _tierLookup;
        private Dictionary<ChapterTheme, List<AnimalData>> _chapterLookup;
        private Dictionary<AnimalRarity, List<AnimalData>> _rarityLookup;
        private bool _isInitialized;
        
        #endregion
        
        #region Initialization
        
        /// <summary>
        /// Initializes lookup dictionaries.
        /// </summary>
        public void Initialize()
        {
            if (_isInitialized) return;
            
            _idLookup = new Dictionary<int, AnimalData>();
            _tierLookup = new Dictionary<(int, int), AnimalData>();
            _chapterLookup = new Dictionary<ChapterTheme, List<AnimalData>>();
            _rarityLookup = new Dictionary<AnimalRarity, List<AnimalData>>();
            
            foreach (var animal in _allAnimals)
            {
                if (animal == null) continue;
                
                // ID lookup
                if (!_idLookup.ContainsKey(animal.AnimalID))
                {
                    _idLookup[animal.AnimalID] = animal;
                }
                
                // Tier lookup
                var tierKey = (animal.AnimalID, animal.Tier);
                _tierLookup[tierKey] = animal;
                
                // Chapter lookup
                if (!_chapterLookup.ContainsKey(animal.Chapter))
                {
                    _chapterLookup[animal.Chapter] = new List<AnimalData>();
                }
                _chapterLookup[animal.Chapter].Add(animal);
                
                // Rarity lookup
                if (!_rarityLookup.ContainsKey(animal.Rarity))
                {
                    _rarityLookup[animal.Rarity] = new List<AnimalData>();
                }
                _rarityLookup[animal.Rarity].Add(animal);
            }
            
            _isInitialized = true;
            Debug.Log($"[AnimalDatabase] Initialized with {_allAnimals.Count} animals.");
        }
        
        private void OnEnable()
        {
            _isInitialized = false;
            Initialize();
        }
        
        #endregion
        
        #region Lookup Methods
        
        /// <summary>
        /// Gets an animal by ID.
        /// </summary>
        public AnimalData GetAnimalByID(int id)
        {
            if (!_isInitialized) Initialize();
            
            if (_idLookup.TryGetValue(id, out AnimalData data))
            {
                return data;
            }
            
            Debug.LogWarning($"[AnimalDatabase] Animal with ID {id} not found.");
            return null;
        }
        
        /// <summary>
        /// Gets an animal by ID and tier.
        /// </summary>
        public AnimalData GetAnimalByTier(int id, int tier)
        {
            if (!_isInitialized) Initialize();
            
            // Clamp tier to max
            tier = Mathf.Clamp(tier, 1, Constants.MAX_ANIMAL_TIER);
            
            if (_tierLookup.TryGetValue((id, tier), out AnimalData data))
            {
                return data;
            }
            
            // If exact tier not found, try to find any tier of this animal
            Debug.LogWarning($"[AnimalDatabase] Animal ID {id} Tier {tier} not found.");
            return null;
        }
        
        /// <summary>
        /// Gets all animals in a chapter.
        /// </summary>
        public List<AnimalData> GetAnimalsByChapter(ChapterTheme chapter)
        {
            if (!_isInitialized) Initialize();
            
            if (_chapterLookup.TryGetValue(chapter, out List<AnimalData> animals))
            {
                return new List<AnimalData>(animals);
            }
            
            return new List<AnimalData>();
        }
        
        /// <summary>
        /// Gets all animals of a rarity.
        /// </summary>
        public List<AnimalData> GetAnimalsByRarity(AnimalRarity rarity)
        {
            if (!_isInitialized) Initialize();
            
            if (_rarityLookup.TryGetValue(rarity, out List<AnimalData> animals))
            {
                return new List<AnimalData>(animals);
            }
            
            return new List<AnimalData>();
        }
        
        /// <summary>
        /// Gets a random animal suitable for a level.
        /// </summary>
        public AnimalData GetRandomAnimalForLevel(int levelIndex, int maxTier = 3)
        {
            if (!_isInitialized) Initialize();
            
            // Filter animals that are:
            // 1. At or below max tier
            // 2. Unlockable at this level
            // 3. Prefer common animals for balance
            
            var candidates = new List<AnimalData>();
            
            foreach (var animal in _allAnimals)
            {
                if (animal.Tier <= maxTier && animal.MinimumLevel <= levelIndex)
                {
                    // Weight common animals more heavily
                    int weight = animal.Rarity == AnimalRarity.Common ? 3 : 1;
                    for (int i = 0; i < weight; i++)
                    {
                        candidates.Add(animal);
                    }
                }
            }
            
            if (candidates.Count == 0)
            {
                Debug.LogWarning($"[AnimalDatabase] No suitable animals found for level {levelIndex}");
                return _allAnimals.Count > 0 ? _allAnimals[0] : null;
            }
            
            return candidates[Random.Range(0, candidates.Count)];
        }
        
        /// <summary>
        /// Gets all tier 1 animals.
        /// </summary>
        public List<AnimalData> GetBaseTierAnimals()
        {
            var result = new List<AnimalData>();
            
            foreach (var animal in _allAnimals)
            {
                if (animal.Tier == 1)
                {
                    result.Add(animal);
                }
            }
            
            return result;
        }
        
        /// <summary>
        /// Gets the next tier animal.
        /// </summary>
        public AnimalData GetNextTier(AnimalData current)
        {
            if (current == null) return null;
            
            if (current.Tier >= Constants.MAX_ANIMAL_TIER)
            {
                return null; // Max tier
            }
            
            return GetAnimalByTier(current.AnimalID, current.Tier + 1);
        }
        
        /// <summary>
        /// Gets the previous tier animal.
        /// </summary>
        public AnimalData GetPreviousTier(AnimalData current)
        {
            if (current == null) return null;
            
            if (current.Tier <= 1)
            {
                return null; // Min tier
            }
            
            return GetAnimalByTier(current.AnimalID, current.Tier - 1);
        }
        
        #endregion
        
        #region Statistics
        
        /// <summary>
        /// Gets total number of animals in database.
        /// </summary>
        public int TotalAnimals => _allAnimals.Count;
        
        /// <summary>
        /// Gets count by rarity.
        /// </summary>
        public int GetCountByRarity(AnimalRarity rarity)
        {
            if (!_isInitialized) Initialize();
            
            if (_rarityLookup.TryGetValue(rarity, out List<AnimalData> animals))
            {
                return animals.Count;
            }
            return 0;
        }
        
        /// <summary>
        /// Gets count by chapter.
        /// </summary>
        public int GetCountByChapter(ChapterTheme chapter)
        {
            if (!_isInitialized) Initialize();
            
            if (_chapterLookup.TryGetValue(chapter, out List<AnimalData> animals))
            {
                return animals.Count;
            }
            return 0;
        }
        
        #endregion
        
        #region Validation
        
#if UNITY_EDITOR
        /// <summary>
        /// Validates the database for completeness.
        /// </summary>
        [ContextMenu("Validate Database")]
        private void ValidateDatabase()
        {
            int issues = 0;
            
            var idSet = new HashSet<int>();
            var tierSet = new HashSet<(int, int)>();
            
            foreach (var animal in _allAnimals)
            {
                if (animal == null)
                {
                    Debug.LogError("[AnimalDatabase] Null animal entry found!");
                    issues++;
                    continue;
                }
                
                // Check for duplicate IDs (within same tier is not allowed)
                var tierKey = (animal.AnimalID, animal.Tier);
                if (tierSet.Contains(tierKey))
                {
                    Debug.LogError($"[AnimalDatabase] Duplicate entry: ID {animal.AnimalID} Tier {animal.Tier}");
                    issues++;
                }
                tierSet.Add(tierKey);
                
                // Check for missing assets
                if (animal.Sprite == null)
                {
                    Debug.LogWarning($"[AnimalDatabase] '{animal.AnimalName}' missing Sprite");
                }
                
                if (animal.Prefab == null)
                {
                    Debug.LogWarning($"[AnimalDatabase] '{animal.AnimalName}' missing Prefab");
                }
            }
            
            if (issues == 0)
            {
                Debug.Log($"[AnimalDatabase] Validation passed! {_allAnimals.Count} animals OK.");
            }
            else
            {
                Debug.LogError($"[AnimalDatabase] Validation found {issues} issues.");
            }
        }
#endif
        
        #endregion
    }
}
