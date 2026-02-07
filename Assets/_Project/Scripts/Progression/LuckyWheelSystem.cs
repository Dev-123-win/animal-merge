// ============================================================================
// ANIMAL MERGE: PROGRESSION - LUCKY WHEEL SYSTEM
// Implements GDD Section 8.2: Daily Wheel Spin
// ============================================================================

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using AnimalMerge.Core;

namespace AnimalMerge.Progression
{
    /// <summary>
    /// Lucky wheel spin system for daily rewards.
    /// Psychological anchor: Variable reward schedules create strong engagement.
    /// </summary>
    public class LuckyWheelSystem : MonoBehaviour
    {
        public static LuckyWheelSystem Instance { get; private set; }
        
        [Header("Wheel Configuration")]
        [SerializeField] private List<WheelSlot> _slots = new List<WheelSlot>();
        [SerializeField] private float _spinDuration = 4f;
        [SerializeField] private int _baseRotations = 3;
        
        [Header("Timing")]
        [SerializeField] private int _freeSpinsPerDay = 1;
        [SerializeField] private int _adSpinsPerDay = 3;
        [SerializeField] private int _spinCostGems = 50;
        
        // Events
        public event Action<WheelSlot> OnSpinComplete;
        public event Action OnSpinStarted;
        public event Action<int> OnFreeSpinsChanged;
        
        // State
        private int _freeSpinsRemaining;
        private int _adSpinsRemaining;
        private DateTime _lastSpinDate;
        private bool _isSpinning;
        
        // Properties
        public bool CanSpinFree => _freeSpinsRemaining > 0 && !_isSpinning;
        public bool CanSpinWithAd => _adSpinsRemaining > 0 && !_isSpinning;
        public bool CanSpinWithGems => GameManager.Instance?.CurrentGems >= _spinCostGems && !_isSpinning;
        public int FreeSpinsRemaining => _freeSpinsRemaining;
        public int AdSpinsRemaining => _adSpinsRemaining;
        public bool IsSpinning => _isSpinning;
        public IReadOnlyList<WheelSlot> Slots => _slots;
        
        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            
            InitializeSlots();
            LoadState();
        }
        
        private void Start()
        {
            CheckDailyReset();
        }
        
        #region Initialization
        
        private void InitializeSlots()
        {
            if (_slots.Count == 0)
            {
                // Default wheel configuration
                _slots = new List<WheelSlot>
                {
                    new WheelSlot { RewardType = WheelRewardType.Gems, Amount = 25, Weight = 25, DisplayName = "25 Gems" },
                    new WheelSlot { RewardType = WheelRewardType.Gems, Amount = 50, Weight = 20, DisplayName = "50 Gems" },
                    new WheelSlot { RewardType = WheelRewardType.Gems, Amount = 100, Weight = 10, DisplayName = "100 Gems" },
                    new WheelSlot { RewardType = WheelRewardType.Gems, Amount = 250, Weight = 3, DisplayName = "250 Gems", IsJackpot = true },
                    new WheelSlot { RewardType = WheelRewardType.Lives, Amount = 3, Weight = 15, DisplayName = "3 Lives" },
                    new WheelSlot { RewardType = WheelRewardType.Lives, Amount = 5, Weight = 8, DisplayName = "Full Lives" },
                    new WheelSlot { RewardType = WheelRewardType.Powerup, Amount = 1, PowerupId = "hammer", Weight = 12, DisplayName = "Hammer" },
                    new WheelSlot { RewardType = WheelRewardType.Powerup, Amount = 1, PowerupId = "shuffle", Weight = 12, DisplayName = "Shuffle" },
                    new WheelSlot { RewardType = WheelRewardType.DoubleReward, Amount = 1, Weight = 5, DisplayName = "2x Next Win" },
                };
            }
        }
        
        private void CheckDailyReset()
        {
            DateTime today = DateTime.Now.Date;
            
            if (_lastSpinDate.Date < today)
            {
                // New day - reset spins
                _freeSpinsRemaining = _freeSpinsPerDay;
                _adSpinsRemaining = _adSpinsPerDay;
                _lastSpinDate = today;
                SaveState();
                
                OnFreeSpinsChanged?.Invoke(_freeSpinsRemaining);
                Debug.Log("[LuckyWheel] Daily reset - spins refreshed!");
            }
        }
        
        #endregion
        
        #region Spinning
        
        /// <summary>
        /// Spin the wheel for free (if available).
        /// </summary>
        public void SpinFree()
        {
            if (!CanSpinFree)
            {
                Debug.LogWarning("[LuckyWheel] No free spins available!");
                return;
            }
            
            _freeSpinsRemaining--;
            OnFreeSpinsChanged?.Invoke(_freeSpinsRemaining);
            StartSpin();
        }
        
        /// <summary>
        /// Spin after watching an ad.
        /// </summary>
        public void SpinWithAd(Action onAdComplete)
        {
            if (!CanSpinWithAd)
            {
                Debug.LogWarning("[LuckyWheel] No ad spins available!");
                return;
            }
            
            Monetization.AdsManager.Instance?.ShowRewardedAd(
                "lucky_wheel",
                success =>
                {
                    if (success)
                    {
                        _adSpinsRemaining--;
                        StartSpin();
                    }
                    onAdComplete?.Invoke();
                }
            );
        }
        
        /// <summary>
        /// Spin using gems.
        /// </summary>
        public void SpinWithGems()
        {
            if (!CanSpinWithGems)
            {
                Debug.LogWarning("[LuckyWheel] Not enough gems!");
                return;
            }
            
            GameManager.Instance?.SpendGems(_spinCostGems);
            StartSpin();
        }
        
        private void StartSpin()
        {
            if (_isSpinning) return;
            
            _isSpinning = true;
            OnSpinStarted?.Invoke();
            
            // Determine result using weighted random
            WheelSlot result = SelectWeightedSlot();
            
            // Start spin animation
            StartCoroutine(SpinAnimation(result));
            
            SaveState();
        }
        
        private WheelSlot SelectWeightedSlot()
        {
            int totalWeight = 0;
            foreach (var slot in _slots)
            {
                totalWeight += slot.Weight;
            }
            
            int random = UnityEngine.Random.Range(0, totalWeight);
            int cumulative = 0;
            
            foreach (var slot in _slots)
            {
                cumulative += slot.Weight;
                if (random < cumulative)
                {
                    return slot;
                }
            }
            
            return _slots[0]; // Fallback
        }
        
        private IEnumerator SpinAnimation(WheelSlot result)
        {
            // Calculate target rotation
            int slotIndex = _slots.IndexOf(result);
            float slotAngle = 360f / _slots.Count;
            float targetAngle = _baseRotations * 360f + (slotIndex * slotAngle) + (slotAngle / 2f);
            
            // Spin with easing
            float elapsed = 0f;
            float currentAngle = 0f;
            
            while (elapsed < _spinDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / _spinDuration;
                
                // Ease out cubic for natural deceleration
                float eased = 1f - Mathf.Pow(1f - t, 3f);
                currentAngle = Mathf.Lerp(0, targetAngle, eased);
                
                // Apply rotation (would be applied to wheel transform in real implementation)
                // _wheelTransform.localRotation = Quaternion.Euler(0, 0, -currentAngle);
                
                // Haptic feedback on slot pass
                if (t < 0.8f && Mathf.FloorToInt(currentAngle / slotAngle) != Mathf.FloorToInt((currentAngle - Time.deltaTime * 360f) / slotAngle))
                {
                    HapticFeedback.Instance?.ButtonPress();
                }
                
                yield return null;
            }
            
            // Spin complete
            _isSpinning = false;
            
            // Grant reward
            GrantReward(result);
            
            // Fire event
            OnSpinComplete?.Invoke(result);
            
            // Haptic celebration
            if (result.IsJackpot)
            {
                HapticFeedback.Instance?.LevelComplete();
            }
            else
            {
                HapticFeedback.Instance?.Merge();
            }
            
            Debug.Log($"[LuckyWheel] Spin result: {result.DisplayName}");
        }
        
        private void GrantReward(WheelSlot slot)
        {
            switch (slot.RewardType)
            {
                case WheelRewardType.Gems:
                    GameManager.Instance?.AddGems(slot.Amount);
                    break;
                    
                case WheelRewardType.Lives:
                    GameManager.Instance?.LifeSystemInstance?.AddLives(slot.Amount);
                    // Also sync with GameManager's lives count
                    if (GameManager.Instance != null)
                    {
                        GameManager.Instance.ModifyLives(slot.Amount);
                    }
                    break;
                    
                case WheelRewardType.Powerup:
                    // Grant powerup based on ID
                    if (Enum.TryParse<Levels.PowerupType>(slot.PowerupId, true, out var powerupType))
                    {
                        Levels.PowerupSystem.Instance?.AddPowerup(powerupType, slot.Amount);
                    }
                    break;
                    
                case WheelRewardType.DoubleReward:
                    // Set double reward flag for next level
                    PlayerPrefs.SetInt("DoubleNextReward", 1);
                    break;
            }
            
            // Analytics
            Analytics.AnalyticsManager.Instance?.TrackEvent("wheel_reward", new Dictionary<string, object>
            {
                { "reward_type", slot.RewardType.ToString() },
                { "amount", slot.Amount },
                { "is_jackpot", slot.IsJackpot }
            });
        }
        
        #endregion
        
        #region Persistence
        
        private void SaveState()
        {
            PlayerPrefs.SetInt("LuckyWheel_FreeSpins", _freeSpinsRemaining);
            PlayerPrefs.SetInt("LuckyWheel_AdSpins", _adSpinsRemaining);
            PlayerPrefs.SetString("LuckyWheel_LastDate", _lastSpinDate.ToString("o"));
            PlayerPrefs.Save();
        }
        
        private void LoadState()
        {
            _freeSpinsRemaining = PlayerPrefs.GetInt("LuckyWheel_FreeSpins", _freeSpinsPerDay);
            _adSpinsRemaining = PlayerPrefs.GetInt("LuckyWheel_AdSpins", _adSpinsPerDay);
            
            string dateStr = PlayerPrefs.GetString("LuckyWheel_LastDate", "");
            if (!string.IsNullOrEmpty(dateStr) && DateTime.TryParse(dateStr, out DateTime date))
            {
                _lastSpinDate = date;
            }
            else
            {
                _lastSpinDate = DateTime.Now.AddDays(-1); // Force reset
            }
        }
        
        #endregion
        
        #region Debug
        
        [ContextMenu("Debug: Reset Spins")]
        private void DebugResetSpins()
        {
            _lastSpinDate = DateTime.Now.AddDays(-1);
            CheckDailyReset();
        }
        
        [ContextMenu("Debug: Force Jackpot")]
        private void DebugForceJackpot()
        {
            var jackpot = _slots.Find(s => s.IsJackpot);
            if (jackpot != null)
            {
                StartCoroutine(SpinAnimation(jackpot));
            }
        }
        
        #endregion
    }
    
    /// <summary>
    /// Wheel slot configuration.
    /// </summary>
    [Serializable]
    public class WheelSlot
    {
        public WheelRewardType RewardType;
        public int Amount;
        public string PowerupId;
        public int Weight = 10;
        public string DisplayName;
        public bool IsJackpot;
        public Sprite Icon;
        public Color SlotColor = Color.white;
    }
    
    /// <summary>
    /// Types of wheel rewards.
    /// </summary>
    public enum WheelRewardType
    {
        Gems,
        Lives,
        Powerup,
        DoubleReward,
        MysteryBox
    }
}
