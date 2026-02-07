// ============================================================================
// ANIMAL MERGE: PROGRESSION - COLLECTION MANAGER
// Implements GDD Section 7.1: The Collection Book
// ============================================================================

using System;
using System.Collections.Generic;
using UnityEngine;
using AnimalMerge.Core;
using AnimalMerge.Merge;

namespace AnimalMerge.Progression
{
    /// <summary>
    /// Manages the player's animal collection.
    /// Implements Zeigarnik effect: showing "84% complete" creates psychological urge to complete.
    /// </summary>
    public class CollectionManager : MonoBehaviour
    {
        public static CollectionManager Instance { get; private set; }
        
        [Header("References")]
        [SerializeField] private AnimalDatabase _animalDatabase;
        
        [Header("Collection Data")]
        [SerializeField] private HashSet<int> _unlockedAnimals = new HashSet<int>();
        [SerializeField] private Dictionary<int, int> _animalMergeCount = new Dictionary<int, int>();
        [SerializeField] private Dictionary<int, DateTime> _firstUnlockTime = new Dictionary<int, DateTime>();
        
        // Events
        public event Action<AnimalData> OnAnimalUnlocked;
        public event Action<AnimalData, int> OnAnimalMerged;
        public event Action<float> OnCollectionProgressChanged;
        public event Action<int> OnMilestoneReached;
        
        // Properties
        public int TotalAnimals => _animalDatabase?.AllAnimals?.Count ?? 0;
        public int UnlockedCount => _unlockedAnimals.Count;
        public float CompletionPercentage => TotalAnimals > 0 ? (float)UnlockedCount / TotalAnimals * 100f : 0f;
        public bool IsCollectionComplete => UnlockedCount >= TotalAnimals;
        
        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            
            LoadCollection();
            SubscribeToEvents();
        }
        
        private void OnDestroy()
        {
            UnsubscribeFromEvents();
        }
        
        #region Event Subscriptions
        
        private void SubscribeToEvents()
        {
            if (MergeController.Instance != null)
            {
                MergeController.Instance.OnMergeComplete += HandleMergeComplete;
            }
        }
        
        private void UnsubscribeFromEvents()
        {
            if (MergeController.Instance != null)
            {
                MergeController.Instance.OnMergeComplete -= HandleMergeComplete;
            }
        }
        
        private void HandleMergeComplete(AnimalData resultAnimal, int mergeCount)
        {
            if (resultAnimal == null) return;
            
            // Track merge count
            TrackAnimalMerge(resultAnimal.AnimalID);
            
            // Check for new unlock
            if (!IsAnimalUnlocked(resultAnimal.AnimalID))
            {
                UnlockAnimal(resultAnimal);
            }
        }
        
        #endregion
        
        #region Collection Management
        
        /// <summary>
        /// Check if an animal has been unlocked.
        /// </summary>
        public bool IsAnimalUnlocked(int animalId)
        {
            return _unlockedAnimals.Contains(animalId);
        }
        
        /// <summary>
        /// Unlock a new animal for the collection.
        /// </summary>
        public void UnlockAnimal(AnimalData animal)
        {
            if (animal == null) return;
            if (_unlockedAnimals.Contains(animal.AnimalID)) return;
            
            _unlockedAnimals.Add(animal.AnimalID);
            _firstUnlockTime[animal.AnimalID] = DateTime.Now;
            
            OnAnimalUnlocked?.Invoke(animal);
            OnCollectionProgressChanged?.Invoke(CompletionPercentage);
            
            // Check milestones
            CheckMilestones();
            
            // Save
            SaveCollection();
            
            Debug.Log($"[Collection] Unlocked: {animal.AnimalName} ({UnlockedCount}/{TotalAnimals})");
        }
        
        /// <summary>
        /// Track merge count for an animal.
        /// </summary>
        private void TrackAnimalMerge(int animalId)
        {
            if (!_animalMergeCount.ContainsKey(animalId))
            {
                _animalMergeCount[animalId] = 0;
            }
            
            _animalMergeCount[animalId]++;
            
            var animal = _animalDatabase?.GetAnimalByID(animalId);
            if (animal != null)
            {
                OnAnimalMerged?.Invoke(animal, _animalMergeCount[animalId]);
            }
        }
        
        /// <summary>
        /// Get merge count for an animal.
        /// </summary>
        public int GetMergeCount(int animalId)
        {
            return _animalMergeCount.TryGetValue(animalId, out int count) ? count : 0;
        }
        
        /// <summary>
        /// Get first unlock time for an animal.
        /// </summary>
        public DateTime? GetUnlockTime(int animalId)
        {
            return _firstUnlockTime.TryGetValue(animalId, out DateTime time) ? time : null;
        }
        
        /// <summary>
        /// Get all unlocked animals.
        /// </summary>
        public List<AnimalData> GetUnlockedAnimals()
        {
            List<AnimalData> result = new List<AnimalData>();
            
            foreach (int id in _unlockedAnimals)
            {
                var animal = _animalDatabase?.GetAnimalByID(id);
                if (animal != null)
                {
                    result.Add(animal);
                }
            }
            
            return result;
        }
        
        /// <summary>
        /// Get all locked animals (creates anticipation/desire).
        /// </summary>
        public List<AnimalData> GetLockedAnimals()
        {
            List<AnimalData> result = new List<AnimalData>();
            
            if (_animalDatabase?.AllAnimals == null) return result;
            
            foreach (var animal in _animalDatabase.AllAnimals)
            {
                if (!_unlockedAnimals.Contains(animal.AnimalID))
                {
                    result.Add(animal);
                }
            }
            
            return result;
        }
        
        /// <summary>
        /// Get the next animal the player might unlock.
        /// Used for "You're ONE MERGE away from..." psychology.
        /// </summary>
        public AnimalData GetNextUnlockableAnimal()
        {
            if (_animalDatabase?.AllAnimals == null) return null;
            
            foreach (var animal in _animalDatabase.AllAnimals)
            {
                if (!_unlockedAnimals.Contains(animal.AnimalID))
                {
                    return animal;
                }
            }
            
            return null;
        }
        
        /// <summary>
        /// Get progress toward next rarity tier.
        /// </summary>
        public (AnimalRarity rarity, int unlocked, int total) GetRarityProgress()
        {
            var allAnimals = _animalDatabase?.AllAnimals;
            if (allAnimals == null) return (AnimalRarity.Common, 0, 0);
            
            foreach (AnimalRarity rarity in Enum.GetValues(typeof(AnimalRarity)))
            {
                int total = 0;
                int unlocked = 0;
                
                foreach (var animal in allAnimals)
                {
                    if (animal.Rarity == rarity)
                    {
                        total++;
                        if (_unlockedAnimals.Contains(animal.AnimalID))
                        {
                            unlocked++;
                        }
                    }
                }
                
                if (unlocked < total)
                {
                    return (rarity, unlocked, total);
                }
            }
            
            return (AnimalRarity.Legendary, UnlockedCount, TotalAnimals);
        }
        
        #endregion
        
        #region Milestones & Rewards
        
        private static readonly int[] Milestones = { 10, 25, 50, 75, 100 };
        private HashSet<int> _claimedMilestones = new HashSet<int>();
        
        private void CheckMilestones()
        {
            int percentComplete = Mathf.RoundToInt(CompletionPercentage);
            
            foreach (int milestone in Milestones)
            {
                if (percentComplete >= milestone && !_claimedMilestones.Contains(milestone))
                {
                    _claimedMilestones.Add(milestone);
                    OnMilestoneReached?.Invoke(milestone);
                    GrantMilestoneReward(milestone);
                }
            }
        }
        
        private void GrantMilestoneReward(int milestone)
        {
            int gemReward = milestone switch
            {
                10 => 50,
                25 => 100,
                50 => 250,
                75 => 500,
                100 => 1000,
                _ => 0
            };
            
            if (gemReward > 0)
            {
                GameManager.Instance?.AddGems(gemReward);
                Debug.Log($"[Collection] Milestone {milestone}% reached! Awarded {gemReward} gems.");
            }
        }
        
        /// <summary>
        /// Get gems reward for completing a percentage.
        /// </summary>
        public int GetMilestoneReward(int percentage)
        {
            return percentage switch
            {
                10 => 50,
                25 => 100,
                50 => 250,
                75 => 500,
                100 => 1000,
                _ => 0
            };
        }
        
        /// <summary>
        /// Check if a milestone has been claimed.
        /// </summary>
        public bool IsMilestoneClaimed(int percentage)
        {
            return _claimedMilestones.Contains(percentage);
        }
        
        #endregion
        
        #region Persistence
        
        private void SaveCollection()
        {
            if (SaveSystem.Instance == null) return;
            
            var data = SaveSystem.Instance.CurrentData;
            if (data == null) return;
            
            data.unlockedAnimals = new List<int>(_unlockedAnimals);
            
            SaveSystem.Instance.Save(data);
        }
        
        private void LoadCollection()
        {
            if (SaveSystem.Instance == null) return;
            
            var data = SaveSystem.Instance.Load();
            if (data?.unlockedAnimals != null)
            {
                _unlockedAnimals = new HashSet<int>(data.unlockedAnimals);
            }
            
            // Set unlocked milestones based on current progress
            UpdateClaimedMilestones();
        }
        
        private void UpdateClaimedMilestones()
        {
            int percentComplete = Mathf.RoundToInt(CompletionPercentage);
            
            foreach (int milestone in Milestones)
            {
                if (percentComplete >= milestone)
                {
                    _claimedMilestones.Add(milestone);
                }
            }
        }
        
        #endregion
        
        #region Debug
        
        [ContextMenu("Debug: Unlock All Animals")]
        private void DebugUnlockAll()
        {
            if (_animalDatabase?.AllAnimals == null) return;
            
            foreach (var animal in _animalDatabase.AllAnimals)
            {
                UnlockAnimal(animal);
            }
        }
        
        [ContextMenu("Debug: Reset Collection")]
        private void DebugResetCollection()
        {
            _unlockedAnimals.Clear();
            _animalMergeCount.Clear();
            _firstUnlockTime.Clear();
            _claimedMilestones.Clear();
            SaveCollection();
            OnCollectionProgressChanged?.Invoke(0);
        }
        
        [ContextMenu("Debug: Log Collection Status")]
        private void DebugLogStatus()
        {
            Debug.Log($"[Collection] Progress: {UnlockedCount}/{TotalAnimals} ({CompletionPercentage:F1}%)");
            Debug.Log($"[Collection] Next unlock: {GetNextUnlockableAnimal()?.AnimalName ?? "All complete!"}");
            
            var rarityProgress = GetRarityProgress();
            Debug.Log($"[Collection] {rarityProgress.rarity}: {rarityProgress.unlocked}/{rarityProgress.total}");
        }
        
        #endregion
    }
}
