// ============================================================================
// ANIMAL MERGE: MERGE VFX CONTROLLER
// Visual feedback system for merge operations
// AAA-Quality Production Code - THE JUICE
// ============================================================================

using System.Collections;
using UnityEngine;
using AnimalMerge.Core;
using DG.Tweening;

namespace AnimalMerge.Merge
{
    /// <summary>
    /// Controls all visual effects for merge operations.
    /// Implements the complete VFX sequence from GDD Section 3.2.
    /// </summary>
    public class MergeVFXController : MonoBehaviour
    {
        #region Singleton
        
        private static MergeVFXController _instance;
        public static MergeVFXController Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<MergeVFXController>();
                }
                return _instance;
            }
        }
        
        #endregion
        
        #region VFX Prefabs
        
        [Header("Particle Prefabs")]
        [Tooltip("Golden sparkles for anticipation phase")]
        // MARK: Asset needed - VFX/AnticipationSparkles.prefab
        [SerializeField] private ParticleSystem _anticipationSparklesPrefab;
        
        [Tooltip("Merge explosion particles")]
        // MARK: Asset needed - VFX/MergeExplosion.prefab
        [SerializeField] private ParticleSystem _mergeExplosionPrefab;
        
        [Tooltip("Spawn glow effect")]
        // MARK: Asset needed - VFX/SpawnGlow.prefab
        [SerializeField] private ParticleSystem _spawnGlowPrefab;
        
        [Tooltip("Shockwave ring effect")]
        // MARK: Asset needed - VFX/ShockwaveRing.prefab
        [SerializeField] private ParticleSystem _shockwaveRingPrefab;
        
        [Tooltip("Rare merge spotlight")]
        // MARK: Asset needed - VFX/Spotlight.prefab
        [SerializeField] private GameObject _spotlightPrefab;
        
        [Tooltip("Confetti for celebrations")]
        // MARK: Asset needed - VFX/Confetti.prefab
        [SerializeField] private ParticleSystem _confettiPrefab;
        
        #endregion
        
        #region Settings
        
        [Header("VFX Settings")]
        [SerializeField] private int _anticipationParticleCount = 20;
        [SerializeField] private int _mergeParticleCount = Constants.MERGE_PARTICLE_COUNT;
        [SerializeField] private float _sparkleOrbitRadius = 0.5f;
        [SerializeField] private float _sparkleOrbitSpeed = 5f;
        
        [Header("Colors")]
        [SerializeField] private Color _commonMergeColor = Constants.COLOR_GOLD;
        [SerializeField] private Color _rareMergeColor = Constants.COLOR_PURPLE;
        [SerializeField] private Color _legendaryMergeColor = new Color(1f, 0.84f, 0f); // Rainbow effect handled in shader
        
        [Header("Post Processing")]
        [SerializeField] private Material _fullscreenFlashMaterial;
        [SerializeField] private Material _chromaticAberrationMaterial;
        
        #endregion
        
        #region Internal
        
        private Transform _vfxContainer;
        private Coroutine _flashCoroutine;
        
        #endregion
        
        #region Unity Lifecycle
        
        private void Awake()
        {
            _instance = this;
            
            // Create VFX container
            _vfxContainer = new GameObject("VFX_Container").transform;
            _vfxContainer.SetParent(transform);
        }
        
        #endregion
        
        #region Anticipation VFX
        
        /// <summary>
        /// Plays the pre-merge anticipation VFX.
        /// Golden sparkles orbit the trio of animals.
        /// </summary>
        public void PlayAnticipationVFX(Vector3 position, int animalCount)
        {
            // Spawn orbiting sparkles from pool
            if (_anticipationSparklesPrefab != null)
            {
                var sparkles = SpawnVFX(_anticipationSparklesPrefab.gameObject, position);
                if (sparkles != null)
                {
                    var ps = sparkles.GetComponent<ParticleSystem>();
                    if (ps != null)
                    {
                        // Configure emission based on animal count
                        var emission = ps.emission;
                        emission.rateOverTime = _anticipationParticleCount * animalCount;
                        
                        // Auto-return to pool after duration
                        StartCoroutine(ReturnVFXAfterDelay(sparkles, Constants.MERGE_ANTICIPATION_DURATION + 0.5f));
                    }
                }
            }
            else
            {
                // Fallback: Create simple particle effect
                CreateFallbackSparkles(position, _anticipationParticleCount);
            }
            
            // Grid cell glow
            var gridCell = GridManager.Instance?.GetCellAtWorldPosition(position);
            gridCell?.PlayMergeGlow();
        }
        
        #endregion
        
        #region Merge VFX
        
        /// <summary>
        /// Plays the merge moment VFX.
        /// Particle explosion with tier-scaled intensity.
        /// </summary>
        public void PlayMergeVFX(Vector3 position, int tier, bool isRare)
        {
            // Scale particles based on tier
            int particleCount = _mergeParticleCount + (tier * 10);
            Color mergeColor = GetMergeColor(tier, isRare);
            
            // Main explosion
            if (_mergeExplosionPrefab != null)
            {
                var explosion = SpawnVFX(_mergeExplosionPrefab.gameObject, position);
                if (explosion != null)
                {
                    var ps = explosion.GetComponent<ParticleSystem>();
                    if (ps != null)
                    {
                        // Scale and color
                        var main = ps.main;
                        main.startColor = mergeColor;
                        main.maxParticles = particleCount;
                        
                        // Scale size based on tier
                        main.startSize = 0.1f + (tier * 0.05f);
                        
                        ps.Play();
                        
                        StartCoroutine(ReturnVFXAfterDelay(explosion, ps.main.duration + 0.5f));
                    }
                }
            }
            else
            {
                CreateFallbackExplosion(position, particleCount, mergeColor);
            }
            
            // Shockwave ring
            if (_shockwaveRingPrefab != null)
            {
                var ring = SpawnVFX(_shockwaveRingPrefab.gameObject, position);
                if (ring != null)
                {
                    StartCoroutine(AnimateShockwave(ring, isRare));
                }
            }
            
            // White flash for rare merges
            if (isRare)
            {
                PlayScreenFlash(0.1f);
            }
            
            // Spotlight for legendary
            if (tier >= 7 && _spotlightPrefab != null)
            {
                var spotlight = SpawnVFX(_spotlightPrefab, position);
                if (spotlight != null)
                {
                    StartCoroutine(AnimateSpotlight(spotlight));
                }
            }
        }
        
        /// <summary>
        /// Plays spawn VFX for new animal.
        /// </summary>
        public void PlaySpawnVFX(Vector3 position, AnimalData data)
        {
            if (data == null) return;
            
            Color glowColor = data.GlowColor;
            
            // Spawn glow
            if (_spawnGlowPrefab != null)
            {
                var glow = SpawnVFX(_spawnGlowPrefab.gameObject, position);
                if (glow != null)
                {
                    var ps = glow.GetComponent<ParticleSystem>();
                    if (ps != null)
                    {
                        var main = ps.main;
                        main.startColor = glowColor;
                        ps.Play();
                        
                        StartCoroutine(ReturnVFXAfterDelay(glow, ps.main.duration + 0.5f));
                    }
                }
            }
            
            // Shockwave for spawn
            if (_shockwaveRingPrefab != null && data.Tier >= 4)
            {
                var ring = SpawnVFX(_shockwaveRingPrefab.gameObject, position);
                if (ring != null)
                {
                    StartCoroutine(AnimateShockwave(ring, data.IsRare));
                }
            }
            
            // Chromatic aberration for epic+
            if (data.UsesChromaticAberration)
            {
                PlayChromaticAberration(position);
            }
        }
        
        #endregion
        
        #region Celebration VFX
        
        /// <summary>
        /// Plays confetti celebration (level complete, rare unlock).
        /// </summary>
        public void PlayConfetti(Vector3 position, int intensity = 1)
        {
            if (_confettiPrefab != null)
            {
                var confetti = SpawnVFX(_confettiPrefab.gameObject, position + Vector3.up * 2f);
                if (confetti != null)
                {
                    var ps = confetti.GetComponent<ParticleSystem>();
                    if (ps != null)
                    {
                        // Burst emission
                        var emission = ps.emission;
                        var burst = new ParticleSystem.Burst(0f, 50 * intensity, 100 * intensity);
                        emission.SetBurst(0, burst);
                        
                        ps.Play();
                        
                        StartCoroutine(ReturnVFXAfterDelay(confetti, ps.main.duration + 1f));
                    }
                }
            }
        }
        
        /// <summary>
        /// Plays star rating animation.
        /// </summary>
        public void PlayStarVFX(Vector3 position, int starIndex)
        {
            // Spawn star with scale animation
            // TODO: Implement star prefab spawn
            
            // Sparkle burst
            CreateFallbackSparkles(position, 20 + (starIndex * 10));
        }
        
        #endregion
        
        #region Screen Effects
        
        /// <summary>
        /// Plays a white screen flash.
        /// </summary>
        public void PlayScreenFlash(float duration)
        {
            if (_flashCoroutine != null)
            {
                StopCoroutine(_flashCoroutine);
            }
            
            _flashCoroutine = StartCoroutine(ScreenFlashRoutine(duration));
        }
        
        private IEnumerator ScreenFlashRoutine(float duration)
        {
            // Create flash overlay
            GameObject flashObj = new GameObject("ScreenFlash");
            flashObj.transform.SetParent(_vfxContainer);
            
            var canvas = flashObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 1000;
            
            var image = new GameObject("FlashImage").AddComponent<UnityEngine.UI.Image>();
            image.transform.SetParent(flashObj.transform);
            image.rectTransform.anchorMin = Vector2.zero;
            image.rectTransform.anchorMax = Vector2.one;
            image.rectTransform.sizeDelta = Vector2.zero;
            image.color = Color.white;
            
            // Fade out
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float alpha = 1f - (elapsed / duration);
                image.color = new Color(1f, 1f, 1f, alpha);
                yield return null;
            }
            
            Destroy(flashObj);
            _flashCoroutine = null;
        }
        
        /// <summary>
        /// Plays chromatic aberration effect.
        /// </summary>
        public void PlayChromaticAberration(Vector3 center)
        {
            StartCoroutine(ChromaticAberrationRoutine());
        }
        
        private IEnumerator ChromaticAberrationRoutine()
        {
            // TODO: Implement with post-processing stack or custom shader
            // For now, this is a placeholder
            yield return new WaitForSeconds(Constants.MERGE_CHROMATIC_RESOLVE_TIME);
        }
        
        #endregion
        
        #region Helper Methods
        
        /// <summary>
        /// Spawns a VFX from pool or instantiate.
        /// </summary>
        private GameObject SpawnVFX(GameObject prefab, Vector3 position)
        {
            if (prefab == null) return null;
            
            // Try pool first
            string poolTag = "VFX_" + prefab.name;
            GameObject obj = ObjectPooler.Instance?.Spawn(poolTag, position);
            
            if (obj == null)
            {
                // Instantiate as fallback
                obj = Instantiate(prefab, position, Quaternion.identity, _vfxContainer);
            }
            
            return obj;
        }
        
        /// <summary>
        /// Returns VFX to pool after delay.
        /// </summary>
        private IEnumerator ReturnVFXAfterDelay(GameObject obj, float delay)
        {
            yield return new WaitForSeconds(delay);
            
            if (obj != null)
            {
                ObjectPooler.Instance?.Despawn(obj);
            }
        }
        
        /// <summary>
        /// Gets merge color based on tier and rarity.
        /// </summary>
        private Color GetMergeColor(int tier, bool isRare)
        {
            if (tier >= 7)
            {
                return _legendaryMergeColor;
            }
            else if (isRare)
            {
                return _rareMergeColor;
            }
            else
            {
                return _commonMergeColor;
            }
        }
        
        /// <summary>
        /// Animates a shockwave ring.
        /// </summary>
        private IEnumerator AnimateShockwave(GameObject ringObj, bool isRare)
        {
            Transform ringTransform = ringObj.transform;
            SpriteRenderer sr = ringObj.GetComponent<SpriteRenderer>();
            
            float duration = 0.4f;
            float maxScale = isRare ? 3f : 2f;
            
            ringTransform.localScale = Vector3.zero;
            if (sr != null) sr.color = Color.white;
            
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                
                // Scale out
                float scale = Mathf.Lerp(0f, maxScale, t);
                ringTransform.localScale = new Vector3(scale, scale, 1f);
                
                // Fade out
                if (sr != null)
                {
                    sr.color = new Color(1f, 1f, 1f, 1f - t);
                }
                
                yield return null;
            }
            
            ObjectPooler.Instance?.Despawn(ringObj);
        }
        
        /// <summary>
        /// Animates spotlight effect.
        /// </summary>
        private IEnumerator AnimateSpotlight(GameObject spotlight)
        {
            spotlight.transform.localScale = Vector3.zero;
            
            // Fade in
            spotlight.transform.DOScale(Vector3.one, 0.3f)
                .SetEase(Ease.OutBack);
            
            yield return new WaitForSeconds(1f);
            
            // Fade out
            spotlight.transform.DOScale(Vector3.zero, 0.2f)
                .SetEase(Ease.InBack);
            
            yield return new WaitForSeconds(0.3f);
            
            ObjectPooler.Instance?.Despawn(spotlight);
        }
        
        /// <summary>
        /// Creates fallback sparkles when prefab is missing.
        /// </summary>
        private void CreateFallbackSparkles(Vector3 position, int count)
        {
            // Create simple particle system
            GameObject sparkleObj = new GameObject("FallbackSparkles");
            sparkleObj.transform.position = position;
            sparkleObj.transform.SetParent(_vfxContainer);
            
            var ps = sparkleObj.AddComponent<ParticleSystem>();
            
            var main = ps.main;
            main.duration = 0.5f;
            main.startLifetime = 0.5f;
            main.startSpeed = 2f;
            main.startSize = 0.1f;
            main.startColor = Constants.COLOR_GOLD;
            main.maxParticles = count;
            
            var emission = ps.emission;
            emission.rateOverTime = 0;
            emission.SetBurst(0, new ParticleSystem.Burst(0f, count));
            
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.3f;
            
            var colorOverLifetime = ps.colorOverLifetime;
            colorOverLifetime.enabled = true;
            var gradient = new Gradient();
            gradient.SetKeys(
                new GradientColorKey[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Constants.COLOR_GOLD, 1f) },
                new GradientAlphaKey[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) }
            );
            colorOverLifetime.color = gradient;
            
            ps.Play();
            
            Destroy(sparkleObj, 1f);
        }
        
        /// <summary>
        /// Creates fallback explosion when prefab is missing.
        /// </summary>
        private void CreateFallbackExplosion(Vector3 position, int count, Color color)
        {
            GameObject explosionObj = new GameObject("FallbackExplosion");
            explosionObj.transform.position = position;
            explosionObj.transform.SetParent(_vfxContainer);
            
            var ps = explosionObj.AddComponent<ParticleSystem>();
            
            var main = ps.main;
            main.duration = 0.3f;
            main.startLifetime = 0.5f;
            main.startSpeed = 5f;
            main.startSize = 0.15f;
            main.startColor = color;
            main.maxParticles = count;
            
            var emission = ps.emission;
            emission.rateOverTime = 0;
            emission.SetBurst(0, new ParticleSystem.Burst(0f, count));
            
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.1f;
            
            var sizeOverLifetime = ps.sizeOverLifetime;
            sizeOverLifetime.enabled = true;
            sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, 1f, 1f, 0f));
            
            ps.Play();
            
            Destroy(explosionObj, 1f);
        }
        
        #endregion
    }
}
