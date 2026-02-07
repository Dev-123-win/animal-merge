// ============================================================================
// ANIMAL MERGE: CORE - NOTIFICATION MANAGER
// Implements GDD Section 8.4: Push Notifications
// ============================================================================

using UnityEngine;
using System;

namespace AnimalMerge.Core
{
    /// <summary>
    /// Manages local push notifications for player engagement.
    /// Follows GDD notification strategy: friendly, max 2/day, emotionally framed.
    /// </summary>
    public class NotificationManager : MonoBehaviour
    {
        public static NotificationManager Instance { get; private set; }
        
        [Header("Settings")]
        [SerializeField] private bool _notificationsEnabled = true;
        
        [Header("Notification Timing (hours)")]
        [SerializeField] private float _livesFull = 2.5f; // 5 lives * 30 min
        [SerializeField] private float _dailyRewardReminder = 18f; // 6 PM
        [SerializeField] private float _eventEnding = 6f; // 6 hours before
        [SerializeField] private float _newLevelReminder = 24f; // 24 hours after session
        
        public bool NotificationsEnabled
        {
            get => _notificationsEnabled;
            set
            {
                _notificationsEnabled = value;
                if (!value)
                {
                    CancelAllNotifications();
                }
                SaveSettings();
            }
        }
        
        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            
            LoadSettings();
            InitializeNotifications();
        }
        
        private void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus)
            {
                // App going to background - schedule notifications
                ScheduleRetentionNotifications();
            }
            else
            {
                // App resuming - clear pending notifications
                ClearDeliveredNotifications();
            }
        }
        
        private void OnApplicationQuit()
        {
            ScheduleRetentionNotifications();
        }
        
        #region Notification Scheduling
        
        /// <summary>
        /// Schedule all retention-focused notifications.
        /// </summary>
        public void ScheduleRetentionNotifications()
        {
            if (!_notificationsEnabled) return;
            
            ScheduleLivesFullNotification();
            ScheduleDailyRewardReminder();
            ScheduleComebackReminder();
        }
        
        /// <summary>
        /// Notify when lives are fully regenerated.
        /// GDD: "Your animals are ready to play! 🐾"
        /// </summary>
        private void ScheduleLivesFullNotification()
        {
            var lifeSystem = Progression.LifeSystem.Instance;
            if (lifeSystem == null || lifeSystem.HasMaxLives) return;
            
            float minutesUntilFull = lifeSystem.TimeUntilNextLife.TotalMinutes + 
                                     ((Constants.MAX_LIVES - lifeSystem.CurrentLives - 1) * 
                                      Constants.LIFE_REGENERATION_MINUTES);
            
            if (minutesUntilFull > 0)
            {
                ScheduleNotification(
                    "lives_full",
                    "Your Animals Are Ready! 🐾",
                    "All lives regenerated! Time to merge some adorable animals.",
                    TimeSpan.FromMinutes(minutesUntilFull)
                );
            }
        }
        
        /// <summary>
        /// Daily reward reminder if not claimed.
        /// GDD: "Don't forget your gift! 🎁"
        /// </summary>
        private void ScheduleDailyRewardReminder()
        {
            var dailyReward = Progression.DailyRewardSystem.Instance;
            if (dailyReward == null || !dailyReward.CanClaimReward) return;
            
            // Schedule for 6 PM local time
            DateTime now = DateTime.Now;
            DateTime reminder = now.Date.AddHours(18); // 6 PM
            
            if (now > reminder)
            {
                reminder = reminder.AddDays(1);
            }
            
            TimeSpan delay = reminder - now;
            
            ScheduleNotification(
                "daily_reward",
                "Your Animals Miss You! 🎁",
                "Don't forget to claim your daily reward - special gifts await!",
                delay
            );
        }
        
        /// <summary>
        /// Comeback reminder after inactivity.
        /// GDD: "Level X awaits! Ready to merge? 🔥"
        /// </summary>
        private void ScheduleComebackReminder()
        {
            int currentLevel = GameManager.Instance?.CurrentLevel ?? 1;
            
            ScheduleNotification(
                "comeback",
                $"Level {currentLevel} Awaits! 🔥",
                "Your animals are lonely! Come back and help them evolve.",
                TimeSpan.FromHours(_newLevelReminder)
            );
        }
        
        /// <summary>
        /// Notify about limited-time events ending.
        /// </summary>
        public void ScheduleEventEndingNotification(string eventName, DateTime endTime)
        {
            if (!_notificationsEnabled) return;
            
            TimeSpan timeUntilEnd = endTime - DateTime.Now;
            TimeSpan notifyTime = timeUntilEnd - TimeSpan.FromHours(_eventEnding);
            
            if (notifyTime.TotalMinutes > 0)
            {
                ScheduleNotification(
                    $"event_{eventName}",
                    $"Last Chance! ⏰",
                    $"{eventName} ends soon! Don't miss exclusive rewards.",
                    notifyTime
                );
            }
        }
        
        #endregion
        
        #region Notification Core
        
        private void InitializeNotifications()
        {
            #if UNITY_ANDROID
            // Request notification permission on Android 13+
            if (isNotificationPermissionRequired())
            {
                RequestNotificationPermission();
            }
            #endif
            
            #if UNITY_IOS
            // iOS requires explicit authorization
            RequestNotificationPermission();
            #endif
        }
        
        private void ScheduleNotification(string id, string title, string body, TimeSpan delay)
        {
            if (!_notificationsEnabled) return;
            if (delay.TotalSeconds < 0) return;
            
            Debug.Log($"[Notifications] Scheduling '{id}' in {delay.TotalMinutes:F1} minutes");
            
            #if UNITY_ANDROID && !UNITY_EDITOR
            ScheduleAndroidNotification(id, title, body, delay);
            #elif UNITY_IOS && !UNITY_EDITOR
            ScheduleiOSNotification(id, title, body, delay);
            #else
            Debug.Log($"[Notifications] Would schedule: {title} - {body}");
            #endif
        }
        
        private void CancelNotification(string id)
        {
            #if UNITY_ANDROID && !UNITY_EDITOR
            CancelAndroidNotification(id);
            #elif UNITY_IOS && !UNITY_EDITOR
            CanceliOSNotification(id);
            #endif
        }
        
        private void CancelAllNotifications()
        {
            #if UNITY_ANDROID && !UNITY_EDITOR
            CancelAllAndroidNotifications();
            #elif UNITY_IOS && !UNITY_EDITOR
            CancelAlliOSNotifications();
            #endif
        }
        
        private void ClearDeliveredNotifications()
        {
            #if UNITY_ANDROID && !UNITY_EDITOR
            ClearAndroidNotifications();
            #elif UNITY_IOS && !UNITY_EDITOR
            CleariOSNotifications();
            #endif
        }
        
        private void RequestNotificationPermission()
        {
            // Implementation depends on Unity's Mobile Notifications package
            // or custom native plugin
            Debug.Log("[Notifications] Requesting permission...");
        }
        
        private bool isNotificationPermissionRequired()
        {
            #if UNITY_ANDROID
            return GetAndroidSDKLevel() >= 33; // Android 13+
            #else
            return false;
            #endif
        }
        
        #if UNITY_ANDROID
        private int GetAndroidSDKLevel()
        {
            using (var version = new AndroidJavaClass("android.os.Build$VERSION"))
            {
                return version.GetStatic<int>("SDK_INT");
            }
        }
        #endif
        
        #endregion
        
        #region Platform-Specific Implementation
        
        #if UNITY_ANDROID && !UNITY_EDITOR
        private void ScheduleAndroidNotification(string id, string title, string body, TimeSpan delay)
        {
            // Requires Unity Mobile Notifications package
            // This is a placeholder - implement with actual package
            /*
            var notification = new AndroidNotification
            {
                Title = title,
                Text = body,
                FireTime = DateTime.Now.Add(delay),
                SmallIcon = "icon_small",
                LargeIcon = "icon_large"
            };
            AndroidNotificationCenter.SendNotificationWithExplicitID(notification, "default", id.GetHashCode());
            */
        }
        
        private void CancelAndroidNotification(string id)
        {
            // AndroidNotificationCenter.CancelNotification(id.GetHashCode());
        }
        
        private void CancelAllAndroidNotifications()
        {
            // AndroidNotificationCenter.CancelAllNotifications();
        }
        
        private void ClearAndroidNotifications()
        {
            // AndroidNotificationCenter.CancelAllDisplayedNotifications();
        }
        #endif
        
        #if UNITY_IOS && !UNITY_EDITOR
        private void ScheduleiOSNotification(string id, string title, string body, TimeSpan delay)
        {
            // Requires Unity Mobile Notifications package
            /*
            var notification = new iOSNotification
            {
                Identifier = id,
                Title = title,
                Body = body,
                ShowInForeground = true,
                Trigger = new iOSNotificationTimeIntervalTrigger
                {
                    TimeInterval = delay,
                    Repeats = false
                }
            };
            iOSNotificationCenter.ScheduleNotification(notification);
            */
        }
        
        private void CanceliOSNotification(string id)
        {
            // iOSNotificationCenter.RemoveScheduledNotification(id);
        }
        
        private void CancelAlliOSNotifications()
        {
            // iOSNotificationCenter.RemoveAllScheduledNotifications();
        }
        
        private void CleariOSNotifications()
        {
            // iOSNotificationCenter.RemoveAllDeliveredNotifications();
        }
        #endif
        
        #endregion
        
        #region Settings Persistence
        
        private void LoadSettings()
        {
            _notificationsEnabled = PlayerPrefs.GetInt(Constants.SAVE_KEY_NOTIFICATIONS, 1) == 1;
        }
        
        private void SaveSettings()
        {
            PlayerPrefs.SetInt(Constants.SAVE_KEY_NOTIFICATIONS, _notificationsEnabled ? 1 : 0);
            PlayerPrefs.Save();
        }
        
        #endregion
    }
}
