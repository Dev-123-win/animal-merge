// ============================================================================
// ANIMAL MERGE: SHOP CONTROLLER
// IAP Shop screen with products and purchases
// AAA-Quality Production Code
// ============================================================================

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using AnimalMerge.Core;
using AnimalMerge.Audio;

namespace AnimalMerge.UI
{
    public class ShopController : MonoBehaviour, IScreenController
    {
        [Header("UI Document")]
        [SerializeField] private UIDocument _uiDocument;
        
        [Header("Products")]
        [SerializeField] private List<ShopProduct> _gemProducts = new List<ShopProduct>();
        [SerializeField] private List<ShopProduct> _powerupProducts = new List<ShopProduct>();
        
        private VisualElement _root;
        private Button _backButton;
        private VisualElement _gemsSection;
        private VisualElement _powerupsSection;
        private Label _currentGemsLabel;
        private bool _isInitialized;
        private bool _isVisible;
        
        private void Awake()
        {
            InitializeDefaultProducts();
            InitializeUI();
        }
        
        private void InitializeDefaultProducts()
        {
            if (_gemProducts.Count == 0)
            {
                _gemProducts = new List<ShopProduct>
                {
                    new ShopProduct { ProductId = "gems_100", Name = "100 Gems", GemAmount = 100, PriceUSD = 0.99f },
                    new ShopProduct { ProductId = "gems_500", Name = "500 Gems", GemAmount = 500, PriceUSD = 4.99f },
                    new ShopProduct { ProductId = "gems_1200", Name = "1,200 Gems", GemAmount = 1200, PriceUSD = 9.99f, BestValue = true }
                };
            }
            
            if (_powerupProducts.Count == 0)
            {
                _powerupProducts = new List<ShopProduct>
                {
                    new ShopProduct { ProductId = "hammer_3", Name = "3x Hammer", GemCost = 50, HammerCount = 3 },
                    new ShopProduct { ProductId = "shuffle_3", Name = "3x Shuffle", GemCost = 40, ShuffleCount = 3 },
                    new ShopProduct { ProductId = "undo_5", Name = "5x Undo", GemCost = 30, UndoCount = 5 }
                };
            }
        }
        
        private void InitializeUI()
        {
            if (_uiDocument == null) return;
            _root = _uiDocument.rootVisualElement;
            _backButton = _root.Q<Button>("back-button");
            _gemsSection = _root.Q("gems-section");
            _powerupsSection = _root.Q("powerups-section");
            _currentGemsLabel = _root.Q<Label>("current-gems");
            _backButton?.RegisterCallback<ClickEvent>(e => UIManager.Instance?.ShowScreen(UIScreen.Home));
            _isInitialized = true;
        }
        
        public void Show()
        {
            if (!_isInitialized) InitializeUI();
            _root.style.display = DisplayStyle.Flex;
            _isVisible = true;
            Refresh();
        }
        
        public void Hide()
        {
            _root.style.display = DisplayStyle.None;
            _isVisible = false;
        }
        
        public void Refresh()
        {
            if (_currentGemsLabel != null)
                _currentGemsLabel.text = (GameManager.Instance?.Gems ?? 0).ToString("N0");
        }
    }
    
    [Serializable]
    public class ShopProduct
    {
        public string ProductId;
        public string Name;
        public float PriceUSD;
        public int GemCost;
        public int GemAmount;
        public int HammerCount;
        public int ShuffleCount;
        public int UndoCount;
        public bool BestValue;
    }
}
