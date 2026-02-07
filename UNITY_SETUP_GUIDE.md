# 🎮 Animal Merge - Complete Unity Setup Guide

> **Version:** 1.0.0  
> **Last Updated:** 2026-02-07  
> **Unity Version:** 2022.3.x LTS (URP)

This document contains **every step** required to set up the Animal Merge game in Unity. Follow these instructions exactly for a successful setup.

---

## 📋 Table of Contents

1. [Project Requirements](#1-project-requirements)
2. [Initial Setup](#2-initial-setup)
3. [Package Installation](#3-package-installation)
4. [Folder Structure Setup](#4-folder-structure-setup)
5. [ScriptableObject Creation](#5-scriptableobject-creation)
6. [Prefab Creation](#6-prefab-creation)
7. [Material Setup](#7-material-setup)
8. [Scene Setup](#8-scene-setup)
9. [UI Document Setup](#9-ui-document-setup)
10. [Audio Setup](#10-audio-setup)
11. [Build Settings](#11-build-settings)
12. [Testing Checklist](#12-testing-checklist)
13. [Troubleshooting](#13-troubleshooting)

---

## 1. Project Requirements

### Minimum System Requirements
- **Unity:** 2022.3.x LTS
- **Render Pipeline:** Universal Render Pipeline (URP)
- **Target Platforms:** Android, iOS, WebGL

### Required Packages
| Package | Version | Purpose |
|---------|---------|---------|
| Universal RP | 14.0+ | Rendering |
| UI Toolkit | Built-in | User Interface |
| TextMeshPro | 3.0+ | Text Rendering |
| Cinemachine | 2.9+ | Camera System |
| DOTween | 1.2+ | Animations (Asset Store) |
| Input System | 1.4+ | Touch/Mouse Input |

---

## 2. Initial Setup

### 2.1 Create New Project
1. Open Unity Hub
2. Click **New Project**
3. Select **3D (URP)** template
4. Name: `AnimalMerge`
5. Click **Create Project**

### 2.2 Use Setup Wizard (Recommended)
After opening the project with our scripts:
1. Go to **Tools → Animal Merge → Setup Wizard**
2. Click **Create All Required Folders**
3. Click **Create Core ScriptableObjects**
4. Click **Create Default Materials**
5. Click **Create Main Scene with All Managers**

---

## 3. Package Installation

### 3.1 Install via Package Manager
1. Open **Window → Package Manager**
2. Install the following (if not already installed):

| Package | Installation Steps |
|---------|-------------------|
| **TextMeshPro** | Click **Install** (if prompted for Essentials, import them) |
| **Cinemachine** | Search in Unity Registry, click **Install** |
| **Input System** | Search in Unity Registry, click **Install** (when prompted to enable New Input System, click **Yes**) |

### 3.2 Install DOTween (Asset Store)
1. Open **Window → Asset Store** or visit [assetstore.unity.com](https://assetstore.unity.com)
2. Search for **DOTween (HOTween v2)**
3. Download and Import the **Free** version
4. After import, click **Setup DOTween** button in the popup
5. Enable all modules and click **Apply**

### 3.3 Verify Installations
1. Go to **Edit → Project Settings → Player**
2. Under **Other Settings**, ensure **API Compatibility Level** is `.NET Standard 2.1` or `.NET Framework`

---

## 4. Folder Structure Setup

Create this exact folder structure (or use Setup Wizard):

```
Assets/
├── _Project/
│   ├── Scripts/
│   │   ├── Analytics/
│   │   ├── Audio/
│   │   ├── Core/
│   │   ├── Editor/
│   │   ├── Levels/
│   │   ├── Merge/
│   │   ├── Monetization/
│   │   ├── Progression/
│   │   ├── Tests/
│   │   ├── Tutorial/
│   │   └── UI/
│   │       ├── Components/
│   │       └── Screens/
│   ├── ScriptableObjects/
│   │   ├── Animals/
│   │   ├── Levels/
│   │   └── Audio/
│   ├── Prefabs/
│   │   ├── Animals/
│   │   ├── Grid/
│   │   ├── VFX/
│   │   └── UI/
│   ├── Shaders/
│   ├── Materials/
│   ├── UI/
│   │   ├── Screens/
│   │   └── Styles/
│   ├── Art/
│   │   ├── Sprites/
│   │   ├── Textures/
│   │   └── Animations/
│   ├── Audio/
│   │   ├── Music/
│   │   └── SFX/
│   └── Scenes/
```

---

## 5. ScriptableObject Creation

### 5.1 Create AnimalDatabase
1. Right-click in `Assets/_Project/ScriptableObjects/`
2. Select **Create → AnimalMerge → Animal Database**
3. Name it `AnimalDatabase`

### 5.2 Create LevelDatabase
1. Right-click in `Assets/_Project/ScriptableObjects/`
2. Select **Create → AnimalMerge → Level Database**
3. Name it `LevelDatabase`

### 5.3 Create Sample Animals
For each animal (Mouse, Rabbit, Fox, Wolf, Bear, Lion, Dragon, Phoenix):

1. Right-click in `Assets/_Project/ScriptableObjects/Animals/`
2. Select **Create → AnimalMerge → Animal Data**
3. Configure each animal:

| Animal | Tier | Rarity | Base Score |
|--------|------|--------|------------|
| Mouse | 1 | Common | 100 |
| Rabbit | 2 | Common | 200 |
| Fox | 3 | Rare | 300 |
| Wolf | 4 | Rare | 400 |
| Bear | 5 | Epic | 500 |
| Lion | 6 | Epic | 600 |
| Dragon | 7 | Legendary | 700 |
| Phoenix | 8 | Legendary | 800 |

4. Add all animals to `AnimalDatabase`:
   - Select `AnimalDatabase`
   - In Inspector, expand **All Animals**
   - Drag all animal assets into the list

### 5.4 Create Sample Levels
Use **Tools → Animal Merge → Level Editor** or:

1. Right-click in `Assets/_Project/ScriptableObjects/Levels/`
2. Select **Create → AnimalMerge → Level Data**
3. Configure each level:

| Level | Moves | Target Score | Goals |
|-------|-------|--------------|-------|
| 1 | 40 | 1000 | Score: 1000 |
| 2 | 38 | 2000 | Score: 2000 |
| 3 | 36 | 3000 | Score: 3000, Merge: 3 Tier 2 |
| ... | ... | ... | ... |

4. Add all levels to `LevelDatabase`

---

## 6. Prefab Creation

### 6.1 Animal Prefab
1. Create empty GameObject, name it `Animal`
2. Add components:
   - **SpriteRenderer** (or 3D mesh)
   - **Rigidbody2D** (Kinematic)
   - **CircleCollider2D**
   - **Animal.cs** script
3. Create Material using `Animal3D.shader`
4. Configure:
   - Layer: `Animals`
   - Tag: `Animal`
5. Save as prefab in `Assets/_Project/Prefabs/Animals/Animal.prefab`

### 6.2 GridCell Prefab
1. Create empty GameObject, name it `GridCell`
2. Add components:
   - **SpriteRenderer** (or Quad mesh)
   - **BoxCollider2D** (Trigger)
   - **GridCell.cs** script
3. Create Material using `GridCell.shader`
4. Configure:
   - Layer: `Grid`
   - Tag: `GridCell`
5. Save as prefab in `Assets/_Project/Prefabs/Grid/GridCell.prefab`

### 6.3 VFX Prefabs

#### Merge VFX
1. Create empty GameObject, name it `MergeVFX`
2. Add **Particle System** with these settings:
   - **Duration:** 0.6s
   - **Looping:** Off
   - **Start Lifetime:** 0.5
   - **Start Speed:** 5
   - **Start Size:** 0.3
   - **Start Color:** Gold (#FFD700)
   - **Emission:** Burst of 50 particles
   - **Shape:** Sphere, radius 0.3
   - **Color over Lifetime:** Fade to transparent
   - **Size over Lifetime:** Shrink to 0
3. Material: Use particle additive shader
4. Save as `Assets/_Project/Prefabs/VFX/MergeVFX.prefab`

#### Spawn VFX
1. Similar to MergeVFX but:
   - Start from center, expand outward
   - Softer colors
   - Ring shape
2. Save as `Assets/_Project/Prefabs/VFX/SpawnVFX.prefab`

#### Confetti VFX
1. Create particle system for celebration:
   - Multi-colored particles
   - Gravity enabled
   - Random rotation
2. Save as `Assets/_Project/Prefabs/VFX/ConfettiVFX.prefab`

---

## 7. Material Setup

### 7.1 Create Materials

| Material | Shader | Purpose |
|----------|--------|---------|
| `AnimalMaterial` | AnimalMerge/Animal3D | Animals |
| `GridCellMaterial` | AnimalMerge/GridCell | Grid cells |
| `MergeVFXMaterial` | AnimalMerge/MergeVFX | Merge particles |
| `ParticleMaterial` | URP/Particles/Unlit | General particles |

### 7.2 Configure Materials

#### AnimalMaterial
- **Outline Color:** Gold (#FFD700)
- **Outline Width:** 0.02
- **Glow Color:** White
- **Fresnel Power:** 2

#### GridCellMaterial
- **Base Color:** Dark blue-gray (#2C3E50)
- **Highlight Color:** Cyan (#00D9FF)
- **Border Color:** Light gray (#64748B)
- **Border Width:** 0.02

---

## 8. Scene Setup

### 8.1 Create Main Scene
1. **File → New Scene**
2. Save as `Assets/_Project/Scenes/Main.unity`

### 8.2 Add Manager Objects
Create empty GameObject named `--- MANAGERS ---` and add children:

| Manager Object | Components |
|----------------|------------|
| GameManager | GameManager.cs |
| SaveSystem | SaveSystem.cs |
| InputManager | InputManager.cs |
| ObjectPooler | ObjectPooler.cs |
| AudioManager | AudioManager.cs |
| LevelManager | LevelManager.cs |
| PowerupSystem | PowerupSystem.cs |
| MergeController | MergeController.cs |
| GridManager | GridManager.cs |
| MergeVFXController | MergeVFXController.cs |
| LifeSystem | LifeSystem.cs |
| DailyRewardSystem | DailyRewardSystem.cs |
| UIManager | UIManager.cs |
| AnalyticsManager | AnalyticsManager.cs |
| AdsManager | AdsManager.cs |
| TutorialSystem | TutorialSystem.cs |

### 8.3 Camera Setup
1. Select **Main Camera**
2. Add **CameraController.cs**
3. Add **Cinemachine Brain** (optional)
4. Configure:
   - Clear Flags: Solid Color
   - Background: Dark blue (#0F172A)
   - Projection: Orthographic (for 2D) or Perspective (for 3D)
   - Size: 7 (adjust for your grid)

### 8.4 Lighting Setup (URP)
1. Add **Directional Light**
   - Rotation: (50, -30, 0)
   - Color: Warm white (#FFF5E6)
   - Intensity: 1.2
2. Set **Environment Lighting** (Window → Rendering → Lighting):
   - Source: Gradient
   - Sky: Light blue
   - Equator: White
   - Ground: Gray

### 8.5 UI Setup
1. Create empty GameObject named `--- UI ---`
2. Add **UIDocument** component
3. Assign **GlobalStyles.uss** to Style Sheets
4. Create individual UIDocuments for each screen or use single document

### 8.6 Configure Manager References
Select each manager and configure:

| Manager | Required References |
|---------|---------------------|
| GridManager | GridCell Prefab, AnimalDatabase |
| MergeController | MergeVFXController reference |
| MergeVFXController | VFX Prefabs (Merge, Spawn, Confetti) |
| LevelManager | LevelDatabase reference |
| ObjectPooler | Pool configurations |
| AudioManager | Audio clips |

### 8.7 Object Pooler Configuration
Add pool entries:

| Tag | Prefab | Size |
|-----|--------|------|
| Animal | Animal.prefab | 50 |
| GridCell | GridCell.prefab | 100 |
| MergeVFX | MergeVFX.prefab | 10 |
| SpawnVFX | SpawnVFX.prefab | 10 |
| Confetti | ConfettiVFX.prefab | 5 |

---

## 9. UI Document Setup

### 9.1 Create PanelSettings
1. Right-click in `Assets/_Project/UI/`
2. **Create → UI Toolkit → Panel Settings Asset**
3. Configure:
   - Scale Mode: Scale With Screen Size
   - Reference Resolution: 1080 x 1920
   - Screen Match Mode: Match Width Or Height
   - Match: 0.5

### 9.2 Assign Panel Settings
1. Select each **UIDocument** in scene
2. Assign the PanelSettings asset

### 9.3 Assign UXML Templates
For each screen controller, assign the corresponding UXML:
- HomeScreenController → HomeScreen.uxml
- GameplayHUDController → GameplayHUD.uxml
- LevelCompleteController → LevelComplete.uxml
- LevelFailController → LevelFail.uxml
- PauseMenuController → PauseMenu.uxml
- SettingsController → Settings.uxml
- CollectionScreenController → Collection.uxml
- ShopController → Shop.uxml

---

## 10. Audio Setup

### 10.1 Required Audio Files
See `Assets/_Project/Audio/AUDIO_MANIFEST.md` for complete list.

### 10.2 Configure AudioManager
1. Select AudioManager object
2. Add AudioSource components:
   - **Music Source:** Loop enabled, 2D
   - **SFX Source:** 2D, Play On Awake disabled
3. Create audio dictionaries or use serialized lists

### 10.3 Import Audio Settings
For each audio file:
- **Music:** Load Type = Streaming, Compression = Vorbis
- **SFX:** Load Type = Decompress On Load, Compression = ADPCM

---

## 11. Build Settings

### 11.1 Player Settings
**Edit → Project Settings → Player**

#### All Platforms
- **Company Name:** Your Company
- **Product Name:** Animal Merge
- **Version:** 1.0.0
- **Default Icon:** Set your app icon

#### Android
- **Package Name:** `com.yourcompany.animalmerge`
- **Minimum API Level:** 23 (Android 6.0)
- **Target API Level:** 34
- **Scripting Backend:** IL2CPP
- **Target Architectures:** ARM64
- **Internet Access:** Require (for ads/analytics)

#### iOS
- **Bundle Identifier:** `com.yourcompany.animalmerge`
- **Target Minimum iOS Version:** 13.0
- **Architecture:** ARM64

#### WebGL
- **Compression Format:** Gzip
- **Memory Size:** 512 MB

### 11.2 Quality Settings
**Edit → Project Settings → Quality**

| Setting | Mobile Value |
|---------|--------------|
| Pixel Light Count | 1 |
| Texture Quality | Half Res |
| Anisotropic Textures | Disabled |
| Anti Aliasing | 2x |
| Soft Particles | Enabled |
| VSync Count | Every V Blank |
| Target Frame Rate | 60 |

### 11.3 URP Settings
1. Select your URP Asset in `Assets/Settings/`
2. Configure:
   - HDR: Enabled
   - MSAA: 2x
   - Render Scale: 1
   - Post-processing: Enabled

---

## 12. Testing Checklist

### Pre-Build Checklist
- [ ] All scripts compile without errors
- [ ] All prefabs have required components
- [ ] All ScriptableObjects are configured
- [ ] All materials have correct shaders
- [ ] All UI elements are assigned
- [ ] Audio clips are imported
- [ ] Pool configurations are set
- [ ] Build settings are correct

### Gameplay Testing
- [ ] Animals spawn correctly
- [ ] Grid initializes properly
- [ ] Animals can be selected
- [ ] Merge detection works (3+ adjacent)
- [ ] Merge VFX plays
- [ ] New animal spawns after merge
- [ ] Chain reactions work
- [ ] Score updates correctly
- [ ] Goals track properly
- [ ] Level complete triggers
- [ ] Level fail triggers
- [ ] Powerups work
- [ ] Lives deduct/regenerate

### UI Testing
- [ ] All screens display correctly
- [ ] Buttons respond to clicks
- [ ] Transitions are smooth
- [ ] Currency displays update
- [ ] Settings persist
- [ ] Pause menu works
- [ ] Navigation works

### Audio Testing
- [ ] Music plays
- [ ] SFX plays
- [ ] Volume settings work
- [ ] Audio fades properly

### Performance Testing
- [ ] 60 FPS on target devices
- [ ] No memory leaks
- [ ] Load times acceptable
- [ ] No frame drops during VFX

---

## 13. Troubleshooting

### Common Issues

#### "Missing Script" Errors
1. Check assembly definitions are correct
2. Ensure all scripts compile
3. Verify namespace matches

#### Pink/Magenta Materials
1. Shader not found - check shader exists
2. Wrong render pipeline - shaders must be URP compatible
3. Missing textures - assign required textures

#### UI Not Showing
1. Check UIDocument is enabled
2. Verify UXML is assigned
3. Check PanelSettings is assigned
4. Ensure UI camera is correct

#### Touch Not Working
1. Enable New Input System
2. Check InputManager is in scene
3. Verify EventSystem exists

#### Audio Not Playing
1. Check AudioListener exists
2. Verify AudioManager is initialized
3. Check volume settings
4. Ensure audio clips are assigned

### Debug Commands
Add these to GameManager for testing:
- `[ContextMenu("Add 1000 Gems")]`
- `[ContextMenu("Skip Level")]`
- `[ContextMenu("Unlock All Animals")]`
- `[ContextMenu("Reset Save Data")]`

---

## 📞 Quick Reference

### Menu Paths
| Tool | Path |
|------|------|
| Setup Wizard | Tools → Animal Merge → Setup Wizard |
| Level Editor | Tools → Animal Merge → Level Editor |
| Animal Database | (Custom Editor in Inspector) |

### Keyboard Shortcuts
| Action | Shortcut |
|--------|----------|
| Pause Game | Escape |
| Debug Menu | ~ (tilde) |

### Layer Setup
| Layer | Index | Usage |
|-------|-------|-------|
| Animals | 8 | Animal objects |
| Grid | 9 | Grid cells |
| UI | 5 | UI elements |
| VFX | 10 | Particles |

### Tags
- `Animal`
- `GridCell`
- `Player`
- `Manager`

---

## ✅ Setup Complete!

Once you've completed all steps:
1. Press **Play** in the Editor
2. The game should load the Home screen
3. Click **Play** to start Level 1
4. Test merge mechanics
5. Verify all systems work

**Next Steps:**
- Import art assets for animals
- Record/import audio files
- Set up ad SDK (AdMob/Unity Ads)
- Configure analytics (Firebase/Unity Analytics)
- Test on actual devices
- Submit to app stores!

---

*Good luck with your game! 🎮🐾*
