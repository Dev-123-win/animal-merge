// ============================================================================
// ANIMAL MERGE: GAMEPLAY HUD CONTROLLER
// In-game UI showing moves, goals, powerups
// AAA-Quality Production Code
// ============================================================================

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using AnimalMerge.Core;
using AnimalMerge.Levels;
using AnimalMerge.Audio;

namespace AnimalMerge.UI
{
    /// <summary>
    /// Controls the in-game HUD during gameplay.
    /// </summary>
    public class GameplayHUDController : MonoBehaviour, IScreenController
    {
        #region UI Elements
        
        [Header("UI Document")]
        [SerializeField] private UIDocument _uiDocument;
        
        private VisualElement _root;
        
        // Top Bar
        private Button _pauseButton;
        private Label _levelLabel;
        private Label _movesLabel;
        private Label _scoreLabel;
        
        // Goals
        private VisualElement _goalsContainer;
        private List<VisualElement> _goalElements = new List<VisualElement>();
        
        // Powerups
        private VisualElement _powerupsContainer;
        private Button _hammerButton;
        private Button _shuffleButton;
        private Button _undoButton;
        private Label _hammerCountLabel;
        private Label _shuffleCountLabel;
        private Label _undoCountLabel;
        
        // Combo
        private VisualElement _comboContainer;
        private Label _comboLabel;
        
        #endregion
        
        #region State
        
        private bool _isInitialized;
        private bool _isVisible;
        private int _currentCombo;
        private Coroutine _comboHideCoroutine;
        
        #endregion
        
        #region Unity Lifecycle
        
        private void Awake()
        {
            InitializeUI();
        }
        
        private void Start()
        {
            SubscribeToEvents();
        }
        
        private void OnDestroy()
        {
            UnsubscribeFromEvents();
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
            
            // Query top bar elements
            _pauseButton = _root.Q<Button>("pause-button");
            _levelLabel = _root.Q<Label>("level-label");
            _movesLabel = _root.Q<Label>("moves-label");
            _scoreLabel = _root.Q<Label>("score-label");
            
            // Query goals container
            _goalsContainer = _root.Q("goals-container");
            
            // Query powerups
            _powerupsContainer = _root.Q("powerups-container");
            _hammerButton = _root.Q<Button>("hammer-button");
            _shuffleButton = _root.Q<Button>("shuffle-button");
            _undoButton = _root.Q<Button>("undo-button");
            _hammerCountLabel = _root.Q<Label>("hammer-count");
            _shuffleCountLabel = _root.Q<Label>("shuffle-count");
            _undoCountLabel = _root.Q<Label>("undo-count");
            
            // Query combo
            _comboContainer = _root.Q("combo-container");
            _comboLabel = _root.Q<Label>("combo-label");
            
            // Register callbacks
            RegisterCallbacks();
            
            _isInitialized = true;
            
            Debug.Log("[GameplayHUD] UI Initialized");
        }
        
        /// <summary>
        /// Registers button callbacks.
        /// </summary>
        private void RegisterCallbacks()
        {
            _pauseButton?.RegisterCallback<ClickEvent>(OnPauseClicked);
            _hammerButton?.RegisterCallback<ClickEvent>(OnHammerClicked);
            _shuffleButton?.RegisterCallback<ClickEvent>(OnShuffleClicked);
            _undoButton?.RegisterCallback<ClickEvent>(OnUndoClicked);
        }
        
        /// <summary>
        /// Subscribes to game events.
        /// </summary>
        private void SubscribeToEvents()
        {
            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.OnMoveUsed += HandleMoveUsed;
                LevelManager.Instance.OnLevelStarted += HandleLevelStarted;
            }
            
            if (GoalTracker.FindObjectOfType<GoalTracker>() is GoalTracker tracker)
            {
                tracker.OnGoalProgress += HandleGoalProgress;
                tracker.OnGoalCompleted += HandleGoalCompleted;
            }
            
            if (Merge.MergeController.Instance != null)
            {
                Merge.MergeController.Instance.OnChainReaction += HandleChainReaction;
            }
            
            if (PowerupSystem.Instance != null)
            {
                PowerupSystem.Instance.OnPowerupCountChanged += HandlePowerupCountChanged;
            }
        }
        
        /// <summary>
        /// Unsubscribes from game events.
        /// </summary>
        private void UnsubscribeFromEvents()
        {
            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.OnMoveUsed -= HandleMoveUsed;
                LevelManager.Instance.OnLevelStarted -= HandleLevelStarted;
            }
            
            if (Merge.MergeController.Instance != null)
            {
                Merge.MergeController.Instance.OnChainReaction -= HandleChainReaction;
            }
            
            if (PowerupSystem.Instance != null)
            {
                PowerupSystem.Instance.OnPowerupCountChanged -= HandlePowerupCountChanged;
            }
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
            
            // Hide combo initially
            if (_comboContainer != null)
            {
                _comboContainer.style.display = DisplayStyle.None;
            }
            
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
            UpdateLevelDisplay();
            UpdateMovesDisplay();
            UpdateScoreDisplay();
            UpdateGoalsDisplay();
            UpdatePowerupsDisplay();
        }
        
        #endregion
        
        #region UI Updates
        
        /// <summary>
        /// Updates level number display.
        /// </summary>
        private void UpdateLevelDisplay()
        {
            if (_levelLabel != null)
            {
                int level = LevelManager.Instance?.CurrentLevel?.LevelIndex ?? 1;
                _levelLabel.text = $"Level {level}";
            }
        }
        
        /// <summary>
        /// Updates moves remaining display.
        /// </summary>
        private void UpdateMovesDisplay()
        {
            if (_movesLabel != null)
            {
                int moves = LevelManager.Instance?.MovesRemaining ?? 0;
                _movesLabel.text = moves.ToString();
                
                // Color code based on remaining moves
                if (moves <= 3)
                {
                    _movesLabel.style.color = Constants.COLOR_RED;
                    PulseMoves();
                }
                else if (moves <= 5)
                {
                    _movesLabel.style.color = Constants.COLOR_GOLD;
                }
                else
                {
                    _movesLabel.style.color = Color.white;
                }
            }
        }
        
        /// <summary>
        /// Updates score display.
        /// </summary>
        private void UpdateScoreDisplay()
        {
            if (_scoreLabel != null)
            {
                int score = LevelManager.Instance?.CurrentScore ?? 0;
                _scoreLabel.text = score.ToString("N0");
            }
        }
        
        /// <summary>
        /// Updates goals display.
        /// </summary>
        private void UpdateGoalsDisplay()
        {
            if (_goalsContainer == null) return;
            
            // Clear existing goals
            _goalsContainer.Clear();
            _goalElements.Clear();
            
            var tracker = FindObjectOfType<GoalTracker>();
            if (tracker == null) return;
            
            var goals = tracker.GoalStates;
            
            foreach (var goalState in goals)
            {
                var goalElement = CreateGoalElement(goalState);
                _goalsContainer.Add(goalElement);
                _goalElements.Add(goalElement);
            }
        }
        
        /// <summary>
        /// Creates a goal display element.
        /// </summary>
        private VisualElement CreateGoalElement(GoalState state)
        {
            var container = new VisualElement();
            container.AddToClassList("goal-item");
            container.style.flexDirection = FlexDirection.Row;
            container.style.alignItems = Align.Center;
            container.style.marginBottom = 8;
            
            // Icon
            var icon = new VisualElement();
            icon.AddToClassList("goal-icon");
            icon.style.width = 40;
            icon.style.height = 40;
            icon.style.marginRight = 8;
            container.Add(icon);
            
            // Progress text
            var progressLabel = new Label($"{state.CurrentCount}/{state.RequiredCount}");
            progressLabel.AddToClassList("goal-progress");
            progressLabel.style.fontSize = 16;
            progressLabel.style.color = state.IsCompleted ? Constants.COLOR_GREEN : Color.white;
            container.Add(progressLabel);
            
            // Checkmark if complete
            if (state.IsCompleted)
            {
                var checkmark = new Label("✓");
                checkmark.style.color = Constants.COLOR_GREEN;
                checkmark.style.marginLeft = 8;
                container.Add(checkmark);
            }
            
            return container;
        }
        
        /// <summary>
        /// Updates powerups display.
        /// </summary>
        private void UpdatePowerupsDisplay()
        {
            if (PowerupSystem.Instance == null) return;
            
            int hammerCount = PowerupSystem.Instance.GetPowerupCount(PowerupType.Hammer);
            int shuffleCount = PowerupSystem.Instance.GetPowerupCount(PowerupType.Shuffle);
            int undoCount = PowerupSystem.Instance.GetPowerupCount(PowerupType.Undo);
            
            if (_hammerCountLabel != null) _hammerCountLabel.text = hammerCount.ToString();
            if (_shuffleCountLabel != null) _shuffleCountLabel.text = shuffleCount.ToString();
            if (_undoCountLabel != null) _undoCountLabel.text = undoCount.ToString();
            
            // Disable buttons if no powerups
            SetButtonEnabled(_hammerButton, hammerCount > 0);
            SetButtonEnabled(_shuffleButton, shuffleCount > 0);
            SetButtonEnabled(_undoButton, undoCount > 0);
        }
        
        /// <summary>
        /// Sets button enabled state.
        /// </summary>
        private void SetButtonEnabled(Button button, bool enabled)
        {
            if (button == null) return;
            
            button.SetEnabled(enabled);
            button.style.opacity = enabled ? 1f : 0.5f;
        }
        
        #endregion
        
        #region Combo Display
        
        /// <summary>
        /// Shows combo notification.
        /// </summary>
        private void ShowCombo(int chainCount)
        {
            if (_comboContainer == null || _comboLabel == null) return;
            
            _currentCombo = chainCount;
            
            string comboText = chainCount switch
            {
                2 => "DOUBLE!",
                3 => "TRIPLE!",
                4 => "AMAZING!",
                _ => chainCount > 4 ? "INCREDIBLE!" : "COMBO!"
            };
            
            _comboLabel.text = comboText;
            _comboContainer.style.display = DisplayStyle.Flex;
            
            // Animate
            _comboContainer.style.scale = new Scale(Vector3.zero);
            _comboContainer.schedule.Execute(() =>
            {
                _comboContainer.style.scale = new Scale(new Vector3(1.2f, 1.2f, 1f));
                
                _comboContainer.schedule.Execute(() =>
                {
                    _comboContainer.style.scale = new Scale(Vector3.one);
                }).ExecuteLater(100);
            });
            
            // Hide after delay
            if (_comboHideCoroutine != null)
            {
                StopCoroutine(_comboHideCoroutine);
            }
            _comboHideCoroutine = StartCoroutine(HideComboAfterDelay());
        }
        
        /// <summary>
        /// Hides combo after delay.
        /// </summary>
        private IEnumerator HideComboAfterDelay()
        {
            yield return new WaitForSeconds(1.5f);
            
            if (_comboContainer != null)
            {
                _comboContainer.style.display = DisplayStyle.None;
            }
            
            _comboHideCoroutine = null;
        }
        
        #endregion
        
        #region Animations
        
        /// <summary>
        /// Plays screen show animation.
        /// </summary>
        private void PlayShowAnimation()
        {
            // Slide in top bar
            var topBar = _root.Q("top-bar");
            if (topBar != null)
            {
                topBar.style.translate = new Translate(0, -100);
                topBar.schedule.Execute(() =>
                {
                    topBar.style.translate = new Translate(0, 0);
                }).ExecuteLater(100);
            }
            
            // Slide in powerups
            if (_powerupsContainer != null)
            {
                _powerupsContainer.style.translate = new Translate(0, 100);
                _powerupsContainer.schedule.Execute(() =>
                {
                    _powerupsContainer.style.translate = new Translate(0, 0);
                }).ExecuteLater(200);
            }
        }
        
        /// <summary>
        /// Pulses moves label when low.
        /// </summary>
        private void PulseMoves()
        {
            if (_movesLabel == null) return;
            
            _movesLabel.style.scale = new Scale(new Vector3(1.3f, 1.3f, 1f));
            _movesLabel.schedule.Execute(() =>
            {
                _movesLabel.style.scale = new Scale(Vector3.one);
            }).ExecuteLater(150);
        }
        
        /// <summary>
        /// Animates goal completion.
        /// </summary>
        private void AnimateGoalComplete(int goalIndex)
        {
            if (goalIndex < 0 || goalIndex >= _goalElements.Count) return;
            
            var element = _goalElements[goalIndex];
            element.style.scale = new Scale(new Vector3(1.2f, 1.2f, 1f));
            element.style.backgroundColor = new Color(0.2f, 0.8f, 0.2f, 0.3f);
            
            element.schedule.Execute(() =>
            {
                element.style.scale = new Scale(Vector3.one);
            }).ExecuteLater(200);
        }
        
        #endregion
        
        #region Event Handlers
        
        private void HandleLevelStarted(LevelData levelData)
        {
            Refresh();
        }
        
        private void HandleMoveUsed(int movesUsed, int movesRemaining)
        {
            UpdateMovesDisplay();
            UpdateScoreDisplay();
        }
        
        private void HandleGoalProgress(int goalIndex, int current, int required)
        {
            UpdateGoalsDisplay();
        }
        
        private void HandleGoalCompleted(int goalIndex)
        {
            AnimateGoalComplete(goalIndex);
            AudioManager.Instance?.PlaySFX("goal_complete");
        }
        
        private void HandleChainReaction(int chainCount)
        {
            ShowCombo(chainCount);
        }
        
        private void HandlePowerupCountChanged(PowerupType type, int count)
        {
            UpdatePowerupsDisplay();
        }
        
        #endregion
        
        #region Button Handlers
        
        private void OnPauseClicked(ClickEvent evt)
        {
            AudioManager.Instance?.PlayButtonClick();
            UIManager.Instance?.ShowPauseMenu();
        }
        
        private void OnHammerClicked(ClickEvent evt)
        {
            AudioManager.Instance?.PlayButtonClick();
            PowerupSystem.Instance?.EnterPowerupMode(PowerupType.Hammer);
        }
        
        private void OnShuffleClicked(ClickEvent evt)
        {
            AudioManager.Instance?.PlayButtonClick();
            PowerupSystem.Instance?.EnterPowerupMode(PowerupType.Shuffle);
        }
        
        private void OnUndoClicked(ClickEvent evt)
        {
            AudioManager.Instance?.PlayButtonClick();
            PowerupSystem.Instance?.EnterPowerupMode(PowerupType.Undo);
        }
        
        #endregion
    }
}
