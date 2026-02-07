// ============================================================================
// ANIMAL MERGE: CAMERA CONTROLLER
// Dynamic camera effects - shake, zoom, drift
// AAA-Quality Production Code
// ============================================================================

using System.Collections;
using UnityEngine;
using AnimalMerge.Core;
using DG.Tweening;

namespace AnimalMerge.Merge
{
    /// <summary>
    /// Controls camera effects for gameplay feedback.
    /// Implements GDD Section 9.3 camera behaviors.
    /// </summary>
    public class CameraController : MonoBehaviour
    {
        #region Singleton
        
        private static CameraController _instance;
        public static CameraController Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<CameraController>();
                }
                return _instance;
            }
        }
        
        #endregion
        
        #region Components
        
        [Header("Camera")]
        [SerializeField] private Camera _camera;
        
        #endregion
        
        #region Settings
        
        [Header("Idle Drift")]
        [SerializeField] private bool _enableIdleDrift = true;
        [SerializeField] private float _driftAmount = 0.5f;
        [SerializeField] private float _driftDuration = 30f;
        
        [Header("Shake")]
        [SerializeField] private float _maxShakeIntensity = 0.3f;
        [SerializeField] private float _shakeFrequency = 25f;
        
        [Header("Zoom")]
        [SerializeField] private float _defaultOrthographicSize = 5f;
        [SerializeField] private float _minOrthographicSize = 4f;
        [SerializeField] private float _maxOrthographicSize = 6f;
        
        #endregion
        
        #region State
        
        private Vector3 _originalPosition;
        private float _originalOrthographicSize;
        private Tweener _driftTween;
        private Tweener _zoomTween;
        private Coroutine _shakeCoroutine;
        private bool _isShaking;
        
        #endregion
        
        #region Unity Lifecycle
        
        private void Awake()
        {
            _instance = this;
            
            if (_camera == null)
            {
                _camera = Camera.main;
            }
            
            if (_camera != null)
            {
                _originalPosition = _camera.transform.position;
                _originalOrthographicSize = _camera.orthographicSize;
                _defaultOrthographicSize = _originalOrthographicSize;
            }
        }
        
        private void Start()
        {
            if (_enableIdleDrift)
            {
                StartIdleDrift();
            }
        }
        
        private void OnDisable()
        {
            StopAllEffects();
        }
        
        #endregion
        
        #region Idle Drift
        
        /// <summary>
        /// Starts subtle idle camera drift.
        /// </summary>
        public void StartIdleDrift()
        {
            if (_camera == null) return;
            
            StopIdleDrift();
            
            Vector3 startPos = _originalPosition;
            Vector3 endPos = _originalPosition + new Vector3(
                _driftAmount * 0.5f * (Random.value > 0.5f ? 1 : -1),
                _driftAmount * 0.3f * (Random.value > 0.5f ? 1 : -1),
                0f
            );
            
            _driftTween = _camera.transform.DOMove(endPos, _driftDuration)
                .SetEase(Ease.InOutSine)
                .SetLoops(-1, LoopType.Yoyo)
                .SetAutoKill(false);
        }
        
        /// <summary>
        /// Stops idle drift.
        /// </summary>
        public void StopIdleDrift()
        {
            _driftTween?.Kill();
            _driftTween = null;
        }
        
        #endregion
        
        #region Shake
        
        /// <summary>
        /// Triggers camera shake.
        /// </summary>
        public void Shake(float intensity = 1f, float duration = -1f)
        {
            if (_camera == null) return;
            
            if (duration < 0)
            {
                duration = Constants.CAMERA_SHAKE_DURATION;
            }
            
            intensity = Mathf.Clamp01(intensity) * _maxShakeIntensity;
            
            if (_shakeCoroutine != null)
            {
                StopCoroutine(_shakeCoroutine);
            }
            
            _shakeCoroutine = StartCoroutine(ShakeRoutine(intensity, duration));
        }
        
        /// <summary>
        /// Shake coroutine using Perlin noise.
        /// </summary>
        private IEnumerator ShakeRoutine(float intensity, float duration)
        {
            _isShaking = true;
            
            // Pause drift during shake
            bool wasDrifting = _driftTween != null && _driftTween.IsPlaying();
            if (wasDrifting)
            {
                _driftTween.Pause();
            }
            
            float elapsed = 0f;
            float seed = Random.Range(0f, 100f);
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                
                // Decay intensity over time
                float currentIntensity = intensity * (1f - t);
                
                // Perlin noise for smooth randomness
                float noiseX = Mathf.PerlinNoise(seed, Time.time * _shakeFrequency) * 2f - 1f;
                float noiseY = Mathf.PerlinNoise(seed + 1f, Time.time * _shakeFrequency) * 2f - 1f;
                
                Vector3 shakeOffset = new Vector3(noiseX, noiseY, 0f) * currentIntensity;
                _camera.transform.position = _originalPosition + shakeOffset;
                
                yield return null;
            }
            
            // Return to original position
            _camera.transform.position = _originalPosition;
            
            _isShaking = false;
            _shakeCoroutine = null;
            
            // Resume drift
            if (wasDrifting && _enableIdleDrift)
            {
                _driftTween?.Play();
            }
        }
        
        /// <summary>
        /// Stops any active shake.
        /// </summary>
        public void StopShake()
        {
            if (_shakeCoroutine != null)
            {
                StopCoroutine(_shakeCoroutine);
                _shakeCoroutine = null;
            }
            
            if (_camera != null)
            {
                _camera.transform.position = _originalPosition;
            }
            
            _isShaking = false;
        }
        
        #endregion
        
        #region Zoom
        
        /// <summary>
        /// Zooms the camera to a specific scale.
        /// </summary>
        public void ZoomTo(float scale, float duration = -1f)
        {
            if (_camera == null || !_camera.orthographic) return;
            
            if (duration < 0)
            {
                duration = Constants.CAMERA_ZOOM_DURATION;
            }
            
            // Scale is relative: 1.0 = normal, 1.05 = zoomed in
            float targetSize = _defaultOrthographicSize / scale;
            targetSize = Mathf.Clamp(targetSize, _minOrthographicSize, _maxOrthographicSize);
            
            _zoomTween?.Kill();
            _zoomTween = DOTween.To(
                () => _camera.orthographicSize,
                x => _camera.orthographicSize = x,
                targetSize,
                duration
            ).SetEase(Ease.OutQuad);
        }
        
        /// <summary>
        /// Zooms in (for rare merges).
        /// </summary>
        public void ZoomIn(float amount = 0.05f, float duration = 0.3f)
        {
            ZoomTo(1f + amount, duration);
        }
        
        /// <summary>
        /// Resets zoom to default.
        /// </summary>
        public void ResetZoom(float duration = 0.2f)
        {
            ZoomTo(1f, duration);
        }
        
        /// <summary>
        /// Instantly sets zoom.
        /// </summary>
        public void SetZoomImmediate(float scale)
        {
            if (_camera == null || !_camera.orthographic) return;
            
            _zoomTween?.Kill();
            _camera.orthographicSize = _defaultOrthographicSize / scale;
        }
        
        #endregion
        
        #region Focus
        
        /// <summary>
        /// Focuses camera on a world position.
        /// </summary>
        public void FocusOn(Vector3 worldPosition, float duration = 0.5f)
        {
            if (_camera == null) return;
            
            // Pause drift
            _driftTween?.Pause();
            
            Vector3 targetPos = new Vector3(worldPosition.x, worldPosition.y, _originalPosition.z);
            
            _camera.transform.DOMove(targetPos, duration)
                .SetEase(Ease.OutQuad);
        }
        
        /// <summary>
        /// Returns camera to original position.
        /// </summary>
        public void ResetPosition(float duration = 0.3f)
        {
            if (_camera == null) return;
            
            _camera.transform.DOMove(_originalPosition, duration)
                .SetEase(Ease.OutQuad)
                .OnComplete(() => {
                    if (_enableIdleDrift)
                    {
                        _driftTween?.Play();
                    }
                });
        }
        
        #endregion
        
        #region Utility
        
        /// <summary>
        /// Stops all camera effects.
        /// </summary>
        public void StopAllEffects()
        {
            StopIdleDrift();
            StopShake();
            _zoomTween?.Kill();
            
            if (_camera != null)
            {
                _camera.transform.position = _originalPosition;
                _camera.orthographicSize = _defaultOrthographicSize;
            }
        }
        
        /// <summary>
        /// Sets the camera reference.
        /// </summary>
        public void SetCamera(Camera cam)
        {
            _camera = cam;
            
            if (_camera != null)
            {
                _originalPosition = _camera.transform.position;
                _originalOrthographicSize = _camera.orthographicSize;
            }
        }
        
        #endregion
    }
}
