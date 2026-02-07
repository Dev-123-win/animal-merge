// ============================================================================
// ANIMAL MERGE: LIFE SYSTEM
// Match-3 style life management with regeneration
// AAA-Quality Production Code
// ============================================================================

using System;
using UnityEngine;

namespace AnimalMerge.Progression
{
    /// <summary>
    /// Manages the life system with regeneration as per GDD Section 2.1.
    /// </summary>
    public class LifeSystem
    {
        #region Events
        
        /// <summary>Fired when lives change.</summary>
        public event Action<int> OnLivesChanged;
        
        /// <summary>Fired when a life regenerates.</summary>
        public event Action<int> OnLifeRegenerated;
        
        /// <summary>Fired when lives are full.</summary>
        public event Action OnLivesFull;
        
        #endregion
        
        #region Properties
        
        private int _currentLives;
        public int CurrentLives => _currentLives;
        
        public int MaxLives => AnimalMerge.Core.Constants.MAX_LIVES;
        
        public bool HasLives => _currentLives > 0;
        public bool IsFull => _currentLives >= MaxLives;
        
        private DateTime _nextLifeTime;
        public DateTime NextLifeTime => _nextLifeTime;
        
        public TimeSpan TimeUntilNextLife
        {
            get
            {
                if (IsFull) return TimeSpan.Zero;
                
                TimeSpan remaining = _nextLifeTime - DateTime.UtcNow;
                return remaining > TimeSpan.Zero ? remaining : TimeSpan.Zero;
            }
        }
        
        public string FormattedTimeUntilNextLife
        {
            get
            {
                TimeSpan time = TimeUntilNextLife;
                if (time == TimeSpan.Zero) return "Full!";
                return $"{time.Minutes:D2}:{time.Seconds:D2}";
            }
        }
        
        #endregion
        
        #region Private Fields
        
        private readonly float _regenerationMinutes;
        
        #endregion
        
        #region Constructor
        
        public LifeSystem(int startingLives, DateTime nextLifeTime)
        {
            _currentLives = Mathf.Clamp(startingLives, 0, MaxLives);
            _nextLifeTime = nextLifeTime;
            _regenerationMinutes = AnimalMerge.Core.Constants.LIFE_REGENERATION_MINUTES;
            
            // Calculate any lives that should have regenerated while away
            CalculateOfflineRegeneration();
        }
        
        #endregion
        
        #region Public Methods
        
        /// <summary>
        /// Consumes a life. Returns true if successful.
        /// </summary>
        public bool ConsumeLife()
        {
            if (!HasLives)
            {
                Debug.LogWarning("[LifeSystem] No lives to consume!");
                return false;
            }
            
            int previousLives = _currentLives;
            _currentLives--;
            
            // Start regeneration timer if we just went below max
            if (previousLives == MaxLives)
            {
                StartRegenTimer();
            }
            
            OnLivesChanged?.Invoke(_currentLives);
            Debug.Log($"[LifeSystem] Life consumed. Remaining: {_currentLives}");
            
            return true;
        }
        
        /// <summary>
        /// Adds lives (e.g., from ad reward).
        /// </summary>
        public void AddLives(int amount)
        {
            if (amount <= 0) return;
            
            int previousLives = _currentLives;
            _currentLives = Mathf.Min(_currentLives + amount, MaxLives);
            
            OnLivesChanged?.Invoke(_currentLives);
            
            if (IsFull)
            {
                _nextLifeTime = DateTime.UtcNow; // Reset timer
                OnLivesFull?.Invoke();
            }
            
            Debug.Log($"[LifeSystem] Added {amount} lives. Total: {_currentLives}");
        }
        
        /// <summary>
        /// Refills all lives.
        /// </summary>
        public void RefillLives()
        {
            _currentLives = MaxLives;
            _nextLifeTime = DateTime.UtcNow;
            
            OnLivesChanged?.Invoke(_currentLives);
            OnLivesFull?.Invoke();
            
            Debug.Log("[LifeSystem] Lives refilled to max.");
        }
        
        /// <summary>
        /// Sets lives directly (for save/load).
        /// </summary>
        public void SetLives(int lives)
        {
            _currentLives = Mathf.Clamp(lives, 0, MaxLives);
            OnLivesChanged?.Invoke(_currentLives);
        }
        
        /// <summary>
        /// Refreshes life count based on elapsed time.
        /// Call this when app returns from background.
        /// </summary>
        public void RefreshLives()
        {
            CalculateOfflineRegeneration();
        }
        
        /// <summary>
        /// Updates the life system. Call from Update loop if needed.
        /// </summary>
        public void Tick()
        {
            if (IsFull) return;
            
            if (DateTime.UtcNow >= _nextLifeTime)
            {
                RegenerateLife();
            }
        }
        
        #endregion
        
        #region Private Methods
        
        /// <summary>
        /// Starts the regeneration timer.
        /// </summary>
        private void StartRegenTimer()
        {
            _nextLifeTime = DateTime.UtcNow.AddMinutes(_regenerationMinutes);
        }
        
        /// <summary>
        /// Regenerates a single life.
        /// </summary>
        private void RegenerateLife()
        {
            if (IsFull) return;
            
            _currentLives++;
            
            OnLifeRegenerated?.Invoke(_currentLives);
            OnLivesChanged?.Invoke(_currentLives);
            
            if (IsFull)
            {
                OnLivesFull?.Invoke();
                Debug.Log("[LifeSystem] Lives are now full!");
            }
            else
            {
                // Set next regeneration time
                StartRegenTimer();
            }
        }
        
        /// <summary>
        /// Calculates how many lives regenerated while app was closed.
        /// </summary>
        private void CalculateOfflineRegeneration()
        {
            if (IsFull) return;
            
            DateTime now = DateTime.UtcNow;
            
            // Calculate how many lives should have regenerated
            while (_nextLifeTime <= now && _currentLives < MaxLives)
            {
                _currentLives++;
                _nextLifeTime = _nextLifeTime.AddMinutes(_regenerationMinutes);
            }
            
            // Ensure next life time is in the future
            if (_nextLifeTime <= now)
            {
                _nextLifeTime = now.AddMinutes(_regenerationMinutes);
            }
            
            if (IsFull)
            {
                OnLivesFull?.Invoke();
            }
            
            OnLivesChanged?.Invoke(_currentLives);
            
            Debug.Log($"[LifeSystem] After offline calculation: {_currentLives} lives, next at {_nextLifeTime}");
        }
        
        #endregion
        
        #region Utility
        
        /// <summary>
        /// Gets save data for the life system.
        /// </summary>
        public (int lives, DateTime nextLifeTime) GetSaveData()
        {
            return (_currentLives, _nextLifeTime);
        }
        
        /// <summary>
        /// Loads life system state from save data.
        /// </summary>
        public void LoadFromSave(int lives, DateTime nextLifeTime)
        {
            _currentLives = Mathf.Clamp(lives, 0, MaxLives);
            _nextLifeTime = nextLifeTime;
            CalculateOfflineRegeneration();
        }
        
        #endregion
    }
}
