// ============================================================================
// ANIMAL MERGE: LEVEL COMPLETE CONTROLLER
// Victory screen with star display and rewards
// AAA-Quality Production Code
// ============================================================================

using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;
using AnimalMerge.Core;
using AnimalMerge.Levels;
using AnimalMerge.Audio;

namespace AnimalMerge.UI
{
    /// <summary>
    /// Controls the level complete/victory screen.
    /// </summary>
    public class LevelCompleteController : MonoBehaviour, IScreenController
    {
        #region UI Elements
        
        [Header("UI Document")]
        [SerializeField] private UIDocument _uiDocument;
        
        private VisualElement _root;
        private Label _levelLabel;
        private VisualElement _starsContainer;
        private VisualElement[] _stars = new VisualElement[3];
        private Label _scoreLabel;
        private Label _movesLabel;
        private Label _gemsLabel;
        private Button _nextButton;
        private Button _replayButton;
        private Button _homeButton;
        private Button _doubleRewardButton;
        
        #endregion
        
        #region State
        
        private bool _isInitialized;
        private bool _isVisible;
        private LevelResult _currentResult;
        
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
            _levelLabel = _root.Q<Label>("level-label");
            _starsContainer = _root.Q("stars-container");
            _scoreLabel = _root.Q<Label>("score-label");
            _movesLabel = _root.Q<Label>("moves-label");
            _gemsLabel = _root.Q<Label>("gems-label");
            
            _nextButton = _root.Q<Button>("next-button");
            _replayButton = _root.Q<Button>("replay-button");
            _homeButton = _root.Q<Button>("home-button");
            _doubleRewardButton = _root.Q<Button>("double-reward-button");
            
            // Query stars
            for (int i = 0; i < 3; i++)
            {
                _stars[i] = _root.Q($"star-{i + 1}");
            }
            
            // Register callbacks
            RegisterCallbacks();
            
            _isInitialized = true;
            
            Debug.Log("[LevelComplete] UI Initialized");
        }
        
        /// <summary>
        /// Registers button callbacks.
        /// </summary>
        private void RegisterCallbacks()
        {
            _nextButton?.RegisterCallback<ClickEvent>(OnNextClicked);
            _replayButton?.RegisterCallback<ClickEvent>(OnReplayClicked);
            _homeButton?.RegisterCallback<ClickEvent>(OnHomeClicked);
            _doubleRewardButton?.RegisterCallback<ClickEvent>(OnDoubleRewardClicked);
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
            
            UpdateDisplay();
            StartCoroutine(PlayShowAnimationSequence());
        }
        
        public void Hide()
        {
            _root.style.display = DisplayStyle.None;
            _isVisible = false;
        }
        
        public void Refresh()
        {
            UpdateDisplay();
        }
        
        #endregion
        
        #region Public API
        
        /// <summary>
        /// Sets the level result to display.
        /// </summary>
        public void SetResult(LevelResult result)
        {
            _currentResult = result;
        }
        
        #endregion
        
        #region UI Updates
        
        /// <summary>
        /// Updates all display elements.
        /// </summary>
        private void UpdateDisplay()
        {
            // Level label
            if (_levelLabel != null)
            {
                _levelLabel.text = $"Level {_currentResult.LevelIndex} Complete!";
            }
            
            // Score
            if (_scoreLabel != null)
            {
                _scoreLabel.text = _currentResult.Score.ToString("N0");
            }
            
            // Moves remaining
            if (_movesLabel != null)
            {
                _movesLabel.text = $"{_currentResult.MovesRemaining} moves remaining";
            }
            
            // Gems earned
            if (_gemsLabel != null)
            {
                _gemsLabel.text = $"+{_currentResult.GemsEarned}";
            }
            
            // Reset stars for animation
            ResetStars();
        }
        
        /// <summary>
        /// Resets stars to hidden state.
        /// </summary>
        private void ResetStars()
        {
            foreach (var star in _stars)
            {
                if (star != null)
                {
                    star.style.scale = new Scale(Vector3.zero);
                    star.style.opacity = 0.3f;
                    star.RemoveFromClassList("star-earned");
                }
            }
        }
        
        #endregion
        
        #region Animations
        
        /// <summary>
        /// Plays the full show sequence with animations.
        /// </summary>
        private IEnumerator PlayShowAnimationSequence()
        {
            // Play victory music/sfx
            AudioManager.Instance?.PlayLevelComplete(_currentResult.StarRating);
            
            // Fade in background
            _root.style.opacity = 0;
            float elapsed = 0f;
            while (elapsed < 0.3f)
            {
                elapsed += Time.deltaTime;
                _root.style.opacity = elapsed / 0.3f;
                yield return null;
            }
            _root.style.opacity = 1;
            
            yield return new WaitForSeconds(0.2f);
            
            // Animate stars
            for (int i = 0; i < _currentResult.StarRating && i < 3; i++)
            {
                yield return AnimateStar(i);
                yield return new WaitForSeconds(0.3f);
            }
            
            yield return new WaitForSeconds(0.2f);
            
            // Animate buttons
            AnimateButtonsIn();
            
            // Show confetti
            if (_currentResult.StarRating >= 3)
            {
                Merge.MergeVFXController.Instance?.PlayConfetti(Vector3.zero, 3);
            }
        }
        
        /// <summary>
        /// Animates a star appearing.
        /// </summary>
        private IEnumerator AnimateStar(int index)
        {
            if (index < 0 || index >= _stars.Length || _stars[index] == null)
            {
                yield break;
            }
            
            var star = _stars[index];
            star.AddToClassList("star-earned");
            star.style.opacity = 1;
            
            // Pop in animation
            float duration = 0.3f;
            float elapsed = 0f;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                
                // Overshoot bounce
                float scale;
                if (t < 0.6f)
                {
                    scale = Mathf.Lerp(0f, 1.3f, t / 0.6f);
                }
                else
                {
                    scale = Mathf.Lerp(1.3f, 1f, (t - 0.6f) / 0.4f);
                }
                
                star.style.scale = new Scale(new Vector3(scale, scale, 1f));
                yield return null;
            }
            
            star.style.scale = new Scale(Vector3.one);
            
            // Play star sound
            AudioManager.Instance?.PlaySFX("star_earn");
            
            // Haptic
            InputManager.Instance?.TriggerHaptic(HapticIntensity.Medium);
        }
        
        /// <summary>
        /// Animates buttons sliding in.
        /// </summary>
        private void AnimateButtonsIn()
        {
            AnimateButtonIn(_nextButton, 0f);
            AnimateButtonIn(_replayButton, 0.1f);
            AnimateButtonIn(_homeButton, 0.15f);
            AnimateButtonIn(_doubleRewardButton, 0.2f);
        }
        
        /// <summary>
        /// Animates a single button sliding in.
        /// </summary>
        private void AnimateButtonIn(Button button, float delay)
        {
            if (button == null) return;
            
            button.style.opacity = 0;
            button.style.translate = new Translate(0, 50);
            
            button.schedule.Execute(() =>
            {
                button.style.opacity = 1;
                button.style.translate = new Translate(0, 0);
            }).ExecuteLater((long)(delay * 1000) + 100);
        }
        
        #endregion
        
        #region Button Handlers
        
        private void OnNextClicked(ClickEvent evt)
        {
            AudioManager.Instance?.PlayButtonClick();
            
            // Check lives
            if (GameManager.Instance?.HasLives != true)
            {
                UIManager.Instance?.ShowToast("No lives remaining!");
                return;
            }
            
            Hide();
            LevelManager.Instance?.LoadNextLevel();
        }
        
        private void OnReplayClicked(ClickEvent evt)
        {
            AudioManager.Instance?.PlayButtonClick();
            
            // Check lives
            if (GameManager.Instance?.HasLives != true)
            {
                UIManager.Instance?.ShowToast("No lives remaining!");
                return;
            }
            
            Hide();
            LevelManager.Instance?.RestartLevel();
        }
        
        private void OnHomeClicked(ClickEvent evt)
        {
            AudioManager.Instance?.PlayButtonClick();
            Hide();
            GameManager.Instance?.ChangeState(GameState.Home);
        }
        
        private void OnDoubleRewardClicked(ClickEvent evt)
        {
            AudioManager.Instance?.PlayButtonClick();
            
            // TODO: Show rewarded ad
            Debug.Log("[LevelComplete] Double reward ad requested");
            
            // After ad watched, double gems
            int doubledGems = _currentResult.GemsEarned;
            GameManager.Instance?.AddGems(doubledGems);
            
            // Update display
            if (_gemsLabel != null)
            {
                _gemsLabel.text = $"+{_currentResult.GemsEarned * 2}";
                _gemsLabel.style.color = Constants.COLOR_GOLD;
            }
            
            // Disable button
            _doubleRewardButton.SetEnabled(false);
            _doubleRewardButton.style.opacity = 0.5f;
            
            UIManager.Instance?.ShowToast($"+{doubledGems} bonus gems!");
        }
        
        #endregion
    }
}
