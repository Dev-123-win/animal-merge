// ============================================================================
// ANIMAL MERGE: DAILY REWARD SYSTEM
// 7-day reward cycle with streak tracking
// AAA-Quality Production Code
// ============================================================================

using System;
using System.Collections.Generic;
using UnityEngine;
using AnimalMerge.Core;
using AnimalMerge.Audio;

namespace AnimalMerge.Progression
{
    /// <summary>
    /// Manages the daily reward system with streak tracking.
    /// </summary>
    public class DailyRewardSystem : MonoBehaviour
    {
        #region Singleton
        
        private static DailyRewardSystem _instance;
        public static DailyRewardSystem Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<DailyRewardSystem>();
                }
                return _instance;
            }
        }
        
        #endregion
        
        #region Events
        
        /// <summary>Fired when daily reward is available.</summary>
        public event Action OnRewardAvailable;
        
        /// <summary>Fired when reward is claimed (day, reward data).</summary>
        public event Action<int, DailyRewardData> OnRewardClaimed;
        
        /// <summary>Fired when streak is reset.</summary>
        public event Action OnStreakReset;
        
        #endregion
        
        #region Configuration
        
        [Header("Configuration")]
        [SerializeField] private List<DailyRewardData> _rewards = new List<DailyRewardData>();
        [SerializeField] private int _cycleLength = 7;
        [SerializeField] private float _resetHourUTC = 0f; // Midnight UTC
        
        #endregion
        
        #region State
        
        private int _currentDay;
        private int _currentStreak;
        private DateTime _lastClaimTime;
        private bool _canClaimToday;
        
        public int CurrentDay => _currentDay;
        public int CurrentStreak => _currentStreak;
        public bool CanClaimToday => _canClaimToday;
        public DateTime LastClaimTime => _lastClaimTime;
        
        /// <summary>Gets rewards list.</summary>
        public IReadOnlyList<DailyRewardData> Rewards => _rewards;
        
        /// <summary>Gets time until next reward.</summary>
        public TimeSpan TimeUntilNextReward
        {
            get
            {
                DateTime now = DateTime.UtcNow;
                DateTime nextReset = GetNextResetTime(now);
                return nextReset - now;
            }
        }
        
        #endregion
        
        #region Unity Lifecycle
        
        private void Awake()
        {
            _instance = this;
            
            if (_rewards.Count == 0)
            {
                InitializeDefaultRewards();
            }
        }
        
        private void Start()
        {
            LoadState();
            CheckDailyReset();
        }
        
        private void OnApplicationPause(bool paused)
        {
            if (!paused)
            {
                CheckDailyReset();
            }
        }
        
        #endregion
        
        #region Initialization
        
        /// <summary>
        /// Initializes default reward schedule.
        /// </summary>
        private void InitializeDefaultRewards()
        {
            _rewards = new List<DailyRewardData>
            {
                new DailyRewardData { Day = 1, RewardType = RewardType.Gems, Amount = 50, Description = "Welcome Back!" },
                new DailyRewardData { Day = 2, RewardType = RewardType.Lives, Amount = 3, Description = "Keep Playing!" },
                new DailyRewardData { Day = 3, RewardType = RewardType.Gems, Amount = 75, Description = "On a Roll!" },
                new DailyRewardData { Day = 4, RewardType = RewardType.Powerup, PowerupType = PowerupType.Hammer, Amount = 2, Description = "Power Up!" },
                new DailyRewardData { Day = 5, RewardType = RewardType.Gems, Amount = 100, Description = "Halfway There!" },
                new DailyRewardData { Day = 6, RewardType = RewardType.Powerup, PowerupType = PowerupType.Shuffle, Amount = 3, Description = "Almost There!" },
                new DailyRewardData { Day = 7, RewardType = RewardType.Gems, Amount = 200, IsPremium = true, Description = "MEGA REWARD!" }
            };
        }
        
        /// <summary>
        /// Loads state from save.
        /// </summary>
        private void LoadState()
        {
            var saveData = SaveSystem.Instance?.Load();
            if (saveData != null)
            {
                _currentDay = saveData.DailyRewardDay;
                _currentStreak = saveData.DailyRewardStreak;
                _lastClaimTime = DateTime.Parse(saveData.LastDailyRewardClaim);
            }
            else
            {
                _currentDay = 0;
                _currentStreak = 0;
                _lastClaimTime = DateTime.MinValue;
            }
        }
        
        /// <summary>
        /// Saves state.
        /// </summary>
        private void SaveState()
        {
            var saveData = SaveSystem.Instance?.Load() ?? new SaveData();
            saveData.DailyRewardDay = _currentDay;
            saveData.DailyRewardStreak = _currentStreak;
            saveData.LastDailyRewardClaim = _lastClaimTime.ToString("O");
            SaveSystem.Instance?.Save(saveData);
        }
        
        #endregion
        
        #region Daily Reset Check
        
        /// <summary>
        /// Checks if daily reset occurred.
        /// </summary>
        private void CheckDailyReset()
        {
            DateTime now = DateTime.UtcNow;
            DateTime todayReset = GetTodayResetTime(now);
            DateTime yesterdayReset = todayReset.AddDays(-1);
            
            // Never claimed
            if (_lastClaimTime == DateTime.MinValue)
            {
                _canClaimToday = true;
                OnRewardAvailable?.Invoke();
                return;
            }
            
            // Check if claimed today
            if (_lastClaimTime >= todayReset)
            {
                _canClaimToday = false;
                return;
            }
            
            // Check if claimed yesterday (streak continues)
            if (_lastClaimTime >= yesterdayReset)
            {
                _canClaimToday = true;
                OnRewardAvailable?.Invoke();
                return;
            }
            
            // Streak broken - reset
            Debug.Log("[DailyReward] Streak broken, resetting...");
            ResetStreak();
            _canClaimToday = true;
            OnRewardAvailable?.Invoke();
        }
        
        /// <summary>
        /// Gets today's reset time.
        /// </summary>
        private DateTime GetTodayResetTime(DateTime now)
        {
            return new DateTime(now.Year, now.Month, now.Day, (int)_resetHourUTC, 0, 0, DateTimeKind.Utc);
        }
        
        /// <summary>
        /// Gets next reset time.
        /// </summary>
        private DateTime GetNextResetTime(DateTime now)
        {
            DateTime todayReset = GetTodayResetTime(now);
            
            if (now < todayReset)
            {
                return todayReset;
            }
            
            return todayReset.AddDays(1);
        }
        
        #endregion
        
        #region Claim Reward
        
        /// <summary>
        /// Claims today's reward.
        /// </summary>
        public bool ClaimReward()
        {
            if (!_canClaimToday)
            {
                Debug.LogWarning("[DailyReward] Cannot claim reward today.");
                return false;
            }
            
            // Advance day
            _currentDay = (_currentDay % _cycleLength) + 1;
            _currentStreak++;
            _lastClaimTime = DateTime.UtcNow;
            _canClaimToday = false;
            
            // Get reward
            DailyRewardData reward = GetRewardForDay(_currentDay);
            
            // Grant reward
            GrantReward(reward);
            
            // Save state
            SaveState();
            
            // Fire event
            OnRewardClaimed?.Invoke(_currentDay, reward);
            
            // Play effects
            AudioManager.Instance?.PlaySFX("reward_claim");
            InputManager.Instance?.TriggerHaptic(HapticIntensity.Heavy);
            
            Debug.Log($"[DailyReward] Claimed day {_currentDay} reward: {reward.Amount} {reward.RewardType}");
            
            return true;
        }
        
        /// <summary>
        /// Gets reward data for a specific day.
        /// </summary>
        public DailyRewardData GetRewardForDay(int day)
        {
            int index = (day - 1) % _rewards.Count;
            return _rewards[index];
        }
        
        /// <summary>
        /// Grants the reward to player.
        /// </summary>
        private void GrantReward(DailyRewardData reward)
        {
            switch (reward.RewardType)
            {
                case RewardType.Gems:
                    GameManager.Instance?.AddGems(reward.Amount);
                    break;
                    
                case RewardType.Coins:
                    GameManager.Instance?.AddCoins(reward.Amount);
                    break;
                    
                case RewardType.Lives:
                    LifeSystem.Instance?.AddLives(reward.Amount);
                    break;
                    
                case RewardType.Powerup:
                    Levels.PowerupSystem.Instance?.AddPowerup(reward.PowerupType, reward.Amount);
                    break;
            }
        }
        
        #endregion
        
        #region Streak Management
        
        /// <summary>
        /// Resets the streak.
        /// </summary>
        private void ResetStreak()
        {
            _currentStreak = 0;
            _currentDay = 0;
            
            OnStreakReset?.Invoke();
            SaveState();
        }
        
        /// <summary>
        /// Gets bonus multiplier for current streak.
        /// </summary>
        public float GetStreakBonus()
        {
            // Bonus increases every 7 days
            int bonusTier = _currentStreak / 7;
            return 1f + (bonusTier * 0.1f); // +10% per week
        }
        
        #endregion
        
        #region Utility
        
        /// <summary>
        /// Formats time until next reward.
        /// </summary>
        public string GetTimeUntilNextRewardFormatted()
        {
            TimeSpan time = TimeUntilNextReward;
            
            if (time.TotalHours >= 1)
            {
                return $"{(int)time.TotalHours}h {time.Minutes}m";
            }
            
            return $"{time.Minutes}m {time.Seconds}s";
        }
        
        /// <summary>
        /// Checks if a day's reward has been claimed.
        /// </summary>
        public bool IsDayClaimed(int day)
        {
            return day <= _currentDay;
        }
        
        /// <summary>
        /// Checks if a day is the current claimable day.
        /// </summary>
        public bool IsCurrentDay(int day)
        {
            int nextDay = (_currentDay % _cycleLength) + 1;
            return day == nextDay && _canClaimToday;
        }
        
        #endregion
        
        #region Debug
        
        [ContextMenu("Debug: Claim Reward")]
        private void DebugClaimReward()
        {
            _canClaimToday = true;
            ClaimReward();
        }
        
        [ContextMenu("Debug: Reset All")]
        private void DebugResetAll()
        {
            _currentDay = 0;
            _currentStreak = 0;
            _lastClaimTime = DateTime.MinValue;
            _canClaimToday = true;
            SaveState();
            Debug.Log("[DailyReward] Reset complete.");
        }
        
        #endregion
    }
    
    /// <summary>
    /// Data for a single daily reward.
    /// </summary>
    [Serializable]
    public class DailyRewardData
    {
        public int Day;
        public RewardType RewardType;
        public int Amount;
        public PowerupType PowerupType;
        public bool IsPremium;
        public string Description;
        public Sprite Icon;
    }
    
    /// <summary>
    /// Types of rewards.
    /// </summary>
    public enum RewardType
    {
        Gems,
        Coins,
        Lives,
        Powerup
    }
    
    /// <summary>
    /// Powerup types (duplicated for visibility, should reference Levels namespace).
    /// </summary>
    public enum PowerupType
    {
        Hammer,
        Shuffle,
        Undo
    }
}
