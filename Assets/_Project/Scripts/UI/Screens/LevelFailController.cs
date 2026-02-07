// ============================================================================
// ANIMAL MERGE: LEVEL FAIL CONTROLLER
// Failure screen with retry and continue options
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
    /// Controls the level fail screen.
    /// </summary>
    public class LevelFailController : MonoBehaviour, IScreenController
    {
        #region UI Elements
        
        [Header("UI Document")]
        [SerializeField] private UIDocument _uiDocument;
        
        private VisualElement _root;
        private Label _levelLabel;
        private Label _failReasonLabel;
        private Label _progressLabel;
        private ProgressBar _progressBar;
        private Button _retryButton;
        private Button _continueButton;
        private Button _homeButton;
        private Button _addMovesButton;
        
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
            _failReasonLabel = _root.Q<Label>("fail-reason-label");
            _progressLabel = _root.Q<Label>("progress-label");
            _progressBar = _root.Q<ProgressBar>("progress-bar");
            
            _retryButton = _root.Q<Button>("retry-button");
            _continueButton = _root.Q<Button>("continue-button");
            _homeButton = _root.Q<Button>("home-button");
            _addMovesButton = _root.Q<Button>("add-moves-button");
            
            // Register callbacks
            RegisterCallbacks();
            
            _isInitialized = true;
            
            Debug.Log("[LevelFail] UI Initialized");
        }
        
        /// <summary>
        /// Registers button callbacks.
        /// </summary>
        private void RegisterCallbacks()
        {
            _retryButton?.RegisterCallback<ClickEvent>(OnRetryClicked);
            _continueButton?.RegisterCallback<ClickEvent>(OnContinueClicked);
            _homeButton?.RegisterCallback<ClickEvent>(OnHomeClicked);
            _addMovesButton?.RegisterCallback<ClickEvent>(OnAddMovesClicked);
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
            StartCoroutine(PlayShowAnimation());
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
                _levelLabel.text = $"Level {_currentResult.LevelIndex}";
            }
            
            // Fail reason
            if (_failReasonLabel != null)
            {
                string reason = _currentResult.FailReason switch
                {
                    FailReason.NoMovesLeft => "Out of Moves!",
                    FailReason.TimedOut => "Time's Up!",
                    FailReason.PlayerQuit => "Level Quit",
                    _ => "Level Failed"
                };
                _failReasonLabel.text = reason;
            }
            
            // Progress
            var tracker = FindObjectOfType<GoalTracker>();
            float progress = tracker?.CompletionPercentage ?? 0f;
            
            if (_progressLabel != null)
            {
                _progressLabel.text = $"{Mathf.RoundToInt(progress * 100)}% Complete";
            }
            
            if (_progressBar != null)
            {
                _progressBar.value = progress * 100f;
            }
            
            // Check lives for retry button
            bool hasLives = GameManager.Instance?.HasLives == true;
            if (_retryButton != null)
            {
                _retryButton.SetEnabled(hasLives);
                _retryButton.style.opacity = hasLives ? 1f : 0.5f;
            }
            
            // Show/hide add moves based on fail reason
            if (_addMovesButton != null)
            {
                bool showAddMoves = _currentResult.FailReason == FailReason.NoMovesLeft && progress > 0.5f;
                _addMovesButton.style.display = showAddMoves ? DisplayStyle.Flex : DisplayStyle.None;
            }
        }
        
        #endregion
        
        #region Animations
        
        /// <summary>
        /// Plays show animation.
        /// </summary>
        private IEnumerator PlayShowAnimation()
        {
            // Play fail sound
            AudioManager.Instance?.PlayLevelFail();
            
            // Fade in
            _root.style.opacity = 0;
            float elapsed = 0f;
            while (elapsed < 0.3f)
            {
                elapsed += Time.deltaTime;
                _root.style.opacity = elapsed / 0.3f;
                yield return null;
            }
            _root.style.opacity = 1;
            
            // Shake effect
            InputManager.Instance?.TriggerHaptic(HapticIntensity.Heavy);
            Merge.CameraController.Instance?.Shake(0.5f, 0.3f);
            
            yield return new WaitForSeconds(0.3f);
            
            // Animate buttons
            AnimateButtonsIn();
        }
        
        /// <summary>
        /// Animates buttons appearing.
        /// </summary>
        private void AnimateButtonsIn()
        {
            AnimateButton(_retryButton, 0f);
            AnimateButton(_continueButton, 0.1f);
            AnimateButton(_homeButton, 0.15f);
            AnimateButton(_addMovesButton, 0.2f);
        }
        
        /// <summary>
        /// Animates a button.
        /// </summary>
        private void AnimateButton(Button button, float delay)
        {
            if (button == null) return;
            
            button.style.opacity = 0;
            button.style.scale = new Scale(new Vector3(0.8f, 0.8f, 1f));
            
            button.schedule.Execute(() =>
            {
                button.style.opacity = 1;
                button.style.scale = new Scale(Vector3.one);
            }).ExecuteLater((long)(delay * 1000) + 100);
        }
        
        #endregion
        
        #region Button Handlers
        
        private void OnRetryClicked(ClickEvent evt)
        {
            AudioManager.Instance?.PlayButtonClick();
            
            if (GameManager.Instance?.HasLives != true)
            {
                UIManager.Instance?.ShowToast("No lives remaining!");
                return;
            }
            
            Hide();
            LevelManager.Instance?.RestartLevel();
        }
        
        private void OnContinueClicked(ClickEvent evt)
        {
            AudioManager.Instance?.PlayButtonClick();
            
            // Continue with ad - gives extra moves
            Debug.Log("[LevelFail] Continue with ad requested");
            
            // TODO: Show rewarded ad, then continue level with extra moves
            UIManager.Instance?.ShowToast("Watch ad for +5 moves");
        }
        
        private void OnHomeClicked(ClickEvent evt)
        {
            AudioManager.Instance?.PlayButtonClick();
            Hide();
            LevelManager.Instance?.ExitLevel();
            GameManager.Instance?.ChangeState(GameState.Home);
        }
        
        private void OnAddMovesClicked(ClickEvent evt)
        {
            AudioManager.Instance?.PlayButtonClick();
            
            // Add moves via ad
            Debug.Log("[LevelFail] Add moves via ad requested");
            
            // TODO: Show rewarded ad, then add moves
            UIManager.Instance?.ShowToast("Watch ad for +5 moves");
        }
        
        #endregion
    }
}
