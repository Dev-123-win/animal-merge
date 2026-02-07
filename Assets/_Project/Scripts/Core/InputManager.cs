// ============================================================================
// ANIMAL MERGE: INPUT MANAGER
// Unified touch/mouse input handling
// AAA-Quality Production Code
// ============================================================================

using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace AnimalMerge.Core
{
    /// <summary>
    /// Unified input manager handling both touch and mouse input.
    /// Provides clean events for gameplay interaction.
    /// </summary>
    public class InputManager : MonoBehaviour
    {
        #region Singleton
        
        private static InputManager _instance;
        public static InputManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<InputManager>();
                    
                    if (_instance == null)
                    {
                        var inputObject = new GameObject("[InputManager]");
                        _instance = inputObject.AddComponent<InputManager>();
                        DontDestroyOnLoad(inputObject);
                    }
                }
                return _instance;
            }
        }
        
        #endregion
        
        #region Events
        
        /// <summary>Fired when touch/click begins.</summary>
        public event Action<Vector2> OnInputDown;
        
        /// <summary>Fired while touch/click is held.</summary>
        public event Action<Vector2> OnInputHeld;
        
        /// <summary>Fired when touch/click ends.</summary>
        public event Action<Vector2> OnInputUp;
        
        /// <summary>Fired when a tap is detected.</summary>
        public event Action<Vector2> OnTap;
        
        /// <summary>Fired when dragging starts.</summary>
        public event Action<Vector2> OnDragStart;
        
        /// <summary>Fired during drag.</summary>
        public event Action<Vector2, Vector2> OnDrag; // currentPosition, delta
        
        /// <summary>Fired when drag ends.</summary>
        public event Action<Vector2> OnDragEnd;
        
        /// <summary>Fired when a swipe is detected.</summary>
        public event Action<Vector2, SwipeDirection> OnSwipe;
        
        #endregion
        
        #region Configuration
        
        [Header("Input Settings")]
        [SerializeField] private float _tapThreshold = 0.2f;
        [SerializeField] private float _dragThreshold = 10f;
        [SerializeField] private float _swipeThreshold = 50f;
        [SerializeField] private float _swipeTimeThreshold = 0.3f;
        
        #endregion
        
        #region State
        
        private bool _isInputEnabled = true;
        public bool IsInputEnabled => _isInputEnabled;
        
        private bool _isInputDown;
        private bool _isDragging;
        private Vector2 _inputStartPosition;
        private Vector2 _lastInputPosition;
        private float _inputStartTime;
        
        private Camera _mainCamera;
        
        #endregion
        
        #region Unity Lifecycle
        
        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }
        
        private void Start()
        {
            _mainCamera = Camera.main;
        }
        
        private void Update()
        {
            if (!_isInputEnabled) return;
            
            // Handle input based on platform
#if UNITY_EDITOR || UNITY_STANDALONE
            HandleMouseInput();
#else
            HandleTouchInput();
#endif
        }
        
        #endregion
        
        #region Mouse Input
        
        private void HandleMouseInput()
        {
            Vector2 mousePosition = Input.mousePosition;
            
            // Mouse down
            if (Input.GetMouseButtonDown(0))
            {
                if (IsPointerOverUI()) return;
                
                HandleInputDown(mousePosition);
            }
            // Mouse held
            else if (Input.GetMouseButton(0) && _isInputDown)
            {
                HandleInputHeld(mousePosition);
            }
            // Mouse up
            else if (Input.GetMouseButtonUp(0) && _isInputDown)
            {
                HandleInputUp(mousePosition);
            }
        }
        
        #endregion
        
        #region Touch Input
        
        private void HandleTouchInput()
        {
            if (Input.touchCount == 0) return;
            
            Touch touch = Input.GetTouch(0);
            Vector2 touchPosition = touch.position;
            
            switch (touch.phase)
            {
                case TouchPhase.Began:
                    if (IsPointerOverUI()) return;
                    HandleInputDown(touchPosition);
                    break;
                    
                case TouchPhase.Moved:
                case TouchPhase.Stationary:
                    if (_isInputDown)
                    {
                        HandleInputHeld(touchPosition);
                    }
                    break;
                    
                case TouchPhase.Ended:
                case TouchPhase.Canceled:
                    if (_isInputDown)
                    {
                        HandleInputUp(touchPosition);
                    }
                    break;
            }
        }
        
        #endregion
        
        #region Input Handling
        
        private void HandleInputDown(Vector2 position)
        {
            _isInputDown = true;
            _isDragging = false;
            _inputStartPosition = position;
            _lastInputPosition = position;
            _inputStartTime = Time.time;
            
            OnInputDown?.Invoke(position);
        }
        
        private void HandleInputHeld(Vector2 position)
        {
            Vector2 delta = position - _lastInputPosition;
            float distanceFromStart = Vector2.Distance(position, _inputStartPosition);
            
            // Check for drag start
            if (!_isDragging && distanceFromStart > _dragThreshold)
            {
                _isDragging = true;
                OnDragStart?.Invoke(_inputStartPosition);
            }
            
            // Drag update
            if (_isDragging)
            {
                OnDrag?.Invoke(position, delta);
            }
            
            OnInputHeld?.Invoke(position);
            _lastInputPosition = position;
        }
        
        private void HandleInputUp(Vector2 position)
        {
            float inputDuration = Time.time - _inputStartTime;
            float distanceFromStart = Vector2.Distance(position, _inputStartPosition);
            
            // Check for tap
            if (!_isDragging && inputDuration < _tapThreshold && distanceFromStart < _dragThreshold)
            {
                OnTap?.Invoke(position);
            }
            
            // Check for swipe
            if (distanceFromStart > _swipeThreshold && inputDuration < _swipeTimeThreshold)
            {
                SwipeDirection direction = GetSwipeDirection(position - _inputStartPosition);
                OnSwipe?.Invoke(position, direction);
            }
            
            // Drag end
            if (_isDragging)
            {
                OnDragEnd?.Invoke(position);
            }
            
            OnInputUp?.Invoke(position);
            
            // Reset state
            _isInputDown = false;
            _isDragging = false;
        }
        
        #endregion
        
        #region Utility Methods
        
        /// <summary>
        /// Determines swipe direction from delta.
        /// </summary>
        private SwipeDirection GetSwipeDirection(Vector2 delta)
        {
            if (Mathf.Abs(delta.x) > Mathf.Abs(delta.y))
            {
                return delta.x > 0 ? SwipeDirection.Right : SwipeDirection.Left;
            }
            else
            {
                return delta.y > 0 ? SwipeDirection.Up : SwipeDirection.Down;
            }
        }
        
        /// <summary>
        /// Checks if pointer is over UI.
        /// </summary>
        private bool IsPointerOverUI()
        {
            // Check if touch/mouse is over a UI element
            if (EventSystem.current == null) return false;
            
#if UNITY_EDITOR || UNITY_STANDALONE
            return EventSystem.current.IsPointerOverGameObject();
#else
            if (Input.touchCount > 0)
            {
                return EventSystem.current.IsPointerOverGameObject(Input.GetTouch(0).fingerId);
            }
            return false;
#endif
        }
        
        /// <summary>
        /// Converts screen position to world position.
        /// </summary>
        public Vector3 ScreenToWorldPosition(Vector2 screenPosition)
        {
            if (_mainCamera == null)
            {
                _mainCamera = Camera.main;
            }
            
            if (_mainCamera == null)
            {
                Debug.LogError("[InputManager] No main camera found!");
                return Vector3.zero;
            }
            
            Vector3 worldPos = _mainCamera.ScreenToWorldPoint(new Vector3(screenPosition.x, screenPosition.y, _mainCamera.nearClipPlane));
            worldPos.z = 0f;
            return worldPos;
        }
        
        /// <summary>
        /// Gets the object under the input position.
        /// </summary>
        public GameObject GetObjectAtPosition(Vector2 screenPosition, LayerMask layerMask)
        {
            Vector3 worldPos = ScreenToWorldPosition(screenPosition);
            
            // Use raycast for 3D
            if (_mainCamera.orthographic)
            {
                RaycastHit2D hit = Physics2D.Raycast(worldPos, Vector2.zero, Mathf.Infinity, layerMask);
                return hit.collider != null ? hit.collider.gameObject : null;
            }
            else
            {
                Ray ray = _mainCamera.ScreenPointToRay(screenPosition);
                if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, layerMask))
                {
                    return hit.collider.gameObject;
                }
                return null;
            }
        }
        
        /// <summary>
        /// Gets component on object under input position.
        /// </summary>
        public T GetComponentAtPosition<T>(Vector2 screenPosition, LayerMask layerMask) where T : Component
        {
            GameObject obj = GetObjectAtPosition(screenPosition, layerMask);
            return obj != null ? obj.GetComponent<T>() : null;
        }
        
        #endregion
        
        #region Control Methods
        
        /// <summary>
        /// Enables input handling.
        /// </summary>
        public void EnableInput()
        {
            _isInputEnabled = true;
        }
        
        /// <summary>
        /// Disables input handling.
        /// </summary>
        public void DisableInput()
        {
            _isInputEnabled = false;
            _isInputDown = false;
            _isDragging = false;
        }
        
        /// <summary>
        /// Sets input enabled state.
        /// </summary>
        public void SetInputEnabled(bool enabled)
        {
            if (enabled)
            {
                EnableInput();
            }
            else
            {
                DisableInput();
            }
        }
        
        #endregion
        
        #region Haptics
        
        /// <summary>
        /// Triggers haptic feedback on supported devices.
        /// </summary>
        public void TriggerHaptic(HapticIntensity intensity)
        {
#if UNITY_ANDROID || UNITY_IOS
            long duration = intensity switch
            {
                HapticIntensity.Light => Constants.HAPTIC_LIGHT_DURATION_MS,
                HapticIntensity.Medium => Constants.HAPTIC_MEDIUM_DURATION_MS,
                HapticIntensity.Heavy => Constants.HAPTIC_HEAVY_DURATION_MS,
                _ => Constants.HAPTIC_LIGHT_DURATION_MS
            };
            
            Handheld.Vibrate();
#endif
        }
        
        #endregion
    }
    
    /// <summary>
    /// Swipe direction enumeration.
    /// </summary>
    public enum SwipeDirection
    {
        Up,
        Down,
        Left,
        Right
    }
}
