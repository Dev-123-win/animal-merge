// ============================================================================
// ANIMAL MERGE: GRID CELL
// Individual grid slot logic and visual state
// AAA-Quality Production Code
// ============================================================================

using System;
using UnityEngine;
using AnimalMerge.Core;
using DG.Tweening;

namespace AnimalMerge.Merge
{
    /// <summary>
    /// Represents a single cell in the merge grid.
    /// Handles animal placement, visual states, and hover effects.
    /// </summary>
    public class GridCell : MonoBehaviour
    {
        #region Events
        
        /// <summary>Fired when an animal is placed in this cell.</summary>
        public event Action<GridCell, Animal> OnAnimalPlaced;
        
        /// <summary>Fired when an animal is removed from this cell.</summary>
        public event Action<GridCell, Animal> OnAnimalRemoved;
        
        /// <summary>Fired when this cell is tapped.</summary>
        public event Action<GridCell> OnCellTapped;
        
        #endregion
        
        #region Components
        
        [Header("Components")]
        [SerializeField] private SpriteRenderer _backgroundRenderer;
        [SerializeField] private SpriteRenderer _highlightRenderer;
        [SerializeField] private Collider2D _collider;
        
        #endregion
        
        #region State
        
        [Header("Grid Position")]
        [SerializeField] private Vector2Int _gridPosition;
        public Vector2Int GridPosition
        {
            get => _gridPosition;
            set => _gridPosition = value;
        }
        
        [Header("Cell State")]
        [SerializeField] private Animal _currentAnimal;
        public Animal CurrentAnimal => _currentAnimal;
        
        [SerializeField] private CellState _state = CellState.Empty;
        public CellState State => _state;
        
        [SerializeField] private bool _isBlocked;
        public bool IsBlocked => _isBlocked;
        
        [SerializeField] private bool _isHighlighted;
        public bool IsHighlighted => _isHighlighted;
        
        #endregion
        
        #region Visual Settings
        
        [Header("Visual Settings")]
        [SerializeField] private Color _normalColor = new Color(0.9f, 0.9f, 0.9f, 0.5f);
        [SerializeField] private Color _highlightColor = new Color(0.5f, 1f, 0.5f, 0.7f);
        [SerializeField] private Color _invalidColor = new Color(1f, 0.5f, 0.5f, 0.7f);
        [SerializeField] private Color _blockedColor = new Color(0.5f, 0.5f, 0.5f, 0.8f);
        [SerializeField] private Color _mergeReadyColor = new Color(1f, 0.84f, 0f, 0.8f);
        
        #endregion
        
        #region Private Fields
        
        private Tweener _highlightTween;
        private Vector3 _worldPosition;
        
        #endregion
        
        #region Properties
        
        /// <summary>
        /// Returns true if this cell can accept an animal.
        /// </summary>
        public bool CanAcceptAnimal => !_isBlocked && _currentAnimal == null && _state != CellState.Disabled;
        
        /// <summary>
        /// Returns true if this cell has an animal.
        /// </summary>
        public bool HasAnimal => _currentAnimal != null;
        
        /// <summary>
        /// Gets the world position of this cell.
        /// </summary>
        public Vector3 WorldPosition => _worldPosition;
        
        #endregion
        
        #region Unity Lifecycle
        
        private void Awake()
        {
            if (_backgroundRenderer == null) _backgroundRenderer = GetComponent<SpriteRenderer>();
            if (_collider == null) _collider = GetComponent<Collider2D>();
            
            _worldPosition = transform.position;
        }
        
        private void OnDisable()
        {
            _highlightTween?.Kill();
        }
        
        #endregion
        
        #region Initialization
        
        /// <summary>
        /// Initializes the cell with grid position.
        /// </summary>
        public void Initialize(Vector2Int position, bool blocked = false)
        {
            _gridPosition = position;
            _isBlocked = blocked;
            _currentAnimal = null;
            _worldPosition = transform.position;
            
            UpdateVisualState();
        }
        
        /// <summary>
        /// Sets the cell as blocked/unblocked.
        /// </summary>
        public void SetBlocked(bool blocked)
        {
            _isBlocked = blocked;
            UpdateVisualState();
        }
        
        #endregion
        
        #region Animal Management
        
        /// <summary>
        /// Places an animal in this cell.
        /// </summary>
        public bool PlaceAnimal(Animal animal)
        {
            if (animal == null)
            {
                Debug.LogError("[GridCell] Cannot place null animal!");
                return false;
            }
            
            if (!CanAcceptAnimal)
            {
                Debug.LogWarning($"[GridCell] Cell {_gridPosition} cannot accept animal.");
                return false;
            }
            
            _currentAnimal = animal;
            animal.GridPosition = _gridPosition;
            animal.transform.position = _worldPosition;
            
            _state = CellState.Occupied;
            UpdateVisualState();
            
            OnAnimalPlaced?.Invoke(this, animal);
            
            return true;
        }
        
        /// <summary>
        /// Removes the animal from this cell.
        /// </summary>
        public Animal RemoveAnimal()
        {
            if (_currentAnimal == null) return null;
            
            Animal removed = _currentAnimal;
            _currentAnimal = null;
            
            _state = CellState.Empty;
            UpdateVisualState();
            
            OnAnimalRemoved?.Invoke(this, removed);
            
            return removed;
        }
        
        /// <summary>
        /// Clears the cell completely.
        /// </summary>
        public void Clear()
        {
            if (_currentAnimal != null)
            {
                RemoveAnimal();
            }
            
            _state = CellState.Empty;
            _isHighlighted = false;
            UpdateVisualState();
        }
        
        #endregion
        
        #region Highlighting
        
        /// <summary>
        /// Sets the highlight state for drag feedback.
        /// </summary>
        public void SetHighlight(HighlightType type)
        {
            _isHighlighted = type != HighlightType.None;
            
            Color targetColor = type switch
            {
                HighlightType.Valid => _highlightColor,
                HighlightType.Invalid => _invalidColor,
                HighlightType.MergeReady => _mergeReadyColor,
                _ => Color.clear
            };
            
            if (_highlightRenderer != null)
            {
                _highlightTween?.Kill();
                
                if (_isHighlighted)
                {
                    _highlightRenderer.gameObject.SetActive(true);
                    _highlightRenderer.color = targetColor;
                    
                    // Pulse animation
                    _highlightTween = _highlightRenderer.DOFade(0.4f, 0.3f)
                        .SetLoops(-1, LoopType.Yoyo)
                        .SetEase(Ease.InOutSine);
                }
                else
                {
                    _highlightRenderer.gameObject.SetActive(false);
                }
            }
        }
        
        /// <summary>
        /// Clears the highlight.
        /// </summary>
        public void ClearHighlight()
        {
            SetHighlight(HighlightType.None);
        }
        
        #endregion
        
        #region Visual State
        
        /// <summary>
        /// Updates the visual appearance based on state.
        /// </summary>
        private void UpdateVisualState()
        {
            if (_backgroundRenderer == null) return;
            
            Color targetColor;
            
            if (_isBlocked)
            {
                targetColor = _blockedColor;
            }
            else if (_currentAnimal != null)
            {
                targetColor = _normalColor;
            }
            else
            {
                targetColor = _normalColor;
            }
            
            _backgroundRenderer.color = targetColor;
        }
        
        /// <summary>
        /// Plays a bounce animation (e.g., when grid builds).
        /// </summary>
        public void PlayBounceAnimation(float delay = 0f)
        {
            Vector3 originalScale = transform.localScale;
            transform.localScale = Vector3.zero;
            
            transform.DOScale(originalScale * 1.2f, 0.2f)
                .SetDelay(delay)
                .SetEase(Ease.OutQuad)
                .OnComplete(() => {
                    transform.DOScale(originalScale, 0.1f)
                        .SetEase(Ease.InOutQuad);
                });
        }
        
        /// <summary>
        /// Plays a glow animation for merge feedback.
        /// </summary>
        public void PlayMergeGlow()
        {
            if (_backgroundRenderer == null) return;
            
            Color originalColor = _backgroundRenderer.color;
            
            _backgroundRenderer.DOColor(_mergeReadyColor, 0.2f)
                .OnComplete(() => {
                    _backgroundRenderer.DOColor(originalColor, 0.3f);
                });
        }
        
        #endregion
        
        #region Adjacency
        
        /// <summary>
        /// Checks if another cell is adjacent (orthogonal or diagonal).
        /// </summary>
        public bool IsAdjacentTo(GridCell other, bool includeDiagonal = true)
        {
            if (other == null) return false;
            
            int dx = Mathf.Abs(_gridPosition.x - other.GridPosition.x);
            int dy = Mathf.Abs(_gridPosition.y - other.GridPosition.y);
            
            if (includeDiagonal)
            {
                return dx <= 1 && dy <= 1 && !(dx == 0 && dy == 0);
            }
            else
            {
                return (dx == 1 && dy == 0) || (dx == 0 && dy == 1);
            }
        }
        
        /// <summary>
        /// Checks if a grid position is adjacent.
        /// </summary>
        public bool IsAdjacentToPosition(Vector2Int position, bool includeDiagonal = true)
        {
            int dx = Mathf.Abs(_gridPosition.x - position.x);
            int dy = Mathf.Abs(_gridPosition.y - position.y);
            
            if (includeDiagonal)
            {
                return dx <= 1 && dy <= 1 && !(dx == 0 && dy == 0);
            }
            else
            {
                return (dx == 1 && dy == 0) || (dx == 0 && dy == 1);
            }
        }
        
        #endregion
        
        #region Input Handling
        
        /// <summary>
        /// Called when this cell is tapped.
        /// </summary>
        public void OnTap()
        {
            OnCellTapped?.Invoke(this);
        }
        
        #endregion
    }
    
    /// <summary>
    /// State of a grid cell.
    /// </summary>
    public enum CellState
    {
        Empty,
        Occupied,
        Blocked,
        Disabled
    }
    
    /// <summary>
    /// Type of highlight to show.
    /// </summary>
    public enum HighlightType
    {
        None,
        Valid,
        Invalid,
        MergeReady
    }
}
