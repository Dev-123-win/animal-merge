// ============================================================================
// ANIMAL MERGE: PROGRESSION - QUEST SYSTEM
// Implements GDD Section 8.3: Daily & Weekly Quests
// ============================================================================

using System;
using System.Collections.Generic;
using UnityEngine;
using AnimalMerge.Core;

namespace AnimalMerge.Progression
{
    /// <summary>
    /// Quest system for daily and weekly challenges.
    /// Creates engagement through achievable goals and rewards.
    /// </summary>
    public class QuestSystem : MonoBehaviour
    {
        public static QuestSystem Instance { get; private set; }
        
        [Header("Quest Configuration")]
        [SerializeField] private List<QuestDefinition> _dailyQuestPool = new List<QuestDefinition>();
        [SerializeField] private List<QuestDefinition> _weeklyQuestPool = new List<QuestDefinition>();
        [SerializeField] private int _dailyQuestCount = 3;
        [SerializeField] private int _weeklyQuestCount = 1;
        
        // Active quests
        private List<ActiveQuest> _activeDailyQuests = new List<ActiveQuest>();
        private List<ActiveQuest> _activeWeeklyQuests = new List<ActiveQuest>();
        
        // Events
        public event Action<ActiveQuest> OnQuestProgress;
        public event Action<ActiveQuest> OnQuestComplete;
        public event Action<ActiveQuest> OnQuestClaimed;
        public event Action OnQuestsRefreshed;
        
        // Properties
        public IReadOnlyList<ActiveQuest> DailyQuests => _activeDailyQuests;
        public IReadOnlyList<ActiveQuest> WeeklyQuests => _activeWeeklyQuests;
        
        private DateTime _lastDailyRefresh;
        private DateTime _lastWeeklyRefresh;
        
        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            
            InitializeQuestPool();
            LoadQuests();
            SubscribeToEvents();
        }
        
        private void OnDestroy()
        {
            UnsubscribeFromEvents();
        }
        
        private void Start()
        {
            CheckRefresh();
        }
        
        #region Initialization
        
        private void InitializeQuestPool()
        {
            if (_dailyQuestPool.Count == 0)
            {
                _dailyQuestPool = new List<QuestDefinition>
                {
                    new QuestDefinition("merge_any", "Merge Maven", "Perform {0} merges", QuestType.MergeAny, 10, 50),
                    new QuestDefinition("merge_any_2", "Merge Master", "Perform {0} merges", QuestType.MergeAny, 25, 100),
                    new QuestDefinition("complete_levels", "Level Crusher", "Complete {0} levels", QuestType.CompleteLevels, 3, 75),
                    new QuestDefinition("complete_levels_2", "Level Champion", "Complete {0} levels", QuestType.CompleteLevels, 5, 125),
                    new QuestDefinition("earn_stars", "Star Collector", "Earn {0} stars", QuestType.EarnStars, 5, 60),
                    new QuestDefinition("use_powerup", "Power User", "Use {0} powerups", QuestType.UsePowerup, 2, 40),
                    new QuestDefinition("chain_merge", "Chain Reaction", "Trigger {0} chain merges", QuestType.ChainMerge, 3, 80),
                    new QuestDefinition("create_tier", "Tier Hunter", "Create a Tier {0} animal", QuestType.CreateTier, 4, 100),
                    new QuestDefinition("perfect_level", "Perfectionist", "Complete a level with 3 stars", QuestType.PerfectLevel, 1, 150),
                    new QuestDefinition("no_powerup", "Purist", "Complete a level without powerups", QuestType.NoPowerupLevel, 1, 75),
                };
            }
            
            if (_weeklyQuestPool.Count == 0)
            {
                _weeklyQuestPool = new List<QuestDefinition>
                {
                    new QuestDefinition("weekly_merge", "Weekly Merger", "Perform {0} merges this week", QuestType.MergeAny, 100, 500),
                    new QuestDefinition("weekly_levels", "Marathon Runner", "Complete {0} levels this week", QuestType.CompleteLevels, 20, 750),
                    new QuestDefinition("weekly_stars", "Star Champion", "Earn {0} stars this week", QuestType.EarnStars, 30, 400),
                    new QuestDefinition("weekly_rare", "Rare Hunter", "Create {0} rare+ animals", QuestType.CreateRare, 10, 600),
                };
            }
        }
        
        private void SubscribeToEvents()
        {
            if (Merge.MergeController.Instance != null)
            {
                Merge.MergeController.Instance.OnMergeComplete += HandleMergeComplete;
            }
            
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnLevelCompleted += HandleLevelComplete;
            }
            
            if (Levels.PowerupSystem.Instance != null)
            {
                Levels.PowerupSystem.Instance.OnPowerupUsed += HandlePowerupUsed;
            }
        }
        
        private void UnsubscribeFromEvents()
        {
            if (Merge.MergeController.Instance != null)
            {
                Merge.MergeController.Instance.OnMergeComplete -= HandleMergeComplete;
            }
            
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnLevelCompleted -= HandleLevelComplete;
            }
        }
        
        #endregion
        
        #region Quest Refresh
        
        private void CheckRefresh()
        {
            DateTime now = DateTime.Now;
            
            // Daily refresh at midnight
            if (_lastDailyRefresh.Date < now.Date)
            {
                RefreshDailyQuests();
            }
            
            // Weekly refresh on Monday
            int daysSinceMonday = ((int)now.DayOfWeek - 1 + 7) % 7;
            DateTime thisMonday = now.Date.AddDays(-daysSinceMonday);
            
            if (_lastWeeklyRefresh.Date < thisMonday)
            {
                RefreshWeeklyQuests();
            }
        }
        
        private void RefreshDailyQuests()
        {
            _activeDailyQuests.Clear();
            
            // Select random quests from pool
            List<QuestDefinition> shuffled = new List<QuestDefinition>(_dailyQuestPool);
            ShuffleList(shuffled);
            
            for (int i = 0; i < Mathf.Min(_dailyQuestCount, shuffled.Count); i++)
            {
                _activeDailyQuests.Add(new ActiveQuest(shuffled[i], false));
            }
            
            _lastDailyRefresh = DateTime.Now;
            SaveQuests();
            OnQuestsRefreshed?.Invoke();
            
            Debug.Log("[Quests] Daily quests refreshed!");
        }
        
        private void RefreshWeeklyQuests()
        {
            _activeWeeklyQuests.Clear();
            
            List<QuestDefinition> shuffled = new List<QuestDefinition>(_weeklyQuestPool);
            ShuffleList(shuffled);
            
            for (int i = 0; i < Mathf.Min(_weeklyQuestCount, shuffled.Count); i++)
            {
                _activeWeeklyQuests.Add(new ActiveQuest(shuffled[i], true));
            }
            
            _lastWeeklyRefresh = DateTime.Now;
            SaveQuests();
            OnQuestsRefreshed?.Invoke();
            
            Debug.Log("[Quests] Weekly quests refreshed!");
        }
        
        private void ShuffleList<T>(List<T> list)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = UnityEngine.Random.Range(0, i + 1);
                T temp = list[i];
                list[i] = list[j];
                list[j] = temp;
            }
        }
        
        #endregion
        
        #region Quest Progress
        
        private void HandleMergeComplete(Merge.Animal animal, int mergeCount)
        {
            // Update merge quests
            UpdateQuestProgress(QuestType.MergeAny, 1);
            
            // Check tier-specific
            if (animal != null && animal.Data != null)
            {
                UpdateQuestProgress(QuestType.CreateTier, 1, animal.Data.Tier);
                
                if (animal.Data.Rarity >= Core.AnimalRarity.Rare)
                {
                    UpdateQuestProgress(QuestType.CreateRare, 1);
                }
            }
            
            // Chain merge
            if (mergeCount > 1)
            {
                UpdateQuestProgress(QuestType.ChainMerge, 1);
            }
        }
        
        private void HandleLevelComplete(int level, int stars)
        {
            UpdateQuestProgress(QuestType.CompleteLevels, 1);
            UpdateQuestProgress(QuestType.EarnStars, stars);
            
            if (stars == 3)
            {
                UpdateQuestProgress(QuestType.PerfectLevel, 1);
            }
        }
        
        private void HandlePowerupUsed(Levels.PowerupType type)
        {
            UpdateQuestProgress(QuestType.UsePowerup, 1);
        }
        
        /// <summary>
        /// Update progress for quests of a specific type.
        /// </summary>
        public void UpdateQuestProgress(QuestType type, int amount, int specificValue = 0)
        {
            // Check daily quests
            foreach (var quest in _activeDailyQuests)
            {
                if (quest.IsComplete || quest.IsClaimed) continue;
                if (quest.Definition.Type != type) continue;
                
                // Check specific value requirement (e.g., tier)
                if (type == QuestType.CreateTier && specificValue < quest.Definition.TargetAmount)
                {
                    continue;
                }
                
                quest.Progress += amount;
                
                if (quest.Progress >= quest.Definition.TargetAmount)
                {
                    quest.Progress = quest.Definition.TargetAmount;
                    quest.IsComplete = true;
                    OnQuestComplete?.Invoke(quest);
                    
                    HapticFeedback.Instance?.Merge();
                    Debug.Log($"[Quests] Quest complete: {quest.Definition.Title}");
                }
                else
                {
                    OnQuestProgress?.Invoke(quest);
                }
            }
            
            // Check weekly quests
            foreach (var quest in _activeWeeklyQuests)
            {
                if (quest.IsComplete || quest.IsClaimed) continue;
                if (quest.Definition.Type != type) continue;
                
                quest.Progress += amount;
                
                if (quest.Progress >= quest.Definition.TargetAmount)
                {
                    quest.Progress = quest.Definition.TargetAmount;
                    quest.IsComplete = true;
                    OnQuestComplete?.Invoke(quest);
                }
                else
                {
                    OnQuestProgress?.Invoke(quest);
                }
            }
            
            SaveQuests();
        }
        
        /// <summary>
        /// Claim rewards for a completed quest.
        /// </summary>
        public bool ClaimQuest(ActiveQuest quest)
        {
            if (!quest.IsComplete || quest.IsClaimed)
            {
                return false;
            }
            
            quest.IsClaimed = true;
            
            // Grant reward
            GameManager.Instance?.AddGems(quest.Definition.RewardGems);
            
            OnQuestClaimed?.Invoke(quest);
            SaveQuests();
            
            // Haptic and audio feedback
            HapticFeedback.Instance?.LevelComplete();
            
            // Analytics
            Analytics.AnalyticsManager.Instance?.TrackEvent("quest_claimed", new Dictionary<string, object>
            {
                { "quest_id", quest.Definition.Id },
                { "is_weekly", quest.IsWeekly },
                { "gems", quest.Definition.RewardGems }
            });
            
            Debug.Log($"[Quests] Claimed: {quest.Definition.Title} (+{quest.Definition.RewardGems} gems)");
            
            return true;
        }
        
        /// <summary>
        /// Get count of claimable quests.
        /// </summary>
        public int GetClaimableCount()
        {
            int count = 0;
            
            foreach (var quest in _activeDailyQuests)
            {
                if (quest.IsComplete && !quest.IsClaimed) count++;
            }
            
            foreach (var quest in _activeWeeklyQuests)
            {
                if (quest.IsComplete && !quest.IsClaimed) count++;
            }
            
            return count;
        }
        
        #endregion
        
        #region Persistence
        
        private void SaveQuests()
        {
            // Save daily quests
            for (int i = 0; i < _activeDailyQuests.Count; i++)
            {
                var q = _activeDailyQuests[i];
                PlayerPrefs.SetString($"Quest_Daily_{i}_Id", q.Definition.Id);
                PlayerPrefs.SetInt($"Quest_Daily_{i}_Progress", q.Progress);
                PlayerPrefs.SetInt($"Quest_Daily_{i}_Complete", q.IsComplete ? 1 : 0);
                PlayerPrefs.SetInt($"Quest_Daily_{i}_Claimed", q.IsClaimed ? 1 : 0);
            }
            PlayerPrefs.SetInt("Quest_Daily_Count", _activeDailyQuests.Count);
            
            // Save weekly quests
            for (int i = 0; i < _activeWeeklyQuests.Count; i++)
            {
                var q = _activeWeeklyQuests[i];
                PlayerPrefs.SetString($"Quest_Weekly_{i}_Id", q.Definition.Id);
                PlayerPrefs.SetInt($"Quest_Weekly_{i}_Progress", q.Progress);
                PlayerPrefs.SetInt($"Quest_Weekly_{i}_Complete", q.IsComplete ? 1 : 0);
                PlayerPrefs.SetInt($"Quest_Weekly_{i}_Claimed", q.IsClaimed ? 1 : 0);
            }
            PlayerPrefs.SetInt("Quest_Weekly_Count", _activeWeeklyQuests.Count);
            
            // Save refresh dates
            PlayerPrefs.SetString("Quest_LastDailyRefresh", _lastDailyRefresh.ToString("o"));
            PlayerPrefs.SetString("Quest_LastWeeklyRefresh", _lastWeeklyRefresh.ToString("o"));
            
            PlayerPrefs.Save();
        }
        
        private void LoadQuests()
        {
            // Load refresh dates
            string dailyStr = PlayerPrefs.GetString("Quest_LastDailyRefresh", "");
            if (!string.IsNullOrEmpty(dailyStr) && DateTime.TryParse(dailyStr, out DateTime dailyDate))
            {
                _lastDailyRefresh = dailyDate;
            }
            
            string weeklyStr = PlayerPrefs.GetString("Quest_LastWeeklyRefresh", "");
            if (!string.IsNullOrEmpty(weeklyStr) && DateTime.TryParse(weeklyStr, out DateTime weeklyDate))
            {
                _lastWeeklyRefresh = weeklyDate;
            }
            
            // Load daily quests
            int dailyCount = PlayerPrefs.GetInt("Quest_Daily_Count", 0);
            for (int i = 0; i < dailyCount; i++)
            {
                string id = PlayerPrefs.GetString($"Quest_Daily_{i}_Id", "");
                var def = _dailyQuestPool.Find(q => q.Id == id);
                if (def != null)
                {
                    var activeQuest = new ActiveQuest(def, false)
                    {
                        Progress = PlayerPrefs.GetInt($"Quest_Daily_{i}_Progress", 0),
                        IsComplete = PlayerPrefs.GetInt($"Quest_Daily_{i}_Complete", 0) == 1,
                        IsClaimed = PlayerPrefs.GetInt($"Quest_Daily_{i}_Claimed", 0) == 1
                    };
                    _activeDailyQuests.Add(activeQuest);
                }
            }
            
            // Load weekly quests
            int weeklyCount = PlayerPrefs.GetInt("Quest_Weekly_Count", 0);
            for (int i = 0; i < weeklyCount; i++)
            {
                string id = PlayerPrefs.GetString($"Quest_Weekly_{i}_Id", "");
                var def = _weeklyQuestPool.Find(q => q.Id == id);
                if (def != null)
                {
                    var activeQuest = new ActiveQuest(def, true)
                    {
                        Progress = PlayerPrefs.GetInt($"Quest_Weekly_{i}_Progress", 0),
                        IsComplete = PlayerPrefs.GetInt($"Quest_Weekly_{i}_Complete", 0) == 1,
                        IsClaimed = PlayerPrefs.GetInt($"Quest_Weekly_{i}_Claimed", 0) == 1
                    };
                    _activeWeeklyQuests.Add(activeQuest);
                }
            }
        }
        
        #endregion
        
        #region Debug
        
        [ContextMenu("Debug: Force Refresh All")]
        private void DebugForceRefresh()
        {
            _lastDailyRefresh = DateTime.Now.AddDays(-1);
            _lastWeeklyRefresh = DateTime.Now.AddDays(-8);
            CheckRefresh();
        }
        
        [ContextMenu("Debug: Complete All Quests")]
        private void DebugCompleteAll()
        {
            foreach (var quest in _activeDailyQuests)
            {
                quest.Progress = quest.Definition.TargetAmount;
                quest.IsComplete = true;
            }
            
            foreach (var quest in _activeWeeklyQuests)
            {
                quest.Progress = quest.Definition.TargetAmount;
                quest.IsComplete = true;
            }
            
            SaveQuests();
        }
        
        #endregion
    }
    
    /// <summary>
    /// Quest definition (template).
    /// </summary>
    [Serializable]
    public class QuestDefinition
    {
        public string Id;
        public string Title;
        public string DescriptionFormat;
        public QuestType Type;
        public int TargetAmount;
        public int RewardGems;
        public Sprite Icon;
        
        public QuestDefinition() { }
        
        public QuestDefinition(string id, string title, string descFormat, QuestType type, int target, int reward)
        {
            Id = id;
            Title = title;
            DescriptionFormat = descFormat;
            Type = type;
            TargetAmount = target;
            RewardGems = reward;
        }
        
        public string GetDescription()
        {
            return string.Format(DescriptionFormat, TargetAmount);
        }
    }
    
    /// <summary>
    /// Active quest instance.
    /// </summary>
    [Serializable]
    public class ActiveQuest
    {
        public QuestDefinition Definition;
        public int Progress;
        public bool IsComplete;
        public bool IsClaimed;
        public bool IsWeekly;
        
        public float ProgressPercent => Definition.TargetAmount > 0 
            ? (float)Progress / Definition.TargetAmount 
            : 0f;
        
        public ActiveQuest(QuestDefinition def, bool weekly)
        {
            Definition = def;
            IsWeekly = weekly;
            Progress = 0;
            IsComplete = false;
            IsClaimed = false;
        }
    }
    
    /// <summary>
    /// Quest types for progress tracking.
    /// </summary>
    public enum QuestType
    {
        MergeAny,
        CompleteLevels,
        EarnStars,
        UsePowerup,
        ChainMerge,
        CreateTier,
        CreateRare,
        PerfectLevel,
        NoPowerupLevel,
        PlayTime
    }
}
