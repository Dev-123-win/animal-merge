// ============================================================================
// ANIMAL MERGE: EDITOR - GAME SETUP WIZARD
// One-click project setup and validation
// ============================================================================

#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;

namespace AnimalMerge.Editor
{
    public class GameSetupWizard : EditorWindow
    {
        private Vector2 _scrollPosition;
        private bool _coreChecked;
        private bool _resourcesChecked;
        private bool _sceneChecked;
        
        [MenuItem("Tools/Animal Merge/Setup Wizard")]
        public static void ShowWindow()
        {
            var window = GetWindow<GameSetupWizard>("Animal Merge Setup");
            window.minSize = new Vector2(500, 600);
        }
        
        private void OnGUI()
        {
            _scrollPosition = EditorGUILayout.BeginScrollView(_scrollPosition);
            
            DrawHeader();
            DrawValidation();
            DrawQuickSetup();
            DrawSceneSetup();
            DrawAssetCreation();
            
            EditorGUILayout.EndScrollView();
        }
        
        private void DrawHeader()
        {
            GUIStyle headerStyle = new GUIStyle(EditorStyles.boldLabel)
            {
                fontSize = 20,
                alignment = TextAnchor.MiddleCenter
            };
            
            EditorGUILayout.Space(15);
            EditorGUILayout.LabelField("🎮 Animal Merge Setup Wizard", headerStyle);
            EditorGUILayout.Space(10);
            
            EditorGUILayout.HelpBox(
                "This wizard helps you set up and validate your Animal Merge project.",
                MessageType.Info
            );
            EditorGUILayout.Space(10);
        }
        
        private void DrawValidation()
        {
            EditorGUILayout.LabelField("✅ Project Validation", EditorStyles.boldLabel);
            EditorGUILayout.BeginVertical("box");
            
            // Check required folders
            DrawCheckItem("Scripts folder exists", Directory.Exists("Assets/_Project/Scripts"));
            DrawCheckItem("Shaders folder exists", Directory.Exists("Assets/_Project/Shaders"));
            DrawCheckItem("UI folder exists", Directory.Exists("Assets/_Project/UI"));
            DrawCheckItem("ScriptableObjects folder exists", Directory.Exists("Assets/_Project/ScriptableObjects"));
            DrawCheckItem("Prefabs folder exists", Directory.Exists("Assets/_Project/Prefabs"));
            DrawCheckItem("Scenes folder exists", Directory.Exists("Assets/_Project/Scenes"));
            
            EditorGUILayout.Space(5);
            
            // Check key assets
            bool hasAnimalDB = AssetDatabase.FindAssets("t:AnimalDatabase").Length > 0;
            bool hasLevelDB = AssetDatabase.FindAssets("t:LevelDatabase").Length > 0;
            
            DrawCheckItem("AnimalDatabase exists", hasAnimalDB);
            DrawCheckItem("LevelDatabase exists", hasLevelDB);
            
            EditorGUILayout.Space(5);
            
            if (GUILayout.Button("🔄 Refresh Validation"))
            {
                AssetDatabase.Refresh();
            }
            
            EditorGUILayout.EndVertical();
            EditorGUILayout.Space(15);
        }
        
        private void DrawCheckItem(string label, bool isValid)
        {
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField(isValid ? "✓" : "✗", GUILayout.Width(20));
            EditorGUILayout.LabelField(label);
            
            GUI.color = isValid ? Color.green : Color.red;
            EditorGUILayout.LabelField(isValid ? "OK" : "Missing", GUILayout.Width(60));
            GUI.color = Color.white;
            
            EditorGUILayout.EndHorizontal();
        }
        
        private void DrawQuickSetup()
        {
            EditorGUILayout.LabelField("⚡ Quick Setup", EditorStyles.boldLabel);
            EditorGUILayout.BeginVertical("box");
            
            if (GUILayout.Button("📁 Create All Required Folders", GUILayout.Height(30)))
            {
                CreateRequiredFolders();
            }
            
            if (GUILayout.Button("📦 Create Core ScriptableObjects", GUILayout.Height(30)))
            {
                CreateCoreAssets();
            }
            
            if (GUILayout.Button("🎨 Create Default Materials", GUILayout.Height(30)))
            {
                CreateDefaultMaterials();
            }
            
            EditorGUILayout.EndVertical();
            EditorGUILayout.Space(15);
        }
        
        private void DrawSceneSetup()
        {
            EditorGUILayout.LabelField("🎬 Scene Setup", EditorStyles.boldLabel);
            EditorGUILayout.BeginVertical("box");
            
            if (GUILayout.Button("🏠 Create Main Scene with All Managers", GUILayout.Height(30)))
            {
                CreateMainScene();
            }
            
            if (GUILayout.Button("🎮 Setup Current Scene", GUILayout.Height(30)))
            {
                SetupCurrentScene();
            }
            
            EditorGUILayout.EndVertical();
            EditorGUILayout.Space(15);
        }
        
        private void DrawAssetCreation()
        {
            EditorGUILayout.LabelField("🐾 Asset Creation", EditorStyles.boldLabel);
            EditorGUILayout.BeginVertical("box");
            
            if (GUILayout.Button("Create Sample Animals (Tier 1-8)", GUILayout.Height(25)))
            {
                CreateSampleAnimals();
            }
            
            if (GUILayout.Button("Create Sample Levels (1-10)", GUILayout.Height(25)))
            {
                CreateSampleLevels();
            }
            
            if (GUILayout.Button("Create Audio Clips Manifest", GUILayout.Height(25)))
            {
                CreateAudioManifest();
            }
            
            EditorGUILayout.EndVertical();
        }
        
        private void CreateRequiredFolders()
        {
            string[] folders = new string[]
            {
                "Assets/_Project",
                "Assets/_Project/Scripts",
                "Assets/_Project/Shaders",
                "Assets/_Project/UI",
                "Assets/_Project/UI/Screens",
                "Assets/_Project/UI/Styles",
                "Assets/_Project/UI/Components",
                "Assets/_Project/ScriptableObjects",
                "Assets/_Project/ScriptableObjects/Animals",
                "Assets/_Project/ScriptableObjects/Levels",
                "Assets/_Project/ScriptableObjects/Audio",
                "Assets/_Project/Prefabs",
                "Assets/_Project/Prefabs/Animals",
                "Assets/_Project/Prefabs/Grid",
                "Assets/_Project/Prefabs/VFX",
                "Assets/_Project/Prefabs/UI",
                "Assets/_Project/Scenes",
                "Assets/_Project/Art",
                "Assets/_Project/Art/Sprites",
                "Assets/_Project/Art/Textures",
                "Assets/_Project/Art/Animations",
                "Assets/_Project/Audio",
                "Assets/_Project/Audio/Music",
                "Assets/_Project/Audio/SFX",
                "Assets/_Project/Materials"
            };
            
            foreach (string folder in folders)
            {
                if (!Directory.Exists(folder))
                {
                    Directory.CreateDirectory(folder);
                }
            }
            
            AssetDatabase.Refresh();
            Debug.Log("✓ All required folders created!");
        }
        
        private void CreateCoreAssets()
        {
            // AnimalDatabase
            if (AssetDatabase.FindAssets("t:AnimalDatabase").Length == 0)
            {
                var db = CreateInstance<Merge.AnimalDatabase>();
                AssetDatabase.CreateAsset(db, "Assets/_Project/ScriptableObjects/AnimalDatabase.asset");
            }
            
            // LevelDatabase
            if (AssetDatabase.FindAssets("t:LevelDatabase").Length == 0)
            {
                var db = CreateInstance<Levels.LevelDatabase>();
                AssetDatabase.CreateAsset(db, "Assets/_Project/ScriptableObjects/LevelDatabase.asset");
            }
            
            AssetDatabase.SaveAssets();
            Debug.Log("✓ Core ScriptableObjects created!");
        }
        
        private void CreateDefaultMaterials()
        {
            string path = "Assets/_Project/Materials";
            
            // Animal material
            if (!File.Exists($"{path}/AnimalMaterial.mat"))
            {
                var shader = Shader.Find("AnimalMerge/Animal3D");
                if (shader == null) shader = Shader.Find("Universal Render Pipeline/Lit");
                
                var mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, $"{path}/AnimalMaterial.mat");
            }
            
            // Grid cell material
            if (!File.Exists($"{path}/GridCellMaterial.mat"))
            {
                var shader = Shader.Find("AnimalMerge/GridCell");
                if (shader == null) shader = Shader.Find("Universal Render Pipeline/Unlit");
                
                var mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, $"{path}/GridCellMaterial.mat");
            }
            
            AssetDatabase.SaveAssets();
            Debug.Log("✓ Default materials created!");
        }
        
        private void CreateMainScene()
        {
            // Create new scene
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            
            SetupCurrentScene();
            
            // Save scene
            string scenePath = "Assets/_Project/Scenes/Main.unity";
            EditorSceneManager.SaveScene(scene, scenePath);
            
            Debug.Log("✓ Main scene created and saved!");
        }
        
        private void SetupCurrentScene()
        {
            // Create managers container
            GameObject managers = new GameObject("--- MANAGERS ---");
            
            // Add all manager components
            CreateManager<Core.GameManager>(managers, "GameManager");
            CreateManager<Core.SaveSystem>(managers, "SaveSystem");
            CreateManager<Core.InputManager>(managers, "InputManager");
            CreateManager<Core.ObjectPooler>(managers, "ObjectPooler");
            CreateManager<Audio.AudioManager>(managers, "AudioManager");
            CreateManager<Levels.LevelManager>(managers, "LevelManager");
            CreateManager<Levels.PowerupSystem>(managers, "PowerupSystem");
            CreateManager<Merge.MergeController>(managers, "MergeController");
            CreateManager<Merge.GridManager>(managers, "GridManager");
            CreateManager<Merge.MergeVFXController>(managers, "MergeVFXController");
            CreateManager<Progression.LifeSystem>(managers, "LifeSystem");
            CreateManager<Progression.DailyRewardSystem>(managers, "DailyRewardSystem");
            CreateManager<UI.UIManager>(managers, "UIManager");
            
            // Create UI container
            GameObject uiRoot = new GameObject("--- UI ---");
            
            // Camera setup
            var cam = Camera.main;
            if (cam != null)
            {
                cam.gameObject.AddComponent<Merge.CameraController>();
            }
            
            Debug.Log("✓ Scene setup complete!");
        }
        
        private void CreateManager<T>(GameObject parent, string name) where T : Component
        {
            var existing = FindObjectOfType<T>();
            if (existing != null) return;
            
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent.transform);
            go.AddComponent<T>();
        }
        
        private void CreateSampleAnimals()
        {
            string path = "Assets/_Project/ScriptableObjects/Animals";
            
            string[] names = { "Mouse", "Rabbit", "Fox", "Wolf", "Bear", "Lion", "Dragon", "Phoenix" };
            Merge.AnimalRarity[] rarities = 
            {
                Merge.AnimalRarity.Common,
                Merge.AnimalRarity.Common,
                Merge.AnimalRarity.Rare,
                Merge.AnimalRarity.Rare,
                Merge.AnimalRarity.Epic,
                Merge.AnimalRarity.Epic,
                Merge.AnimalRarity.Legendary,
                Merge.AnimalRarity.Legendary
            };
            
            for (int i = 0; i < names.Length; i++)
            {
                string assetPath = $"{path}/Animal_{names[i]}.asset";
                if (File.Exists(assetPath)) continue;
                
                var animal = CreateInstance<Merge.AnimalData>();
                animal.AnimalID = i + 1;
                animal.AnimalName = names[i];
                animal.Tier = i + 1;
                animal.Rarity = rarities[i];
                animal.Description = $"A {rarities[i].ToString().ToLower()} tier {i + 1} animal.";
                animal.BaseScore = (i + 1) * 100;
                animal.MergeScore = (i + 1) * 50;
                
                AssetDatabase.CreateAsset(animal, assetPath);
            }
            
            AssetDatabase.SaveAssets();
            Debug.Log("✓ Sample animals created!");
        }
        
        private void CreateSampleLevels()
        {
            string path = "Assets/_Project/ScriptableObjects/Levels";
            
            for (int i = 1; i <= 10; i++)
            {
                string assetPath = $"{path}/Level_{i:D3}.asset";
                if (File.Exists(assetPath)) continue;
                
                var level = CreateInstance<Levels.LevelData>();
                level.LevelIndex = i;
                level.LevelName = $"Level {i}";
                level.MovesAllowed = 40 - (i * 2);
                level.TargetScore = i * 1000;
                level.GemsReward = 10 + (i * 5);
                level.Difficulty = i <= 3 ? Levels.Difficulty.Easy :
                                   i <= 6 ? Levels.Difficulty.Normal :
                                   Levels.Difficulty.Hard;
                
                level.GridConfig = new Levels.GridConfig
                {
                    Width = 7,
                    Height = 7,
                    BlockedCells = new System.Collections.Generic.List<Vector2Int>()
                };
                
                level.Goals = new System.Collections.Generic.List<Levels.GoalData>
                {
                    new Levels.GoalData
                    {
                        GoalType = Levels.GoalType.Score,
                        TargetAmount = i * 1000
                    }
                };
                
                AssetDatabase.CreateAsset(level, assetPath);
            }
            
            AssetDatabase.SaveAssets();
            Debug.Log("✓ Sample levels created!");
        }
        
        private void CreateAudioManifest()
        {
            string content = @"# Animal Merge Audio Manifest

## Music Tracks Needed
- `Music_Home.mp3` - Home screen music (uplifting, welcoming)
- `Music_Gameplay.mp3` - Main gameplay music (focused, rhythmic)
- `Music_Boss.mp3` - Boss level music (epic, intense)
- `Music_Victory.mp3` - Level complete stinger (triumphant)

## SFX Needed

### UI Sounds
- `UI_ButtonClick.wav` - Crisp click
- `UI_MenuOpen.wav` - Whoosh + chime
- `UI_MenuClose.wav` - Reverse whoosh
- `UI_Purchase.wav` - Coin jingle

### Merge Sounds (by tier)
- `Merge_Tier1.wav` - Soft plop (high pitch)
- `Merge_Tier2.wav` - Soft plop (slightly lower)
- `Merge_Tier3.wav` - Deeper bloop (mid pitch)
- `Merge_Tier4.wav` - Deeper bloop (lower)
- `Merge_Tier5.wav` - Rich chime
- `Merge_Tier6.wav` - Rich chime (fuller)
- `Merge_Tier7.wav` - Magical shimmer
- `Merge_Tier8.wav` - Magical shimmer (layered)

### Combo Sounds
- `Combo_2x.wav` - Double merge celebration
- `Combo_3x.wav` - Triple merge celebration
- `Combo_4x.wav` - Quad merge celebration
- `Combo_5x.wav` - Mega combo explosion

### Game Events
- `Level_Start.wav` - Level beginning fanfare
- `Level_Complete.wav` - Victory celebration
- `Level_Fail.wav` - Soft failure sound
- `Star_Earned.wav` - Star reveal sound
- `Goal_Complete.wav` - Goal achieved ding

### Powerups
- `Powerup_Hammer.wav` - Impact smash
- `Powerup_Shuffle.wav` - Whoosh shuffle
- `Powerup_Undo.wav` - Time reverse effect

### Ambient
- `Ambience_Forest.wav` - Birds, wind rustling
- `Ambience_Beach.wav` - Waves, seagulls

## Notes
- All SFX should be <1 second unless noted
- Use WAV or OGG format for quality
- Normalize audio levels to -3dB
- Consider pitch variation ±10% for repeated sounds
";
            
            File.WriteAllText("Assets/_Project/Audio/AUDIO_MANIFEST.md", content);
            AssetDatabase.Refresh();
            Debug.Log("✓ Audio manifest created at Assets/_Project/Audio/AUDIO_MANIFEST.md");
        }
    }
}
#endif
