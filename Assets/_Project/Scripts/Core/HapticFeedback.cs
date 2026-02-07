// ============================================================================
// ANIMAL MERGE: CORE - HAPTIC FEEDBACK SYSTEM
// Implements GDD Section 15: Advanced Polish Elements - Haptic Feedback
// ============================================================================

using UnityEngine;
using System.Collections;

namespace AnimalMerge.Core
{
    /// <summary>
    /// Manages haptic feedback for mobile devices.
    /// Implements tiered vibration patterns based on GDD specifications.
    /// </summary>
    public class HapticFeedback : MonoBehaviour
    {
        public static HapticFeedback Instance { get; private set; }
        
        [Header("Settings")]
        [SerializeField] private bool _hapticsEnabled = true;
        
        [Header("Vibration Durations (ms)")]
        [SerializeField] private long _lightDuration = 10;
        [SerializeField] private long _mediumDuration = 25;
        [SerializeField] private long _heavyDuration = 50;
        [SerializeField] private long _mergeDuration = 40;
        [SerializeField] private long _rareMergeDuration = 80;
        
        public bool HapticsEnabled
        {
            get => _hapticsEnabled;
            set
            {
                _hapticsEnabled = value;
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
        }
        
        #region Haptic Triggers
        
        /// <summary>
        /// Light haptic for UI button presses.
        /// </summary>
        public void ButtonPress()
        {
            TriggerHaptic(HapticType.Light);
        }
        
        /// <summary>
        /// Medium haptic for selections.
        /// </summary>
        public void Selection()
        {
            TriggerHaptic(HapticType.Medium);
        }
        
        /// <summary>
        /// Animal selected feedback.
        /// </summary>
        public void AnimalSelected()
        {
            TriggerHaptic(HapticType.Light);
        }
        
        /// <summary>
        /// Standard merge feedback.
        /// </summary>
        public void Merge()
        {
            TriggerHaptic(HapticType.Merge);
        }
        
        /// <summary>
        /// Rare animal merge feedback (enhanced).
        /// </summary>
        public void RareMerge()
        {
            TriggerHaptic(HapticType.RareMerge);
        }
        
        /// <summary>
        /// Chain reaction feedback (pulsing pattern).
        /// </summary>
        public void ChainReaction(int chainLength)
        {
            StartCoroutine(ChainReactionPattern(chainLength));
        }
        
        /// <summary>
        /// Level complete celebration.
        /// </summary>
        public void LevelComplete()
        {
            StartCoroutine(CelebrationPattern());
        }
        
        /// <summary>
        /// Error or fail feedback.
        /// </summary>
        public void Error()
        {
            StartCoroutine(ErrorPattern());
        }
        
        /// <summary>
        /// Powerup activation.
        /// </summary>
        public void PowerupActivate()
        {
            TriggerHaptic(HapticType.Heavy);
        }
        
        #endregion
        
        #region Haptic Patterns
        
        private IEnumerator ChainReactionPattern(int chainLength)
        {
            chainLength = Mathf.Clamp(chainLength, 1, 10);
            
            for (int i = 0; i < chainLength; i++)
            {
                // Escalating intensity
                long duration = _lightDuration + (i * 10);
                Vibrate(duration);
                yield return new WaitForSeconds(0.1f);
            }
        }
        
        private IEnumerator CelebrationPattern()
        {
            // Victory pulse pattern: quick-quick-long
            Vibrate(_lightDuration);
            yield return new WaitForSeconds(0.05f);
            Vibrate(_lightDuration);
            yield return new WaitForSeconds(0.05f);
            Vibrate(_heavyDuration);
            yield return new WaitForSeconds(0.1f);
            Vibrate(_mediumDuration);
        }
        
        private IEnumerator ErrorPattern()
        {
            // Double buzz for error
            Vibrate(_mediumDuration);
            yield return new WaitForSeconds(0.1f);
            Vibrate(_mediumDuration);
        }
        
        #endregion
        
        #region Core Vibration
        
        private enum HapticType
        {
            Light,
            Medium,
            Heavy,
            Merge,
            RareMerge
        }
        
        private void TriggerHaptic(HapticType type)
        {
            if (!_hapticsEnabled) return;
            
            long duration = type switch
            {
                HapticType.Light => _lightDuration,
                HapticType.Medium => _mediumDuration,
                HapticType.Heavy => _heavyDuration,
                HapticType.Merge => _mergeDuration,
                HapticType.RareMerge => _rareMergeDuration,
                _ => _lightDuration
            };
            
            Vibrate(duration);
        }
        
        private void Vibrate(long milliseconds)
        {
            if (!_hapticsEnabled) return;
            
            #if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using (var unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using (var currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity"))
                using (var vibrator = currentActivity.Call<AndroidJavaObject>("getSystemService", "vibrator"))
                {
                    if (vibrator != null)
                    {
                        // Android 26+ uses VibrationEffect
                        if (GetSDKLevel() >= 26)
                        {
                            using (var vibrationEffect = new AndroidJavaClass("android.os.VibrationEffect"))
                            {
                                var effect = vibrationEffect.CallStatic<AndroidJavaObject>(
                                    "createOneShot", milliseconds, -1);
                                vibrator.Call("vibrate", effect);
                            }
                        }
                        else
                        {
                            vibrator.Call("vibrate", milliseconds);
                        }
                    }
                }
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"Haptic feedback failed: {e.Message}");
            }
            #elif UNITY_IOS && !UNITY_EDITOR
            // iOS haptics via native plugin
            iOSHapticFeedback(milliseconds < 30 ? 0 : (milliseconds < 60 ? 1 : 2));
            #endif
        }
        
        #if UNITY_ANDROID
        private int GetSDKLevel()
        {
            using (var version = new AndroidJavaClass("android.os.Build$VERSION"))
            {
                return version.GetStatic<int>("SDK_INT");
            }
        }
        #endif
        
        #if UNITY_IOS
        [System.Runtime.InteropServices.DllImport("__Internal")]
        private static extern void iOSHapticFeedback(int style);
        #endif
        
        #endregion
        
        #region Settings
        
        private void LoadSettings()
        {
            _hapticsEnabled = PlayerPrefs.GetInt(Constants.SAVE_KEY_VIBRATION, 1) == 1;
        }
        
        private void SaveSettings()
        {
            PlayerPrefs.SetInt(Constants.SAVE_KEY_VIBRATION, _hapticsEnabled ? 1 : 0);
            PlayerPrefs.Save();
        }
        
        #endregion
    }
}
