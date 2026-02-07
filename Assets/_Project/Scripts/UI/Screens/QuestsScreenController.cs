// ============================================================================
// ANIMAL MERGE: UI - QUESTS SCREEN CONTROLLER
// UI Toolkit controller for the quests screen
// ============================================================================

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using AnimalMerge.Core;
using AnimalMerge.Progression;

namespace AnimalMerge.UI
{
    /// <summary>
    /// Controls the Quests screen UI.
    /// </summary>
    public class QuestsScreenController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private UIDocument _uiDocument;
        [SerializeField] private VisualTreeAsset _questCardTemplate;
        
        private VisualElement _root;
        private Button _backBtn;
        private Button _dailyTab;
        private Button _weeklyTab;
        private Label _refreshTimer;
        private VisualElement _dailyQuestsContainer;
        private VisualElement _weeklyQuestsContainer;
        private VisualElement _claimAllContainer;
        private Button _claimAllBtn;
        private Label _claimAllAmount;
        
        private bool _showingDaily = true;
        private float _refreshUpdateTimer = 0f;
        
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
            RefreshQuests();
            ShowDailyQuests();
        }
        
        private void OnDisable()
        {
            UnsubscribeFromEvents();
        }
        
        private void Update()
        {
            // Update refresh timer every second
            _refreshUpdateTimer += Time.deltaTime;
            if (_refreshUpdateTimer >= 1f)
            {
                _refreshUpdateTimer = 0f;
                UpdateRefreshTimer();
            }
        }
        
        #region Setup
        
        private void SetupUI()
        {
            _root = _uiDocument.rootVisualElement.Q<VisualElement>("quests-screen");
            if (_root == null) return;
            
            _backBtn = _root.Q<Button>("back-btn");
            _dailyTab = _root.Q<Button>("daily-tab");
            _weeklyTab = _root.Q<Button>("weekly-tab");
            _refreshTimer = _root.Q<Label>("refresh-timer");
            _dailyQuestsContainer = _root.Q<VisualElement>("daily-quests");
            _weeklyQuestsContainer = _root.Q<VisualElement>("weekly-quests");
            _claimAllContainer = _root.Q<VisualElement>("claim-all-container");
            _claimAllBtn = _root.Q<Button>("claim-all-btn");
            _claimAllAmount = _root.Q<Label>("claim-all-amount");
            
            // Button callbacks
            _backBtn?.RegisterCallback<ClickEvent>(evt => OnBackClicked());
            _dailyTab?.RegisterCallback<ClickEvent>(evt => ShowDailyQuests());
            _weeklyTab?.RegisterCallback<ClickEvent>(evt => ShowWeeklyQuests());
            _claimAllBtn?.RegisterCallback<ClickEvent>(evt => OnClaimAllClicked());
        }
        
        private void SubscribeToEvents()
        {
            if (QuestSystem.Instance != null)
            {
                QuestSystem.Instance.OnQuestProgress += HandleQuestProgress;
                QuestSystem.Instance.OnQuestComplete += HandleQuestComplete;
                QuestSystem.Instance.OnQuestClaimed += HandleQuestClaimed;
                QuestSystem.Instance.OnQuestsRefreshed += HandleQuestsRefreshed;
            }
        }
        
        private void UnsubscribeFromEvents()
        {
            if (QuestSystem.Instance != null)
            {
                QuestSystem.Instance.OnQuestProgress -= HandleQuestProgress;
                QuestSystem.Instance.OnQuestComplete -= HandleQuestComplete;
                QuestSystem.Instance.OnQuestClaimed -= HandleQuestClaimed;
                QuestSystem.Instance.OnQuestsRefreshed -= HandleQuestsRefreshed;
            }
        }
        
        #endregion
        
        #region Tab Switching
        
        private void ShowDailyQuests()
        {
            _showingDaily = true;
            
            // Update tabs
            _dailyTab?.AddToClassList("active");
            _weeklyTab?.RemoveFromClassList("active");
            
            // Show/hide containers
            _dailyQuestsContainer?.RemoveFromClassList("hidden");
            _weeklyQuestsContainer?.AddToClassList("hidden");
            
            UpdateClaimAllButton();
            
            HapticFeedback.Instance?.ButtonPress();
        }
        
        private void ShowWeeklyQuests()
        {
            _showingDaily = false;
            
            // Update tabs
            _weeklyTab?.AddToClassList("active");
            _dailyTab?.RemoveFromClassList("active");
            
            // Show/hide containers
            _weeklyQuestsContainer?.RemoveFromClassList("hidden");
            _dailyQuestsContainer?.AddToClassList("hidden");
            
            UpdateClaimAllButton();
            
            HapticFeedback.Instance?.ButtonPress();
        }
        
        #endregion
        
        #region Quest Display
        
        private void RefreshQuests()
        {
            BuildQuestCards(_dailyQuestsContainer, QuestSystem.Instance?.DailyQuests);
            BuildQuestCards(_weeklyQuestsContainer, QuestSystem.Instance?.WeeklyQuests);
            UpdateClaimAllButton();
            UpdateRefreshTimer();
        }
        
        private void BuildQuestCards(VisualElement container, IReadOnlyList<ActiveQuest> quests)
        {
            if (container == null || quests == null) return;
            
            container.Clear();
            
            foreach (var quest in quests)
            {
                var card = CreateQuestCard(quest);
                container.Add(card);
            }
        }
        
        private VisualElement CreateQuestCard(ActiveQuest quest)
        {
            var card = new VisualElement();
            card.AddToClassList("quest-card");
            
            if (quest.IsClaimed)
            {
                card.AddToClassList("claimed");
            }
            else if (quest.IsComplete)
            {
                card.AddToClassList("complete");
            }
            
            if (quest.IsWeekly)
            {
                card.AddToClassList("weekly");
            }
            
            // Icon
            var iconContainer = new VisualElement();
            iconContainer.AddToClassList("quest-icon-container");
            var icon = new Label(GetQuestIcon(quest.Definition.Type));
            icon.AddToClassList("quest-icon");
            iconContainer.Add(icon);
            card.Add(iconContainer);
            
            // Info section
            var infoSection = new VisualElement();
            infoSection.AddToClassList("quest-info");
            
            var title = new Label(quest.Definition.Title);
            title.AddToClassList("quest-title");
            infoSection.Add(title);
            
            var desc = new Label(quest.Definition.GetDescription());
            desc.AddToClassList("quest-desc");
            infoSection.Add(desc);
            
            if (!quest.IsClaimed)
            {
                // Progress bar
                var progressContainer = new VisualElement();
                progressContainer.AddToClassList("quest-progress-container");
                
                var progressBar = new VisualElement();
                progressBar.AddToClassList("quest-progress-bar");
                
                var progressFill = new VisualElement();
                progressFill.AddToClassList("quest-progress-fill");
                progressFill.style.width = new Length(quest.ProgressPercent * 100, LengthUnit.Percent);
                
                progressBar.Add(progressFill);
                progressContainer.Add(progressBar);
                
                var progressText = new Label($"{quest.Progress}/{quest.Definition.TargetAmount}");
                progressText.AddToClassList("quest-progress-text");
                progressContainer.Add(progressText);
                
                infoSection.Add(progressContainer);
            }
            else
            {
                var completedLabel = new Label("Completed!");
                completedLabel.AddToClassList("quest-completed");
                infoSection.Add(completedLabel);
            }
            
            card.Add(infoSection);
            
            // Reward section
            var rewardContainer = new VisualElement();
            rewardContainer.AddToClassList("quest-reward-container");
            
            if (quest.IsClaimed)
            {
                var claimedBadge = new VisualElement();
                claimedBadge.AddToClassList("quest-claimed-badge");
                var check = new Label("✓");
                check.AddToClassList("claimed-check");
                claimedBadge.Add(check);
                rewardContainer.Add(claimedBadge);
            }
            else
            {
                var claimBtn = new Button();
                claimBtn.AddToClassList("quest-claim-btn");
                
                if (quest.IsComplete)
                {
                    claimBtn.AddToClassList("ready");
                    claimBtn.Add(new Label("CLAIM"));
                    claimBtn.clicked += () => ClaimQuest(quest);
                }
                else
                {
                    claimBtn.AddToClassList("disabled");
                    claimBtn.SetEnabled(false);
                    claimBtn.Add(new Label("💎"));
                    claimBtn.Add(new Label(quest.Definition.RewardGems.ToString()));
                }
                
                rewardContainer.Add(claimBtn);
            }
            
            card.Add(rewardContainer);
            
            return card;
        }
        
        private string GetQuestIcon(QuestType type)
        {
            return type switch
            {
                QuestType.MergeAny => "🔀",
                QuestType.CompleteLevels => "🏆",
                QuestType.EarnStars => "⭐",
                QuestType.UsePowerup => "⚡",
                QuestType.ChainMerge => "🔗",
                QuestType.CreateTier => "🎯",
                QuestType.CreateRare => "💎",
                QuestType.PerfectLevel => "🌟",
                QuestType.NoPowerupLevel => "🛡️",
                _ => "📋"
            };
        }
        
        #endregion
        
        #region Actions
        
        private void ClaimQuest(ActiveQuest quest)
        {
            HapticFeedback.Instance?.ButtonPress();
            Audio.AudioManager.Instance?.PlaySFX("ui_purchase");
            
            QuestSystem.Instance?.ClaimQuest(quest);
        }
        
        private void OnClaimAllClicked()
        {
            HapticFeedback.Instance?.LevelComplete();
            Audio.AudioManager.Instance?.PlaySFX("ui_purchase");
            
            var quests = _showingDaily 
                ? QuestSystem.Instance?.DailyQuests 
                : QuestSystem.Instance?.WeeklyQuests;
            
            if (quests == null) return;
            
            foreach (var quest in quests)
            {
                if (quest.IsComplete && !quest.IsClaimed)
                {
                    QuestSystem.Instance?.ClaimQuest(quest);
                }
            }
        }
        
        private void OnBackClicked()
        {
            HapticFeedback.Instance?.ButtonPress();
            Audio.AudioManager.Instance?.PlaySFX("ui_close");
            
            UIManager.Instance?.ShowScreen(GameState.Home);
        }
        
        #endregion
        
        #region Updates
        
        private void UpdateClaimAllButton()
        {
            var quests = _showingDaily 
                ? QuestSystem.Instance?.DailyQuests 
                : QuestSystem.Instance?.WeeklyQuests;
            
            if (quests == null)
            {
                _claimAllContainer?.AddToClassList("hidden");
                return;
            }
            
            int claimableCount = 0;
            int totalGems = 0;
            
            foreach (var quest in quests)
            {
                if (quest.IsComplete && !quest.IsClaimed)
                {
                    claimableCount++;
                    totalGems += quest.Definition.RewardGems;
                }
            }
            
            if (claimableCount > 1)
            {
                _claimAllContainer?.RemoveFromClassList("hidden");
                _claimAllAmount?.SetText($"(+{totalGems} 💎)");
            }
            else
            {
                _claimAllContainer?.AddToClassList("hidden");
            }
        }
        
        private void UpdateRefreshTimer()
        {
            DateTime now = DateTime.Now;
            DateTime reset;
            
            if (_showingDaily)
            {
                reset = now.Date.AddDays(1); // Midnight tonight
            }
            else
            {
                // Next Monday
                int daysUntilMonday = ((int)DayOfWeek.Monday - (int)now.DayOfWeek + 7) % 7;
                if (daysUntilMonday == 0) daysUntilMonday = 7;
                reset = now.Date.AddDays(daysUntilMonday);
            }
            
            TimeSpan remaining = reset - now;
            _refreshTimer?.SetText($"Resets in: {remaining.Hours:D2}:{remaining.Minutes:D2}:{remaining.Seconds:D2}");
        }
        
        #endregion
        
        #region Event Handlers
        
        private void HandleQuestProgress(ActiveQuest quest)
        {
            RefreshQuests();
        }
        
        private void HandleQuestComplete(ActiveQuest quest)
        {
            RefreshQuests();
            
            // Show notification
            // NotificationToast.Instance?.Show($"Quest Complete: {quest.Definition.Title}!");
        }
        
        private void HandleQuestClaimed(ActiveQuest quest)
        {
            RefreshQuests();
        }
        
        private void HandleQuestsRefreshed()
        {
            RefreshQuests();
        }
        
        #endregion
    }
}
