# ASSETS_NEEDED.md - Required Assets for Animal Merge Game

## Overview
This document lists all external assets (sprites, audio, prefabs, scenes) that must be created or imported into the project for full functionality.

---

## 1. Folder Structure to Create

### Essential Folders:
```
Assets/_Project/
├── ScriptableObjects/          # Database configurations
│   ├── Animals/
│   ├── Levels/
│   └── Shop/
├── Prefabs/                    # Reusable game objects
│   ├── Animals/
│   ├── UI/
│   └── VFX/
├── Scenes/                     # Game scenes
│   ├── MainMenu.unity
│   ├── Gameplay.unity
│   └── Loading.unity
└── Materials/                  # Shaders and materials
```

---

## 2. Sprite Assets Required

### Animal Sprites:
- Individual animal sprites for each merge tier (Level 1-5 animals)
- Sprite sheet for animations if needed
- Animal icons for collection UI
- Rarity indicator badges

### UI Sprites:
- Button backgrounds (normal, hover, pressed states)
- Panel backgrounds
- Icons for: Home, Shop, Collection, Settings, Quests, Lucky Wheel
- Merge effect particles
- Reward icons (coins, gems, boosters)
- Star ratings for levels
- Lock/unlock icons
- Power-up icons (bomb, line clear, hammer, lightning)

### Background Assets:
- Main menu background
- Game level backgrounds
- Shop background
- Collection background

---

## 3. Prefabs to Create

### Animal Prefabs:
- `Prefabs/Animals/AnimalTile.prefab` - Base animal tile with physics
- Prefab variants for each animal type

### UI Prefabs:
- `Prefabs/UI/Panel_Shop.prefab`
- `Prefabs/UI/Panel_Collection.prefab`
- `Prefabs/UI/Panel_Settings.prefab`
- `Prefabs/UI/Panel_Quests.prefab`
- `Prefabs/UI/Panel_LuckyWheel.prefab`
- `Prefabs/UI/Button_Generic.prefab`
- `Prefabs/UI/PopupReward.prefab`
- `Prefabs/UI/PopupLevelFailed.prefab`
- `Prefabs/UI/PopupLevelComplete.prefab`

### VFX Prefabs:
- `Prefabs/VFX/MergeEffect.prefab` - Particle system for merging
- `Prefabs/VFX/LevelCompleteEffect.prefab` - Celebration particles
- `Prefabs/VFX/PowerupActivationEffect.prefab`

---

## 4. Scenes to Create

1. **Scenes/MainMenu.unity**
   - Home Screen UI
   - Navigation to gameplay/shop/collection/settings
   
2. **Scenes/Gameplay.unity**
   - Grid system with cells
   - Animal tiles
   - UI HUD (score, moves, objectives)
   - Pause menu overlay
   
3. **Scenes/Loading.unity**
   - Loading bar
   - Game initialization

---

## 5. Audio Assets Required

### Music:
- `menu_bg_music.mp3` - Main menu background music
- `gameplay_bg_music.mp3` - Gameplay background music
- `shop_bg_music.mp3` - Shop background music

### Sound Effects:
- `sfx_merge.wav` - Animal merge sound
- `sfx_move.wav` - Tile movement sound
- `sfx_invalid_move.wav` - Invalid action sound
- `sfx_level_complete.wav` - Level victory sound
- `sfx_level_failed.wav` - Level failure sound
- `sfx_button_click.wav` - UI button click
- `sfx_popup_open.wav` - Popup appear
- `sfx_collect_reward.wav` - Reward collection
- `sfx_powerup_activate.wav` - Power-up activation
- `sfx_lucky_wheel_spin.wav` - Lucky wheel spinning
- `sfx_lucky_wheel_stop.wav` - Lucky wheel stop

---

## 6. ScriptableObject Configurations to Create

These will be created in `Assets/_Project/ScriptableObjects/`

### Animal Database:
- Individual `.asset` files for each animal configuration
- Content: Sprite, merge target, rarity, stats, unlock conditions

### Level Database:
- Level configuration `.asset` files
- Content: Grid size, initial animals, objectives, star requirements, rewards

### Shop Database:
- Shop item configurations
- Content: Item type, price (coins/gems), description, icon

### Settings Database:
- Game configuration (volume, quality, language, etc.)

---

## 7. Additional Assets

### Fonts:
- Custom fonts for UI text (if not using default Unity fonts)

### Materials/Shaders:
- UI material for transparency/effects
- Sprite materials if using custom shaders

### Input Settings:
- Configure input for touch and mouse controls

---

## Asset Import Checklist

- [ ] All sprite assets imported with correct texture settings (Sprite type, compression)
- [ ] Audio files imported with appropriate compression (mono/stereo, sample rate)
- [ ] Prefabs have proper layers and tags set
- [ ] Scenes assigned to Build Settings
- [ ] ScriptableObjects created and referenced in managers

---

## Notes

- Sprites should use Sprite Renderer with sorting layers configured
- Audio should use AudioSource components with proper mixer groups
- All prefabs should be linked to their corresponding managers
- Consider using TextMesh Pro for UI text rendering
