// ============================================================================
// ANIMAL MERGE: HOME SCREEN CONTROLLER
// Main menu interface with play, collection, settings
// AAA-Quality Production Code
// ============================================================================

using System;
using UnityEngine;
using UnityEngine.UIElements;
using AnimalMerge.Core;
using AnimalMerge.Audio;

namespace AnimalMerge.UI
{
    /// <summary>
    /// Controls the home/main menu screen.
    /// </summary>
    public class HomeScreenController : MonoBehaviour, IScreenController
    {
        #region UI Elements
        
        [Header("UI Document")]
        [SerializeField] private UIDocument _uiDocument;
        
        private VisualElement _root;
        private Button _playButton;
        private Button _collectionButton;
        private Button _settingsButton;
        private Button _shopButton;
        private Button _dailyRewardButton;
        
        private Label _levelLabel;
        private Label _gemsLabel;
        private VisualElement _livesContainer;
        private Label _livesLabel;
        private Label _livesTimerLabel;
        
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
        
        private void Start()
        {
            // Subscribe to events (using simple events with single parameter)
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnGemsChanged_Simple += UpdateGemsDisplay;
                GameManager.Instance.OnLivesChanged_Simple += UpdateLivesDisplay;
            }
        }
        
        private void Update()
        {
            if (_isVisible)
            {
                UpdateLivesTimer();
            }
        }
        
        private void OnDestroy()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnGemsChanged_Simple -= UpdateGemsDisplay;
                GameManager.Instance.OnLivesChanged_Simple -= UpdateLivesDisplay;
            }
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
            _playButton = _root.Q<Button>("play-button");
            _collectionButton = _root.Q<Button>("collection-button");
            _settingsButton = _root.Q<Button>("settings-button");
            _shopButton = _root.Q<Button>("shop-button");
            _dailyRewardButton = _root.Q<Button>("daily-reward-button");
            
            _levelLabel = _root.Q<Label>("level-label");
            _gemsLabel = _root.Q<Label>("gems-label");
            _livesContainer = _root.Q("lives-container");
            _livesLabel = _root.Q<Label>("lives-label");
            _livesTimerLabel = _root.Q<Label>("lives-timer-label");
            
            // Register callbacks
            RegisterCallbacks();
            
            _isInitialized = true;
            
            Debug.Log("[HomeScreen] UI Initialized");
        }
        
        /// <summary>
        /// Registers button callbacks.
        /// </summary>
        private void RegisterCallbacks()
        {
            _playButton?.RegisterCallback<ClickEvent>(OnPlayClicked);
            _collectionButton?.RegisterCallback<ClickEvent>(OnCollectionClicked);
            _settingsButton?.RegisterCallback<ClickEvent>(OnSettingsClicked);
            _shopButton?.RegisterCallback<ClickEvent>(OnShopClicked);
            _dailyRewardButton?.RegisterCallback<ClickEvent>(OnDailyRewardClicked);
            
            // Add hover effects
            AddButtonHoverEffects(_playButton);
            AddButtonHoverEffects(_collectionButton);
            AddButtonHoverEffects(_settingsButton);
            AddButtonHoverEffects(_shopButton);
            AddButtonHoverEffects(_dailyRewardButton);
        }
        
        /// <summary>
        /// Adds hover effects to a button.
        /// </summary>
        private void AddButtonHoverEffects(Button button)
        {
            if (button == null) return;
            
            button.RegisterCallback<PointerEnterEvent>(e =>
            {
                button.style.scale = new Scale(new Vector3(1.05f, 1.05f, 1f));
            });
            
            button.RegisterCallback<PointerLeaveEvent>(e =>
            {
                button.style.scale = new Scale(Vector3.one);
            });
            
            button.RegisterCallback<PointerDownEvent>(e =>
            {
                button.style.scale = new Scale(new Vector3(0.95f, 0.95f, 1f));
            });
            
            button.RegisterCallback<PointerUpEvent>(e =>
            {
                button.style.scale = new Scale(Vector3.one);
            });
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
            
            // Play show animation
            PlayShowAnimation();
        }
        
        public void Hide()
        {
            _root.style.display = DisplayStyle.None;
            _isVisible = false;
        }
        
        public void Refresh()
        {
            UpdateLevelDisplay();
            UpdateGemsDisplay(GameManager.Instance?.Gems ?? 0);
            UpdateLivesDisplay(GameManager.Instance?.Lives ?? Constants.MAX_LIVES);
        }
        
        #endregion
        
        #region UI Updates
        
        /// <summary>
        /// Updates level display.
        /// </summary>
        private void UpdateLevelDisplay()
        {
            int currentLevel = GameManager.Instance?.CurrentLevelIndex ?? 1;
            if (_levelLabel != null)
            {
                _levelLabel.text = $"Level {currentLevel}";
            }
        }
        
        /// <summary>
        /// Updates gems display.
        /// </summary>
        private void UpdateGemsDisplay(int gems)
        {
            if (_gemsLabel != null)
            {
                _gemsLabel.text = FormatNumber(gems);
            }
        }
        
        /// <summary>
        /// Updates lives display.
        /// </summary>
        private void UpdateLivesDisplay(int lives)
        {
            if (_livesLabel != null)
            {
                _livesLabel.text = $"{lives}/{Constants.MAX_LIVES}";
            }
            
            // Show/hide timer based on lives
            if (_livesTimerLabel != null)
            {
                bool showTimer = lives < Constants.MAX_LIVES;
                _livesTimerLabel.style.display = showTimer ? DisplayStyle.Flex : DisplayStyle.None;
            }
        }
        
        /// <summary>
        /// Updates life regeneration timer.
        /// </summary>
        private void UpdateLivesTimer()
        {
            if (_livesTimerLabel == null) return;
            
            // Get timer from LifeSystem via GameManager
            var lifeSystem = GameManager.Instance?.LifeSystemInstance;
            if (lifeSystem != null && !lifeSystem.IsFull)
            {
                _livesTimerLabel.text = lifeSystem.FormattedTimeUntilNextLife;
            }
            else
            {
                _livesTimerLabel.text = "Full!";
            }
        }
        
        /// <summary>
        /// Formats large numbers (e.g., 1.5K).
        /// </summary>
        private string FormatNumber(int value)
        {
            if (value >= 1000000)
            {
                return $"{value / 1000000f:F1}M";
            }
            else if (value >= 1000)
            {
                return $"{value / 1000f:F1}K";
            }
            return value.ToString();
        }
        
        #endregion
        
        #region Animations
        
        /// <summary>
        /// Plays screen show animation.
        /// </summary>
        private void PlayShowAnimation()
        {
            // Animate play button
            if (_playButton != null)
            {
                AnimateButtonBounce(_playButton, 0f);
            }
            
            // Animate other buttons with stagger
            AnimateButtonBounce(_collectionButton, 0.1f);
            AnimateButtonBounce(_settingsButton, 0.15f);
            AnimateButtonBounce(_dailyRewardButton, 0.2f);
        }
        
        /// <summary>
        /// Animates a button with bounce effect.
        /// </summary>
        private void AnimateButtonBounce(Button button, float delay)
        {
            if (button == null) return;
            
            button.style.scale = new Scale(Vector3.zero);
            button.style.opacity = 0;
            
            button.schedule.Execute(() =>
            {
                button.style.opacity = 1;
                button.style.scale = new Scale(new Vector3(1.1f, 1.1f, 1f));
                
                button.schedule.Execute(() =>
                {
                    button.style.scale = new Scale(Vector3.one);
                }).ExecuteLater(100);
                
            }).ExecuteLater((long)(delay * 1000));
        }
        
        #endregion
        
        #region Button Handlers
        
        private void OnPlayClicked(ClickEvent evt)
        {
            AudioManager.Instance?.PlayButtonClick();
            
            // Check if player has lives
            if (GameManager.Instance?.HasLives != true)
            {
                UIManager.Instance?.ShowToast("No lives remaining!");
                // Show ad offer or wait prompt
                return;
            }
            
            // Start game
            int currentLevel = GameManager.Instance?.CurrentLevel ?? 1;
            GameManager.Instance?.StartLevel(currentLevel);
            
            Debug.Log("[HomeScreen] Play clicked");
        }
        
        private void OnCollectionClicked(ClickEvent evt)
        {
            AudioManager.Instance?.PlayButtonClick();
            UIManager.Instance?.ShowScreen(UIScreen.Collection);
            
            Debug.Log("[HomeScreen] Collection clicked");
        }
        
        private void OnSettingsClicked(ClickEvent evt)
        {
            AudioManager.Instance?.PlayButtonClick();
            UIManager.Instance?.ShowScreen(UIScreen.Settings);
            
            Debug.Log("[HomeScreen] Settings clicked");
        }
        
        private void OnShopClicked(ClickEvent evt)
        {
            AudioManager.Instance?.PlayButtonClick();
            UIManager.Instance?.ShowScreen(UIScreen.Shop);
            
            Debug.Log("[HomeScreen] Shop clicked");
        }
        
        private void OnDailyRewardClicked(ClickEvent evt)
        {
            AudioManager.Instance?.PlayButtonClick();
            UIManager.Instance?.ShowPopup("daily-reward-popup");
            
            Debug.Log("[HomeScreen] Daily reward clicked");
        }
        
        #endregion
    }
}
