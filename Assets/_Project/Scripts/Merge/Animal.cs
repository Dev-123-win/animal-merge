// ============================================================================
// ANIMAL MERGE: ANIMAL (MonoBehaviour)
// Runtime behavior component for animals in gameplay
// AAA-Quality Production Code
// ============================================================================

using System;
using System.Collections;
using UnityEngine;
using AnimalMerge.Core;
using DG.Tweening;

namespace AnimalMerge.Merge
{
    /// <summary>
    /// Runtime component attached to animal GameObjects.
    /// Handles animations, interactions, and visual feedback.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    [RequireComponent(typeof(Collider2D))]
    public class Animal : MonoBehaviour, IPoolable
    {
        #region Events
        
        /// <summary>Fired when this animal is tapped.</summary>
        public event Action<Animal> OnTapped;
        
        /// <summary>Fired when this animal starts being dragged.</summary>
        public event Action<Animal> OnDragStarted;
        
        /// <summary>Fired when this animal is being dragged.</summary>
        public event Action<Animal, Vector2> OnDragging;
        
        /// <summary>Fired when this animal is released.</summary>
        public event Action<Animal> OnReleased;
        
        /// <summary>Fired when this animal is merged.</summary>
        public event Action<Animal> OnMerged;
        
        #endregion
        
        #region Components
        
        [Header("Components")]
        [SerializeField] private SpriteRenderer _spriteRenderer;
        [SerializeField] private Collider2D _collider;
        [SerializeField] private Animator _animator;
        
        #endregion
        
        #region Data
        
        [Header("Animal Data")]
        [SerializeField] private AnimalData _data;
        public AnimalData Data => _data;
        
        [Header("Grid Position")]
        [SerializeField] private Vector2Int _gridPosition;
        public Vector2Int GridPosition
        {
            get => _gridPosition;
            set => _gridPosition = value;
        }
        
        [Header("State")]
        [SerializeField] private bool _isSelected;
        public bool IsSelected => _isSelected;
        
        [SerializeField] private bool _isMerging;
        public bool IsMerging => _isMerging;
        
        [SerializeField] private bool _isDragging;
        public bool IsDragging => _isDragging;
        
        #endregion
        
        #region Private Fields
        
        private Vector3 _originalPosition;
        private Vector3 _originalScale;
        private Color _originalColor;
        
        private Tweener _idleTween;
        private Tweener _hoverTween;
        private Tweener _pulseTween;
        
        private MaterialPropertyBlock _propertyBlock;
        
        // Shader property IDs for performance
        private static readonly int OutlineColorProperty = Shader.PropertyToID("_OutlineColor");
        private static readonly int OutlineWidthProperty = Shader.PropertyToID("_OutlineWidth");
        private static readonly int GlowIntensityProperty = Shader.PropertyToID("_GlowIntensity");
        
        #endregion
        
        #region Unity Lifecycle
        
        private void Awake()
        {
            // Get components
            if (_spriteRenderer == null) _spriteRenderer = GetComponent<SpriteRenderer>();
            if (_collider == null) _collider = GetComponent<Collider2D>();
            if (_animator == null) _animator = GetComponent<Animator>();
            
            _propertyBlock = new MaterialPropertyBlock();
            _originalScale = transform.localScale;
        }
        
        private void OnEnable()
        {
            StartIdleAnimation();
        }
        
        private void OnDisable()
        {
            StopAllAnimations();
        }
        
        private void OnDestroy()
        {
            StopAllAnimations();
        }
        
        #endregion
        
        #region Initialization
        
        /// <summary>
        /// Initializes the animal with data.
        /// </summary>
        public void Initialize(AnimalData data, Vector2Int gridPos)
        {
            if (data == null)
            {
                Debug.LogError("[Animal] Cannot initialize with null data!");
                return;
            }
            
            _data = data;
            _gridPosition = gridPos;
            
            // Apply visuals
            if (data.Sprite != null)
            {
                _spriteRenderer.sprite = data.Sprite;
            }
            
            // Apply animator
            if (data.AnimatorController != null && _animator != null)
            {
                _animator.runtimeAnimatorController = data.AnimatorController;
            }
            
            // Reset state
            _isSelected = false;
            _isMerging = false;
            _isDragging = false;
            
            _originalColor = _spriteRenderer.color;
            
            // Start idle animation
            StartIdleAnimation();
        }
        
        #endregion
        
        #region Idle Animation
        
        /// <summary>
        /// Starts the idle breathing animation.
        /// </summary>
        private void StartIdleAnimation()
        {
            StopIdleAnimation();
            
            float targetScale = _data != null ? _data.IdleBreatheScale : Constants.UI_BREATHE_SCALE_MAX;
            float speed = _data != null ? _data.IdleBreatheSpeed : 1f;
            float duration = Constants.UI_BREATHE_DURATION / speed;
            
            _idleTween = transform.DOScale(_originalScale * targetScale, duration)
                .SetEase(Ease.InOutSine)
                .SetLoops(-1, LoopType.Yoyo)
                .SetAutoKill(false);
        }
        
        /// <summary>
        /// Stops the idle animation.
        /// </summary>
        private void StopIdleAnimation()
        {
            _idleTween?.Kill();
            _idleTween = null;
        }
        
        /// <summary>
        /// Stops all animations.
        /// </summary>
        private void StopAllAnimations()
        {
            _idleTween?.Kill();
            _hoverTween?.Kill();
            _pulseTween?.Kill();
            
            transform.localScale = _originalScale;
        }
        
        #endregion
        
        #region Selection
        
        /// <summary>
        /// Selects this animal.
        /// </summary>
        public void Select()
        {
            if (_isSelected) return;
            
            _isSelected = true;
            
            // Visual feedback
            ShowOutline(true);
            
            // Scale up slightly
            StopIdleAnimation();
            transform.DOScale(_originalScale * 1.1f, 0.15f)
                .SetEase(Ease.OutBack);
            
            // Play sound
            PlayTapSound();
        }
        
        /// <summary>
        /// Deselects this animal.
        /// </summary>
        public void Deselect()
        {
            if (!_isSelected) return;
            
            _isSelected = false;
            
            // Visual feedback
            ShowOutline(false);
            
            // Return to original scale
            transform.DOScale(_originalScale, 0.15f)
                .SetEase(Ease.OutQuad)
                .OnComplete(StartIdleAnimation);
        }
        
        /// <summary>
        /// Shows or hides the selection outline.
        /// </summary>
        private void ShowOutline(bool show)
        {
            _spriteRenderer.GetPropertyBlock(_propertyBlock);
            
            Color outlineColor = show ? (_data?.OutlineColor ?? Constants.COLOR_GOLD) : Color.clear;
            float outlineWidth = show ? 0.02f : 0f;
            
            _propertyBlock.SetColor(OutlineColorProperty, outlineColor);
            _propertyBlock.SetFloat(OutlineWidthProperty, outlineWidth);
            
            _spriteRenderer.SetPropertyBlock(_propertyBlock);
        }
        
        #endregion
        
        #region Merge Animations (GDD Section 3.2)
        
        /// <summary>
        /// Plays the pre-merge anticipation animation.
        /// </summary>
        public void PlayAnticipationAnimation()
        {
            if (_isMerging) return;
            _isMerging = true;
            
            StopIdleAnimation();
            StartCoroutine(AnticipationSequence());
        }
        
        /// <summary>
        /// Pre-merge anticipation sequence as per GDD Section 3.2.
        /// </summary>
        private IEnumerator AnticipationSequence()
        {
            _originalPosition = transform.position;
            
            // Outline pulse (2x)
            for (int i = 0; i < Constants.MERGE_OUTLINE_PULSE_COUNT; i++)
            {
                PulseOutline();
                yield return new WaitForSeconds(Constants.MERGE_OUTLINE_PULSE_DURATION);
            }
            
            // Hover levitation
            float hoverHeight = Constants.MERGE_HOVER_HEIGHT / 100f; // Convert to world units
            transform.DOMoveY(_originalPosition.y + hoverHeight, Constants.MERGE_ANTICIPATION_DURATION * 0.5f)
                .SetEase(Ease.OutSine);
            
            // Glow intensify
            SetGlowIntensity(1f);
        }
        
        /// <summary>
        /// Pulses the outline effect.
        /// </summary>
        private void PulseOutline()
        {
            _spriteRenderer.GetPropertyBlock(_propertyBlock);
            
            Color baseColor = _data?.OutlineColor ?? Constants.COLOR_GOLD;
            
            DOTween.To(
                () => 0f,
                v => {
                    _propertyBlock.SetFloat(OutlineWidthProperty, 0.02f + v * 0.02f);
                    _spriteRenderer.SetPropertyBlock(_propertyBlock);
                },
                1f,
                Constants.MERGE_OUTLINE_PULSE_DURATION * 0.5f
            ).SetLoops(2, LoopType.Yoyo);
        }
        
        /// <summary>
        /// Plays the merge moment animation (being consumed).
        /// </summary>
        public void PlayMergeAnimation(Vector3 mergeCenter)
        {
            StartCoroutine(MergeSequence(mergeCenter));
        }
        
        /// <summary>
        /// Merge moment sequence as per GDD Section 3.2.
        /// </summary>
        private IEnumerator MergeSequence(Vector3 mergeCenter)
        {
            // Squash inward
            transform.DOScale(_originalScale * Constants.MERGE_SQUASH_SCALE, 0.16f)
                .SetEase(Ease.InQuad);
            
            // Move toward center
            transform.DOMove(mergeCenter, 0.16f)
                .SetEase(Ease.InQuad);
            
            yield return new WaitForSeconds(0.16f);
            
            // White flash
            _spriteRenderer.DOColor(Color.white, 0.1f);
            
            yield return new WaitForSeconds(0.1f);
            
            // Fade out and scale down
            Sequence fadeSequence = DOTween.Sequence();
            fadeSequence.Join(transform.DOScale(0f, 0.24f).SetEase(Ease.InQuad));
            fadeSequence.Join(_spriteRenderer.DOFade(0f, 0.24f));
            
            yield return fadeSequence.WaitForCompletion();
            
            OnMerged?.Invoke(this);
        }
        
        /// <summary>
        /// Plays the spawn animation (result of merge).
        /// </summary>
        public void PlaySpawnAnimation()
        {
            StartCoroutine(SpawnSequence());
        }
        
        /// <summary>
        /// Spawn sequence as per GDD Section 3.2.
        /// </summary>
        private IEnumerator SpawnSequence()
        {
            // Start invisible and small
            transform.localScale = Vector3.zero;
            _spriteRenderer.color = Color.white;
            
            // Set glow
            SetGlowIntensity(2f);
            
            // Elastic spawn
            transform.DOScale(_originalScale * Constants.MERGE_SPAWN_SCALE_OVERSHOOT, 0.4f)
                .SetEase(Ease.OutElastic);
            
            yield return new WaitForSeconds(0.3f);
            
            // Settle to normal
            transform.DOScale(_originalScale, 0.1f)
                .SetEase(Ease.InOutQuad);
            
            // Fade color back
            _spriteRenderer.DOColor(_originalColor, 0.2f);
            
            // Fade out glow
            DOTween.To(
                () => 2f,
                SetGlowIntensity,
                0f,
                0.4f
            );
            
            yield return new WaitForSeconds(0.2f);
            
            // Play spawn sound
            PlaySpawnSound();
            
            // Resume idle
            _isMerging = false;
            StartIdleAnimation();
        }
        
        /// <summary>
        /// Sets the glow intensity on the material.
        /// </summary>
        private void SetGlowIntensity(float intensity)
        {
            _spriteRenderer.GetPropertyBlock(_propertyBlock);
            _propertyBlock.SetFloat(GlowIntensityProperty, intensity);
            _spriteRenderer.SetPropertyBlock(_propertyBlock);
        }
        
        #endregion
        
        #region Drag & Drop
        
        /// <summary>
        /// Begins dragging this animal.
        /// </summary>
        public void StartDrag()
        {
            if (_isDragging || _isMerging) return;
            
            _isDragging = true;
            _originalPosition = transform.position;
            
            // Disable collider during drag
            _collider.enabled = false;
            
            // Visual feedback
            StopIdleAnimation();
            transform.DOScale(_originalScale * 1.15f, 0.1f);
            _spriteRenderer.sortingOrder += 100;
            
            OnDragStarted?.Invoke(this);
        }
        
        /// <summary>
        /// Updates drag position.
        /// </summary>
        public void UpdateDrag(Vector3 worldPosition)
        {
            if (!_isDragging) return;
            
            transform.position = worldPosition;
            OnDragging?.Invoke(this, worldPosition);
        }
        
        /// <summary>
        /// Ends dragging.
        /// </summary>
        public void EndDrag(bool snapBack = true)
        {
            if (!_isDragging) return;
            
            _isDragging = false;
            _collider.enabled = true;
            _spriteRenderer.sortingOrder -= 100;
            
            if (snapBack)
            {
                // Return to original position
                transform.DOMove(_originalPosition, 0.2f)
                    .SetEase(Ease.OutQuad);
            }
            
            transform.DOScale(_originalScale, 0.15f)
                .SetEase(Ease.OutQuad)
                .OnComplete(StartIdleAnimation);
            
            OnReleased?.Invoke(this);
        }
        
        #endregion
        
        #region Audio
        
        private void PlayTapSound()
        {
            if (_data?.TapSound != null)
            {
                // TODO: Use AudioManager
                Debug.Log($"[Animal] Play tap sound: {_data.TapSound.name}");
            }
        }
        
        private void PlayMergeSound()
        {
            if (_data?.MergeSound != null)
            {
                // TODO: Use AudioManager
                Debug.Log($"[Animal] Play merge sound: {_data.MergeSound.name}");
            }
        }
        
        private void PlaySpawnSound()
        {
            if (_data?.SpawnSound != null)
            {
                // TODO: Use AudioManager  
                Debug.Log($"[Animal] Play spawn sound: {_data.SpawnSound.name}");
            }
        }
        
        #endregion
        
        #region IPoolable Implementation
        
        public void OnSpawnFromPool()
        {
            // Reset state
            _isSelected = false;
            _isMerging = false;
            _isDragging = false;
            
            // Reset visuals
            transform.localScale = _originalScale;
            _spriteRenderer.color = Color.white;
            _spriteRenderer.sortingOrder = 0;
            
            // Re-enable collider
            if (_collider != null) _collider.enabled = true;
            
            // Clear property block
            _spriteRenderer.GetPropertyBlock(_propertyBlock);
            _propertyBlock.SetFloat(OutlineWidthProperty, 0f);
            _propertyBlock.SetFloat(GlowIntensityProperty, 0f);
            _spriteRenderer.SetPropertyBlock(_propertyBlock);
            
            StartIdleAnimation();
        }
        
        public void OnReturnToPool()
        {
            StopAllAnimations();
            
            // Clear events
            OnTapped = null;
            OnDragStarted = null;
            OnDragging = null;
            OnReleased = null;
            OnMerged = null;
        }
        
        #endregion
        
        #region Utility
        
        /// <summary>
        /// Gets the tier of this animal.
        /// </summary>
        public int GetTier() => _data?.Tier ?? 1;
        
        /// <summary>
        /// Gets the animal ID.
        /// </summary>
        public int GetID() => _data?.AnimalID ?? 0;
        
        /// <summary>
        /// Checks if this animal can merge with another.
        /// </summary>
        public bool CanMergeWith(Animal other)
        {
            if (other == null) return false;
            if (other == this) return false;
            if (_isMerging || other._isMerging) return false;
            
            return GetID() == other.GetID() && GetTier() == other.GetTier();
        }
        
        #endregion
    }
}
