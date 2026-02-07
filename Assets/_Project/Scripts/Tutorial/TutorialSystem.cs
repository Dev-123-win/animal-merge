// ============================================================================
// ANIMAL MERGE: TUTORIAL SYSTEM
// First-time player guidance and onboarding
// AAA-Quality Production Code
// ============================================================================

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using AnimalMerge.Core;
using AnimalMerge.Audio;

namespace AnimalMerge.Tutorial
{
    /// <summary>
    /// Manages the tutorial and onboarding experience.
    /// </summary>
    public class TutorialSystem : MonoBehaviour
    {
        #region Singleton
        
        private static TutorialSystem _instance;
        public static TutorialSystem Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<TutorialSystem>();
                }
                return _instance;
            }
        }
        
        #endregion
        
        #region Events
        
        /// <summary>Fired when tutorial starts.</summary>
        public event Action OnTutorialStarted;
        
        /// <summary>Fired when a step completes.</summary>
        public event Action<int, TutorialStep> OnStepCompleted;
        
        /// <summary>Fired when tutorial ends.</summary>
        public event Action OnTutorialCompleted;
        
        /// <summary>Fired when tutorial is skipped.</summary>
        public event Action OnTutorialSkipped;
        
        #endregion
        
        #region Configuration
        
        [Header("Configuration")]
        [SerializeField] private List<TutorialStep> _steps = new List<TutorialStep>();
        [SerializeField] private bool _allowSkip = true;
        [SerializeField] private float _highlightPulseDuration = 0.5f;
        
        [Header("UI References")]
        [SerializeField] private UIDocument _tutorialUIDocument;
        
        #endregion
        
        #region State
        
        private int _currentStepIndex = -1;
        private TutorialStep _currentStep;
        private bool _isActive;
        private bool _isWaitingForAction;
        private HashSet<string> _completedTutorials = new HashSet<string>();
        
        public bool IsActive => _isActive;
        public int CurrentStepIndex => _currentStepIndex;
        public TutorialStep CurrentStep => _currentStep;
        
        // UI Elements
        private VisualElement _tutorialRoot;
        private VisualElement _overlay;
        private VisualElement _spotlight;
        private VisualElement _dialogBox;
        private Label _dialogText;
        private Button _nextButton;
        private Button _skipButton;
        private VisualElement _handPointer;
        
        #endregion
        
        #region Unity Lifecycle
        
        private void Awake()
        {
            _instance = this;
            
            if (_steps.Count == 0)
            {
                InitializeDefaultSteps();
            }
        }
        
        private void Start()
        {
            LoadCompletedTutorials();
            InitializeUI();
        }
        
        private void Update()
        {
            if (_isActive && _isWaitingForAction)
            {
                CheckActionCompletion();
            }
        }
        
        #endregion
        
        #region Initialization
        
        /// <summary>
        /// Initializes default tutorial steps.
        /// </summary>
        private void InitializeDefaultSteps()
        {
            _steps = new List<TutorialStep>
            {
                new TutorialStep
                {
                    StepId = "welcome",
                    Title = "Welcome to Animal Merge!",
                    Message = "Let's learn how to play! Tap anywhere to continue.",
                    Type = TutorialStepType.Dialog,
                    Position = DialogPosition.Center
                },
                new TutorialStep
                {
                    StepId = "tap_animal",
                    Title = "Select an Animal",
                    Message = "Tap on any animal to select it.",
                    Type = TutorialStepType.HighlightArea,
                    TargetArea = "grid-area",
                    RequiredAction = TutorialAction.TapAnimal
                },
                new TutorialStep
                {
                    StepId = "drag_merge",
                    Title = "Drag to Merge",
                    Message = "Find matching animals nearby and drag to merge them together!",
                    Type = TutorialStepType.HighlightArea,
                    RequiredAction = TutorialAction.MergeAnimals,
                    ShowHandPointer = true
                },
                new TutorialStep
                {
                    StepId = "explain_goals",
                    Title = "Complete Goals",
                    Message = "Collect the required animals to complete the level!",
                    Type = TutorialStepType.HighlightElement,
                    TargetElement = "goals-container",
                    Position = DialogPosition.Bottom
                },
                new TutorialStep
                {
                    StepId = "explain_moves",
                    Title = "Watch Your Moves",
                    Message = "Each merge uses one move. Plan wisely!",
                    Type = TutorialStepType.HighlightElement,
                    TargetElement = "moves-label",
                    Position = DialogPosition.Bottom
                },
                new TutorialStep
                {
                    StepId = "explain_powerups",
                    Title = "Use Powerups",
                    Message = "When stuck, use powerups to help! The hammer destroys animals, shuffle rearranges, and undo reverses your last move.",
                    Type = TutorialStepType.HighlightElement,
                    TargetElement = "powerups-container",
                    Position = DialogPosition.Top
                },
                new TutorialStep
                {
                    StepId = "complete",
                    Title = "You're Ready!",
                    Message = "Great job! Now complete this level to continue your adventure!",
                    Type = TutorialStepType.Dialog,
                    Position = DialogPosition.Center
                }
            };
        }
        
        /// <summary>
        /// Initializes tutorial UI.
        /// </summary>
        private void InitializeUI()
        {
            if (_tutorialUIDocument == null) return;
            
            _tutorialRoot = _tutorialUIDocument.rootVisualElement;
            
            // Create overlay
            _overlay = new VisualElement();
            _overlay.name = "tutorial-overlay";
            _overlay.style.position = Position.Absolute;
            _overlay.style.left = 0;
            _overlay.style.right = 0;
            _overlay.style.top = 0;
            _overlay.style.bottom = 0;
            _overlay.style.backgroundColor = new Color(0, 0, 0, 0.7f);
            _overlay.style.display = DisplayStyle.None;
            _tutorialRoot.Add(_overlay);
            
            // Create spotlight (hole in overlay)
            _spotlight = new VisualElement();
            _spotlight.name = "spotlight";
            _spotlight.style.position = Position.Absolute;
            _spotlight.style.backgroundColor = Color.clear;
            _spotlight.style.borderTopLeftRadius = 16;
            _spotlight.style.borderTopRightRadius = 16;
            _spotlight.style.borderBottomLeftRadius = 16;
            _spotlight.style.borderBottomRightRadius = 16;
            _overlay.Add(_spotlight);
            
            // Create dialog box
            _dialogBox = new VisualElement();
            _dialogBox.name = "dialog-box";
            _dialogBox.style.position = Position.Absolute;
            _dialogBox.style.backgroundColor = new Color(0.1f, 0.1f, 0.2f, 0.95f);
            _dialogBox.style.borderTopLeftRadius = 16;
            _dialogBox.style.borderTopRightRadius = 16;
            _dialogBox.style.borderBottomLeftRadius = 16;
            _dialogBox.style.borderBottomRightRadius = 16;
            _dialogBox.style.paddingTop = 24;
            _dialogBox.style.paddingBottom = 24;
            _dialogBox.style.paddingLeft = 24;
            _dialogBox.style.paddingRight = 24;
            _dialogBox.style.minWidth = 300;
            _dialogBox.style.maxWidth = 400;
            _dialogBox.style.borderTopWidth = 2;
            _dialogBox.style.borderRightWidth = 2;
            _dialogBox.style.borderBottomWidth = 2;
            _dialogBox.style.borderLeftWidth = 2;
            _dialogBox.style.borderTopColor = Constants.COLOR_PRIMARY;
            _dialogBox.style.borderRightColor = Constants.COLOR_PRIMARY;
            _dialogBox.style.borderBottomColor = Constants.COLOR_PRIMARY;
            _dialogBox.style.borderLeftColor = Constants.COLOR_PRIMARY;
            _overlay.Add(_dialogBox);
            
            // Dialog text
            _dialogText = new Label();
            _dialogText.name = "dialog-text";
            _dialogText.style.color = Color.white;
            _dialogText.style.fontSize = 18;
            _dialogText.style.whiteSpace = WhiteSpace.Normal;
            _dialogText.style.marginBottom = 16;
            _dialogBox.Add(_dialogText);
            
            // Button container
            var buttonContainer = new VisualElement();
            buttonContainer.style.flexDirection = FlexDirection.Row;
            buttonContainer.style.justifyContent = Justify.SpaceBetween;
            _dialogBox.Add(buttonContainer);
            
            // Skip button
            _skipButton = new Button(() => SkipTutorial());
            _skipButton.text = "Skip";
            _skipButton.style.backgroundColor = Color.clear;
            _skipButton.style.color = new Color(0.6f, 0.6f, 0.6f);
            buttonContainer.Add(_skipButton);
            
            // Next button
            _nextButton = new Button(() => AdvanceStep());
            _nextButton.text = "Next";
            _nextButton.style.backgroundColor = Constants.COLOR_PRIMARY;
            _nextButton.style.color = Color.white;
            _nextButton.style.paddingLeft = 24;
            _nextButton.style.paddingRight = 24;
            _nextButton.style.borderTopLeftRadius = 8;
            _nextButton.style.borderTopRightRadius = 8;
            _nextButton.style.borderBottomLeftRadius = 8;
            _nextButton.style.borderBottomRightRadius = 8;
            buttonContainer.Add(_nextButton);
            
            // Hand pointer
            _handPointer = new VisualElement();
            _handPointer.name = "hand-pointer";
            _handPointer.style.position = Position.Absolute;
            _handPointer.style.width = 48;
            _handPointer.style.height = 48;
            _handPointer.style.display = DisplayStyle.None;
            _overlay.Add(_handPointer);
        }
        
        /// <summary>
        /// Loads completed tutorials from save.
        /// </summary>
        private void LoadCompletedTutorials()
        {
            var saveData = SaveSystem.Instance?.Load();
            if (saveData?.CompletedTutorials != null)
            {
                _completedTutorials = new HashSet<string>(saveData.CompletedTutorials);
            }
        }
        
        /// <summary>
        /// Saves completed tutorials.
        /// </summary>
        private void SaveCompletedTutorials()
        {
            var saveData = SaveSystem.Instance?.Load() ?? new SaveData();
            saveData.CompletedTutorials = new List<string>(_completedTutorials);
            SaveSystem.Instance?.Save(saveData);
        }
        
        #endregion
        
        #region Tutorial Control
        
        /// <summary>
        /// Starts a tutorial by ID.
        /// </summary>
        public void StartTutorial(string tutorialId = "main")
        {
            if (_completedTutorials.Contains(tutorialId))
            {
                Debug.Log($"[Tutorial] Tutorial '{tutorialId}' already completed.");
                return;
            }
            
            if (_isActive)
            {
                Debug.LogWarning("[Tutorial] Tutorial already in progress.");
                return;
            }
            
            _isActive = true;
            _currentStepIndex = -1;
            
            // Show overlay
            if (_overlay != null)
            {
                _overlay.style.display = DisplayStyle.Flex;
            }
            
            // Pause game
            Time.timeScale = 0f;
            
            OnTutorialStarted?.Invoke();
            
            // Start first step
            AdvanceStep();
            
            Debug.Log("[Tutorial] Tutorial started.");
        }
        
        /// <summary>
        /// Advances to next step.
        /// </summary>
        public void AdvanceStep()
        {
            // Mark current step complete
            if (_currentStep != null)
            {
                OnStepCompleted?.Invoke(_currentStepIndex, _currentStep);
            }
            
            _currentStepIndex++;
            
            // Check if tutorial complete
            if (_currentStepIndex >= _steps.Count)
            {
                CompleteTutorial();
                return;
            }
            
            _currentStep = _steps[_currentStepIndex];
            ShowStep(_currentStep);
            
            // Play sound
            AudioManager.Instance?.PlaySFX("tutorial_advance");
        }
        
        /// <summary>
        /// Shows a tutorial step.
        /// </summary>
        private void ShowStep(TutorialStep step)
        {
            // Update dialog
            _dialogText.text = $"<b>{step.Title}</b>\n\n{step.Message}";
            
            // Position dialog
            PositionDialog(step.Position);
            
            // Handle step type
            switch (step.Type)
            {
                case TutorialStepType.Dialog:
                    _spotlight.style.display = DisplayStyle.None;
                    _isWaitingForAction = false;
                    break;
                    
                case TutorialStepType.HighlightElement:
                case TutorialStepType.HighlightArea:
                    HighlightTarget(step);
                    _isWaitingForAction = step.RequiredAction != TutorialAction.None;
                    break;
            }
            
            // Show/hide buttons based on action requirement
            if (step.RequiredAction != TutorialAction.None)
            {
                _nextButton.style.display = DisplayStyle.None;
            }
            else
            {
                _nextButton.style.display = DisplayStyle.Flex;
                _nextButton.text = _currentStepIndex >= _steps.Count - 1 ? "Finish" : "Next";
            }
            
            // Skip button visibility
            _skipButton.style.display = _allowSkip ? DisplayStyle.Flex : DisplayStyle.None;
            
            // Hand pointer
            if (step.ShowHandPointer && _handPointer != null)
            {
                _handPointer.style.display = DisplayStyle.Flex;
                StartCoroutine(AnimateHandPointer());
            }
            else if (_handPointer != null)
            {
                _handPointer.style.display = DisplayStyle.None;
            }
            
            Debug.Log($"[Tutorial] Showing step {_currentStepIndex + 1}: {step.Title}");
        }
        
        /// <summary>
        /// Positions the dialog box.
        /// </summary>
        private void PositionDialog(DialogPosition position)
        {
            if (_dialogBox == null) return;
            
            switch (position)
            {
                case DialogPosition.Top:
                    _dialogBox.style.top = 50;
                    _dialogBox.style.bottom = StyleKeyword.Auto;
                    _dialogBox.style.left = Length.Percent(50);
                    _dialogBox.style.translate = new Translate(Length.Percent(-50), 0);
                    break;
                    
                case DialogPosition.Center:
                    _dialogBox.style.top = Length.Percent(50);
                    _dialogBox.style.left = Length.Percent(50);
                    _dialogBox.style.translate = new Translate(Length.Percent(-50), Length.Percent(-50));
                    break;
                    
                case DialogPosition.Bottom:
                    _dialogBox.style.top = StyleKeyword.Auto;
                    _dialogBox.style.bottom = 100;
                    _dialogBox.style.left = Length.Percent(50);
                    _dialogBox.style.translate = new Translate(Length.Percent(-50), 0);
                    break;
            }
        }
        
        /// <summary>
        /// Highlights a target element or area.
        /// </summary>
        private void HighlightTarget(TutorialStep step)
        {
            // For now, just show spotlight in center
            // In production, you'd find the actual element and position spotlight over it
            if (_spotlight != null)
            {
                _spotlight.style.display = DisplayStyle.Flex;
                _spotlight.style.left = Length.Percent(25);
                _spotlight.style.right = Length.Percent(25);
                _spotlight.style.top = Length.Percent(30);
                _spotlight.style.bottom = Length.Percent(30);
                
                // Pulse animation
                StartCoroutine(PulseSpotlight());
            }
        }
        
        /// <summary>
        /// Completes the tutorial.
        /// </summary>
        private void CompleteTutorial()
        {
            _isActive = false;
            _currentStep = null;
            _currentStepIndex = -1;
            
            // Hide overlay
            if (_overlay != null)
            {
                _overlay.style.display = DisplayStyle.None;
            }
            
            // Resume game
            Time.timeScale = 1f;
            
            // Mark complete
            _completedTutorials.Add("main");
            SaveCompletedTutorials();
            
            OnTutorialCompleted?.Invoke();
            AudioManager.Instance?.PlaySFX("tutorial_complete");
            
            Debug.Log("[Tutorial] Tutorial completed!");
        }
        
        /// <summary>
        /// Skips the tutorial.
        /// </summary>
        public void SkipTutorial()
        {
            if (!_allowSkip) return;
            
            _isActive = false;
            _currentStep = null;
            
            // Hide overlay
            if (_overlay != null)
            {
                _overlay.style.display = DisplayStyle.None;
            }
            
            // Resume game
            Time.timeScale = 1f;
            
            // Mark complete
            _completedTutorials.Add("main");
            SaveCompletedTutorials();
            
            OnTutorialSkipped?.Invoke();
            
            Debug.Log("[Tutorial] Tutorial skipped.");
        }
        
        #endregion
        
        #region Action Detection
        
        /// <summary>
        /// Checks if the required action was completed.
        /// </summary>
        private void CheckActionCompletion()
        {
            if (_currentStep == null) return;
            
            // In production, you'd check actual game events
            // For now, just advance after a delay for demo purposes
        }
        
        /// <summary>
        /// Called when player completes an action.
        /// </summary>
        public void NotifyAction(TutorialAction action)
        {
            if (!_isActive || _currentStep == null) return;
            
            if (_currentStep.RequiredAction == action)
            {
                _isWaitingForAction = false;
                AdvanceStep();
            }
        }
        
        #endregion
        
        #region Animations
        
        /// <summary>
        /// Pulses the spotlight.
        /// </summary>
        private IEnumerator PulseSpotlight()
        {
            while (_isActive && _spotlight != null && _spotlight.style.display == DisplayStyle.Flex)
            {
                // Grow
                float elapsed = 0f;
                while (elapsed < _highlightPulseDuration / 2)
                {
                    elapsed += Time.unscaledDeltaTime;
                    float scale = 1f + (0.05f * (elapsed / (_highlightPulseDuration / 2)));
                    _spotlight.style.scale = new Scale(new Vector3(scale, scale, 1f));
                    yield return null;
                }
                
                // Shrink
                elapsed = 0f;
                while (elapsed < _highlightPulseDuration / 2)
                {
                    elapsed += Time.unscaledDeltaTime;
                    float scale = 1.05f - (0.05f * (elapsed / (_highlightPulseDuration / 2)));
                    _spotlight.style.scale = new Scale(new Vector3(scale, scale, 1f));
                    yield return null;
                }
            }
        }
        
        /// <summary>
        /// Animates the hand pointer.
        /// </summary>
        private IEnumerator AnimateHandPointer()
        {
            while (_isActive && _handPointer != null && _handPointer.style.display == DisplayStyle.Flex)
            {
                // Move down
                float elapsed = 0f;
                while (elapsed < 0.5f)
                {
                    elapsed += Time.unscaledDeltaTime;
                    float offset = 10f * Mathf.Sin((elapsed / 0.5f) * Mathf.PI);
                    _handPointer.style.translate = new Translate(0, offset);
                    yield return null;
                }
                
                yield return new WaitForSecondsRealtime(0.2f);
            }
        }
        
        #endregion
        
        #region Utility
        
        /// <summary>
        /// Checks if the main tutorial is completed.
        /// </summary>
        public bool IsTutorialCompleted(string tutorialId = "main")
        {
            return _completedTutorials.Contains(tutorialId);
        }
        
        /// <summary>
        /// Resets tutorial completion (for testing).
        /// </summary>
        [ContextMenu("Debug: Reset Tutorial")]
        public void ResetTutorial()
        {
            _completedTutorials.Clear();
            SaveCompletedTutorials();
            Debug.Log("[Tutorial] Tutorial reset.");
        }
        
        #endregion
    }
    
    /// <summary>
    /// Data for a tutorial step.
    /// </summary>
    [Serializable]
    public class TutorialStep
    {
        public string StepId;
        public string Title;
        [TextArea(2, 4)]
        public string Message;
        public TutorialStepType Type;
        public DialogPosition Position;
        public string TargetElement;
        public string TargetArea;
        public TutorialAction RequiredAction;
        public bool ShowHandPointer;
    }
    
    /// <summary>
    /// Types of tutorial steps.
    /// </summary>
    public enum TutorialStepType
    {
        Dialog,
        HighlightElement,
        HighlightArea
    }
    
    /// <summary>
    /// Positions for the dialog box.
    /// </summary>
    public enum DialogPosition
    {
        Top,
        Center,
        Bottom
    }
    
    /// <summary>
    /// Actions the player can take.
    /// </summary>
    public enum TutorialAction
    {
        None,
        TapAnimal,
        MergeAnimals,
        UsePowerup,
        CompleteGoal
    }
}
