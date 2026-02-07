# Animal Merge - Complete Asset Requirements

> **Last Updated:** 2026-02-07
> **Purpose:** Comprehensive list of all assets needed to complete the game

---

## 📦 Asset Categories Overview

| Category | Items Needed | Priority | Status |
|----------|-------------|----------|--------|
| Animal Sprites/Models | 32+ | 🔴 High | Pending |
| Audio - Music | 5 | 🟡 Medium | Pending |
| Audio - SFX | 40+ | 🟡 Medium | Pending |
| VFX Prefabs | 12+ | 🔴 High | Pending |
| UI Icons/Sprites | 25+ | 🟡 Medium | Pending |
| Fonts | 2 | 🟢 Low | Pending |

---

## 🐾 1. ANIMAL SPRITES/3D MODELS

### Specification Requirements

**Format:** Either 2D Sprites (recommended) or 3D Models
- **For 2D Sprites:** PNG with transparency, 256x256px or 512x512px
- **For 3D Models:** FBX format, low-poly (500-2000 tris), with UV mapped textures

### Required Animals (8 Base Types × 8 Tiers = 64 Total)

#### Base Animals (Tier 1)
| # | Animal | File Name | Recommended Style |
|---|--------|-----------|-------------------|
| 1 | Cat | `cat_tier1.png` | Cute, round face, big eyes |
| 2 | Dog | `dog_tier1.png` | Friendly, floppy ears |
| 3 | Bunny | `bunny_tier1.png` | Fluffy, long ears |
| 4 | Fox | `fox_tier1.png` | Clever expression |
| 5 | Bear | `bear_tier1.png` | Chubby, friendly |
| 6 | Panda | `panda_tier1.png` | Black/white markings |
| 7 | Owl | `owl_tier1.png` | Big round eyes |
| 8 | Penguin | `penguin_tier1.png` | Cute, waddling pose |

#### Tier Progression (Each Animal)
| Tier | Visual Evolution | Size Scaling | Rarity |
|------|-----------------|--------------|--------|
| 1 | Baby/Small | 1.0x | Common |
| 2 | Teen | 1.1x | Common |
| 3 | Adult | 1.2x | Uncommon |
| 4 | Decorated | 1.3x | Uncommon |
| 5 | Glowing | 1.4x | Rare |
| 6 | Magical | 1.5x | Rare |
| 7 | Epic | 1.6x | Epic |
| 8 | Legendary (Crown) | 1.7x | Legendary |

#### Example Tier Progression (Cat):
- `cat_tier1.png` - Kitten, simple
- `cat_tier2.png` - Larger kitten with collar
- `cat_tier3.png` - Adult cat
- `cat_tier4.png` - Cat with hat
- `cat_tier5.png` - Cat with glow outline
- `cat_tier6.png` - Cat with wings
- `cat_tier7.png` - Cat with armor
- `cat_tier8.png` - Legendary cat with crown and aura

#### Alternative: Minimum Viable Version
If full 64 assets not feasible, minimum 24 assets (8 animals × 3 tiers):
- Tier 1: `{animal}_tier1.png`
- Tier 4: `{animal}_tier4.png` (mid-tier)
- Tier 8: `{animal}_tier8.png` (legendary)

### Animal Image Specifications
```
Resolution: 512x512px (recommended) or 256x256px
Format: PNG with transparent background
Style: Consistent across all animals
  - Isometric or front-facing view
  - Cel-shaded / cartoon style
  - Vibrant colors
  - Clear silhouettes
Naming: {animal_name}_tier{1-8}.png
```

---

## 🎵 2. AUDIO - MUSIC

### Music Tracks Required

| # | Track Name | File Name | Duration | Style |
|---|------------|-----------|----------|-------|
| 1 | Main Menu | `music_main_menu.ogg` | 2-3 min (loop) | Cheerful, inviting |
| 2 | Forest Levels | `music_forest.ogg` | 2-3 min (loop) | Nature, peaceful |
| 3 | Ocean Levels | `music_ocean.ogg` | 2-3 min (loop) | Watery, calm |
| 4 | Sky Levels | `music_sky.ogg` | 2-3 min (loop) | Airy, uplifting |
| 5 | Boss/Challenge | `music_boss.ogg` | 2 min (loop) | Intense, exciting |

### Music Specifications
```
Format: OGG Vorbis (preferred) or MP3
Sample Rate: 44100 Hz
Bit Rate: 192-320 kbps
Looping: Seamless loop points
Volume: Normalized to -14 LUFS
```

---

## 🔊 3. AUDIO - SOUND EFFECTS

### UI Sounds
| # | Sound | File Name | Description |
|---|-------|-----------|-------------|
| 1 | Button Click | `sfx_ui_button_click.ogg` | Soft pop/click |
| 2 | Button Hover | `sfx_ui_button_hover.ogg` | Subtle whoosh |
| 3 | Screen Open | `sfx_ui_screen_open.ogg` | Slide/pop in |
| 4 | Screen Close | `sfx_ui_screen_close.ogg` | Slide out |
| 5 | Popup Appear | `sfx_ui_popup.ogg` | Bounce sound |
| 6 | Error | `sfx_ui_error.ogg` | Negative buzz |
| 7 | Coin/Gem | `sfx_ui_coin.ogg` | Cha-ching |
| 8 | Notification | `sfx_ui_notification.ogg` | Bell/chime |

### Merge Sounds (Tier-based)
| # | Sound | File Name | Description |
|---|-------|-----------|-------------|
| 1 | Merge Tier 1 | `sfx_merge_tier_1.ogg` | Light pop |
| 2 | Merge Tier 2 | `sfx_merge_tier_2.ogg` | Slightly bigger pop |
| 3 | Merge Tier 3 | `sfx_merge_tier_3.ogg` | Medium magical |
| 4 | Merge Tier 4 | `sfx_merge_tier_4.ogg` | Sparkly |
| 5 | Merge Tier 5 | `sfx_merge_tier_5.ogg` | Magical with glow |
| 6 | Merge Tier 6 | `sfx_merge_tier_6.ogg` | Epic magical |
| 7 | Merge Tier 7 | `sfx_merge_tier_7.ogg` | Epic with fanfare |
| 8 | Merge Tier 8 | `sfx_merge_tier_8.ogg` | Legendary fanfare |

### Gameplay Sounds
| # | Sound | File Name | Description |
|---|-------|-----------|-------------|
| 1 | Animal Tap | `sfx_animal_tap.ogg` | Soft boing |
| 2 | Animal Drag | `sfx_animal_drag.ogg` | Swoosh |
| 3 | Animal Drop | `sfx_animal_drop.ogg` | Plop |
| 4 | Chain Bonus | `sfx_chain_bonus.ogg` | Rising chime cascade |
| 5 | Move Invalid | `sfx_move_invalid.ogg` | Bounce back |
| 6 | Anticipation | `sfx_merge_anticipation.ogg` | Rising tension |
| 7 | Spawn | `sfx_animal_spawn.ogg` | Pop into existence |

### Level Sounds
| # | Sound | File Name | Description |
|---|-------|-----------|-------------|
| 1 | Level Start | `sfx_level_start.ogg` | Ready-set-go |
| 2 | Level Complete | `sfx_level_complete.ogg` | Victory fanfare |
| 3 | Level Complete 3★ | `sfx_level_complete_3star.ogg` | Extended fanfare |
| 4 | Level Fail | `sfx_level_fail.ogg` | Sad trombone |
| 5 | Star Earned | `sfx_star_earned.ogg` | Sparkle chime |
| 6 | Timer Warning | `sfx_timer_warning.ogg` | Tick-tock urgent |

### Powerup Sounds
| # | Sound | File Name | Description |
|---|-------|-----------|-------------|
| 1 | Hammer | `sfx_powerup_hammer.ogg` | Smash sound |
| 2 | Shuffle | `sfx_powerup_shuffle.ogg` | Whoosh shuffle |
| 3 | Undo | `sfx_powerup_undo.ogg` | Rewind sound |
| 4 | Generic | `sfx_powerup_generic.ogg` | Power-up chime |

### Wheel/Reward Sounds
| # | Sound | File Name | Description |
|---|-------|-----------|-------------|
| 1 | Wheel Spin | `sfx_wheel_spin.ogg` | Spinning sound |
| 2 | Wheel Tick | `sfx_wheel_tick.ogg` | Tick per slot |
| 3 | Wheel Win | `sfx_wheel_win.ogg` | Win sound |
| 4 | Jackpot | `sfx_jackpot.ogg` | Big win fanfare |
| 5 | Reward Collect | `sfx_reward_collect.ogg` | Coins collecting |

### SFX Specifications
```
Format: OGG Vorbis (preferred) or WAV
Sample Rate: 44100 Hz
Duration: 0.1s - 3s (most under 1s)
Channels: Mono (for 2D sounds) or Stereo
Volume: Normalized
```

---

## ✨ 4. VFX PREFABS (PARTICLE SYSTEMS)

### Required Particle Effects

| # | Effect Name | Prefab Path | Description |
|---|-------------|-------------|-------------|
| 1 | Merge Sparkles | `VFX/MergeSparkles.prefab` | Golden sparkles during merge |
| 2 | Merge Flash | `VFX/MergeFlash.prefab` | White flash at merge point |
| 3 | Tier Up Burst | `VFX/TierUpBurst.prefab` | Radial burst when new tier spawns |
| 4 | Chain Combo | `VFX/ChainCombo.prefab` | Lightning/energy for chains |
| 5 | Star Collect | `VFX/StarCollect.prefab` | Stars flying to UI |
| 6 | Gem Collect | `VFX/GemCollect.prefab` | Gems flying to counter |
| 7 | Level Complete | `VFX/LevelComplete.prefab` | Confetti/fireworks |
| 8 | Rare Spawn | `VFX/RareSpawn.prefab` | Special glow for rare animals |
| 9 | Legendary Spawn | `VFX/LegendarySpawn.prefab` | Epic aura for legendary |
| 10 | Powerup Activate | `VFX/PowerupActivate.prefab` | Generic powerup activation |
| 11 | Hammer Strike | `VFX/HammerStrike.prefab` | Impact effect |
| 12 | Shuffle | `VFX/Shuffle.prefab` | Swirl effect for shuffle |

### VFX Specifications
```
Type: Unity Particle Systems
Render Mode: Billboard or Mesh (low-poly)
Max Particles: 50-200 per system
Duration: 0.5-3 seconds
Performance: Optimized for mobile
```

---

## 🎨 5. UI ICONS & SPRITES

### Header/Branding
| # | Asset | File Name | Size |
|---|-------|-----------|------|
| 1 | Game Logo | `ui_logo.png` | 512x256 |
| 2 | App Icon | `app_icon.png` | 1024x1024 |

### Currency Icons
| # | Asset | File Name | Size |
|---|-------|-----------|------|
| 1 | Gem | `ui_gem.png` | 64x64 |
| 2 | Life/Heart | `ui_heart.png` | 64x64 |
| 3 | Star | `ui_star.png` | 64x64 |
| 4 | Star Empty | `ui_star_empty.png` | 64x64 |
| 5 | Coin | `ui_coin.png` | 64x64 |

### Button Icons
| # | Asset | File Name | Size |
|---|-------|-----------|------|
| 1 | Play | `ui_btn_play.png` | 128x128 |
| 2 | Settings | `ui_btn_settings.png` | 64x64 |
| 3 | Pause | `ui_btn_pause.png` | 64x64 |
| 4 | Home | `ui_btn_home.png` | 64x64 |
| 5 | Close/X | `ui_btn_close.png` | 64x64 |
| 6 | Back Arrow | `ui_btn_back.png` | 64x64 |
| 7 | Sound On | `ui_btn_sound_on.png` | 64x64 |
| 8 | Sound Off | `ui_btn_sound_off.png` | 64x64 |
| 9 | Music On | `ui_btn_music_on.png` | 64x64 |
| 10 | Music Off | `ui_btn_music_off.png` | 64x64 |

### Powerup Icons
| # | Asset | File Name | Size |
|---|-------|-----------|------|
| 1 | Hammer | `ui_powerup_hammer.png` | 96x96 |
| 2 | Shuffle | `ui_powerup_shuffle.png` | 96x96 |
| 3 | Undo | `ui_powerup_undo.png` | 96x96 |

### Wheel/Quest Icons
| # | Asset | File Name | Size |
|---|-------|-----------|------|
| 1 | Lucky Wheel Background | `ui_wheel_bg.png` | 512x512 |
| 2 | Wheel Pointer | `ui_wheel_pointer.png` | 64x128 |
| 3 | Quest Icon | `ui_quest.png` | 64x64 |
| 4 | Daily Badge | `ui_badge_daily.png` | 96x96 |
| 5 | Weekly Badge | `ui_badge_weekly.png` | 96x96 |

### UI Sprite Specifications
```
Format: PNG with transparency
Resolution: As specified (2x for retina recommended)
Style: Consistent with game art style
Color: Vibrant, clear iconography
```

---

## 📝 6. FONTS

### Required Fonts

| # | Usage | Font Name | Style |
|---|-------|-----------|-------|
| 1 | Headers/Titles | Custom or Google Font (e.g., "Fredoka One") | Bold, playful |
| 2 | Body Text | Clean Sans (e.g., "Nunito", "Poppins") | Readable |

### Font Specifications
```
Format: TTF or OTF
License: Commercial use allowed
Include: Regular, Bold, SemiBold weights
```

---

## 📁 Recommended Folder Structure

```
Assets/_Project/
├── Art/
│   ├── Animals/
│   │   ├── Cat/
│   │   │   ├── cat_tier1.png
│   │   │   └── ... (tier 2-8)
│   │   ├── Dog/
│   │   └── ... (other animals)
│   ├── UI/
│   │   ├── Icons/
│   │   ├── Buttons/
│   │   └── Backgrounds/
│   └── VFX/
│       └── Textures/
├── Audio/
│   ├── Music/
│   │   └── music_*.ogg
│   └── SFX/
│       └── sfx_*.ogg
├── Fonts/
│   └── *.ttf
└── Prefabs/
    ├── Animals/
    │   └── Animal.prefab
    └── VFX/
        └── *.prefab
```

---

## ✅ Asset Checklist

Copy this checklist to track progress:

```markdown
## Animal Sprites
- [ ] Cat (8 tiers)
- [ ] Dog (8 tiers)
- [ ] Bunny (8 tiers)
- [ ] Fox (8 tiers)
- [ ] Bear (8 tiers)
- [ ] Panda (8 tiers)
- [ ] Owl (8 tiers)
- [ ] Penguin (8 tiers)

## Music
- [ ] Main Menu
- [ ] Forest Theme
- [ ] Ocean Theme
- [ ] Sky Theme
- [ ] Boss Theme

## SFX - UI
- [ ] Button Click
- [ ] Screen Transitions
- [ ] Popups
- [ ] Errors

## SFX - Gameplay
- [ ] Merge sounds (8 tiers)
- [ ] Animal interactions
- [ ] Powerups
- [ ] Level sounds

## VFX
- [ ] Merge effects
- [ ] Spawn effects
- [ ] Level complete
- [ ] Powerup effects

## UI Assets
- [ ] Game logo
- [ ] Currency icons
- [ ] Button icons
- [ ] Powerup icons

## Fonts
- [ ] Header font
- [ ] Body font
```

---

## 💡 Asset Creation Tips

1. **Consistency**: All animals should share the same art style
2. **Readability**: Icons should be recognizable at small sizes
3. **Performance**: Keep textures power-of-2 (256, 512, 1024)
4. **Accessibility**: Use distinct colors for colorblind players
5. **Scalability**: Design for mobile first, then scale up

---

## 🔗 Recommended Asset Sources

- **Sprites**: [itch.io](https://itch.io/game-assets), [OpenGameArt](https://opengameart.org)
- **Music**: [Epidemic Sound](https://www.epidemicsound.com), [Artlist](https://artlist.io)
- **SFX**: [Freesound](https://freesound.org), [ZapSplat](https://www.zapsplat.com)
- **Fonts**: [Google Fonts](https://fonts.google.com)
- **AI Generation**: DALL-E, Midjourney for placeholder concepts

---

*This document should be updated as assets are acquired and integrated.*
