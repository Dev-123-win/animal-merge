// ============================================================================
// ANIMAL MERGE: PAUSE MENU CONTROLLER
// In-game pause overlay
// AAA-Quality Production Code
// ============================================================================

using UnityEngine;
using UnityEngine.UIElements;
using AnimalMerge.Core;
using AnimalMerge.Levels;
using AnimalMerge.Audio;

namespace AnimalMerge.UI
{
    /// <summary>
    /// Controls the pause menu overlay.
    /// </summary>
    public class PauseMenuController : MonoBehaviour, IScreenController
    {
        #region UI Elements
        
        [Header("UI Document")]
        [SerializeField] private UIDocument _uiDocument;
        
        private VisualElement _root;
        private VisualElement _overlay;
        private VisualElement _menuPanel;
        private Label _levelLabel;
        private Button _resumeButton;
        private Button _restartButton;
        private Button _settingsButton;
        private Button _homeButton;
        private Slider _musicSlider;
        private Slider _sfxSlider;
        private Toggle _vibrateToggle;
        
        #endregion
        
        #region State
        
        private bool _isInitialized;
        private bool _isVisible;
        
        #endregion
        
        #region Unity Lifecycle
        
        private void Awake()
        {
            InitializeUI();
        }
        
        #endregion
        
        #region Initialization
        
        /// <summary>
        /// Initializes UI elements.
        /// </summary>
        private void InitializeUI()
        {
            if (_uiDocument == null) return;
            
            _root = _uiDocument.rootVisualElement;
            
            // Query elements
            _overlay = _root.Q("pause-overlay");
            _menuPanel = _root.Q("menu-panel");
            _levelLabel = _root.Q<Label>("level-label");
            
            _resumeButton = _root.Q<Button>("resume-button");
            _restartButton = _root.Q<Button>("restart-button");
            _settingsButton = _root.Q<Button>("settings-button");
            _homeButton = _root.Q<Button>("home-button");
            
            _musicSlider = _root.Q<Slider>("music-slider");
            _sfxSlider = _root.Q<Slider>("sfx-slider");
            _vibrateToggle = _root.Q<Toggle>("vibrate-toggle");
            
            // Register callbacks
            RegisterCallbacks();
            
            // Hide by default
            if (_overlay != null)
            {
                _overlay.style.display = DisplayStyle.None;
            }
            
            _isInitialized = true;
            
            Debug.Log("[PauseMenu] UI Initialized");
        }
        
        /// <summary>
        /// Registers button callbacks.
        /// </summary>
        private void RegisterCallbacks()
        {
            _resumeButton?.RegisterCallback<ClickEvent>(OnResumeClicked);
            _restartButton?.RegisterCallback<ClickEvent>(OnRestartClicked);
            _settingsButton?.RegisterCallback<ClickEvent>(OnSettingsClicked);
            _homeButton?.RegisterCallback<ClickEvent>(OnHomeClicked);
            
            // Click on overlay to resume
            _overlay?.RegisterCallback<ClickEvent>(evt =>
            {
                if (evt.target == _overlay)
                {
                    OnResumeClicked(evt);
                }
            });
            
            // Audio sliders
            _musicSlider?.RegisterValueChangedCallback(OnMusicVolumeChanged);
            _sfxSlider?.RegisterValueChangedCallback(OnSFXVolumeChanged);
            _vibrateToggle?.RegisterValueChangedCallback(OnVibrateChanged);
        }
        
        #endregion
        
        #region IScreenController Implementation
        
        public void Show()
        {
            if (!_isInitialized)
            {
                InitializeUI();
            }
            
            if (_overlay != null)
            {
                _overlay.style.display = DisplayStyle.Flex;
            }
            
            _isVisible = true;
            
            Refresh();
            PlayShowAnimation();
        }
        
        public void Hide()
        {
            PlayHideAnimation();
        }
        
        public void Refresh()
        {
            // Update level label
            if (_levelLabel != null)
            {
                int level = LevelManager.Instance?.CurrentLevel?.LevelIndex ?? 1;
                _levelLabel.text = $"Level {level}";
            }
            
            // Update slider values
            if (_musicSlider != null)
            {
                _musicSlider.value = AudioManager.Instance?.MusicVolume ?? 0.7f;
            }
            
            if (_sfxSlider != null)
            {
                _sfxSlider.value = AudioManager.Instance?.SFXVolume ?? 1f;
            }
            
            if (_vibrateToggle != null)
            {
                _vibrateToggle.value = GameManager.Instance?.VibrationEnabled ?? true;
            }
        }
        
        #endregion
        
        #region Animations
        
        /// <summary>
        /// Plays show animation.
        /// </summary>
        private void PlayShowAnimation()
        {
            // Fade in overlay
            if (_overlay != null)
            {
                _overlay.style.opacity = 0;
                _overlay.schedule.Execute(() =>
                {
                    _overlay.style.opacity = 1;
                }).ExecuteLater(50);
            }
            
            // Scale in menu panel
            if (_menuPanel != null)
            {
                _menuPanel.style.scale = new Scale(new Vector3(0.8f, 0.8f, 1f));
                _menuPanel.style.opacity = 0;
                
                _menuPanel.schedule.Execute(() =>
                {
                    _menuPanel.style.scale = new Scale(Vector3.one);
                    _menuPanel.style.opacity = 1;
                }).ExecuteLater(100);
            }
        }
        
        /// <summary>
        /// Plays hide animation.
        /// </summary>
        private void PlayHideAnimation()
        {
            if (_menuPanel != null)
            {
                _menuPanel.style.scale = new Scale(new Vector3(0.8f, 0.8f, 1f));
                _menuPanel.style.opacity = 0;
            }
            
            if (_overlay != null)
            {
                _overlay.schedule.Execute(() =>
                {
                    _overlay.style.display = DisplayStyle.None;
                    _isVisible = false;
                }).ExecuteLater(200);
            }
        }
        
        #endregion
        
        #region Button Handlers
        
        private void OnResumeClicked(ClickEvent evt)
        {
            AudioManager.Instance?.PlayButtonClick();
            UIManager.Instance?.HidePauseMenu();
        }
        
        private void OnRestartClicked(ClickEvent evt)
        {
            AudioManager.Instance?.PlayButtonClick();
            
            // Show confirmation
            ShowRestartConfirmation();
        }
        
        private void OnSettingsClicked(ClickEvent evt)
        {
            AudioManager.Instance?.PlayButtonClick();
            
            // Show full settings
            UIManager.Instance?.ShowScreen(UIScreen.Settings);
        }
        
        private void OnHomeClicked(ClickEvent evt)
        {
            AudioManager.Instance?.PlayButtonClick();
            
            // Show confirmation
            ShowQuitConfirmation();
        }
        
        #endregion
        
        #region Audio Callbacks
        
        private void OnMusicVolumeChanged(ChangeEvent<float> evt)
        {
            AudioManager.Instance?.SetMusicVolume(evt.newValue);
        }
        
        private void OnSFXVolumeChanged(ChangeEvent<float> evt)
        {
            AudioManager.Instance?.SetSFXVolume(evt.newValue);
        }
        
        private void OnVibrateChanged(ChangeEvent<bool> evt)
        {
            GameManager.Instance?.SetVibration(evt.newValue);
        }
        
        #endregion
        
        #region Confirmations
        
        /// <summary>
        /// Shows restart confirmation.
        /// </summary>
        private void ShowRestartConfirmation()
        {
            // Simple confirmation - in production, use a proper popup
            Debug.Log("[PauseMenu] Restart confirmation");
            
            // For now, just restart
            Hide();
            Time.timeScale = 1f;
            LevelManager.Instance?.RestartLevel();
        }
        
        /// <summary>
        /// Shows quit confirmation.
        /// </summary>
        private void ShowQuitConfirmation()
        {
            // Simple confirmation
            Debug.Log("[PauseMenu] Quit confirmation");
            
            // For now, just quit
            Hide();
            Time.timeScale = 1f;
            LevelManager.Instance?.ExitLevel();
            GameManager.Instance?.ChangeState(GameState.Home);
        }
        
        #endregion
    }
}
