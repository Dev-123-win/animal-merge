// ============================================================================
// ANIMAL MERGE: ADS MANAGER
// Ad monetization with rewarded, interstitial, and banner ads
// AAA-Quality Production Code
// ============================================================================

using System;
using UnityEngine;
using AnimalMerge.Core;

namespace AnimalMerge.Monetization
{
    public class AdsManager : MonoBehaviour
    {
        private static AdsManager _instance;
        public static AdsManager Instance => _instance ??= FindObjectOfType<AdsManager>();
        
        public event Action OnRewardedAdCompleted;
        public event Action OnRewardedAdFailed;
        public event Action OnInterstitialClosed;
        
        [Header("Ad Unit IDs")]
        [SerializeField] private string _bannerAdUnitId = "ca-app-pub-xxx/banner";
        [SerializeField] private string _interstitialAdUnitId = "ca-app-pub-xxx/interstitial";
        [SerializeField] private string _rewardedAdUnitId = "ca-app-pub-xxx/rewarded";
        
        [Header("Settings")]
        [SerializeField] private int _interstitialFrequency = 3;
        [SerializeField] private bool _showBannerOnStart = true;
        
        private int _levelsSinceLastAd;
        private bool _adsDisabled;
        private bool _isRewardedReady;
        private bool _isInterstitialReady;
        
        public bool AdsDisabled => _adsDisabled;
        public bool IsRewardedReady => _isRewardedReady;
        public bool IsInterstitialReady => _isInterstitialReady;
        
        private void Awake()
        {
            _instance = this;
            LoadAdSettings();
        }
        
        private void Start()
        {
            InitializeAds();
        }
        
        private void LoadAdSettings()
        {
            _adsDisabled = PlayerPrefs.GetInt(Constants.SAVE_KEY_NO_ADS, 0) == 1;
        }
        
        public void InitializeAds()
        {
            if (_adsDisabled)
            {
                Debug.Log("[AdsManager] Ads disabled by user.");
                return;
            }
            
            // TODO: Initialize ad SDK (AdMob, Unity Ads, etc.)
            Debug.Log("[AdsManager] Initializing ads...");
            
            LoadRewarded();
            LoadInterstitial();
            
            if (_showBannerOnStart) ShowBanner();
        }
        
        #region Banner Ads
        
        public void ShowBanner()
        {
            if (_adsDisabled) return;
            Debug.Log("[AdsManager] Showing banner ad");
            // TODO: Show banner via ad SDK
        }
        
        public void HideBanner()
        {
            Debug.Log("[AdsManager] Hiding banner ad");
            // TODO: Hide banner via ad SDK
        }
        
        #endregion
        
        #region Interstitial Ads
        
        public void LoadInterstitial()
        {
            if (_adsDisabled) return;
            Debug.Log("[AdsManager] Loading interstitial...");
            // TODO: Load via ad SDK
            _isInterstitialReady = true;
        }
        
        public void ShowInterstitial()
        {
            if (_adsDisabled || !_isInterstitialReady) return;
            
            Debug.Log("[AdsManager] Showing interstitial");
            _isInterstitialReady = false;
            
            // TODO: Show via ad SDK, then:
            OnInterstitialClosed?.Invoke();
            LoadInterstitial();
        }
        
        public void TryShowInterstitialAfterLevel()
        {
            if (_adsDisabled) return;
            
            _levelsSinceLastAd++;
            if (_levelsSinceLastAd >= _interstitialFrequency)
            {
                _levelsSinceLastAd = 0;
                ShowInterstitial();
            }
        }
        
        #endregion
        
        #region Rewarded Ads
        
        public void LoadRewarded()
        {
            if (_adsDisabled) return;
            Debug.Log("[AdsManager] Loading rewarded ad...");
            // TODO: Load via ad SDK
            _isRewardedReady = true;
        }
        
        public void ShowRewarded(Action onComplete, Action onFailed = null)
        {
            if (!_isRewardedReady)
            {
                onFailed?.Invoke();
                OnRewardedAdFailed?.Invoke();
                return;
            }
            
            Debug.Log("[AdsManager] Showing rewarded ad");
            _isRewardedReady = false;
            
            // TODO: Show via ad SDK, simulate for now:
            onComplete?.Invoke();
            OnRewardedAdCompleted?.Invoke();
            LoadRewarded();
        }
        
        #endregion
        
        #region Ad Control
        
        public void DisableAds()
        {
            _adsDisabled = true;
            PlayerPrefs.SetInt(Constants.SAVE_KEY_NO_ADS, 1);
            PlayerPrefs.Save();
            
            HideBanner();
            Debug.Log("[AdsManager] Ads permanently disabled.");
        }
        
        #endregion
    }
}
