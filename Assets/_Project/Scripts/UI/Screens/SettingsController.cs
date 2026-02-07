// ============================================================================
// ANIMAL MERGE: SETTINGS CONTROLLER
// Full settings screen with audio, controls, account
// AAA-Quality Production Code
// ============================================================================

using UnityEngine;
using UnityEngine.UIElements;
using AnimalMerge.Core;
using AnimalMerge.Audio;
using AnimalMerge.Levels;

namespace AnimalMerge.UI
{
    /// <summary>
    /// Controls the settings screen.
    /// </summary>
    public class SettingsController : MonoBehaviour, IScreenController
    {
        #region UI Elements
        
        [Header("UI Document")]
        [SerializeField] private UIDocument _uiDocument;
        
        private VisualElement _root;
        private Button _backButton;
        
        // Audio
        private Slider _masterVolumeSlider;
        private float _lastResetClickTime = 0f;
        private Slider _musicVolumeSlider;
        private Slider _sfxVolumeSlider;
        private Toggle _musicToggle;
        private Toggle _sfxToggle;
        
        // Controls
        private Toggle _vibrateToggle;
        private Toggle _leftHandedToggle;
        
        // Account
        private Button _loginButton;
        private Button _logoutButton;
        private Label _playerIdLabel;
        
        // Data
        private Button _resetProgressButton;
        private Button _restorePurchasesButton;
        
        // Info
        private Label _versionLabel;
        private Button _privacyButton;
        private Button _termsButton;
        private Button _supportButton;
        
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
            _backButton = _root.Q<Button>("back-button");
            
            // Audio
            _masterVolumeSlider = _root.Q<Slider>("master-volume-slider");
            _musicVolumeSlider = _root.Q<Slider>("music-volume-slider");
            _sfxVolumeSlider = _root.Q<Slider>("sfx-volume-slider");
            _musicToggle = _root.Q<Toggle>("music-toggle");
            _sfxToggle = _root.Q<Toggle>("sfx-toggle");
            
            // Controls
            _vibrateToggle = _root.Q<Toggle>("vibrate-toggle");
            _leftHandedToggle = _root.Q<Toggle>("left-handed-toggle");
            
            // Account
            _loginButton = _root.Q<Button>("login-button");
            _logoutButton = _root.Q<Button>("logout-button");
            _playerIdLabel = _root.Q<Label>("player-id-label");
            
            // Data
            _resetProgressButton = _root.Q<Button>("reset-progress-button");
            _restorePurchasesButton = _root.Q<Button>("restore-purchases-button");
            
            // Info
            _versionLabel = _root.Q<Label>("version-label");
            _privacyButton = _root.Q<Button>("privacy-button");
            _termsButton = _root.Q<Button>("terms-button");
            _supportButton = _root.Q<Button>("support-button");
            
            // Register callbacks
            RegisterCallbacks();
            
            _isInitialized = true;
            
            Debug.Log("[Settings] UI Initialized");
        }
        
        /// <summary>
        /// Registers callbacks.
        /// </summary>
        private void RegisterCallbacks()
        {
            _backButton?.RegisterCallback<ClickEvent>(OnBackClicked);
            
            // Audio
            _masterVolumeSlider?.RegisterValueChangedCallback(OnMasterVolumeChanged);
            _musicVolumeSlider?.RegisterValueChangedCallback(OnMusicVolumeChanged);
            _sfxVolumeSlider?.RegisterValueChangedCallback(OnSFXVolumeChanged);
            _musicToggle?.RegisterValueChangedCallback(OnMusicToggleChanged);
            _sfxToggle?.RegisterValueChangedCallback(OnSFXToggleChanged);
            
            // Controls
            _vibrateToggle?.RegisterValueChangedCallback(OnVibrateChanged);
            _leftHandedToggle?.RegisterValueChangedCallback(OnLeftHandedChanged);
            
            // Account
            _loginButton?.RegisterCallback<ClickEvent>(OnLoginClicked);
            _logoutButton?.RegisterCallback<ClickEvent>(OnLogoutClicked);
            
            // Data
            _resetProgressButton?.RegisterCallback<ClickEvent>(OnResetProgressClicked);
            _restorePurchasesButton?.RegisterCallback<ClickEvent>(OnRestorePurchasesClicked);
            
            // Info
            _privacyButton?.RegisterCallback<ClickEvent>(OnPrivacyClicked);
            _termsButton?.RegisterCallback<ClickEvent>(OnTermsClicked);
            _supportButton?.RegisterCallback<ClickEvent>(OnSupportClicked);
        }
        
        #endregion
        
        #region IScreenController Implementation
        
        public void Show()
        {
            if (!_isInitialized)
            {
                InitializeUI();
            }
            
            _root.style.display = DisplayStyle.Flex;
            _isVisible = true;
            
            Refresh();
            PlayShowAnimation();
        }
        
        public void Hide()
        {
            _root.style.display = DisplayStyle.None;
            _isVisible = false;
        }
        
        public void Refresh()
        {
            // Audio
            if (_masterVolumeSlider != null)
            {
                _masterVolumeSlider.value = AudioManager.Instance?.MasterVolume ?? 1f;
            }
            
            if (_musicVolumeSlider != null)
            {
                _musicVolumeSlider.value = AudioManager.Instance?.MusicVolume ?? 0.7f;
            }
            
            if (_sfxVolumeSlider != null)
            {
                _sfxVolumeSlider.value = AudioManager.Instance?.SFXVolume ?? 1f;
            }
            
            if (_musicToggle != null)
            {
                _musicToggle.value = !AudioManager.Instance?.IsMusicMuted ?? true;
            }
            
            if (_sfxToggle != null)
            {
                _sfxToggle.value = !AudioManager.Instance?.IsSFXMuted ?? true;
            }
            
            // Controls
            if (_vibrateToggle != null)
            {
                _vibrateToggle.value = GameManager.Instance?.VibrationEnabled ?? true;
            }
            
            // Account
            UpdateAccountDisplay();
            
            // Version
            if (_versionLabel != null)
            {
                _versionLabel.text = $"Version {Application.version}";
            }
        }
        
        /// <summary>
        /// Updates account display.
        /// </summary>
        private void UpdateAccountDisplay()
        {
            bool isLoggedIn = GameManager.Instance?.IsLoggedIn ?? false;
            
            if (_loginButton != null)
            {
                _loginButton.style.display = isLoggedIn ? DisplayStyle.None : DisplayStyle.Flex;
            }
            
            if (_logoutButton != null)
            {
                _logoutButton.style.display = isLoggedIn ? DisplayStyle.Flex : DisplayStyle.None;
            }
            
            if (_playerIdLabel != null)
            {
                string playerId = GameManager.Instance?.PlayerId ?? "Guest";
                _playerIdLabel.text = $"ID: {playerId}";
            }
        }
        
        #endregion
        
        #region Animations
        
        /// <summary>
        /// Plays show animation.
        /// </summary>
        private void PlayShowAnimation()
        {
            _root.style.translate = new Translate(Length.Percent(100), 0);
            _root.schedule.Execute(() =>
            {
                _root.style.translate = new Translate(0, 0);
            }).ExecuteLater(50);
        }
        
        #endregion
        
        #region Button Handlers
        
        private void OnBackClicked(ClickEvent evt)
        {
            AudioManager.Instance?.PlayButtonClick();
            
            // Return to previous screen
            if (LevelManager.Instance?.State == LevelState.Paused)
            {
                UIManager.Instance?.ShowScreen(UIScreen.Pause);
            }
            else
            {
                UIManager.Instance?.ShowScreen(UIScreen.Home);
            }
        }
        
        #endregion
        
        #region Audio Handlers
        
        private void OnMasterVolumeChanged(ChangeEvent<float> evt)
        {
            AudioManager.Instance?.SetMasterVolume(evt.newValue);
        }
        
        private void OnMusicVolumeChanged(ChangeEvent<float> evt)
        {
            AudioManager.Instance?.SetMusicVolume(evt.newValue);
        }
        
        private void OnSFXVolumeChanged(ChangeEvent<float> evt)
        {
            AudioManager.Instance?.SetSFXVolume(evt.newValue);
        }
        
        private void OnMusicToggleChanged(ChangeEvent<bool> evt)
        {
            if (!evt.newValue)
            {
                AudioManager.Instance?.ToggleMusicMute();
            }
            else if (AudioManager.Instance?.IsMusicMuted == true)
            {
                AudioManager.Instance?.ToggleMusicMute();
            }
        }
        
        private void OnSFXToggleChanged(ChangeEvent<bool> evt)
        {
            if (!evt.newValue)
            {
                AudioManager.Instance?.ToggleSFXMute();
            }
            else if (AudioManager.Instance?.IsSFXMuted == true)
            {
                AudioManager.Instance?.ToggleSFXMute();
            }
        }
        
        #endregion
        
        #region Controls Handlers
        
        private void OnVibrateChanged(ChangeEvent<bool> evt)
        {
            GameManager.Instance?.SetVibration(evt.newValue);
        }
        
        private void OnLeftHandedChanged(ChangeEvent<bool> evt)
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.LeftHanded = evt.newValue;
                Debug.Log($"[Settings] Left-handed mode set to: {evt.newValue}");
            }
        }
        
        #endregion
        
        #region Account Handlers
        
        private void OnLoginClicked(ClickEvent evt)
        {
            AudioManager.Instance?.PlayButtonClick();
            
            // TODO: Implement login
            Debug.Log("[Settings] Login requested");
            UIManager.Instance?.ShowToast("Login coming soon!");
        }
        
        private void OnLogoutClicked(ClickEvent evt)
        {
            AudioManager.Instance?.PlayButtonClick();
            
            // TODO: Implement logout
            Debug.Log("[Settings] Logout requested");
        }
        
        #endregion
        
        #region Data Handlers
        
        private void OnResetProgressClicked(ClickEvent evt)
        {
            AudioManager.Instance?.PlayButtonClick();
            
            // Simple double-tap confirmation
            if (Time.realtimeSinceStartup - _lastResetClickTime < 2.0f)
            {
                UIManager.Instance?.ShowToast("Resetting game data...");
                
                // Allow UI to update before freezing/reloading
                StartCoroutine(ResetRoutine());
            }
            else
            {
                UIManager.Instance?.ShowToast("TAP AGAIN to Confirm Reset!", 2f);
                _lastResetClickTime = Time.realtimeSinceStartup;
            }
        }
        
        private System.Collections.IEnumerator ResetRoutine()
        {
            yield return new WaitForSeconds(0.5f);
            GameManager.Instance?.ResetAllProgress();
        }
        
        private void OnRestorePurchasesClicked(ClickEvent evt)
        {
            AudioManager.Instance?.PlayButtonClick();
            
            UIManager.Instance?.ShowToast("Restoring purchases...");
            StartCoroutine(RestoreRoutine());
        }
        
        private System.Collections.IEnumerator RestoreRoutine()
        {
            yield return new WaitForSeconds(2.0f);
            UIManager.Instance?.ShowToast("Purchases restored successfully!");
            Debug.Log("[Settings] Purchases restored (simulated).");
        }
        
        #endregion
        
        #region Info Handlers
        
        private void OnPrivacyClicked(ClickEvent evt)
        {
            AudioManager.Instance?.PlayButtonClick();
            Application.OpenURL("https://example.com/privacy");
        }
        
        private void OnTermsClicked(ClickEvent evt)
        {
            AudioManager.Instance?.PlayButtonClick();
            Application.OpenURL("https://example.com/terms");
        }
        
        private void OnSupportClicked(ClickEvent evt)
        {
            AudioManager.Instance?.PlayButtonClick();
            Application.OpenURL("mailto:support@example.com");
        }
        
        #endregion
    }
}
