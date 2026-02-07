// ============================================================================
// ANIMAL MERGE: EDITOR - ANIMAL DATABASE INSPECTOR
// Custom editor for managing animal collection
// ============================================================================

#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using AnimalMerge.Merge;

namespace AnimalMerge.Editor
{
    [CustomEditor(typeof(AnimalDatabase))]
    public class AnimalDatabaseEditor : UnityEditor.Editor
    {
        private AnimalDatabase _database;
        private Vector2 _scrollPosition;
        private int _selectedAnimalIndex = -1;
        private bool _showStatistics = true;
        private bool _showAnimalList = true;
        private string _searchFilter = "";
        
        private GUIStyle _headerStyle;
        private GUIStyle _boxStyle;
        
        private void OnEnable()
        {
            _database = (AnimalDatabase)target;
        }
        
        public override void OnInspectorGUI()
        {
            InitializeStyles();
            
            serializedObject.Update();
            
            DrawHeader();
            DrawStatistics();
            DrawToolbar();
            DrawAnimalList();
            DrawSelectedAnimalDetails();
            
            serializedObject.ApplyModifiedProperties();
        }
        
        private void InitializeStyles()
        {
            if (_headerStyle == null)
            {
                _headerStyle = new GUIStyle(EditorStyles.boldLabel)
                {
                    fontSize = 16,
                    alignment = TextAnchor.MiddleCenter
                };
            }
            
            if (_boxStyle == null)
            {
                _boxStyle = new GUIStyle("box")
                {
                    padding = new RectOffset(10, 10, 10, 10)
                };
            }
        }
        
        private void DrawHeader()
        {
            EditorGUILayout.Space(10);
            EditorGUILayout.LabelField("🐾 Animal Database", _headerStyle);
            EditorGUILayout.Space(5);
            
            EditorGUILayout.HelpBox(
                "Manage all animal definitions. Each animal has tiers, sprites, and stats.",
                MessageType.Info
            );
            EditorGUILayout.Space(10);
        }
        
        private void DrawStatistics()
        {
            _showStatistics = EditorGUILayout.Foldout(_showStatistics, "📊 Statistics", true);
            
            if (_showStatistics)
            {
                EditorGUILayout.BeginVertical(_boxStyle);
                
                var animals = _database?.AllAnimals;
                int total = animals?.Count ?? 0;
                
                EditorGUILayout.LabelField($"Total Animals: {total}");
                
                if (animals != null && total > 0)
                {
                    // Count by rarity
                    int common = 0, rare = 0, epic = 0, legendary = 0;
                    foreach (var animal in animals)
                    {
                        if (animal == null) continue;
                        switch (animal.Rarity)
                        {
                            case AnimalRarity.Common: common++; break;
                            case AnimalRarity.Rare: rare++; break;
                            case AnimalRarity.Epic: epic++; break;
                            case AnimalRarity.Legendary: legendary++; break;
                        }
                    }
                    
                    EditorGUILayout.Space(5);
                    EditorGUILayout.LabelField("By Rarity:");
                    EditorGUI.indentLevel++;
                    EditorGUILayout.LabelField($"Common: {common}");
                    EditorGUILayout.LabelField($"Rare: {rare}");
                    EditorGUILayout.LabelField($"Epic: {epic}");
                    EditorGUILayout.LabelField($"Legendary: {legendary}");
                    EditorGUI.indentLevel--;
                }
                
                EditorGUILayout.EndVertical();
            }
        }
        
        private void DrawToolbar()
        {
            EditorGUILayout.Space(10);
            EditorGUILayout.BeginHorizontal();
            
            // Search
            EditorGUILayout.LabelField("🔍", GUILayout.Width(20));
            _searchFilter = EditorGUILayout.TextField(_searchFilter);
            
            // Add button
            if (GUILayout.Button("+ Add Animal", GUILayout.Width(100)))
            {
                CreateNewAnimal();
            }
            
            EditorGUILayout.EndHorizontal();
            EditorGUILayout.Space(5);
        }
        
        private void DrawAnimalList()
        {
            _showAnimalList = EditorGUILayout.Foldout(_showAnimalList, "🐾 Animals", true);
            
            if (!_showAnimalList) return;
            
            var animals = _database?.AllAnimals;
            if (animals == null) return;
            
            _scrollPosition = EditorGUILayout.BeginScrollView(
                _scrollPosition, 
                GUILayout.Height(300)
            );
            
            for (int i = 0; i < animals.Count; i++)
            {
                var animal = animals[i];
                if (animal == null) continue;
                
                // Filter
                if (!string.IsNullOrEmpty(_searchFilter) &&
                    !animal.AnimalName.ToLower().Contains(_searchFilter.ToLower()))
                {
                    continue;
                }
                
                DrawAnimalRow(i, animal);
            }
            
            EditorGUILayout.EndScrollView();
        }
        
        private void DrawAnimalRow(int index, AnimalData animal)
        {
            bool isSelected = index == _selectedAnimalIndex;
            GUI.backgroundColor = isSelected ? Color.cyan : Color.white;
            
            EditorGUILayout.BeginHorizontal("box");
            GUI.backgroundColor = Color.white;
            
            // Thumbnail
            if (animal.Sprite != null)
            {
                GUILayout.Label(
                    AssetPreview.GetAssetPreview(animal.Sprite),
                    GUILayout.Width(40),
                    GUILayout.Height(40)
                );
            }
            else
            {
                GUILayout.Box("?", GUILayout.Width(40), GUILayout.Height(40));
            }
            
            // Info
            EditorGUILayout.BeginVertical();
            EditorGUILayout.LabelField(animal.AnimalName, EditorStyles.boldLabel);
            EditorGUILayout.LabelField(
                $"Tier {animal.Tier} | {animal.Rarity}",
                EditorStyles.miniLabel
            );
            EditorGUILayout.EndVertical();
            
            // Select button
            if (GUILayout.Button("Edit", GUILayout.Width(50)))
            {
                _selectedAnimalIndex = index;
                Selection.activeObject = animal;
            }
            
            // Remove button
            GUI.backgroundColor = Color.red;
            if (GUILayout.Button("X", GUILayout.Width(25)))
            {
                if (EditorUtility.DisplayDialog(
                    "Remove Animal",
                    $"Remove {animal.AnimalName} from database?",
                    "Yes", "No"))
                {
                    RemoveAnimal(index);
                }
            }
            GUI.backgroundColor = Color.white;
            
            EditorGUILayout.EndHorizontal();
        }
        
        private void DrawSelectedAnimalDetails()
        {
            if (_selectedAnimalIndex < 0) return;
            
            var animals = _database?.AllAnimals;
            if (animals == null || _selectedAnimalIndex >= animals.Count) return;
            
            var animal = animals[_selectedAnimalIndex];
            if (animal == null) return;
            
            EditorGUILayout.Space(15);
            EditorGUILayout.LabelField("Selected Animal Details", EditorStyles.boldLabel);
            
            EditorGUILayout.BeginVertical(_boxStyle);
            
            // Quick edit fields
            EditorGUI.BeginChangeCheck();
            
            string newName = EditorGUILayout.TextField("Name", animal.AnimalName);
            int newTier = EditorGUILayout.IntSlider("Tier", animal.Tier, 1, 8);
            AnimalRarity newRarity = (AnimalRarity)EditorGUILayout.EnumPopup("Rarity", animal.Rarity);
            
            if (EditorGUI.EndChangeCheck())
            {
                Undo.RecordObject(animal, "Edit Animal");
                animal.AnimalName = newName;
                animal.Tier = newTier;
                animal.Rarity = newRarity;
                EditorUtility.SetDirty(animal);
            }
            
            EditorGUILayout.Space(5);
            
            if (GUILayout.Button("Open Full Inspector"))
            {
                Selection.activeObject = animal;
            }
            
            EditorGUILayout.EndVertical();
        }
        
        private void CreateNewAnimal()
        {
            string path = EditorUtility.SaveFilePanelInProject(
                "Create New Animal",
                "Animal_New",
                "asset",
                "Choose location for new animal asset"
            );
            
            if (string.IsNullOrEmpty(path)) return;
            
            AnimalData newAnimal = CreateInstance<AnimalData>();
            newAnimal.AnimalName = "New Animal";
            newAnimal.AnimalID = System.Guid.NewGuid().GetHashCode();
            
            AssetDatabase.CreateAsset(newAnimal, path);
            AssetDatabase.SaveAssets();
            
            // Add to database
            serializedObject.Update();
            var listProp = serializedObject.FindProperty("_allAnimals");
            listProp.arraySize++;
            listProp.GetArrayElementAtIndex(listProp.arraySize - 1).objectReferenceValue = newAnimal;
            serializedObject.ApplyModifiedProperties();
            
            Selection.activeObject = newAnimal;
        }
        
        private void RemoveAnimal(int index)
        {
            serializedObject.Update();
            var listProp = serializedObject.FindProperty("_allAnimals");
            listProp.DeleteArrayElementAtIndex(index);
            serializedObject.ApplyModifiedProperties();
            
            _selectedAnimalIndex = -1;
        }
    }
}
#endif
