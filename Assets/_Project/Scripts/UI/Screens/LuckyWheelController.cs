// ============================================================================
// ANIMAL MERGE: UI - LUCKY WHEEL CONTROLLER
// UI Toolkit controller for the lucky wheel popup
// ============================================================================

using System;
using UnityEngine;
using UnityEngine.UIElements;
using AnimalMerge.Core;
using AnimalMerge.Progression;

namespace AnimalMerge.UI
{
    /// <summary>
    /// Controls the Lucky Wheel popup UI.
    /// </summary>
    public class LuckyWheelController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private UIDocument _uiDocument;
        [SerializeField] private VisualTreeAsset _wheelTemplate;
        
        private VisualElement _root;
        private VisualElement _wheelElement;
        private VisualElement _resultPanel;
        private Button _spinFreeBtn;
        private Button _spinAdBtn;
        private Button _spinGemsBtn;
        private Button _claimBtn;
        private Button _closeBtn;
        private Label _spinsRemainingLabel;
        private Label _adSpinsCountLabel;
        private Label _rewardIcon;
        private Label _rewardAmount;
        
        private float _currentRotation = 0f;
        private bool _isAnimating = false;
        
        private void Awake()
        {
            if (_uiDocument == null)
            {
                _uiDocument = GetComponent<UIDocument>();
            }
        }
        
        private void OnEnable()
        {
            SetupUI();
            SubscribeToEvents();
            UpdateUI();
        }
        
        private void OnDisable()
        {
            UnsubscribeFromEvents();
        }
        
        #region Setup
        
        private void SetupUI()
        {
            _root = _uiDocument.rootVisualElement.Q<VisualElement>("lucky-wheel-screen");
            if (_root == null) return;
            
            _wheelElement = _root.Q<VisualElement>("wheel");
            _resultPanel = _root.Q<VisualElement>("result-panel");
            _spinFreeBtn = _root.Q<Button>("spin-free-btn");
            _spinAdBtn = _root.Q<Button>("spin-ad-btn");
            _spinGemsBtn = _root.Q<Button>("spin-gems-btn");
            _claimBtn = _root.Q<Button>("claim-btn");
            _closeBtn = _root.Q<Button>("close-btn");
            _spinsRemainingLabel = _root.Q<Label>("spins-remaining");
            _adSpinsCountLabel = _root.Q<Label>("ad-spins-count");
            _rewardIcon = _root.Q<Label>("reward-icon");
            _rewardAmount = _root.Q<Label>("reward-amount");
            
            // Button callbacks
            _spinFreeBtn?.RegisterCallback<ClickEvent>(evt => OnSpinFreeClicked());
            _spinAdBtn?.RegisterCallback<ClickEvent>(evt => OnSpinAdClicked());
            _spinGemsBtn?.RegisterCallback<ClickEvent>(evt => OnSpinGemsClicked());
            _claimBtn?.RegisterCallback<ClickEvent>(evt => OnClaimClicked());
            _closeBtn?.RegisterCallback<ClickEvent>(evt => Close());
            
            // Hide result panel initially
            _resultPanel?.AddToClassList("hidden");
        }
        
        private void SubscribeToEvents()
        {
            if (LuckyWheelSystem.Instance != null)
            {
                LuckyWheelSystem.Instance.OnSpinStarted += HandleSpinStarted;
                LuckyWheelSystem.Instance.OnSpinComplete += HandleSpinComplete;
                LuckyWheelSystem.Instance.OnFreeSpinsChanged += HandleFreeSpinsChanged;
            }
        }
        
        private void UnsubscribeFromEvents()
        {
            if (LuckyWheelSystem.Instance != null)
            {
                LuckyWheelSystem.Instance.OnSpinStarted -= HandleSpinStarted;
                LuckyWheelSystem.Instance.OnSpinComplete -= HandleSpinComplete;
                LuckyWheelSystem.Instance.OnFreeSpinsChanged -= HandleFreeSpinsChanged;
            }
        }
        
        #endregion
        
        #region UI Updates
        
        private void UpdateUI()
        {
            var wheel = LuckyWheelSystem.Instance;
            if (wheel == null) return;
            
            // Update spin counts
            if (_spinsRemainingLabel != null)
                _spinsRemainingLabel.text = $"Free spins: {wheel.FreeSpinsRemaining}";
            if (_adSpinsCountLabel != null)
                _adSpinsCountLabel.text = $"({wheel.AdSpinsRemaining} left)";
            
            // Update button states
            UpdateButtonStates();
        }
        
        private void UpdateButtonStates()
        {
            var wheel = LuckyWheelSystem.Instance;
            if (wheel == null) return;
            
            bool spinning = wheel.IsSpinning || _isAnimating;
            
            // Free spin button
            _spinFreeBtn?.SetEnabled(wheel.CanSpinFree && !spinning);
            _spinFreeBtn?.EnableInClassList("disabled", !wheel.CanSpinFree || spinning);
            
            // Ad spin button
            _spinAdBtn?.SetEnabled(wheel.CanSpinWithAd && !spinning);
            _spinAdBtn?.EnableInClassList("disabled", !wheel.CanSpinWithAd || spinning);
            
            // Gem spin button
            _spinGemsBtn?.SetEnabled(wheel.CanSpinWithGems && !spinning);
            _spinGemsBtn?.EnableInClassList("disabled", !wheel.CanSpinWithGems || spinning);
        }
        
        #endregion
        
        #region Button Handlers
        
        private void OnSpinFreeClicked()
        {
            HapticFeedback.Instance?.ButtonPress();
            Audio.AudioManager.Instance?.PlaySFX("ui_click");
            LuckyWheelSystem.Instance?.SpinFree();
        }
        
        private void OnSpinAdClicked()
        {
            HapticFeedback.Instance?.ButtonPress();
            Audio.AudioManager.Instance?.PlaySFX("ui_click");
            LuckyWheelSystem.Instance?.SpinWithAd(() => UpdateUI());
        }
        
        private void OnSpinGemsClicked()
        {
            HapticFeedback.Instance?.ButtonPress();
            Audio.AudioManager.Instance?.PlaySFX("ui_click");
            LuckyWheelSystem.Instance?.SpinWithGems();
        }
        
        private void OnClaimClicked()
        {
            HapticFeedback.Instance?.ButtonPress();
            Audio.AudioManager.Instance?.PlaySFX("ui_purchase");
            
            // Hide result, show buttons
            _resultPanel?.AddToClassList("hidden");
            UpdateUI();
        }
        
        public void Show()
        {
            gameObject.SetActive(true);
            _root?.RemoveFromClassList("hidden");
            UpdateUI();
            
            // Animation via USS transitions
            if (_root != null)
            {
                _root.style.scale = new Scale(Vector2.one * 0.8f);
                _root.style.opacity = 0f;
                _root.schedule.Execute(() =>
                {
                    _root.style.scale = new Scale(Vector2.one);
                    _root.style.opacity = 1f;
                }).ExecuteLater(50);
            }
        }
        
        public void Close()
        {
            HapticFeedback.Instance?.ButtonPress();
            Audio.AudioManager.Instance?.PlaySFX("ui_close");
            
            // Animation via USS transitions then hide
            if (_root != null)
            {
                _root.style.scale = new Scale(Vector2.one * 0.8f);
                _root.style.opacity = 0f;
                _root.schedule.Execute(() =>
                {
                    _root.AddToClassList("hidden");
                    gameObject.SetActive(false);
                }).ExecuteLater(200);
            }
            else
            {
                gameObject.SetActive(false);
            }
        }
        
        #endregion
        
        #region Event Handlers
        
        private void HandleSpinStarted()
        {
            _isAnimating = true;
            UpdateButtonStates();
            
            Audio.AudioManager.Instance?.PlaySFX("wheel_spin");
        }
        
        private void HandleSpinComplete(WheelSlot result)
        {
            _isAnimating = false;
            
            // Show result
            ShowResult(result);
        }
        
        private void HandleFreeSpinsChanged(int remaining)
        {
            if (_spinsRemainingLabel != null)
                _spinsRemainingLabel.text = $"Free spins: {remaining}";
            UpdateButtonStates();
        }
        
        private void ShowResult(WheelSlot result)
        {
            // Set reward display
            string icon = result.RewardType switch
            {
                WheelRewardType.Gems => "💎",
                WheelRewardType.Lives => "❤️",
                WheelRewardType.Powerup => "⚡",
                WheelRewardType.DoubleReward => "2️⃣",
                _ => "🎁"
            };
            
            if (_rewardIcon != null)
                _rewardIcon.text = icon;
            if (_rewardAmount != null)
                _rewardAmount.text = result.DisplayName;
            
            // Show result panel
            _resultPanel?.RemoveFromClassList("hidden");
            
            // Sound
            if (result.IsJackpot)
            {
                Audio.AudioManager.Instance?.PlaySFX("jackpot");
            }
            else
            {
                Audio.AudioManager.Instance?.PlaySFX("wheel_win");
            }
        }
        
        #endregion
    }
}
