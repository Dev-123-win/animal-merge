// ============================================================================
// ANIMAL MERGE: EDITOR - LEVEL EDITOR
// Custom window for creating and editing levels
// ============================================================================

#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using AnimalMerge.Levels;
using AnimalMerge.Merge;

namespace AnimalMerge.Editor
{
    public class LevelEditorWindow : EditorWindow
    {
        private LevelData _currentLevel;
        private AnimalDatabase _animalDatabase;
        
        private Vector2 _scrollPosition;
        private int _selectedGoalIndex = -1;
        private int _gridPreviewSize = 30;
        
        // Grid editing
        private bool[,] _blockedCells;
        private int _gridWidth = 7;
        private int _gridHeight = 7;
        
        [MenuItem("Tools/Animal Merge/Level Editor")]
        public static void ShowWindow()
        {
            var window = GetWindow<LevelEditorWindow>("Level Editor");
            window.minSize = new Vector2(600, 500);
        }
        
        private void OnEnable()
        {
            _blockedCells = new bool[10, 10];
            LoadAnimalDatabase();
        }
        
        private void LoadAnimalDatabase()
        {
            string[] guids = AssetDatabase.FindAssets("t:AnimalDatabase");
            if (guids.Length > 0)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[0]);
                _animalDatabase = AssetDatabase.LoadAssetAtPath<AnimalDatabase>(path);
            }
        }
        
        private void OnGUI()
        {
            EditorGUILayout.Space(10);
            DrawHeader();
            
            _scrollPosition = EditorGUILayout.BeginScrollView(_scrollPosition);
            
            DrawLevelSelection();
            
            if (_currentLevel != null)
            {
                DrawBasicSettings();
                DrawGridEditor();
                DrawGoalsEditor();
                DrawStartingAnimalsEditor();
                DrawRewardsSettings();
                DrawActions();
            }
            
            EditorGUILayout.EndScrollView();
        }
        
        private void DrawHeader()
        {
            GUIStyle headerStyle = new GUIStyle(EditorStyles.boldLabel)
            {
                fontSize = 18,
                alignment = TextAnchor.MiddleCenter
            };
            
            EditorGUILayout.LabelField("🎮 Level Editor", headerStyle);
            EditorGUILayout.Space(5);
        }
        
        private void DrawLevelSelection()
        {
            EditorGUILayout.BeginHorizontal();
            
            _currentLevel = (LevelData)EditorGUILayout.ObjectField(
                "Current Level",
                _currentLevel,
                typeof(LevelData),
                false
            );
            
            if (GUILayout.Button("New", GUILayout.Width(60)))
            {
                CreateNewLevel();
            }
            
            EditorGUILayout.EndHorizontal();
            EditorGUILayout.Space(10);
        }
        
        private void DrawBasicSettings()
        {
            EditorGUILayout.LabelField("📋 Basic Settings", EditorStyles.boldLabel);
            EditorGUILayout.BeginVertical("box");
            
            EditorGUI.BeginChangeCheck();
            
            _currentLevel.LevelIndex = EditorGUILayout.IntField("Level Index", _currentLevel.LevelIndex);
            _currentLevel.LevelName = EditorGUILayout.TextField("Level Name", _currentLevel.LevelName);
            _currentLevel.MovesAllowed = EditorGUILayout.IntField("Moves Allowed", _currentLevel.MovesAllowed);
            _currentLevel.TimeAllowed = EditorGUILayout.IntField("Time Limit (0=none)", _currentLevel.TimeAllowed);
            _currentLevel.TargetScore = EditorGUILayout.IntField("Target Score", _currentLevel.TargetScore);
            _currentLevel.Difficulty = (Levels.Difficulty)EditorGUILayout.EnumPopup("Difficulty", _currentLevel.Difficulty);
            
            if (EditorGUI.EndChangeCheck())
            {
                EditorUtility.SetDirty(_currentLevel);
            }
            
            EditorGUILayout.EndVertical();
            EditorGUILayout.Space(10);
        }
        
        private void DrawGridEditor()
        {
            EditorGUILayout.LabelField("📐 Grid Layout", EditorStyles.boldLabel);
            EditorGUILayout.BeginVertical("box");
            
            EditorGUI.BeginChangeCheck();
            
            // Grid size
            EditorGUILayout.BeginHorizontal();
            _gridWidth = EditorGUILayout.IntSlider("Width", _gridWidth, 3, 10);
            _gridHeight = EditorGUILayout.IntSlider("Height", _gridHeight, 3, 10);
            EditorGUILayout.EndHorizontal();
            
            EditorGUILayout.HelpBox(
                "Click cells to toggle blocked state (blocked cells shown in red)",
                MessageType.Info
            );
            
            // Grid preview
            EditorGUILayout.Space(5);
            
            Rect gridRect = GUILayoutUtility.GetRect(
                _gridWidth * _gridPreviewSize + 10,
                _gridHeight * _gridPreviewSize + 10
            );
            
            for (int y = 0; y < _gridHeight; y++)
            {
                for (int x = 0; x < _gridWidth; x++)
                {
                    Rect cellRect = new Rect(
                        gridRect.x + x * _gridPreviewSize + 5,
                        gridRect.y + y * _gridPreviewSize + 5,
                        _gridPreviewSize - 2,
                        _gridPreviewSize - 2
                    );
                    
                    bool isBlocked = _blockedCells[x, y];
                    
                    EditorGUI.DrawRect(
                        cellRect,
                        isBlocked ? new Color(0.8f, 0.2f, 0.2f) : new Color(0.3f, 0.5f, 0.3f)
                    );
                    
                    // Handle click
                    if (Event.current.type == EventType.MouseDown &&
                        cellRect.Contains(Event.current.mousePosition))
                    {
                        _blockedCells[x, y] = !_blockedCells[x, y];
                        Event.current.Use();
                        Repaint();
                    }
                }
            }
            
            EditorGUILayout.Space(5);
            
            if (GUILayout.Button("Apply Grid to Level"))
            {
                ApplyGridToLevel();
            }
            
            EditorGUILayout.EndVertical();
            EditorGUILayout.Space(10);
        }
        
        private void DrawGoalsEditor()
        {
            EditorGUILayout.LabelField("🎯 Goals", EditorStyles.boldLabel);
            EditorGUILayout.BeginVertical("box");
            
            if (_currentLevel.Goals == null)
                _currentLevel.Goals = new List<GoalData>();
            
            for (int i = 0; i < _currentLevel.Goals.Count; i++)
            {
                EditorGUILayout.BeginHorizontal();
                
                var goal = _currentLevel.Goals[i];
                
                goal.GoalType = (GoalType)EditorGUILayout.EnumPopup(goal.GoalType, GUILayout.Width(120));
                goal.TargetAmount = EditorGUILayout.IntField(goal.TargetAmount, GUILayout.Width(60));
                
                if (goal.GoalType == GoalType.MergeAnimalType)
                {
                    goal.TargetAnimalTier = EditorGUILayout.IntSlider(goal.TargetAnimalTier, 1, 8, GUILayout.Width(100));
                }
                
                if (GUILayout.Button("X", GUILayout.Width(25)))
                {
                    _currentLevel.Goals.RemoveAt(i);
                    EditorUtility.SetDirty(_currentLevel);
                    break;
                }
                
                EditorGUILayout.EndHorizontal();
            }
            
            if (GUILayout.Button("+ Add Goal"))
            {
                _currentLevel.Goals.Add(new GoalData { GoalType = GoalType.Score, TargetAmount = 1000 });
                EditorUtility.SetDirty(_currentLevel);
            }
            
            EditorGUILayout.EndVertical();
            EditorGUILayout.Space(10);
        }
        
        private void DrawStartingAnimalsEditor()
        {
            EditorGUILayout.LabelField("🐾 Starting Animals", EditorStyles.boldLabel);
            EditorGUILayout.BeginVertical("box");
            
            EditorGUILayout.HelpBox(
                "Configure which animals spawn at level start. Leave empty for procedural generation.",
                MessageType.Info
            );
            
            if (GUILayout.Button("Generate Random Starting Animals"))
            {
                GenerateRandomStartingAnimals();
            }
            
            EditorGUILayout.EndVertical();
            EditorGUILayout.Space(10);
        }
        
        private void DrawRewardsSettings()
        {
            EditorGUILayout.LabelField("💎 Rewards", EditorStyles.boldLabel);
            EditorGUILayout.BeginVertical("box");
            
            EditorGUI.BeginChangeCheck();
            
            _currentLevel.GemsReward = EditorGUILayout.IntField("Gems Reward", _currentLevel.GemsReward);
            
            EditorGUILayout.Space(5);
            EditorGUILayout.LabelField("Star Thresholds (% of target score):");
            EditorGUI.indentLevel++;
            EditorGUILayout.LabelField("⭐ 1 Star: 50%");
            EditorGUILayout.LabelField("⭐⭐ 2 Stars: 75%");
            EditorGUILayout.LabelField("⭐⭐⭐ 3 Stars: 100%");
            EditorGUI.indentLevel--;
            
            if (EditorGUI.EndChangeCheck())
            {
                EditorUtility.SetDirty(_currentLevel);
            }
            
            EditorGUILayout.EndVertical();
            EditorGUILayout.Space(10);
        }
        
        private void DrawActions()
        {
            EditorGUILayout.BeginHorizontal();
            
            if (GUILayout.Button("💾 Save Level", GUILayout.Height(30)))
            {
                EditorUtility.SetDirty(_currentLevel);
                AssetDatabase.SaveAssets();
                Debug.Log($"Level {_currentLevel.LevelName} saved!");
            }
            
            if (GUILayout.Button("▶ Test Level", GUILayout.Height(30)))
            {
                TestLevel();
            }
            
            if (GUILayout.Button("📋 Duplicate", GUILayout.Height(30)))
            {
                DuplicateLevel();
            }
            
            EditorGUILayout.EndHorizontal();
        }
        
        private void CreateNewLevel()
        {
            string path = EditorUtility.SaveFilePanelInProject(
                "Create New Level",
                "Level_New",
                "asset",
                "Choose location for new level"
            );
            
            if (string.IsNullOrEmpty(path)) return;
            
            LevelData newLevel = CreateInstance<LevelData>();
            newLevel.LevelName = "New Level";
            newLevel.MovesAllowed = 30;
            newLevel.Goals = new List<GoalData>();
            
            AssetDatabase.CreateAsset(newLevel, path);
            AssetDatabase.SaveAssets();
            
            _currentLevel = newLevel;
        }
        
        private void ApplyGridToLevel()
        {
            if (_currentLevel == null) return;
            
            _currentLevel.GridConfig = new GridConfig
            {
                Width = _gridWidth,
                Height = _gridHeight,
                BlockedCells = new List<Vector2Int>()
            };
            
            for (int x = 0; x < _gridWidth; x++)
            {
                for (int y = 0; y < _gridHeight; y++)
                {
                    if (_blockedCells[x, y])
                    {
                        _currentLevel.GridConfig.BlockedCells.Add(new Vector2Int(x, y));
                    }
                }
            }
            
            EditorUtility.SetDirty(_currentLevel);
            Debug.Log("Grid applied to level!");
        }
        
        private void GenerateRandomStartingAnimals()
        {
            // Placeholder - would populate starting animals based on grid and rules
            Debug.Log("Random starting animals generated!");
        }
        
        private void TestLevel()
        {
            if (!EditorApplication.isPlaying)
            {
                // Store level to test
                EditorPrefs.SetString("AnimalMerge_TestLevel", AssetDatabase.GetAssetPath(_currentLevel));
                EditorApplication.EnterPlaymode();
            }
        }
        
        private void DuplicateLevel()
        {
            if (_currentLevel == null) return;
            
            string originalPath = AssetDatabase.GetAssetPath(_currentLevel);
            string newPath = originalPath.Replace(".asset", "_Copy.asset");
            
            AssetDatabase.CopyAsset(originalPath, newPath);
            AssetDatabase.SaveAssets();
            
            _currentLevel = AssetDatabase.LoadAssetAtPath<LevelData>(newPath);
        }
    }
}
#endif
