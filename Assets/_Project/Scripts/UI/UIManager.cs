// ============================================================================
// ANIMAL MERGE: UI MANAGER
// Central UI orchestration and screen management
// AAA-Quality Production Code
// ============================================================================

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using AnimalMerge.Core;
using AnimalMerge.Levels;

namespace AnimalMerge.UI
{
    /// <summary>
    /// Central manager for all UI screens and transitions.
    /// Uses Unity UI Toolkit for modern, performant UI.
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        #region Singleton
        
        private static UIManager _instance;
        public static UIManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<UIManager>();
                }
                return _instance;
            }
        }
        
        #endregion
        
        #region Events
        
        /// <summary>Fired when a screen is shown.</summary>
        public event Action<UIScreen> OnScreenShown;
        
        /// <summary>Fired when a screen is hidden.</summary>
        public event Action<UIScreen> OnScreenHidden;
        
        /// <summary>Fired when a popup is shown.</summary>
        public event Action<string> OnPopupShown;
        
        /// <summary>Fired when a popup is hidden.</summary>
        public event Action<string> OnPopupHidden;
        
        #endregion
        
        #region UI Documents
        
        [Header("UI Documents")]
        [SerializeField] private UIDocument _mainUIDocument;
        [SerializeField] private UIDocument _popupUIDocument;
        [SerializeField] private UIDocument _hudUIDocument;
        
        #endregion
        
        #region Screen Controllers
        
        [Header("Screen Controllers")]
        [SerializeField] private HomeScreenController _homeScreen;
        [SerializeField] private GameplayHUDController _gameplayHUD;
        [SerializeField] private LevelCompleteController _levelCompleteScreen;
        [SerializeField] private LevelFailController _levelFailScreen;
        [SerializeField] private PauseMenuController _pauseMenu;
        [SerializeField] private SettingsController _settingsScreen;
        [SerializeField] private CollectionScreenController _collectionScreen;
        
        #endregion
        
        #region State
        
        [Header("State")]
        [SerializeField] private UIScreen _currentScreen = UIScreen.None;
        public UIScreen CurrentScreen => _currentScreen;
        
        [SerializeField] private List<string> _activePopups = new List<string>();
        
        private Dictionary<UIScreen, IScreenController> _screenControllers = new Dictionary<UIScreen, IScreenController>();
        private VisualElement _rootElement;
        private VisualElement _popupContainer;
        private VisualElement _transitionOverlay;
        
        #endregion
        
        #region Animation Settings
        
        [Header("Animation Settings")]
        [SerializeField] private float _screenTransitionDuration = 0.3f;
        [SerializeField] private float _popupFadeDuration = 0.2f;
        
        #endregion
        
        #region Unity Lifecycle
        
        private void Awake()
        {
            _instance = this;
            InitializeUI();
        }
        
        private void Start()
        {
            // Subscribe to game events
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnGameStateChanged += HandleGameStateChanged;
            }
            
            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.OnLevelReady += HandleLevelReady;
                LevelManager.Instance.OnLevelCompleted += HandleLevelCompleted;
                LevelManager.Instance.OnLevelFailed += HandleLevelFailed;
            }
        }
        
        private void OnDestroy()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnGameStateChanged -= HandleGameStateChanged;
            }
            
            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.OnLevelReady -= HandleLevelReady;
                LevelManager.Instance.OnLevelCompleted -= HandleLevelCompleted;
                LevelManager.Instance.OnLevelFailed -= HandleLevelFailed;
            }
        }
        
        #endregion
        
        #region Initialization
        
        /// <summary>
        /// Initializes UI system.
        /// </summary>
        private void InitializeUI()
        {
            // Get root elements
            if (_mainUIDocument != null)
            {
                _rootElement = _mainUIDocument.rootVisualElement;
            }
            
            if (_popupUIDocument != null)
            {
                _popupContainer = _popupUIDocument.rootVisualElement;
            }
            
            // Create transition overlay
            CreateTransitionOverlay();
            
            // Register screen controllers
            RegisterScreenControllers();
            
            Debug.Log("[UIManager] UI System initialized.");
        }
        
        /// <summary>
        /// Creates the transition overlay element.
        /// </summary>
        private void CreateTransitionOverlay()
        {
            if (_rootElement == null) return;
            
            _transitionOverlay = new VisualElement();
            _transitionOverlay.name = "TransitionOverlay";
            _transitionOverlay.style.position = Position.Absolute;
            _transitionOverlay.style.left = 0;
            _transitionOverlay.style.right = 0;
            _transitionOverlay.style.top = 0;
            _transitionOverlay.style.bottom = 0;
            _transitionOverlay.style.backgroundColor = Color.black;
            _transitionOverlay.style.opacity = 0;
            _transitionOverlay.pickingMode = PickingMode.Ignore;
            
            _rootElement.Add(_transitionOverlay);
        }
        
        /// <summary>
        /// Registers all screen controllers.
        /// </summary>
        private void RegisterScreenControllers()
        {
            if (_homeScreen != null)
            {
                _screenControllers[UIScreen.Home] = _homeScreen;
            }
            
            if (_gameplayHUD != null)
            {
                _screenControllers[UIScreen.Gameplay] = _gameplayHUD;
            }
            
            if (_levelCompleteScreen != null)
            {
                _screenControllers[UIScreen.LevelComplete] = _levelCompleteScreen;
            }
            
            if (_levelFailScreen != null)
            {
                _screenControllers[UIScreen.LevelFail] = _levelFailScreen;
            }
            
            if (_settingsScreen != null)
            {
                _screenControllers[UIScreen.Settings] = _settingsScreen;
            }
            
            if (_collectionScreen != null)
            {
                _screenControllers[UIScreen.Collection] = _collectionScreen;
            }
        }
        
        #endregion
        
        #region Screen Management
        
        /// <summary>
        /// Shows a screen with optional transition.
        /// </summary>
        public void ShowScreen(UIScreen screen, bool animate = true)
        {
            if (screen == _currentScreen) return;
            
            StartCoroutine(ShowScreenRoutine(screen, animate));
        }
        
        /// <summary>
        /// Screen transition coroutine.
        /// </summary>
        private IEnumerator ShowScreenRoutine(UIScreen screen, bool animate)
        {
            UIScreen previousScreen = _currentScreen;
            
            // Fade out current screen
            if (animate && previousScreen != UIScreen.None)
            {
                yield return FadeTransition(true);
            }
            
            // Hide current screen
            if (_screenControllers.TryGetValue(previousScreen, out IScreenController currentController))
            {
                currentController.Hide();
                OnScreenHidden?.Invoke(previousScreen);
            }
            
            // Show new screen
            _currentScreen = screen;
            
            if (_screenControllers.TryGetValue(screen, out IScreenController newController))
            {
                newController.Show();
                OnScreenShown?.Invoke(screen);
            }
            
            // Fade in new screen
            if (animate)
            {
                yield return FadeTransition(false);
            }
            
            Debug.Log($"[UIManager] Screen changed: {previousScreen} -> {screen}");
        }
        
        /// <summary>
        /// Hides the current screen.
        /// </summary>
        public void HideCurrentScreen()
        {
            if (_currentScreen == UIScreen.None) return;
            
            if (_screenControllers.TryGetValue(_currentScreen, out IScreenController controller))
            {
                controller.Hide();
                OnScreenHidden?.Invoke(_currentScreen);
            }
            
            _currentScreen = UIScreen.None;
        }
        
        /// <summary>
        /// Fades the transition overlay.
        /// </summary>
        private IEnumerator FadeTransition(bool fadeIn)
        {
            if (_transitionOverlay == null) yield break;
            
            float startOpacity = fadeIn ? 0f : 1f;
            float endOpacity = fadeIn ? 1f : 0f;
            float elapsed = 0f;
            
            _transitionOverlay.pickingMode = PickingMode.Position;
            
            while (elapsed < _screenTransitionDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = elapsed / _screenTransitionDuration;
                float opacity = Mathf.Lerp(startOpacity, endOpacity, t);
                _transitionOverlay.style.opacity = opacity;
                yield return null;
            }
            
            _transitionOverlay.style.opacity = endOpacity;
            _transitionOverlay.pickingMode = fadeIn ? PickingMode.Position : PickingMode.Ignore;
        }
        
        #endregion
        
        #region Popup Management
        
        /// <summary>
        /// Shows a popup by ID.
        /// </summary>
        public void ShowPopup(string popupId, object data = null)
        {
            if (_activePopups.Contains(popupId)) return;
            
            StartCoroutine(ShowPopupRoutine(popupId, data));
        }
        
        /// <summary>
        /// Popup show coroutine.
        /// </summary>
        private IEnumerator ShowPopupRoutine(string popupId, object data)
        {
            _activePopups.Add(popupId);
            
            // Find popup element
            VisualElement popup = _popupContainer?.Q(popupId);
            if (popup != null)
            {
                popup.style.display = DisplayStyle.Flex;
                popup.style.opacity = 0;
                
                // Animate in
                float elapsed = 0f;
                while (elapsed < _popupFadeDuration)
                {
                    elapsed += Time.unscaledDeltaTime;
                    popup.style.opacity = elapsed / _popupFadeDuration;
                    yield return null;
                }
                popup.style.opacity = 1;
            }
            
            OnPopupShown?.Invoke(popupId);
            
            Debug.Log($"[UIManager] Popup shown: {popupId}");
        }
        
        /// <summary>
        /// Hides a popup by ID.
        /// </summary>
        public void HidePopup(string popupId)
        {
            if (!_activePopups.Contains(popupId)) return;
            
            StartCoroutine(HidePopupRoutine(popupId));
        }
        
        /// <summary>
        /// Popup hide coroutine.
        /// </summary>
        private IEnumerator HidePopupRoutine(string popupId)
        {
            VisualElement popup = _popupContainer?.Q(popupId);
            if (popup != null)
            {
                // Animate out
                float elapsed = 0f;
                while (elapsed < _popupFadeDuration)
                {
                    elapsed += Time.unscaledDeltaTime;
                    popup.style.opacity = 1f - (elapsed / _popupFadeDuration);
                    yield return null;
                }
                
                popup.style.display = DisplayStyle.None;
            }
            
            _activePopups.Remove(popupId);
            OnPopupHidden?.Invoke(popupId);
            
            Debug.Log($"[UIManager] Popup hidden: {popupId}");
        }
        
        /// <summary>
        /// Hides all active popups.
        /// </summary>
        public void HideAllPopups()
        {
            foreach (var popupId in new List<string>(_activePopups))
            {
                HidePopup(popupId);
            }
        }
        
        /// <summary>
        /// Checks if a popup is visible.
        /// </summary>
        public bool IsPopupVisible(string popupId)
        {
            return _activePopups.Contains(popupId);
        }
        
        #endregion
        
        #region Pause Menu
        
        /// <summary>
        /// Shows pause menu.
        /// </summary>
        public void ShowPauseMenu()
        {
            _pauseMenu?.Show();
            GameManager.Instance?.PauseGame();
        }
        
        /// <summary>
        /// Hides pause menu.
        /// </summary>
        public void HidePauseMenu()
        {
            _pauseMenu?.Hide();
            GameManager.Instance?.ResumeGame();
        }
        
        #endregion
        
        #region Toast/Notification
        
        /// <summary>
        /// Shows a toast notification.
        /// </summary>
        public void ShowToast(string message, float duration = 2f)
        {
            StartCoroutine(ShowToastRoutine(message, duration));
        }
        
        /// <summary>
        /// Toast display coroutine.
        /// </summary>
        private IEnumerator ShowToastRoutine(string message, float duration)
        {
            // Create toast element
            var toast = new VisualElement();
            toast.AddToClassList("toast");
            toast.style.position = Position.Absolute;
            toast.style.bottom = 100;
            toast.style.left = Length.Percent(50);
            toast.style.translate = new Translate(Length.Percent(-50), 0);
            toast.style.backgroundColor = new Color(0, 0, 0, 0.8f);
            toast.style.paddingTop = 12;
            toast.style.paddingBottom = 12;
            toast.style.paddingLeft = 24;
            toast.style.paddingRight = 24;
            toast.style.borderTopLeftRadius = 8;
            toast.style.borderTopRightRadius = 8;
            toast.style.borderBottomLeftRadius = 8;
            toast.style.borderBottomRightRadius = 8;
            toast.style.opacity = 0;
            
            var label = new Label(message);
            label.style.color = Color.white;
            label.style.fontSize = 16;
            toast.Add(label);
            
            _rootElement?.Add(toast);
            
            // Fade in
            float fadeTime = 0.2f;
            float elapsed = 0f;
            while (elapsed < fadeTime)
            {
                elapsed += Time.unscaledDeltaTime;
                toast.style.opacity = elapsed / fadeTime;
                yield return null;
            }
            
            // Wait
            yield return new WaitForSecondsRealtime(duration);
            
            // Fade out
            elapsed = 0f;
            while (elapsed < fadeTime)
            {
                elapsed += Time.unscaledDeltaTime;
                toast.style.opacity = 1f - (elapsed / fadeTime);
                yield return null;
            }
            
            toast.RemoveFromHierarchy();
        }
        
        #endregion
        
        #region Event Handlers
        
        private void HandleGameStateChanged(GameState oldState, GameState newState)
        {
            switch (newState)
            {
                case GameState.Home:
                    ShowScreen(UIScreen.Home);
                    break;
                    
                case GameState.Playing:
                    if (_currentScreen != UIScreen.Gameplay)
                    {
                        ShowScreen(UIScreen.Gameplay);
                    }
                    break;
                    
                case GameState.Paused:
                    ShowPauseMenu();
                    break;
            }
        }
        
        private void HandleLevelReady(LevelData levelData)
        {
            ShowScreen(UIScreen.Gameplay);
        }
        
        private void HandleLevelCompleted(LevelResult result)
        {
            StartCoroutine(ShowLevelCompleteDelayed(result));
        }
        
        private IEnumerator ShowLevelCompleteDelayed(LevelResult result)
        {
            yield return new WaitForSeconds(Constants.LEVEL_COMPLETE_DELAY);
            
            if (_levelCompleteScreen != null)
            {
                _levelCompleteScreen.SetResult(result);
                ShowScreen(UIScreen.LevelComplete);
            }
        }
        
        private void HandleLevelFailed(LevelResult result)
        {
            StartCoroutine(ShowLevelFailDelayed(result));
        }
        
        private IEnumerator ShowLevelFailDelayed(LevelResult result)
        {
            yield return new WaitForSeconds(Constants.LEVEL_FAIL_DELAY);
            
            if (_levelFailScreen != null)
            {
                _levelFailScreen.SetResult(result);
                ShowScreen(UIScreen.LevelFail);
            }
        }
        
        #endregion
        
        #region Utility
        
        /// <summary>
        /// Gets the root visual element.
        /// </summary>
        public VisualElement GetRootElement()
        {
            return _rootElement;
        }
        
        /// <summary>
        /// Finds an element by name.
        /// </summary>
        public VisualElement FindElement(string name)
        {
            return _rootElement?.Q(name);
        }
        
        /// <summary>
        /// Finds an element by type.
        /// </summary>
        public T FindElement<T>(string name = null) where T : VisualElement
        {
            if (string.IsNullOrEmpty(name))
            {
                return _rootElement?.Q<T>();
            }
            return _rootElement?.Q<T>(name);
        }
        
        #endregion
    }
    
    /// <summary>
    /// Available UI screens.
    /// </summary>
    public enum UIScreen
    {
        None,
        Loading,
        Home,
        Gameplay,
        LevelComplete,
        LevelFail,
        Pause,
        Settings,
        Collection,
        Shop,
        DailyReward
    }
    
    /// <summary>
    /// Interface for screen controllers.
    /// </summary>
    public interface IScreenController
    {
        void Show();
        void Hide();
        void Refresh();
    }
}
