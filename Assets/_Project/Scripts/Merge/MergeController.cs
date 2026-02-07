// ============================================================================
// ANIMAL MERGE: MERGE CONTROLLER
// Core merge detection, execution, and chain reaction handling
// AAA-Quality Production Code - THE HEART OF THE GAME
// ============================================================================

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using AnimalMerge.Core;

namespace AnimalMerge.Merge
{
    /// <summary>
    /// Central controller for all merge operations.
    /// Handles detection, validation, execution, and chain reactions.
    /// </summary>
    public class MergeController : MonoBehaviour
    {
        #region Singleton
        
        private static MergeController _instance;
        public static MergeController Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<MergeController>();
                }
                return _instance;
            }
        }
        
        #endregion
        
        #region Events
        
        /// <summary>Fired when a merge is about to happen.</summary>
        public event Action<List<Animal>> OnMergeStarting;
        
        /// <summary>Fired when a merge completes.</summary>
        public event Action<Animal, int> OnMergeComplete; // newAnimal, chainCount
        
        /// <summary>Fired when a chain reaction occurs.</summary>
        public event Action<int> OnChainReaction; // chainCount
        
        /// <summary>Fired when no more merges are possible.</summary>
        public event Action OnNoMergesAvailable;
        
        #endregion
        
        #region Configuration
        
        [Header("Configuration")]
        [SerializeField] private int _mergeRequiredCount = Constants.MERGE_REQUIRED_COUNT;
        [SerializeField] private bool _allowDiagonalAdjacency = true;
        [SerializeField] private bool _autoChainReactions = true;
        
        [Header("Animal Database")]
        [SerializeField] private AnimalDatabase _animalDatabase;
        
        [Header("VFX")]
        [SerializeField] private MergeVFXController _vfxController;
        
        #endregion
        
        #region State
        
        [Header("State")]
        [SerializeField] private bool _isMerging;
        public bool IsMerging => _isMerging;
        
        [SerializeField] private int _currentChainCount;
        public int CurrentChainCount => _currentChainCount;
        
        [SerializeField] private List<Animal> _selectedAnimals = new List<Animal>();
        
        #endregion
        
        #region Internal
        
        private GridManager _gridManager;
        private Queue<List<Animal>> _pendingMerges = new Queue<List<Animal>>();
        
        #endregion
        
        #region Unity Lifecycle
        
        private void Awake()
        {
            _instance = this;
        }
        
        private void Start()
        {
            _gridManager = FindObjectOfType<GridManager>();
            
            if (_vfxController == null)
            {
                _vfxController = FindObjectOfType<MergeVFXController>();
            }
        }
        
        #endregion
        
        #region Public API
        
        /// <summary>
        /// Attempts to select an animal for merging.
        /// </summary>
        public bool TrySelectAnimal(Animal animal)
        {
            if (animal == null || _isMerging)
            {
                return false;
            }
            
            // Check if already selected
            if (_selectedAnimals.Contains(animal))
            {
                DeselectAnimal(animal);
                return true;
            }
            
            // Check if compatible with current selection
            if (_selectedAnimals.Count > 0)
            {
                if (!animal.CanMergeWith(_selectedAnimals[0]))
                {
                    Debug.Log("[MergeController] Animal not compatible with current selection.");
                    ClearSelection();
                    // Start new selection with this animal
                }
            }
            
            // Add to selection
            _selectedAnimals.Add(animal);
            animal.Select();
            
            // Check if we have enough for merge
            if (_selectedAnimals.Count >= _mergeRequiredCount)
            {
                // Validate adjacency
                if (ValidateMergeGroup(_selectedAnimals))
                {
                    ExecuteMerge(_selectedAnimals);
                }
                else
                {
                    Debug.Log("[MergeController] Selected animals are not adjacent.");
                    // Keep selection, let player adjust
                }
            }
            
            return true;
        }
        
        /// <summary>
        /// Attempts to merge animals at specific positions.
        /// </summary>
        public bool TryMergeAtPositions(List<Vector2Int> positions)
        {
            if (positions == null || positions.Count < _mergeRequiredCount)
            {
                return false;
            }
            
            if (_gridManager == null)
            {
                Debug.LogError("[MergeController] GridManager not found!");
                return false;
            }
            
            List<Animal> animals = new List<Animal>();
            
            foreach (var pos in positions)
            {
                var cell = _gridManager.GetCell(pos);
                if (cell?.CurrentAnimal != null)
                {
                    animals.Add(cell.CurrentAnimal);
                }
            }
            
            if (animals.Count >= _mergeRequiredCount && ValidateMergeGroup(animals))
            {
                ExecuteMerge(animals);
                return true;
            }
            
            return false;
        }
        
        /// <summary>
        /// Deselects an animal.
        /// </summary>
        public void DeselectAnimal(Animal animal)
        {
            if (animal == null) return;
            
            _selectedAnimals.Remove(animal);
            animal.Deselect();
        }
        
        /// <summary>
        /// Clears all selected animals.
        /// </summary>
        public void ClearSelection()
        {
            foreach (var animal in _selectedAnimals)
            {
                animal?.Deselect();
            }
            _selectedAnimals.Clear();
        }
        
        /// <summary>
        /// Checks if a merge is possible anywhere on the grid.
        /// </summary>
        public bool HasAnyValidMerge()
        {
            if (_gridManager == null) return false;
            
            var allCells = _gridManager.GetAllOccupiedCells();
            
            // Group by animal type and tier
            var groups = new Dictionary<int, List<GridCell>>();
            
            foreach (var cell in allCells)
            {
                if (cell.CurrentAnimal == null) continue;
                
                int key = cell.CurrentAnimal.GetID() * 100 + cell.CurrentAnimal.GetTier();
                
                if (!groups.ContainsKey(key))
                {
                    groups[key] = new List<GridCell>();
                }
                groups[key].Add(cell);
            }
            
            // Check each group for valid merges
            foreach (var group in groups.Values)
            {
                if (group.Count >= _mergeRequiredCount)
                {
                    // Check if any combination is adjacent
                    if (FindAdjacentGroup(group, _mergeRequiredCount) != null)
                    {
                        return true;
                    }
                }
            }
            
            return false;
        }
        
        /// <summary>
        /// Finds all possible merges on the grid.
        /// </summary>
        public List<List<Animal>> FindAllPossibleMerges()
        {
            var result = new List<List<Animal>>();
            
            if (_gridManager == null) return result;
            
            var allCells = _gridManager.GetAllOccupiedCells();
            
            // Group by animal type and tier
            var groups = new Dictionary<int, List<GridCell>>();
            
            foreach (var cell in allCells)
            {
                if (cell.CurrentAnimal == null) continue;
                
                int key = cell.CurrentAnimal.GetID() * 100 + cell.CurrentAnimal.GetTier();
                
                if (!groups.ContainsKey(key))
                {
                    groups[key] = new List<GridCell>();
                }
                groups[key].Add(cell);
            }
            
            // Find adjacent groups
            foreach (var group in groups.Values)
            {
                if (group.Count >= _mergeRequiredCount)
                {
                    var adjacentGroup = FindAdjacentGroup(group, _mergeRequiredCount);
                    if (adjacentGroup != null)
                    {
                        var animals = new List<Animal>();
                        foreach (var cell in adjacentGroup)
                        {
                            animals.Add(cell.CurrentAnimal);
                        }
                        result.Add(animals);
                    }
                }
            }
            
            return result;
        }
        
        #endregion
        
        #region Merge Execution
        
        /// <summary>
        /// Executes a merge operation.
        /// </summary>
        private void ExecuteMerge(List<Animal> animals)
        {
            if (animals == null || animals.Count < _mergeRequiredCount)
            {
                Debug.LogError("[MergeController] Invalid animal list for merge!");
                return;
            }
            
            // Validate all animals exist and match
            for (int i = 0; i < animals.Count; i++)
            {
                if (animals[i] == null)
                {
                    Debug.LogError("[MergeController] Null animal in merge list!");
                    ClearSelection();
                    return;
                }
                
                if (i > 0 && !animals[i].CanMergeWith(animals[0]))
                {
                    Debug.LogError("[MergeController] Animals in merge list don't match!");
                    ClearSelection();
                    return;
                }
            }
            
            _isMerging = true;
            _currentChainCount = 0;
            
            OnMergeStarting?.Invoke(animals);
            
            StartCoroutine(ExecuteMergeSequence(new List<Animal>(animals)));
        }
        
        /// <summary>
        /// The complete merge sequence as per GDD Section 3.2.
        /// </summary>
        private IEnumerator ExecuteMergeSequence(List<Animal> animals)
        {
            _currentChainCount++;
            
            // Calculate merge center position
            Vector3 mergeCenter = CalculateMergeCenter(animals);
            
            // Get the animal data for result
            AnimalData currentData = animals[0].Data;
            int currentTier = currentData.Tier;
            GridCell targetCell = _gridManager.GetCell(animals[0].GridPosition);
            
            // Clear selection
            ClearSelection();
            
            // =====================================================
            // PHASE 1: Pre-Merge Anticipation (0.3s)
            // =====================================================
            
            // Play anticipation on all animals
            foreach (var animal in animals)
            {
                animal.PlayAnticipationAnimation();
            }
            
            // VFX: Golden sparkles orbit the trio
            _vfxController?.PlayAnticipationVFX(mergeCenter, animals.Count);
            
            // Audio: Rising chime
            // TODO: AudioManager.Instance.PlaySound("merge_anticipation");
            
            yield return new WaitForSeconds(Constants.MERGE_ANTICIPATION_DURATION);
            
            // =====================================================
            // PHASE 2: The Merge Moment (0.6s)
            // =====================================================
            
            // Remove animals from grid
            foreach (var animal in animals)
            {
                var cell = _gridManager.GetCell(animal.GridPosition);
                cell?.RemoveAnimal();
            }
            
            // Play merge animation on all animals
            foreach (var animal in animals)
            {
                animal.PlayMergeAnimation(mergeCenter);
            }
            
            // VFX: Particle explosion
            _vfxController?.PlayMergeVFX(mergeCenter, currentTier, currentData.IsRare);
            
            // Audio: Merge sound
            // TODO: AudioManager.Instance.PlayMergeSound(currentTier);
            
            // Camera effects for rare merges
            if (currentData.IsRare)
            {
                // Camera shake
                CameraController.Instance?.Shake(currentData.ScreenShakeIntensity);
                
                // Zoom for legendary
                if (currentData.IsLegendary)
                {
                    CameraController.Instance?.ZoomTo(Constants.MERGE_CAMERA_ZOOM, 0.3f);
                }
            }
            
            yield return new WaitForSeconds(Constants.MERGE_MOMENT_DURATION);
            
            // =====================================================
            // PHASE 3: Post-Merge Aftermath (0.4s)
            // =====================================================
            
            // Slow-motion for legendary
            if (currentData.IsLegendary)
            {
                Time.timeScale = Constants.MERGE_RARE_SLOWMO_SCALE;
            }
            
            // Spawn new animal
            Animal newAnimal = SpawnMergeResult(currentData, currentTier + 1, targetCell);
            
            if (newAnimal != null)
            {
                newAnimal.PlaySpawnAnimation();
                
                // VFX: Spawn effects
                _vfxController?.PlaySpawnVFX(newAnimal.transform.position, newAnimal.Data);
            }
            
            // Reset time scale
            if (currentData.IsLegendary)
            {
                yield return new WaitForSecondsRealtime(Constants.MERGE_RARE_SLOWMO_DURATION);
                Time.timeScale = 1f;
            }
            
            // Camera zoom out
            CameraController.Instance?.ZoomTo(1f, 0.2f);
            
            yield return new WaitForSeconds(Constants.MERGE_AFTERMATH_DURATION);
            
            // Return merged animals to pool
            foreach (var animal in animals)
            {
                if (animal != null && animal.gameObject != null)
                {
                    ObjectPooler.Instance?.Despawn(animal.gameObject);
                }
            }
            
            // Fire completion event
            OnMergeComplete?.Invoke(newAnimal, _currentChainCount);
            
            // =====================================================
            // PHASE 4: Check for Chain Reactions
            // =====================================================
            
            if (_autoChainReactions && newAnimal != null)
            {
                yield return new WaitForSeconds(0.1f);
                
                var chainMerge = FindMergeGroupAt(newAnimal.GridPosition);
                if (chainMerge != null && chainMerge.Count >= _mergeRequiredCount)
                {
                    OnChainReaction?.Invoke(_currentChainCount + 1);
                    StartCoroutine(ExecuteMergeSequence(chainMerge));
                    yield break; // Continue chain
                }
            }
            
            // Merge sequence complete
            _isMerging = false;
            
            // Check if any merges remain
            if (!HasAnyValidMerge())
            {
                OnNoMergesAvailable?.Invoke();
            }
            
            // Track analytics
            GameManager.Instance?.TrackEvent(Constants.EVENT_MERGE_PERFORMED, new Dictionary<string, object>
            {
                { "tier", currentTier },
                { "chain", _currentChainCount },
                { "is_rare", currentData.IsRare }
            });
        }
        
        #endregion
        
        #region Helper Methods
        
        /// <summary>
        /// Validates that all animals in the group are adjacent.
        /// </summary>
        private bool ValidateMergeGroup(List<Animal> animals)
        {
            if (animals.Count < 2) return true;
            
            // Build adjacency graph
            HashSet<int> connected = new HashSet<int> { 0 };
            Queue<int> toProcess = new Queue<int>();
            toProcess.Enqueue(0);
            
            while (toProcess.Count > 0)
            {
                int current = toProcess.Dequeue();
                var currentPos = animals[current].GridPosition;
                
                for (int i = 0; i < animals.Count; i++)
                {
                    if (connected.Contains(i)) continue;
                    
                    var cell = _gridManager?.GetCell(currentPos);
                    if (cell != null && cell.IsAdjacentToPosition(animals[i].GridPosition, _allowDiagonalAdjacency))
                    {
                        connected.Add(i);
                        toProcess.Enqueue(i);
                    }
                }
            }
            
            return connected.Count == animals.Count;
        }
        
        /// <summary>
        /// Calculates the center position for merge VFX.
        /// </summary>
        private Vector3 CalculateMergeCenter(List<Animal> animals)
        {
            Vector3 center = Vector3.zero;
            
            foreach (var animal in animals)
            {
                center += animal.transform.position;
            }
            
            return center / animals.Count;
        }
        
        /// <summary>
        /// Spawns the result animal from a merge.
        /// </summary>
        private Animal SpawnMergeResult(AnimalData sourceData, int newTier, GridCell targetCell)
        {
            if (targetCell == null)
            {
                Debug.LogError("[MergeController] Target cell is null!");
                return null;
            }
            
            // Get the next tier animal data
            AnimalData nextTierData = _animalDatabase?.GetAnimalByTier(sourceData.AnimalID, newTier);
            
            if (nextTierData == null)
            {
                // Max tier reached - could trigger special completion
                Debug.Log($"[MergeController] Max tier reached for animal {sourceData.AnimalName}!");
                // TODO: Handle max tier completion bonus
                return null;
            }
            
            // Spawn from pool
            GameObject animalObj = ObjectPooler.Instance?.Spawn("Animal", targetCell.WorldPosition);
            
            if (animalObj == null)
            {
                // Fallback - instantiate directly
                animalObj = Instantiate(nextTierData.Prefab, targetCell.WorldPosition, Quaternion.identity);
            }
            
            Animal newAnimal = animalObj.GetComponent<Animal>();
            
            if (newAnimal != null)
            {
                newAnimal.Initialize(nextTierData, targetCell.GridPosition);
                targetCell.PlaceAnimal(newAnimal);
            }
            
            return newAnimal;
        }
        
        /// <summary>
        /// Finds a valid merge group at the given position.
        /// </summary>
        private List<Animal> FindMergeGroupAt(Vector2Int position)
        {
            if (_gridManager == null) return null;
            
            var cell = _gridManager.GetCell(position);
            if (cell?.CurrentAnimal == null) return null;
            
            Animal centerAnimal = cell.CurrentAnimal;
            int targetID = centerAnimal.GetID();
            int targetTier = centerAnimal.GetTier();
            
            // Get adjacent cells with matching animals
            List<Animal> group = new List<Animal> { centerAnimal };
            var adjacentCells = _gridManager.GetAdjacentCells(position, _allowDiagonalAdjacency);
            
            foreach (var adjCell in adjacentCells)
            {
                if (adjCell?.CurrentAnimal != null &&
                    adjCell.CurrentAnimal.GetID() == targetID &&
                    adjCell.CurrentAnimal.GetTier() == targetTier)
                {
                    group.Add(adjCell.CurrentAnimal);
                }
            }
            
            return group.Count >= _mergeRequiredCount ? group : null;
        }
        
        /// <summary>
        /// Finds an adjacent group of cells from a list.
        /// </summary>
        private List<GridCell> FindAdjacentGroup(List<GridCell> cells, int requiredCount)
        {
            if (cells.Count < requiredCount) return null;
            
            // Try each cell as starting point
            foreach (var startCell in cells)
            {
                var group = new List<GridCell> { startCell };
                var remaining = new List<GridCell>(cells);
                remaining.Remove(startCell);
                
                // Flood fill to find adjacent cells
                while (group.Count < requiredCount && remaining.Count > 0)
                {
                    GridCell foundAdj = null;
                    
                    foreach (var cell in remaining)
                    {
                        foreach (var groupCell in group)
                        {
                            if (groupCell.IsAdjacentTo(cell, _allowDiagonalAdjacency))
                            {
                                foundAdj = cell;
                                break;
                            }
                        }
                        if (foundAdj != null) break;
                    }
                    
                    if (foundAdj != null)
                    {
                        group.Add(foundAdj);
                        remaining.Remove(foundAdj);
                    }
                    else
                    {
                        break; // No more adjacent cells
                    }
                }
                
                if (group.Count >= requiredCount)
                {
                    return group;
                }
            }
            
            return null;
        }
        
        #endregion
    }
}
