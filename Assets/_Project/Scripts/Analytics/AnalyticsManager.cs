// ============================================================================
// ANIMAL MERGE: ANALYTICS MANAGER
// Event tracking and analytics integration
// AAA-Quality Production Code
// ============================================================================

using System;
using System.Collections.Generic;
using UnityEngine;
using AnimalMerge.Core;

namespace AnimalMerge.Analytics
{
    public class AnalyticsManager : MonoBehaviour
    {
        private static AnalyticsManager _instance;
        public static AnalyticsManager Instance => _instance ??= FindObjectOfType<AnalyticsManager>();
        
        [Header("Settings")]
        [SerializeField] private bool _enableAnalytics = true;
        [SerializeField] private bool _logEvents = true;
        
        private string _sessionId;
        private DateTime _sessionStart;
        private int _eventsThisSession;
        
        private void Awake()
        {
            _instance = this;
            StartSession();
        }
        
        private void OnApplicationPause(bool paused)
        {
            if (paused) EndSession();
            else StartSession();
        }
        
        private void OnApplicationQuit()
        {
            EndSession();
        }
        
        private void StartSession()
        {
            _sessionId = Guid.NewGuid().ToString().Substring(0, 8);
            _sessionStart = DateTime.UtcNow;
            _eventsThisSession = 0;
            
            TrackEvent(Constants.ANALYTICS_SESSION_START);
        }
        
        private void EndSession()
        {
            var duration = (DateTime.UtcNow - _sessionStart).TotalSeconds;
            TrackEvent(Constants.ANALYTICS_SESSION_END, new Dictionary<string, object>
            {
                { "duration_seconds", duration },
                { "events_count", _eventsThisSession }
            });
        }
        
        public void TrackEvent(string eventName, Dictionary<string, object> parameters = null)
        {
            if (!_enableAnalytics) return;
            
            _eventsThisSession++;
            
            if (_logEvents)
            {
                string paramsStr = parameters != null ? string.Join(", ", parameters) : "none";
                Debug.Log($"[Analytics] {eventName}: {paramsStr}");
            }
            
            // TODO: Send to analytics service (Firebase, Unity Analytics, etc.)
        }
        
        public void TrackLevelStart(int levelIndex)
        {
            TrackEvent(Constants.ANALYTICS_LEVEL_START, new Dictionary<string, object>
            {
                { "level_index", levelIndex }
            });
        }
        
        public void TrackLevelComplete(int levelIndex, int stars, int moves, int score)
        {
            TrackEvent(Constants.ANALYTICS_LEVEL_COMPLETE, new Dictionary<string, object>
            {
                { "level_index", levelIndex },
                { "stars", stars },
                { "moves_remaining", moves },
                { "score", score }
            });
        }
        
        public void TrackLevelFail(int levelIndex, string reason)
        {
            TrackEvent(Constants.ANALYTICS_LEVEL_FAIL, new Dictionary<string, object>
            {
                { "level_index", levelIndex },
                { "fail_reason", reason }
            });
        }
        
        public void TrackPurchase(string productId, float price, string currency = "USD")
        {
            TrackEvent(Constants.ANALYTICS_PURCHASE, new Dictionary<string, object>
            {
                { "product_id", productId },
                { "price", price },
                { "currency", currency }
            });
        }
        
        public void TrackAdWatched(string adType, bool completed)
        {
            TrackEvent(Constants.ANALYTICS_AD_WATCHED, new Dictionary<string, object>
            {
                { "ad_type", adType },
                { "completed", completed }
            });
        }
        
        public void TrackMerge(int tier, int chainCount)
        {
            TrackEvent(Constants.ANALYTICS_MERGE, new Dictionary<string, object>
            {
                { "result_tier", tier },
                { "chain_count", chainCount }
            });
        }
        
        public void TrackPowerupUsed(string powerupType)
        {
            TrackEvent(Constants.ANALYTICS_POWERUP_USED, new Dictionary<string, object>
            {
                { "powerup_type", powerupType }
            });
        }
        
        public void TrackTutorialStep(int stepIndex, bool completed)
        {
            TrackEvent("tutorial_step", new Dictionary<string, object>
            {
                { "step", stepIndex },
                { "completed", completed }
            });
        }
        
        public void SetUserProperty(string name, object value)
        {
            if (_logEvents)
                Debug.Log($"[Analytics] User Property: {name} = {value}");
            
            // TODO: Set in analytics service
        }
    }
}
