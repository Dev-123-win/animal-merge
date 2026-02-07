// ============================================================================
// ANIMAL MERGE: ANIMAL DATA (ScriptableObject)
// Data container for all animal properties
// AAA-Quality Production Code
// ============================================================================

using UnityEngine;
using AnimalMerge.Core;

namespace AnimalMerge.Merge
{
    /// <summary>
    /// ScriptableObject defining all properties for an animal type.
    /// Create instances via Assets > Create > AnimalMerge > Animal Data
    /// </summary>
    [CreateAssetMenu(fileName = "Animal_New", menuName = "AnimalMerge/Animal Data")]
    public class AnimalData : ScriptableObject
    {
        #region Identity
        
        [Header("Identity")]
        [Tooltip("Unique ID for this animal")]
        public int AnimalID;
        
        [Tooltip("Display name")]
        public string AnimalName = "New Animal";
        
        [Tooltip("Description for collection book")]
        [TextArea(2, 4)]
        public string Description = "A cute animal waiting to be discovered!";
        
        #endregion
        
        #region Tier System
        
        [Header("Tier & Rarity")]
        [Tooltip("Tier level (1-8: Mouse → Phoenix)")]
        [Range(1, 8)]
        public int Tier = 1;
        
        [Tooltip("Rarity classification")]
        public AnimalRarity Rarity = AnimalRarity.Common;
        
        [Tooltip("Chapter/collection this animal belongs to")]
        public ChapterTheme Chapter = ChapterTheme.Forest;
        
        #endregion
        
        #region Visuals
        
        [Header("Visual Assets")]
        [Tooltip("Main sprite for the animal")]
        // MARK: Asset needed - Animals/[Name]_Tier[X].png
        public Sprite Sprite;
        
        [Tooltip("Icon for UI/collection")]
        // MARK: Asset needed - Animals/Icons/[Name]_Icon.png
        public Sprite Icon;
        
        [Tooltip("Prefab for the animal in gameplay")]
        // MARK: Asset needed - Prefabs/Animals/[Name].prefab
        public GameObject Prefab;
        
        [Tooltip("Glow color for merge effects")]
        public Color GlowColor = Color.white;
        
        [Tooltip("Outline color for selection")]
        public Color OutlineColor = new Color(1f, 0.84f, 0f); // Gold
        
        #endregion
        
        #region Animation
        
        [Header("Animation")]
        [Tooltip("Animator controller for this animal")]
        public RuntimeAnimatorController AnimatorController;
        
        [Tooltip("Idle animation scale multiplier")]
        [Range(0.95f, 1.05f)]
        public float IdleBreatheScale = 1.02f;
        
        [Tooltip("Idle animation speed")]
        [Range(0.5f, 2f)]
        public float IdleBreatheSpeed = 1f;
        
        #endregion
        
        #region Audio
        
        [Header("Audio")]
        [Tooltip("Sound when this animal is tapped")]
        // MARK: Asset needed - SFX/Animals/[Name]_Tap.wav
        public AudioClip TapSound;
        
        [Tooltip("Sound when this animal is merged")]
        // MARK: Asset needed - SFX/Merge/Merge_Tier[X].wav
        public AudioClip MergeSound;
        
        [Tooltip("Sound when this animal spawns from merge")]
        // MARK: Asset needed - SFX/Animals/[Name]_Spawn.wav
        public AudioClip SpawnSound;
        
        [Tooltip("Pitch variation for sounds")]
        [Range(0f, 0.2f)]
        public float PitchVariance = 0.1f;
        
        #endregion
        
        #region VFX
        
        [Header("Visual Effects")]
        [Tooltip("Particles for merge anticipation")]
        public Color MergeParticleColor = Color.yellow;
        
        [Tooltip("Uses chromatic aberration on spawn")]
        public bool UsesChromaticAberration = false;
        
        [Tooltip("Uses slow-motion on merge (rare/legendary only)")]
        public bool UsesSlowMotion = false;
        
        [Tooltip("Screen shake intensity on merge")]
        [Range(0f, 1f)]
        public float ScreenShakeIntensity = 0f;
        
        #endregion
        
        #region Economy
        
        [Header("Economy")]
        [Tooltip("Gem value when completing collection")]
        public int GemsValue = 10;
        
        [Tooltip("Score value when merged")]
        public int ScoreValue = 100;
        
        #endregion
        
        #region Unlock Conditions
        
        [Header("Unlock")]
        [Tooltip("Minimum level to encounter this animal")]
        public int MinimumLevel = 1;
        
        [Tooltip("Unlock requirement type")]
        public UnlockRequirement UnlockType = UnlockRequirement.MergeBased;
        
        [Tooltip("Achievement ID if unlock is achievement-based")]
        public string AchievementID;
        
        #endregion
        
        #region Helper Properties
        
        /// <summary>
        /// Gets the rarity color for this animal.
        /// </summary>
        public Color RarityColor => Constants.GetRarityColor(Rarity);
        
        /// <summary>
        /// Returns true if this is a rare or higher animal.
        /// </summary>
        public bool IsRare => Rarity >= AnimalRarity.Rare;
        
        /// <summary>
        /// Returns true if this is an epic or higher animal.
        /// </summary>
        public bool IsEpic => Rarity >= AnimalRarity.Epic;
        
        /// <summary>
        /// Returns true if this is a legendary animal.
        /// </summary>
        public bool IsLegendary => Rarity == AnimalRarity.Legendary;
        
        /// <summary>
        /// Gets description based on tier.
        /// </summary>
        public string TierDescription => Tier switch
        {
            1 => "Base Tier",
            2 => "Tier 2",
            3 => "Tier 3",
            4 => "Tier 4",
            5 => "Tier 5",
            6 => "Tier 6",
            7 => "Tier 7",
            8 => "Ultimate Tier",
            _ => "Unknown"
        };
        
        #endregion
        
        #region Validation
        
#if UNITY_EDITOR
        private void OnValidate()
        {
            // Auto-set VFX based on rarity
            if (Rarity >= AnimalRarity.Epic)
            {
                UsesChromaticAberration = true;
            }
            
            if (Rarity >= AnimalRarity.Legendary)
            {
                UsesSlowMotion = true;
                ScreenShakeIntensity = Mathf.Max(ScreenShakeIntensity, 0.5f);
            }
            
            // Scale gem value based on tier
            if (GemsValue <= 10)
            {
                GemsValue = Tier * 10 + (int)Rarity * 50;
            }
            
            // Scale score value based on tier
            if (ScoreValue <= 100)
            {
                ScoreValue = Tier * 100 + (int)Rarity * 200;
            }
        }
#endif
        
        #endregion
    }
    
    /// <summary>
    /// How an animal can be unlocked.
    /// </summary>
    public enum UnlockRequirement
    {
        MergeBased,         // Unlocked through normal gameplay
        AchievementBased,   // Requires specific achievement
        EventBased,         // Only during events
        IAPBased           // Premium purchase only
    }
}
