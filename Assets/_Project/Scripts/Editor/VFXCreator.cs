// ============================================================================
// ANIMAL MERGE: VFX CREATOR (EDITOR TOOL)
// Automates creation of VFX prefabs for the project
// ============================================================================

using UnityEngine;
using UnityEditor;
using System.IO;
using AnimalMerge.Merge;

namespace AnimalMerge.Editor
{
    public class VFXCreator : EditorWindow
    {
        [MenuItem("Tools/Animal Merge/Create VFX Prefabs")]
        public static void CreateVFXPrefabs()
        {
            string path = "Assets/_Project/Prefabs/VFX";
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
                AssetDatabase.Refresh();
            }

            // Create specific prefabs required by MergeVFXController
            CreateMergeExplosion(path);
            CreateAnticipationSparkles(path);
            CreateSpawnGlow(path);
            CreateShockwaveRing(path);
            CreateSpotlight(path);
            CreateConfetti(path);
            
            AssetDatabase.Refresh();
            
            // Try to auto-assign to controller
            AssignToController(path);
            
            Debug.Log($"[VFXCreator] VFX Prefabs created in {path}");
        }

        private static void AssignToController(string basePath)
        {
            var controller = GameObject.FindObjectOfType<MergeVFXController>();
            if (controller == null)
            {
                Debug.LogWarning("[VFXCreator] MergeVFXController not found in active scene. Prefabs created but not assigned.");
                return;
            }

            SerializedObject so = new SerializedObject(controller);
            
            AssignField(so, "_mergeExplosionPrefab", basePath, "MergeExplosion.prefab", true);
            AssignField(so, "_anticipationSparklesPrefab", basePath, "AnticipationSparkles.prefab", true);
            AssignField(so, "_spawnGlowPrefab", basePath, "SpawnGlow.prefab", true);
            AssignField(so, "_shockwaveRingPrefab", basePath, "ShockwaveRing.prefab", true);
            AssignField(so, "_spotlightPrefab", basePath, "Spotlight.prefab", false); // GameObject field
            AssignField(so, "_confettiPrefab", basePath, "Confetti.prefab", true);
            
            if (so.ApplyModifiedProperties())
            {
                Debug.Log($"[VFXCreator] Successfully assigned prefabs to {controller.name}");
            }
        }

        private static void AssignField(SerializedObject so, string fieldName, string basePath, string filename, bool needsComponent)
        {
             var prop = so.FindProperty(fieldName);
             if (prop != null)
             {
                 string assetPath = Path.Combine(basePath, filename);
                 GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
                 if (prefab != null)
                 {
                     if (needsComponent)
                     {
                         var component = prefab.GetComponent<ParticleSystem>();
                         if (component != null)
                             prop.objectReferenceValue = component;
                         else
                             Debug.LogWarning($"[VFXCreator] {filename} missing ParticleSystem component");
                     }
                     else
                     {
                         prop.objectReferenceValue = prefab;
                     }
                 }
                 else
                 {
                     Debug.LogWarning($"[VFXCreator] Could not load asset at {assetPath}");
                 }
             }
        }

        private static void CreateMergeExplosion(string basePath)
        {
            GameObject go = new GameObject("MergeExplosion");
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.duration = 1.0f;
            main.startLifetime = 0.5f;
            main.startSpeed = 10.0f;
            main.startSize = 0.2f;
            main.startColor = Color.white;
            main.stopAction = ParticleSystemStopAction.Destroy;
            
            var emission = ps.emission;
            emission.rateOverTime = 0;
            // Burst will be set by controller, but add a default one
            emission.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0.0f, 30) });
            
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.1f;
            
            var renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.material = GetDefaultParticleMaterial();
            
            SavePrefab(go, Path.Combine(basePath, "MergeExplosion.prefab"));
        }

        private static void CreateAnticipationSparkles(string basePath)
        {
            GameObject go = new GameObject("AnticipationSparkles");
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.loop = true;
            main.startLifetime = 1.0f;
            main.startSpeed = 0.5f;
            main.startSize = 0.1f;
            main.startColor = new Color(1f, 0.9f, 0.4f); // Light Gold
            
            var emission = ps.emission;
            emission.rateOverTime = 20;
            
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.8f;
            
            var vel = ps.velocityOverLifetime;
            vel.enabled = true;
            vel.orbitalZ = 5.0f; // Orbit effect
            
            var renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.material = GetDefaultParticleMaterial();
            
            SavePrefab(go, Path.Combine(basePath, "AnticipationSparkles.prefab"));
        }

        private static void CreateSpawnGlow(string basePath)
        {
            GameObject go = new GameObject("SpawnGlow");
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.duration = 1.0f;
            main.startLifetime = 0.8f;
            main.startSpeed = 0f;
            main.startSize = 2.0f;
            main.startColor = Color.white;
            main.stopAction = ParticleSystemStopAction.Destroy;
            
            var emission = ps.emission;
            emission.rateOverTime = 0;
            emission.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0.0f, 1) });
            
            var colorLife = ps.colorOverLifetime;
            colorLife.enabled = true;
            Gradient grad = new Gradient();
            grad.SetKeys(
                new GradientColorKey[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new GradientAlphaKey[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(0.5f, 0.5f), new GradientAlphaKey(0f, 1f) }
            );
            colorLife.color = grad;
            
            var renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.material = GetDefaultParticleMaterial();
            
            SavePrefab(go, Path.Combine(basePath, "SpawnGlow.prefab"));
        }

        private static void CreateShockwaveRing(string basePath)
        {
            GameObject go = new GameObject("ShockwaveRing");
            // Uses simple sprite renderer instead of particles for ring usually, but let's make a particle version
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.startLifetime = 0.5f;
            main.startSpeed = 0f;
            main.startSize = 0.5f;
            main.stopAction = ParticleSystemStopAction.Destroy;
            
            var sizeLife = ps.sizeOverLifetime;
            sizeLife.enabled = true;
            AnimationCurve curve = new AnimationCurve();
            curve.AddKey(0f, 0f);
            curve.AddKey(1f, 5f); // Grow to 5x size
            sizeLife.size = new ParticleSystem.MinMaxCurve(1f, curve);
            
            var emission = ps.emission;
            emission.rateOverTime = 0;
            emission.SetBurst(0, new ParticleSystem.Burst(0f, 1));
            
            var renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.material = GetDefaultParticleMaterial();
            
            SavePrefab(go, Path.Combine(basePath, "ShockwaveRing.prefab"));
        }

        private static void CreateSpotlight(string basePath)
        {
            GameObject go = new GameObject("Spotlight");
            // Use a light + volumetric-ish particle
            var light = go.AddComponent<Light>();
            light.type = LightType.Spot;
            light.intensity = 5.0f;
            light.spotAngle = 45f;
            light.color = Color.yellow;
            
            SavePrefab(go, Path.Combine(basePath, "Spotlight.prefab"));
        }

        private static void CreateConfetti(string basePath)
        {
            GameObject go = new GameObject("Confetti");
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.startLifetime = 2.0f;
            main.startSpeed = 5.0f;
            main.startSize = 0.15f;
            main.gravityModifier = 1.0f;
            main.stopAction = ParticleSystemStopAction.Destroy;
            
            var emission = ps.emission;
            emission.rateOverTime = 0;
            emission.SetBurst(0, new ParticleSystem.Burst(0f, 100));
            
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 45f;
            
            // Random rotation
            var rot = ps.rotationOverLifetime;
            rot.enabled = true;
            rot.z = 180f;
            
            var renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.material = GetDefaultParticleMaterial();
            
            SavePrefab(go, Path.Combine(basePath, "Confetti.prefab"));
        }

        private static Material GetDefaultParticleMaterial()
        {
            // Try to find default particle material
            Material mat = AssetDatabase.GetBuiltinExtraResource<Material>("Default-Particle.mat");
            if (mat == null)
            {
               // Create a simple one if needed, or null (purple)
               mat = new Material(Shader.Find("Particles/Standard Unlit")); 
            }
            return mat;
        }

        private static void SavePrefab(GameObject go, string fullPath)
        {
            PrefabUtility.SaveAsPrefabAsset(go, fullPath);
            GameObject.DestroyImmediate(go);
        }
    }
}
