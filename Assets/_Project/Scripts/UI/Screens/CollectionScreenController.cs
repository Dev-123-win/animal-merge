// ============================================================================
// ANIMAL MERGE: COLLECTION SCREEN CONTROLLER
// Animal collection/album display
// AAA-Quality Production Code
// ============================================================================

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using AnimalMerge.Core;
using AnimalMerge.Merge;
using AnimalMerge.Audio;

namespace AnimalMerge.UI
{
    /// <summary>
    /// Controls the animal collection/album screen.
    /// </summary>
    public class CollectionScreenController : MonoBehaviour, IScreenController
    {
        #region UI Elements
        
        [Header("UI Document")]
        [SerializeField] private UIDocument _uiDocument;
        
        [Header("Dependencies")]
        [SerializeField] private AnimalDatabase _animalDatabase;
        
        private VisualElement _root;
        private Button _backButton;
        private Label _progressLabel;
        private ProgressBar _progressBar;
        private VisualElement _gridContainer;
        private VisualElement _detailPanel;
        
        // Detail panel elements
        private VisualElement _detailImage;
        private Label _detailName;
        private Label _detailTier;
        private Label _detailRarity;
        private Label _detailDescription;
        private Label _detailStats;
        
        #endregion
        
        #region State
        
        private bool _isInitialized;
        private bool _isVisible;
        private AnimalData _selectedAnimal;
        private HashSet<int> _unlockedAnimalIds = new HashSet<int>();
        
        #endregion
        
        #region Unity Lifecycle
        
        private void Awake()
        {
            InitializeUI();
        }
        
        #endregion
        
        #region Initialization
        
        /// <summary>
        /// Initializes UI elements.
        /// </summary>
        private void InitializeUI()
        {
            if (_uiDocument == null) return;
            
            _root = _uiDocument.rootVisualElement;
            
            // Query elements
            _backButton = _root.Q<Button>("back-button");
            _progressLabel = _root.Q<Label>("progress-label");
            _progressBar = _root.Q<ProgressBar>("progress-bar");
            _gridContainer = _root.Q("collection-grid");
            _detailPanel = _root.Q("detail-panel");
            
            // Detail elements
            _detailImage = _root.Q("detail-image");
            _detailName = _root.Q<Label>("detail-name");
            _detailTier = _root.Q<Label>("detail-tier");
            _detailRarity = _root.Q<Label>("detail-rarity");
            _detailDescription = _root.Q<Label>("detail-description");
            _detailStats = _root.Q<Label>("detail-stats");
            
            // Register callbacks
            _backButton?.RegisterCallback<ClickEvent>(OnBackClicked);
            
            _isInitialized = true;
            
            Debug.Log("[Collection] UI Initialized");
        }
        
        #endregion
        
        #region IScreenController Implementation
        
        public void Show()
        {
            if (!_isInitialized)
            {
                InitializeUI();
            }
            
            _root.style.display = DisplayStyle.Flex;
            _isVisible = true;
            
            LoadUnlockedAnimals();
            Refresh();
            HideDetailPanel();
            PlayShowAnimation();
        }
        
        public void Hide()
        {
            _root.style.display = DisplayStyle.None;
            _isVisible = false;
        }
        
        public void Refresh()
        {
            UpdateProgressDisplay();
            PopulateGrid();
        }
        
        #endregion
        
        #region Data Loading
        
        /// <summary>
        /// Loads unlocked animals from save.
        /// </summary>
        private void LoadUnlockedAnimals()
        {
            _unlockedAnimalIds.Clear();
            
            var saveData = SaveSystem.Instance?.Load();
            if (saveData?.UnlockedAnimals != null)
            {
                foreach (int id in saveData.UnlockedAnimals)
                {
                    _unlockedAnimalIds.Add(id);
                }
            }
        }
        
        /// <summary>
        /// Checks if an animal is unlocked.
        /// </summary>
        private bool IsAnimalUnlocked(int animalId)
        {
            return _unlockedAnimalIds.Contains(animalId);
        }
        
        #endregion
        
        #region UI Updates
        
        /// <summary>
        /// Updates progress display.
        /// </summary>
        private void UpdateProgressDisplay()
        {
            if (_animalDatabase == null) return;
            
            int total = _animalDatabase.TotalAnimals;
            int unlocked = _unlockedAnimalIds.Count;
            float progress = total > 0 ? (float)unlocked / total : 0f;
            
            if (_progressLabel != null)
            {
                _progressLabel.text = $"{unlocked}/{total} Collected";
            }
            
            if (_progressBar != null)
            {
                _progressBar.value = progress * 100f;
            }
        }
        
        /// <summary>
        /// Populates the animal grid.
        /// </summary>
        private void PopulateGrid()
        {
            if (_gridContainer == null || _animalDatabase == null) return;
            
            _gridContainer.Clear();
            
            var allAnimals = _animalDatabase.GetAllAnimals();
            
            foreach (var animal in allAnimals)
            {
                var card = CreateAnimalCard(animal);
                _gridContainer.Add(card);
            }
        }
        
        /// <summary>
        /// Creates an animal card element.
        /// </summary>
        private VisualElement CreateAnimalCard(AnimalData animal)
        {
            bool isUnlocked = IsAnimalUnlocked(animal.AnimalID);
            
            var card = new VisualElement();
            card.AddToClassList("animal-card");
            card.style.width = 80;
            card.style.height = 100;
            card.style.marginRight = 8;
            card.style.marginBottom = 8;
            card.style.alignItems = Align.Center;
            card.style.justifyContent = Justify.Center;
            card.style.borderTopLeftRadius = 8;
            card.style.borderTopRightRadius = 8;
            card.style.borderBottomLeftRadius = 8;
            card.style.borderBottomRightRadius = 8;
            
            // Background based on rarity
            Color bgColor = isUnlocked ? animal.RarityColor : new Color(0.3f, 0.3f, 0.3f, 0.8f);
            bgColor.a = 0.3f;
            card.style.backgroundColor = bgColor;
            
            // Border
            card.style.borderTopColor = isUnlocked ? animal.RarityColor : Color.gray;
            card.style.borderRightColor = isUnlocked ? animal.RarityColor : Color.gray;
            card.style.borderBottomColor = isUnlocked ? animal.RarityColor : Color.gray;
            card.style.borderLeftColor = isUnlocked ? animal.RarityColor : Color.gray;
            card.style.borderTopWidth = 2;
            card.style.borderRightWidth = 2;
            card.style.borderBottomWidth = 2;
            card.style.borderLeftWidth = 2;
            
            // Animal image
            var image = new VisualElement();
            image.AddToClassList("animal-image");
            image.style.width = 60;
            image.style.height = 60;
            
            if (isUnlocked && animal.Sprite != null)
            {
                image.style.backgroundImage = new StyleBackground(animal.Sprite);
            }
            else
            {
                // Show silhouette or question mark
                image.style.backgroundColor = new Color(0.2f, 0.2f, 0.2f, 0.8f);
                var questionMark = new Label("?");
                questionMark.style.fontSize = 32;
                questionMark.style.color = Color.gray;
                questionMark.style.unityTextAlign = TextAnchor.MiddleCenter;
                image.Add(questionMark);
            }
            
            card.Add(image);
            
            // Tier label
            var tierLabel = new Label($"T{animal.Tier}");
            tierLabel.AddToClassList("tier-label");
            tierLabel.style.fontSize = 12;
            tierLabel.style.color = isUnlocked ? Color.white : Color.gray;
            tierLabel.style.marginTop = 4;
            card.Add(tierLabel);
            
            // Click handler
            card.RegisterCallback<ClickEvent>(evt =>
            {
                OnAnimalCardClicked(animal, isUnlocked);
            });
            
            // Hover effects
            card.RegisterCallback<PointerEnterEvent>(evt =>
            {
                card.style.scale = new Scale(new Vector3(1.1f, 1.1f, 1f));
            });
            
            card.RegisterCallback<PointerLeaveEvent>(evt =>
            {
                card.style.scale = new Scale(Vector3.one);
            });
            
            return card;
        }
        
        #endregion
        
        #region Detail Panel
        
        /// <summary>
        /// Shows detail panel for an animal.
        /// </summary>
        private void ShowDetailPanel(AnimalData animal, bool isUnlocked)
        {
            if (_detailPanel == null) return;
            
            _selectedAnimal = animal;
            _detailPanel.style.display = DisplayStyle.Flex;
            
            // Image
            if (_detailImage != null && animal.Sprite != null && isUnlocked)
            {
                _detailImage.style.backgroundImage = new StyleBackground(animal.Sprite);
            }
            
            // Name
            if (_detailName != null)
            {
                _detailName.text = isUnlocked ? animal.DisplayName : "???";
            }
            
            // Tier
            if (_detailTier != null)
            {
                _detailTier.text = $"Tier {animal.Tier}";
            }
            
            // Rarity
            if (_detailRarity != null)
            {
                _detailRarity.text = animal.RarityDescription;
                _detailRarity.style.color = animal.RarityColor;
            }
            
            // Description
            if (_detailDescription != null)
            {
                _detailDescription.text = isUnlocked ? animal.GetDescription() : "Collect this animal to unlock its details!";
            }
            
            // Stats
            if (_detailStats != null && isUnlocked)
            {
                _detailStats.text = $"Score Value: {animal.ScoreValue}\nCoin Value: {animal.CoinValue}";
            }
            
            // Animate in
            _detailPanel.style.opacity = 0;
            _detailPanel.style.translate = new Translate(50, 0);
            _detailPanel.schedule.Execute(() =>
            {
                _detailPanel.style.opacity = 1;
                _detailPanel.style.translate = new Translate(0, 0);
            }).ExecuteLater(50);
        }
        
        /// <summary>
        /// Hides the detail panel.
        /// </summary>
        private void HideDetailPanel()
        {
            if (_detailPanel != null)
            {
                _detailPanel.style.display = DisplayStyle.None;
            }
            _selectedAnimal = null;
        }
        
        #endregion
        
        #region Animations
        
        /// <summary>
        /// Plays show animation.
        /// </summary>
        private void PlayShowAnimation()
        {
            // Slide in from right
            _root.style.translate = new Translate(Length.Percent(100), 0);
            _root.schedule.Execute(() =>
            {
                _root.style.translate = new Translate(0, 0);
            }).ExecuteLater(50);
            
            // Animate cards staggered
            if (_gridContainer != null)
            {
                int index = 0;
                foreach (var child in _gridContainer.Children())
                {
                    child.style.opacity = 0;
                    child.style.scale = new Scale(new Vector3(0.8f, 0.8f, 1f));
                    
                    int delay = index * 30;
                    child.schedule.Execute(() =>
                    {
                        child.style.opacity = 1;
                        child.style.scale = new Scale(Vector3.one);
                    }).ExecuteLater(delay + 200);
                    
                    index++;
                }
            }
        }
        
        #endregion
        
        #region Event Handlers
        
        private void OnBackClicked(ClickEvent evt)
        {
            AudioManager.Instance?.PlayButtonClick();
            UIManager.Instance?.ShowScreen(UIScreen.Home);
        }
        
        private void OnAnimalCardClicked(AnimalData animal, bool isUnlocked)
        {
            AudioManager.Instance?.PlayButtonClick();
            ShowDetailPanel(animal, isUnlocked);
        }
        
        #endregion
    }
}
