// ============================================================================
// ANIMAL MERGE: CONSTANTS
// All magic numbers and game-wide constants centralized here
// AAA-Quality Production Code - Zero Hardcoded Values Policy
// ============================================================================

using UnityEngine;

namespace AnimalMerge.Core
{
    /// <summary>
    /// Centralized constants for the entire game.
    /// All magic numbers MUST be defined here - never scattered in code.
    /// </summary>
    public static class Constants
    {
        // ========================================================================
        // GAME META
        // ========================================================================
        public const string GAME_VERSION = "1.0.0";
        public const string GAME_NAME = "Animal Merge";
        
        // ========================================================================
        // LIFE SYSTEM (GDD Section 2.1)
        // ========================================================================
        public const int MAX_LIVES = 5;
        public const int STARTING_LIVES = 5;
        public const float LIFE_REGENERATION_MINUTES = 30f;
        public const int LIVES_FROM_AD = 3;
        public const int LIVES_FROM_GEMS = 5;
        public const int GEMS_COST_FOR_LIVES = 100;
        public const float UNLIMITED_LIVES_DURATION_MINUTES = 30f;
        
        // ========================================================================
        // CURRENCY (GDD Section 7.1)
        // ========================================================================
        public const int STARTING_GEMS = 500;
        public const int GEM_REWARD_LEVEL_COMPLETE_MIN = 50;
        public const int GEM_REWARD_LEVEL_COMPLETE_MAX = 150;
        public const int GEM_REWARD_THREE_STAR = 100;
        public const int GEM_REWARD_DAILY_LOGIN_BASE = 100;
        public const int GEM_REWARD_DAILY_QUEST = 200;
        public const int GEM_REWARD_AD_WATCH = 50;
        public const int GEM_REWARD_COLLECTION_MILESTONE = 500;
        
        // ========================================================================
        // DAILY REWARDS (GDD Section 8.1)
        // ========================================================================
        public static readonly int[] DAILY_REWARD_GEMS = { 100, 0, 200, 0, 300, 0, 500 };
        public const int DAILY_REWARD_STREAK_LENGTH = 7;
        
        // ========================================================================
        // MERGE MECHANICS (GDD Section 3.1)
        // ========================================================================
        public const int MERGE_REQUIRED_COUNT = 3;
        public const int MAX_ANIMAL_TIER = 8;
        public const int CHAIN_REACTION_BONUS_MULTIPLIER = 2;
        
        // ========================================================================
        // MERGE VFX TIMING (GDD Section 3.2) - THE JUICE
        // ========================================================================
        public const float MERGE_ANTICIPATION_DURATION = 0.3f;
        public const float MERGE_MOMENT_DURATION = 0.6f;
        public const float MERGE_AFTERMATH_DURATION = 0.4f;
        public const float MERGE_TOTAL_DURATION = 1.3f;
        
        // Pre-Merge Anticipation
        public const float MERGE_HOVER_HEIGHT = 10f; // pixels
        public const float MERGE_OUTLINE_PULSE_COUNT = 2;
        public const float MERGE_OUTLINE_PULSE_DURATION = 0.15f;
        
        // Merge Moment
        public const float MERGE_SQUASH_SCALE = 0.8f;
        public const float MERGE_CAMERA_ZOOM = 1.05f;
        public const float MERGE_SPAWN_SCALE_OVERSHOOT = 1.2f;
        public const float MERGE_SCREEN_SHAKE_INTENSITY = 2f; // pixels
        public const int MERGE_PARTICLE_COUNT = 50;
        
        // Post-Merge
        public const float MERGE_CHROMATIC_RESOLVE_TIME = 0.2f;
        public const float MERGE_RARE_SLOWMO_SCALE = 0.3f;
        public const float MERGE_RARE_SLOWMO_DURATION = 0.5f;
        
        // ========================================================================
        // LEVEL GENERATION (GDD Section 2.2)
        // ========================================================================
        public const float DIFFICULTY_BASE = 1.0f;
        public const float DIFFICULTY_SCALE_FACTOR = 0.1f;
        public const int MOVES_BASE = 40;
        public const int BLOCKERS_BASE = 2;
        public const int SPECIAL_TILES_BASE = 0;
        
        // Difficulty scaling thresholds
        public const int DIFFICULTY_TIER_1_END = 10;    // Levels 1-10
        public const int DIFFICULTY_TIER_2_END = 30;    // Levels 11-30
        public const int DIFFICULTY_TIER_3_END = 60;    // Levels 31-60
        // Level 61+ is tier 4
        
        // Moves per tier
        public const int MOVES_TIER_1 = 40;
        public const int MOVES_TIER_2 = 35;
        public const int MOVES_TIER_3 = 30;
        public const int MOVES_TIER_4 = 25;
        
        // AI Solver validation
        public const int AI_SOLVER_ATTEMPTS = 1000;
        public const float AI_WIN_RATE_MIN = 0.30f;
        public const float AI_WIN_RATE_MAX = 0.60f;
        
        // Dynamic Difficulty Adjustment
        public const int DDA_FAIL_THRESHOLD = 3;
        public const float DDA_BLOCKER_REDUCTION = 0.10f;
        public const int DDA_EXTRA_MOVES = 2;
        public const int DDA_WIN_STREAK_THRESHOLD = 10;
        public const float DDA_DIFFICULTY_SPIKE = 0.15f;
        
        // ========================================================================
        // GRID DIMENSIONS
        // ========================================================================
        public const int DEFAULT_GRID_WIDTH = 7;
        public const int DEFAULT_GRID_HEIGHT = 7;
        public const float GRID_CELL_SIZE = 1.0f;
        public const float GRID_SPACING = 0.05f;
        
        // ========================================================================
        // UI/UX ANIMATION (GDD Section 5.1)
        // ========================================================================
        
        // Breathing Animation
        public const float UI_BREATHE_SCALE_MIN = 0.98f;
        public const float UI_BREATHE_SCALE_MAX = 1.02f;
        public const float UI_BREATHE_DURATION = 2.0f;
        
        // Button Press
        public const float UI_BUTTON_PRESS_SCALE = 0.9f;
        public const float UI_BUTTON_PRESS_DURATION = 0.1f;
        
        // Play Button Animation
        public const float UI_PLAY_BUTTON_SCALE = 1.05f;
        public const float UI_PLAY_BUTTON_DURATION = 1.0f;
        
        // Screen Transitions
        public const float UI_TRANSITION_DURATION = 0.4f;
        public const float UI_FADE_DURATION = 0.3f;
        
        // Level Start Sequence (GDD Section 5.3)
        public const float LEVEL_START_ZOOM_OUT_DURATION = 0.5f;
        public const float LEVEL_START_THEME_REVEAL_DURATION = 0.5f;
        public const float LEVEL_START_GRID_BUILD_DURATION = 0.5f;
        public const float LEVEL_START_ANIMALS_POPULATE_DURATION = 0.5f;
        public const float LEVEL_START_UI_ENTER_DURATION = 0.5f;
        public const float LEVEL_START_COLUMN_DELAY = 0.1f;
        public const float LEVEL_START_ANIMAL_DELAY = 0.05f;
        
        // Level Complete Sequence (GDD Section 5.4)
        public const float LEVEL_COMPLETE_FREEZE_DURATION = 0.5f;
        public const float LEVEL_COMPLETE_STAR_DURATION = 1.0f;
        public const float LEVEL_COMPLETE_REWARD_DURATION = 1.5f;
        public const float LEVEL_COMPLETE_TEASE_DURATION = 1.0f;
        public const float LEVEL_COMPLETE_CTA_DURATION = 1.0f;
        
        // ========================================================================
        // STAR RATING
        // ========================================================================
        public const int STAR_1_MOVES_REMAINING_PERCENT = 0;   // Complete level = 1 star
        public const int STAR_2_MOVES_REMAINING_PERCENT = 20;  // 20% moves left = 2 stars
        public const int STAR_3_MOVES_REMAINING_PERCENT = 40;  // 40% moves left = 3 stars
        
        // ========================================================================
        // POWERUPS
        // ========================================================================
        public const int POWERUP_SLOTS_MAX = 3;
        public const int EXTRA_MOVES_AMOUNT = 5;
        public const int TIER_SKIP_AMOUNT = 2;
        public const int PHOENIX_REBIRTH_EXTRA_MOVES = 10;
        public const float TIME_FREEZE_DURATION = 30f;
        public const int CHAIN_REACTOR_COUNT = 3;
        
        // Powerup Costs in Gems
        public const int POWERUP_COMMON_COST = 150;
        public const int POWERUP_RARE_COST = 500;
        public const int POWERUP_LEGENDARY_COST = 1500;
        
        // Powerup Starting Counts
        public const int STARTING_HAMMER_COUNT = 3;
        public const int STARTING_SHUFFLE_COUNT = 2;
        public const int STARTING_UNDO_COUNT = 1;
        
        // ========================================================================
        // MONETIZATION (GDD Section 6)
        // ========================================================================
        
        // Ad Timing
        public const int INTERSTITIAL_LEVEL_INTERVAL = 10;
        public const float INTERSTITIAL_COOLDOWN_MINUTES = 15f;
        public const int MAX_INTERSTITIALS_PER_DAY = 4;
        public const float BANNER_SLIDE_UP_DELAY = 3f;
        
        // Ad Rewards
        public const int AD_REWARD_EXTRA_MOVES = 5;
        public const float AD_REWARD_DOUBLE_MULTIPLIER = 2f;
        
        // ========================================================================
        // SAVE SYSTEM
        // ========================================================================
        public const string SAVE_FILE_NAME = "game_save.json";
        public const float AUTO_SAVE_INTERVAL_MINUTES = 5f;
        public const string PLAYER_PREFS_SAVE_KEY = "AnimalMergeSaveData";
        
        // Settings Keys
        public const string SAVE_KEY_VIBRATION = "AnimalMerge_Vibration";
        public const string SAVE_KEY_NOTIFICATIONS = "AnimalMerge_Notifications";
        public const string SAVE_KEY_MUSIC_VOLUME = "AnimalMerge_MusicVolume";
        public const string SAVE_KEY_SFX_VOLUME = "AnimalMerge_SFXVolume";
        public const string SAVE_KEY_LEFT_HANDED = "AnimalMerge_LeftHanded";
        
        // ========================================================================
        // ANALYTICS EVENT NAMES
        // ========================================================================
        public const string EVENT_LEVEL_START = "level_start";
        public const string EVENT_LEVEL_COMPLETE = "level_complete";
        public const string EVENT_LEVEL_FAIL = "level_fail";
        public const string EVENT_REWARDED_AD_SHOWN = "rewarded_ad_shown";
        public const string EVENT_IAP_PURCHASE = "iap_purchase";
        public const string EVENT_POWERUP_USED = "powerup_used";
        public const string EVENT_ANIMAL_UNLOCKED = "animal_unlocked";
        public const string EVENT_MERGE_PERFORMED = "merge_performed";
        
        // ========================================================================
        // AUDIO (GDD Section 11)
        // ========================================================================
        public const float MUSIC_CROSSFADE_DURATION = 1.0f;
        public const float SFX_PITCH_VARIANCE = 0.1f;
        public const int MAX_SIMULTANEOUS_MERGE_SOUNDS = 5;
        public const float DEFAULT_MUSIC_VOLUME = 0.7f;
        public const float DEFAULT_SFX_VOLUME = 0.9f;
        public const string SAVE_KEY_MASTER_VOLUME = "AnimalMerge_MasterVolume";
        
        // SFX Keys
        public const string SFX_UI_BUTTON_CLICK = "ui_button_click";
        public const string SFX_UI_BUTTON_HOVER = "ui_button_hover";
        public const string SFX_UI_POPUP = "ui_popup";
        public const string SFX_UI_SCREEN_OPEN = "ui_screen_open";
        public const string SFX_UI_SCREEN_CLOSE = "ui_screen_close";
        public const string SFX_UI_ERROR = "ui_error";
        public const string SFX_UI_NOTIFICATION = "ui_notification";
        public const string SFX_LEVEL_START = "level_start";
        public const string SFX_LEVEL_COMPLETE = "level_complete";
        public const string SFX_LEVEL_COMPLETE_3STAR = "level_complete_3star";
        public const string SFX_LEVEL_FAIL = "level_fail";
        public const string SFX_STAR_EARNED = "star_earned";
        public const string SFX_MERGE_ANTICIPATION = "merge_anticipation";
        public const string SFX_MERGE_COMPLETE = "merge_complete";
        public const string SFX_ANIMAL_TAP = "animal_tap";
        public const string SFX_ANIMAL_DRAG = "animal_drag";
        public const string SFX_ANIMAL_DROP = "animal_drop";
        public const string SFX_ANIMAL_SPAWN = "animal_spawn";
        public const string SFX_CHAIN_BONUS = "chain_bonus";
        public const string SFX_POWERUP_HAMMER = "powerup_hammer";
        public const string SFX_POWERUP_SHUFFLE = "powerup_shuffle";
        public const string SFX_POWERUP_UNDO = "powerup_undo";
        public const string SFX_POWERUP_GENERIC = "powerup_generic";
        public const string SFX_REWARD_COLLECT = "reward_collect";
        public const string SFX_WHEEL_SPIN = "wheel_spin";
        public const string SFX_WHEEL_TICK = "wheel_tick";
        public const string SFX_JACKPOT = "jackpot";
        
        // ========================================================================
        // CAMERA (GDD Section 9.3)
        // ========================================================================
        public const float CAMERA_IDLE_DRIFT_PIXELS = 50f;
        public const float CAMERA_IDLE_DRIFT_DURATION = 30f;
        public const float CAMERA_SHAKE_DURATION = 0.1f;
        public const float CAMERA_ZOOM_DURATION = 0.3f;
        
        // ========================================================================
        // OBJECT POOLING
        // ========================================================================
        public const int POOL_ANIMALS_INITIAL = 100;
        public const int POOL_PARTICLES_INITIAL = 200;
        public const int POOL_UI_ELEMENTS_INITIAL = 50;
        
        // ========================================================================
        // PARALLAX BACKGROUND (GDD Section 5.2)
        // ========================================================================
        public const float PARALLAX_SKY_SPEED = 0f;           // Static gradient
        public const float PARALLAX_CLOUDS_SPEED = 5f;        // pixels/second
        public const float PARALLAX_MOUNTAINS_SPEED = 2f;     // pixels/second
        public const float PARALLAX_FOREGROUND_SPEED = 10f;   // pixels/second
        public const float DAY_NIGHT_CYCLE_DURATION = 600f;   // 10 minutes
        
        // ========================================================================
        // COLLECTION SYSTEM (GDD Section 7.3)
        // ========================================================================
        public const int TOTAL_ANIMALS = 120;
        public const int ANIMALS_PER_CHAPTER = 15;
        public const int TOTAL_CHAPTERS = 8;
        public const int COMMON_ANIMALS = 70;
        public const int RARE_ANIMALS = 30;
        public const int EPIC_ANIMALS = 15;
        public const int LEGENDARY_ANIMALS = 5;
        
        // ========================================================================
        // HAPTIC FEEDBACK
        // ========================================================================
        public const long HAPTIC_LIGHT_DURATION_MS = 10;
        public const long HAPTIC_MEDIUM_DURATION_MS = 30;
        public const long HAPTIC_HEAVY_DURATION_MS = 50;
        
        // ========================================================================
        // NOTIFICATION TIMING
        // ========================================================================
        public const int NOTIFICATION_LIVES_FULL_DELAY_MINUTES = 0;  // When full
        public const int NOTIFICATION_DAILY_REWARD_HOUR = 18;        // 6 PM local
        public const int NOTIFICATION_EVENT_ENDING_HOURS = 6;        // Before end
        public const int NOTIFICATION_NEW_LEVEL_HOURS = 24;          // After last session
        public const int MAX_NOTIFICATIONS_PER_DAY = 2;
        
        // ========================================================================
        // PERFORMANCE TARGETS (GDD Section 10.4)
        // ========================================================================
        public const int TARGET_FPS_HIGH = 60;
        public const int TARGET_FPS_LOW = 30;
        public const int MAX_DRAW_CALLS_TARGET = 100;
        public const int MAX_TRIANGLES_TARGET = 50000;
        
        // ========================================================================
        // LAYERS AND TAGS
        // ========================================================================
        public const string LAYER_ANIMALS = "Animals";
        public const string LAYER_GRID = "Grid";
        public const string LAYER_UI = "UI";
        public const string LAYER_VFX = "VFX";
        
        public const string TAG_ANIMAL = "Animal";
        public const string TAG_GRID_CELL = "GridCell";
        public const string TAG_BLOCKER = "Blocker";
        
        // ========================================================================
        // SORTING LAYERS
        // ========================================================================
        public const string SORT_LAYER_BACKGROUND = "Background";
        public const string SORT_LAYER_GRID = "Grid";
        public const string SORT_LAYER_ANIMALS = "Animals";
        public const string SORT_LAYER_VFX = "VFX";
        public const string SORT_LAYER_UI = "UI";
        
        // ========================================================================
        // COLOR PALETTE (GDD Section 9.1)
        // ========================================================================
        public static readonly Color COLOR_GOLD = HexToColor("#FFD700");
        public static readonly Color COLOR_SOFT_BLUE = HexToColor("#4A90E2");
        public static readonly Color COLOR_VIBRANT_GREEN = HexToColor("#7ED321");
        public static readonly Color COLOR_PURPLE = HexToColor("#9013FE");
        public static readonly Color COLOR_RED_ORANGE = HexToColor("#FF6B6B");
        public static readonly Color COLOR_OFF_WHITE = HexToColor("#F5F5F5");
        public static readonly Color COLOR_CHARCOAL = HexToColor("#2C3E50");
        
        // Rarity Colors
        public static readonly Color COLOR_COMMON = HexToColor("#A0A0A0");
        public static readonly Color COLOR_RARE = HexToColor("#4169E1");
        public static readonly Color COLOR_EPIC = HexToColor("#9400D3");
        public static readonly Color COLOR_LEGENDARY = HexToColor("#FFD700");
        
        // ========================================================================
        // HELPER METHODS
        // ========================================================================
        
        /// <summary>
        /// Converts a hex color string to Unity Color.
        /// </summary>
        public static Color HexToColor(string hex)
        {
            if (ColorUtility.TryParseHtmlString(hex, out Color color))
            {
                return color;
            }
            Debug.LogWarning($"[Constants] Failed to parse color: {hex}");
            return Color.magenta; // Obvious error color
        }
        
        /// <summary>
        /// Gets the moves allowed for a given level index.
        /// </summary>
        public static int GetMovesForLevel(int levelIndex)
        {
            if (levelIndex <= DIFFICULTY_TIER_1_END) return MOVES_TIER_1;
            if (levelIndex <= DIFFICULTY_TIER_2_END) return MOVES_TIER_2;
            if (levelIndex <= DIFFICULTY_TIER_3_END) return MOVES_TIER_3;
            return MOVES_TIER_4;
        }
        
        /// <summary>
        /// Gets the difficulty multiplier for a given level.
        /// </summary>
        public static float GetDifficultyForLevel(int levelIndex)
        {
            return DIFFICULTY_BASE + (levelIndex / 10f) * DIFFICULTY_SCALE_FACTOR;
        }
        
        /// <summary>
        /// Gets the gem reward for completing a level based on difficulty.
        /// </summary>
        public static int GetGemRewardForLevel(int levelIndex)
        {
            float t = Mathf.Clamp01((float)levelIndex / 100f);
            return Mathf.RoundToInt(Mathf.Lerp(GEM_REWARD_LEVEL_COMPLETE_MIN, GEM_REWARD_LEVEL_COMPLETE_MAX, t));
        }
        
        /// <summary>
        /// Gets the color for a given rarity.
        /// </summary>
        public static Color GetRarityColor(AnimalRarity rarity)
        {
            return rarity switch
            {
                AnimalRarity.Common => COLOR_COMMON,
                AnimalRarity.Rare => COLOR_RARE,
                AnimalRarity.Epic => COLOR_EPIC,
                AnimalRarity.Legendary => COLOR_LEGENDARY,
                _ => COLOR_COMMON
            };
        }
    }
    
    /// <summary>
    /// Animal rarity enumeration.
    /// </summary>
    public enum AnimalRarity
    {
        Common = 0,
        Rare = 1,
        Epic = 2,
        Legendary = 3
    }
    
    /// <summary>
    /// Game state enumeration.
    /// </summary>
    public enum GameState
    {
        Loading,
        Home,
        Playing,
        Paused,
        LevelComplete,
        LevelFailed,
        OutOfLives,
        Settings,
        Collection,
        Shop,
        DailyRewards,
        Event
    }
    
    /// <summary>
    /// Level goal types (GDD Section 2.3).
    /// </summary>
    public enum GoalType
    {
        MergeToTarget,      // "Create 3 Golden Eagles"
        Collection,         // "Collect 50 animals of any type"
        Rescue,            // "Free 10 animals from ice blocks"
        BossBattle,        // "Defeat the Dragon"
        TimeTrial,         // "Merge 30 animals in 60 seconds"
        ComboChain         // "Achieve 5 merges in a row"
    }
    
    /// <summary>
    /// Powerup types (GDD Section 4.2).
    /// </summary>
    public enum PowerupType
    {
        // Common
        ExtraMoves,
        ShuffleBoard,
        RevealHint,
        
        // Rare
        AnimalBomb,
        TierSkip,
        GoldenMerge,
        
        // Legendary
        PhoenixRebirth,
        TimeFreeze,
        ChainReactor
    }
    
    /// <summary>
    /// Powerup tiers for categorization.
    /// </summary>
    public enum PowerupTier
    {
        Common = 0,
        Rare = 1,
        Legendary = 2
    }
    
    /// <summary>
    /// Ad placement types (GDD Section 6.2).
    /// </summary>
    public enum AdPlacement
    {
        AfterLevelFailure,
        LivesRefill,
        DoubleRewards,
        DailyBonusChest,
        LuckyWheelSpin
    }
    
    /// <summary>
    /// Haptic intensity levels.
    /// </summary>
    public enum HapticIntensity
    {
        Light,
        Medium,
        Heavy
    }
    
    /// <summary>
    /// Level template types (GDD Section 2.2).
    /// </summary>
    public enum LevelTemplateType
    {
        ClassicGrid,        // 7x7, symmetric, beginner-friendly
        NarrowCorridor,     // 3x9, forces strategy
        IslandClusters,     // 3 separate 4x4 grids
        Spiral,             // Animals unlock inward
        Diamond,            // Center is premium space
        Hexagonal          // Different merge adjacency rules
    }
    
    /// <summary>
    /// Chapter themes for collection (GDD Section 7.3).
    /// </summary>
    public enum ChapterTheme
    {
        Forest,
        Ocean,
        Desert,
        Arctic,
        Jungle,
        Sky,
        Mythical,
        Legendary
    }
}
