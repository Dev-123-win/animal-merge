// ============================================================================
// ANIMAL MERGE: MONETIZATION - IAP MANAGER
// Implements GDD Section 6: Monetization Strategy - In-App Purchases
// ============================================================================

using System;
using System.Collections.Generic;
using UnityEngine;
using AnimalMerge.Core;

namespace AnimalMerge.Monetization
{
    /// <summary>
    /// Manages in-app purchases for the game.
    /// Integrates with Unity IAP (placeholder - requires Unity IAP package).
    /// </summary>
    public class IAPManager : MonoBehaviour
    {
        public static IAPManager Instance { get; private set; }
        
        // Events
        public event Action<string, bool> OnPurchaseComplete;
        public event Action<string> OnPurchaseStarted;
        public event Action<string, string> OnPurchaseFailed;
        public event Action OnRestoreComplete;
        
        [Header("Product Definitions")]
        [SerializeField] private List<IAPProduct> _products = new List<IAPProduct>();
        
        private Dictionary<string, IAPProduct> _productMap = new Dictionary<string, IAPProduct>();
        private bool _isInitialized = false;
        
        #region Product IDs (Match store listings)
        
        // Gems
        public const string GEMS_HANDFUL = "com.animalmerge.gems.80";
        public const string GEMS_POUCH = "com.animalmerge.gems.500";
        public const string GEMS_CHEST = "com.animalmerge.gems.1200";
        public const string GEMS_VAULT = "com.animalmerge.gems.2500";
        public const string GEMS_FORTUNE = "com.animalmerge.gems.6500";
        
        // Bundles
        public const string STARTER_PACK = "com.animalmerge.bundle.starter";
        public const string LEGENDARY_PACK = "com.animalmerge.bundle.legendary";
        public const string VIP_WEEKLY = "com.animalmerge.sub.vip.weekly";
        
        // Special
        public const string REMOVE_ADS = "com.animalmerge.noads";
        public const string INFINITE_LIVES_30M = "com.animalmerge.lives.30min";
        
        #endregion
        
        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            
            InitializeProducts();
        }
        
        private void Start()
        {
            InitializeIAP();
        }
        
        #region Initialization
        
        private void InitializeProducts()
        {
            _products = new List<IAPProduct>
            {
                // Gem Packs
                new IAPProduct(GEMS_HANDFUL, "Handful of Gems", "80 Gems", 0.99f, ProductType.Consumable, 80, 0),
                new IAPProduct(GEMS_POUCH, "Pouch of Gems", "500 Gems", 4.99f, ProductType.Consumable, 500, 25),
                new IAPProduct(GEMS_CHEST, "Chest of Gems", "1,200 Gems", 9.99f, ProductType.Consumable, 1200, 50),
                new IAPProduct(GEMS_VAULT, "Vault of Gems", "2,500 Gems", 19.99f, ProductType.Consumable, 2500, 100),
                new IAPProduct(GEMS_FORTUNE, "Fortune of Gems", "6,500 Gems", 49.99f, ProductType.Consumable, 6500, 300),
                
                // Bundles
                new IAPProduct(STARTER_PACK, "Starter Bundle", "500 Gems + 3 Powerups", 2.99f, ProductType.Consumable, 500, 0, true),
                new IAPProduct(LEGENDARY_PACK, "Legendary Bundle", "2000 Gems + 10 Powerups", 14.99f, ProductType.Consumable, 2000, 0, true),
                
                // Non-Consumable
                new IAPProduct(REMOVE_ADS, "Remove Ads", "No more ads forever!", 4.99f, ProductType.NonConsumable, 0, 0),
                
                // Subscriptions
                new IAPProduct(VIP_WEEKLY, "VIP Pass", "Weekly VIP benefits", 2.99f, ProductType.Subscription, 0, 0)
            };
            
            _productMap.Clear();
            foreach (var product in _products)
            {
                _productMap[product.ProductId] = product;
            }
        }
        
        private void InitializeIAP()
        {
            #if UNITY_EDITOR
            Debug.Log("[IAP] Unity Editor - using mock purchases");
            _isInitialized = true;
            #else
            // Initialize Unity IAP here
            // ConfigurationBuilder builder = ConfigurationBuilder.Instance(StandardPurchasingModule.Instance());
            // foreach (var product in _products)
            // {
            //     builder.AddProduct(product.ProductId, product.Type.ToUnityIAPType());
            // }
            // UnityPurchasing.Initialize(this, builder);
            _isInitialized = true;
            #endif
        }
        
        #endregion
        
        #region Purchase Flow
        
        /// <summary>
        /// Initiate purchase of a product.
        /// </summary>
        public void Purchase(string productId)
        {
            if (!_isInitialized)
            {
                Debug.LogError("[IAP] Not initialized!");
                OnPurchaseFailed?.Invoke(productId, "Store not initialized");
                return;
            }
            
            if (!_productMap.ContainsKey(productId))
            {
                Debug.LogError($"[IAP] Unknown product: {productId}");
                OnPurchaseFailed?.Invoke(productId, "Unknown product");
                return;
            }
            
            Debug.Log($"[IAP] Starting purchase: {productId}");
            OnPurchaseStarted?.Invoke(productId);
            
            #if UNITY_EDITOR
            // Simulate successful purchase in editor
            SimulatePurchase(productId);
            #else
            // Trigger actual IAP
            // _storeController.InitiatePurchase(productId);
            #endif
        }
        
        /// <summary>
        /// Get product info by ID.
        /// </summary>
        public IAPProduct GetProduct(string productId)
        {
            return _productMap.TryGetValue(productId, out var product) ? product : null;
        }
        
        /// <summary>
        /// Get all products of a type.
        /// </summary>
        public List<IAPProduct> GetProducts(ProductType type)
        {
            return _products.FindAll(p => p.Type == type);
        }
        
        /// <summary>
        /// Get all gem pack products.
        /// </summary>
        public List<IAPProduct> GetGemPacks()
        {
            return _products.FindAll(p => p.Type == ProductType.Consumable && !p.IsBundle && p.GemAmount > 0);
        }
        
        /// <summary>
        /// Get all bundle products.
        /// </summary>
        public List<IAPProduct> GetBundles()
        {
            return _products.FindAll(p => p.IsBundle);
        }
        
        /// <summary>
        /// Check if non-consumable has been purchased.
        /// </summary>
        public bool HasPurchased(string productId)
        {
            return PlayerPrefs.GetInt($"IAP_{productId}", 0) == 1;
        }
        
        /// <summary>
        /// Restore purchases (for non-consumables).
        /// </summary>
        public void RestorePurchases()
        {
            Debug.Log("[IAP] Restoring purchases...");
            
            #if UNITY_EDITOR
            OnRestoreComplete?.Invoke();
            #else
            // _storeExtensionProvider.GetExtension<IAppleExtensions>().RestoreTransactions((result) => {
            //     OnRestoreComplete?.Invoke();
            // });
            #endif
        }
        
        #endregion
        
        #region Purchase Processing
        
        private void SimulatePurchase(string productId)
        {
            // Simulate network delay
            StartCoroutine(SimulatePurchaseCoroutine(productId));
        }
        
        private System.Collections.IEnumerator SimulatePurchaseCoroutine(string productId)
        {
            yield return new WaitForSeconds(1f);
            ProcessPurchase(productId);
        }
        
        private void ProcessPurchase(string productId)
        {
            var product = GetProduct(productId);
            if (product == null) return;
            
            Debug.Log($"[IAP] Processing purchase: {productId}");
            
            switch (product.Type)
            {
                case ProductType.Consumable:
                    // Grant gems
                    if (product.GemAmount > 0)
                    {
                        int totalGems = product.GemAmount + product.BonusGems;
                        GameManager.Instance?.AddGems(totalGems);
                        Debug.Log($"[IAP] Granted {totalGems} gems");
                    }
                    
                    // Grant bundle powerups
                    if (product.IsBundle)
                    {
                        GrantBundleRewards(productId);
                    }
                    break;
                    
                case ProductType.NonConsumable:
                    // Permanent unlock
                    PlayerPrefs.SetInt($"IAP_{productId}", 1);
                    PlayerPrefs.Save();
                    
                    if (productId == REMOVE_ADS)
                    {
                        AdsManager.Instance?.DisableAds();
                    }
                    break;
                    
                case ProductType.Subscription:
                    // Set subscription expiry
                    DateTime expiry = DateTime.Now.AddDays(7);
                    PlayerPrefs.SetString($"IAP_{productId}_expiry", expiry.ToString("o"));
                    PlayerPrefs.Save();
                    break;
            }
            
            // Track analytics
            Analytics.AnalyticsManager.Instance?.TrackPurchase(productId, product.Price);
            
            OnPurchaseComplete?.Invoke(productId, true);
        }
        
        private void GrantBundleRewards(string bundleId)
        {
            // Grant powerups based on bundle type
            switch (bundleId)
            {
                case STARTER_PACK:
                    Levels.PowerupSystem.Instance?.AddPowerup(Levels.PowerupType.Hammer, 1);
                    Levels.PowerupSystem.Instance?.AddPowerup(Levels.PowerupType.Shuffle, 1);
                    Levels.PowerupSystem.Instance?.AddPowerup(Levels.PowerupType.Undo, 1);
                    break;
                    
                case LEGENDARY_PACK:
                    Levels.PowerupSystem.Instance?.AddPowerup(Levels.PowerupType.Hammer, 5);
                    Levels.PowerupSystem.Instance?.AddPowerup(Levels.PowerupType.Shuffle, 3);
                    Levels.PowerupSystem.Instance?.AddPowerup(Levels.PowerupType.Undo, 2);
                    break;
            }
        }
        
        #endregion
        
        #region Subscription Check
        
        /// <summary>
        /// Check if VIP subscription is active.
        /// </summary>
        public bool IsVIPActive()
        {
            string expiryStr = PlayerPrefs.GetString($"IAP_{VIP_WEEKLY}_expiry", "");
            if (string.IsNullOrEmpty(expiryStr)) return false;
            
            if (DateTime.TryParse(expiryStr, out DateTime expiry))
            {
                return DateTime.Now < expiry;
            }
            
            return false;
        }
        
        #endregion
    }
    
    /// <summary>
    /// IAP product definition.
    /// </summary>
    [Serializable]
    public class IAPProduct
    {
        public string ProductId;
        public string Title;
        public string Description;
        public float Price;
        public ProductType Type;
        public int GemAmount;
        public int BonusGems;
        public bool IsBundle;
        
        public IAPProduct(string id, string title, string desc, float price, ProductType type, 
                         int gems = 0, int bonus = 0, bool bundle = false)
        {
            ProductId = id;
            Title = title;
            Description = desc;
            Price = price;
            Type = type;
            GemAmount = gems;
            BonusGems = bonus;
            IsBundle = bundle;
        }
        
        public string FormattedPrice => $"${Price:F2}";
        public int TotalGems => GemAmount + BonusGems;
    }
    
    public enum ProductType
    {
        Consumable,
        NonConsumable,
        Subscription
    }
}
