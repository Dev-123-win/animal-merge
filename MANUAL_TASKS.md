# MANUAL_TASKS.md - Unity Editor Setup Instructions

## Overview
This document contains all manual setup tasks that must be completed in the Unity Editor. These steps are required to prepare the game for development and testing.

---

## Phase 1: Project Structure Setup

### 1.1 Create Required Folders
In the Unity Editor or file explorer, create the following folder structure:

```
Assets/_Project/
├── ScriptableObjects/
│   ├── Animals/
│   ├── Levels/
│   └── Shop/
├── Prefabs/
│   ├── Animals/
│   ├── UI/
│   └── VFX/
└── Scenes/
```

**Steps:**
1. Open Project tab in Unity Editor
2. Navigate to `Assets/_Project/`
3. Create each folder by right-clicking > Create > Folder
4. Name them as shown above

---

## Phase 2: Scene Setup

### 2.1 Create Main Scenes
Create three main scenes in `Assets/_Project/Scenes/`:

1. **MainMenu.unity**
   - Will contain: Home screen, Navigation buttons
   - Name: `MainMenu`

2. **Gameplay.unity**
   - Will contain: Game grid, Animals, HUD
   - Name: `Gameplay`

3. **Loading.unity**
   - Will contain: Loading bar, progress indicator
   - Name: `Loading`

**Steps:**
1. File > New Scene
2. Press Ctrl+S or File > Save As
3. Navigate to `Assets/_Project/Scenes/`
4. Save with appropriate name
5. Repeat for each scene

### 2.2 Add Scenes to Build Settings
1. File > Build Settings
2. For each scene file:
   - Click "Add Open Scene" or drag scenes from Project tab
3. Ensure order:
   - Index 0: Loading.unity
   - Index 1: MainMenu.unity
   - Index 2: Gameplay.unity

---

## Phase 3: Canvas & UI Setup

### 3.1 Create Canvas (Do for MainMenu.unity first)
1. Right-click in Hierarchy > UI > Canvas
2. Name it `UICanvas`
3. Set Canvas Scaler:
   - Scale with Screen Size
   - Reference Resolution: 1080 x 1920 (mobile)
   - Match: 0.5 (between width and height)

### 3.2 Configure Canvas for Different Screens
1. Select Canvas
2. In Inspector > Canvas > Render Mode: Screen Space - Overlay
3. Sort Order: 100
4. Canvas Scaler > Dynamic Pixels Per Unit: 1

### 3.3 Create Base UI Hierarchy (For MainMenu)
```
UICanvas
├── Panel_Background (Image component)
├── Panel_Buttons (VerticalLayoutGroup)
│   ├── Button_Play
│   ├── Button_Shop
│   ├── Button_Collection
│   └── Button_Settings
└── Panel_TopBar (Image component)
    ├── Text_CurrencyCoins
    └── Text_CurrencyGems
```

---

## Phase 4: Game Grid Setup (Gameplay.unity)

### 4.1 Create Grid GameObject
1. Create Empty GameObject > Name: `GameGrid`
2. Add Component: `GridManager` (already scripted)
3. Set Grid Parameters:
   - Rows: 4
   - Columns: 4
   - Cell Size: 1.0
   - Spacing: 0.1

### 4.2 Create Grid Cells
1. Create Prefab: `Prefabs/Animals/GridCell.prefab`
   - Add Sprite Renderer component
   - Add `GridCell.cs` script component
   - Add Physics2D Box Collider
2. Instantiate 16 cells in the grid (4x4)
3. Position them according to GridManager coordinates

### 4.3 Setup Camera
1. Create Camera GameObject (or use Main Camera)
2. Position to view entire grid
3. Set Orthographic view for 2D
4. Add `CameraController.cs` script

---

## Phase 5: Manager Setup

### 5.1 Create Game Manager GameObject
1. Create Empty GameObject at root: `GameManager`
2. Add these components in order:
   - `GameManager.cs`
   - `InputManager.cs`
   - `SaveSystem.cs`
   - `AudioManager.cs`
   - `NotificationManager.cs`
   - `ObjectPooler.cs`

3. Link AudioManager to AudioListener
4. Configure SaveSystem path (DefaultPath)

### 5.2 Create Level Manager
1. Create Empty GameObject: `LevelManager`
2. Add these components:
   - `LevelManager.cs`
   - `LevelDatabase.cs`
   - `GoalTracker.cs`
   - `LevelGenerator.cs`

### 5.3 Create Merge System Manager
1. Create Empty GameObject: `MergeSystem`
2. Add these components:
   - `MergeController.cs`
   - `AnimalDatabase.cs`
   - `MergeVFXController.cs`

### 5.4 Create Progression Managers
1. Create Empty GameObject: `Progression`
2. Add Child Objects with components:
   - `LifeSystem.cs`
   - `QuestSystem.cs`
   - `DailyRewardSystem.cs`
   - `LuckyWheelSystem.cs`
   - `CollectionManager.cs`

### 5.5 Create Monetization Manager
1. Create Empty GameObject: `Monetization`
2. Add Child Objects with components:
   - `AdsManager.cs` (with proper ad unit IDs)
   - `IAPManager.cs` (with product IDs)

### 5.6 Create UI Manager
1. Create Empty GameObject: `UIController`
2. Add `UIManager.cs` component
3. Link all Screen Controllers:
   - HomeScreenController
   - GameplayHUDController
   - CollectionScreenController
   - ShopController
   - SettingsController
   - QuestsScreenController
   - PauseMenuController
   - LuckyWheelController
   - LevelCompleteController
   - LevelFailController

---

## Phase 6: Animal & Level Database Configuration

### 6.1 Create Animal ScriptableObjects
1. Right-click in `Assets/_Project/ScriptableObjects/Animals/`
2. Create > Animal Data
3. Create entries for:
   - Tier 1: Common animals
   - Tier 2: Uncommon animals
   - Tier 3: Rare animals
   - Tier 4: Epic animals
   - Tier 5: Legendary animals
4. Set for each:
   - Animal ID
   - Sprite
   - Merge Target ID
   - Base Stats

### 6.2 Create Level ScriptableObjects
1. Right-click in `Assets/_Project/ScriptableObjects/Levels/`
2. Create > Level Data
3. Create at least 10 levels
4. Configure each with:
   - Level ID
   - Grid Size
   - Initial Animals
   - Objectives
   - Star Requirements (1/2/3 stars)

---

## Phase 7: Input Configuration

### 7.1 Setup Input Manager
1. Edit > Project Settings > Input Manager
2. Verify axes:
   - Horizontal
   - Vertical
   - Mouse X
   - Mouse Y

### 7.2 Configure Touch Input (Mobile)
1. Edit > Project Settings > Input Manager
2. Add Touch 0 input axis if not present
3. Set up multi-touch support for gesture recognition

---

## Phase 8: Audio Setup

### 8.1 Create Audio Mixer
1. Right-click in Assets > Audio > Audio Mixer
2. Name: `GameAudioMixer`
3. Create 3 groups:
   - Master (volume 0 dB)
   - Music (volume -10 dB)
   - SFX (volume -5 dB)

### 8.2 Link AudioManager
1. Select GameManager > AudioManager component
2. Drag `GameAudioMixer` to Audio Mixer field
3. Assign audio clip categories to mixer groups

---

## Phase 9: Tags & Layers Setup

### 9.1 Create Layers
1. Edit > Project Settings > Tags and Layers
2. Add Layers:
   - Animal
   - Grid
   - UI
   - Enemy (if needed)
   - VFX

### 9.2 Create Tags
1. Edit > Project Settings > Tags and Layers
2. Add Tags:
   - Animal
   - GridCell
   - Mergeable
   - Powerup

---

## Phase 10: Physics Configuration

### 10.1 Configure Physics 2D
1. Edit > Project Settings > Physics2D
2. Set:
   - Gravity: (0, -2)
   - Default Material: High friction, no bounce
   - Solver Iterations: 8

### 10.2 Configure Colliders
1. All Animal tiles: Use Capsule Collider 2D
2. Grid cells: Use Box Collider 2D (trigger)
3. UI elements: No colliders needed

---

## Phase 11: Quality & Graphics Setup

### 11.1 Configure Graphics Settings
1. Edit > Project Settings > Graphics
2. Set Quality Level for mobile:
   - Anti-aliasing: Disabled
   - Texture Quality: Half Res
   - Shadow Distance: Low
   - LOD Bias: 0.7

### 11.2 Setup Universal Render Pipeline (URP)
1. Ensure URP asset is selected in Project Settings
2. Configure:
   - Render Scale: 0.9 (for mobile performance)
   - MSAA: 2x or 4x
   - HDR: Disabled

---

## Phase 12: Build Settings Configuration

### 12.1 Platform Setup
1. File > Build Settings
2. Select platform (Android/iOS)
3. Configure:
   - Resolution: 1080 x 1920
   - Fullscreen: Enabled
   - Orientation: Portrait
   - Auto Rotation: Disabled

### 12.2 Player Settings
1. Edit > Project Settings > Player
2. Set:
   - Company Name: [Your Company]
   - Product Name: Animal Merge
   - Bundle Identifier: com.company.animalmerge
   - Target API Level: 33 (Android) or latest (iOS)

---

## Phase 13: Testing & Verification

### 13.1 First Scene Load Test
1. Open MainMenu.unity
2. Press Play in Editor
3. Verify:
   - No console errors
   - Canvas renders correctly
   - No missing script references

### 13.2 Manager Initialization Test
1. Open Gameplay.unity
2. Check console for initialization messages
3. Verify all managers are instantiated

### 13.3 Save System Test
1. Test SaveSystem initialization
2. Verify save path is accessible
3. Check for permission errors

---

## Phase 14: Documentation & Final Checks

### 14.1 Create ReadMe Files
1. In Assets/_Project/, create `README.md`
2. Document:
   - Project structure
   - How to add new animals
   - How to create new levels
   - Common issues and solutions

### 14.2 Version Control Setup
1. Initialize Git (if not done)
2. Create `.gitignore` for Unity projects
3. Commit initial setup

### 14.3 Editor Preferences
1. Edit > Preferences
2. Set auto-save interval
3. Configure visual preferences

---

## Checklist

- [ ] All folders created
- [ ] Scenes created and added to Build Settings
- [ ] Canvas configured with proper scaler
- [ ] GameManager and all systems instantiated
- [ ] Input Manager configured
- [ ] Audio Mixer created and linked
- [ ] Tags and Layers added
- [ ] Physics 2D configured
- [ ] Graphics/URP settings optimized
- [ ] Build Settings configured
- [ ] No console errors on Play
- [ ] All managers initialize without errors

---

## Next Steps

Once all manual tasks are complete:
1. Run TESTING_CHECKLIST.md to verify functionality
2. Start creating art assets (sprites, animations)
3. Import audio files
4. Configure monetization (ads/IAP)
5. Begin gameplay balancing and tuning
