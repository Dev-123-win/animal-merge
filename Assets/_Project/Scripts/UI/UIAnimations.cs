// ============================================================================
// ANIMAL MERGE: UI ANIMATIONS
// Reusable UI animation utilities
// AAA-Quality Production Code
// ============================================================================

using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

namespace AnimalMerge.UI
{
    /// <summary>
    /// Static utility class for common UI animations.
    /// </summary>
    public static class UIAnimations
    {
        #region Fade Animations
        
        /// <summary>
        /// Fades an element in.
        /// </summary>
        public static IEnumerator FadeIn(VisualElement element, float duration = 0.3f, Action onComplete = null)
        {
            if (element == null) yield break;
            
            element.style.display = DisplayStyle.Flex;
            element.style.opacity = 0;
            
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                element.style.opacity = elapsed / duration;
                yield return null;
            }
            
            element.style.opacity = 1;
            onComplete?.Invoke();
        }
        
        /// <summary>
        /// Fades an element out.
        /// </summary>
        public static IEnumerator FadeOut(VisualElement element, float duration = 0.3f, Action onComplete = null)
        {
            if (element == null) yield break;
            
            float startOpacity = element.resolvedStyle.opacity;
            
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                element.style.opacity = Mathf.Lerp(startOpacity, 0f, elapsed / duration);
                yield return null;
            }
            
            element.style.opacity = 0;
            element.style.display = DisplayStyle.None;
            onComplete?.Invoke();
        }
        
        #endregion
        
        #region Scale Animations
        
        /// <summary>
        /// Scales an element with bounce effect.
        /// </summary>
        public static IEnumerator ScaleBounce(VisualElement element, float targetScale = 1f, float duration = 0.3f, Action onComplete = null)
        {
            if (element == null) yield break;
            
            float elapsed = 0f;
            float overshoot = targetScale * 1.15f;
            
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = elapsed / duration;
                
                float scale;
                if (t < 0.6f)
                {
                    scale = Mathf.Lerp(0f, overshoot, t / 0.6f);
                }
                else
                {
                    scale = Mathf.Lerp(overshoot, targetScale, (t - 0.6f) / 0.4f);
                }
                
                element.style.scale = new Scale(new Vector3(scale, scale, 1f));
                yield return null;
            }
            
            element.style.scale = new Scale(new Vector3(targetScale, targetScale, 1f));
            onComplete?.Invoke();
        }
        
        /// <summary>
        /// Pulses an element's scale.
        /// </summary>
        public static IEnumerator Pulse(VisualElement element, float intensity = 1.2f, float duration = 0.2f)
        {
            if (element == null) yield break;
            
            float halfDuration = duration / 2f;
            
            // Scale up
            float elapsed = 0f;
            while (elapsed < halfDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float scale = Mathf.Lerp(1f, intensity, elapsed / halfDuration);
                element.style.scale = new Scale(new Vector3(scale, scale, 1f));
                yield return null;
            }
            
            // Scale down
            elapsed = 0f;
            while (elapsed < halfDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float scale = Mathf.Lerp(intensity, 1f, elapsed / halfDuration);
                element.style.scale = new Scale(new Vector3(scale, scale, 1f));
                yield return null;
            }
            
            element.style.scale = new Scale(Vector3.one);
        }
        
        #endregion
        
        #region Slide Animations
        
        /// <summary>
        /// Slides an element from a direction.
        /// </summary>
        public static IEnumerator SlideIn(VisualElement element, SlideDirection direction, float duration = 0.3f, Action onComplete = null)
        {
            if (element == null) yield break;
            
            element.style.display = DisplayStyle.Flex;
            element.style.opacity = 1;
            
            Vector2 startOffset = GetSlideOffset(direction, 100f);
            
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = EaseOutQuad(elapsed / duration);
                
                float x = Mathf.Lerp(startOffset.x, 0f, t);
                float y = Mathf.Lerp(startOffset.y, 0f, t);
                
                element.style.translate = new Translate(Length.Percent(x), Length.Percent(y));
                yield return null;
            }
            
            element.style.translate = new Translate(0, 0);
            onComplete?.Invoke();
        }
        
        /// <summary>
        /// Slides an element out in a direction.
        /// </summary>
        public static IEnumerator SlideOut(VisualElement element, SlideDirection direction, float duration = 0.3f, Action onComplete = null)
        {
            if (element == null) yield break;
            
            Vector2 endOffset = GetSlideOffset(direction, 100f);
            
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = EaseInQuad(elapsed / duration);
                
                float x = Mathf.Lerp(0f, endOffset.x, t);
                float y = Mathf.Lerp(0f, endOffset.y, t);
                
                element.style.translate = new Translate(Length.Percent(x), Length.Percent(y));
                yield return null;
            }
            
            element.style.display = DisplayStyle.None;
            element.style.translate = new Translate(0, 0);
            onComplete?.Invoke();
        }
        
        /// <summary>
        /// Gets the slide offset for a direction.
        /// </summary>
        private static Vector2 GetSlideOffset(SlideDirection direction, float distance)
        {
            return direction switch
            {
                SlideDirection.Left => new Vector2(-distance, 0),
                SlideDirection.Right => new Vector2(distance, 0),
                SlideDirection.Up => new Vector2(0, -distance),
                SlideDirection.Down => new Vector2(0, distance),
                _ => Vector2.zero
            };
        }
        
        #endregion
        
        #region Shake Animation
        
        /// <summary>
        /// Shakes an element.
        /// </summary>
        public static IEnumerator Shake(VisualElement element, float intensity = 5f, float duration = 0.3f)
        {
            if (element == null) yield break;
            
            float elapsed = 0f;
            
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float progress = elapsed / duration;
                float dampening = 1f - progress;
                
                float offsetX = UnityEngine.Random.Range(-intensity, intensity) * dampening;
                float offsetY = UnityEngine.Random.Range(-intensity, intensity) * dampening;
                
                element.style.translate = new Translate(offsetX, offsetY);
                yield return null;
            }
            
            element.style.translate = new Translate(0, 0);
        }
        
        #endregion
        
        #region Number Counter
        
        /// <summary>
        /// Animates a number counting up/down.
        /// </summary>
        public static IEnumerator CountTo(Label label, int startValue, int endValue, float duration = 1f, string format = "N0")
        {
            if (label == null) yield break;
            
            float elapsed = 0f;
            
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = elapsed / duration;
                
                int currentValue = (int)Mathf.Lerp(startValue, endValue, t);
                label.text = currentValue.ToString(format);
                
                yield return null;
            }
            
            label.text = endValue.ToString(format);
        }
        
        #endregion
        
        #region Easing Functions
        
        /// <summary>
        /// Quadratic ease out.
        /// </summary>
        public static float EaseOutQuad(float t)
        {
            return 1f - (1f - t) * (1f - t);
        }
        
        /// <summary>
        /// Quadratic ease in.
        /// </summary>
        public static float EaseInQuad(float t)
        {
            return t * t;
        }
        
        /// <summary>
        /// Bounce ease out.
        /// </summary>
        public static float EaseOutBounce(float t)
        {
            const float n1 = 7.5625f;
            const float d1 = 2.75f;
            
            if (t < 1 / d1)
            {
                return n1 * t * t;
            }
            else if (t < 2 / d1)
            {
                return n1 * (t -= 1.5f / d1) * t + 0.75f;
            }
            else if (t < 2.5 / d1)
            {
                return n1 * (t -= 2.25f / d1) * t + 0.9375f;
            }
            else
            {
                return n1 * (t -= 2.625f / d1) * t + 0.984375f;
            }
        }
        
        /// <summary>
        /// Elastic ease out.
        /// </summary>
        public static float EaseOutElastic(float t)
        {
            const float c4 = (2f * Mathf.PI) / 3f;
            
            if (t == 0) return 0;
            if (t == 1) return 1;
            
            return Mathf.Pow(2f, -10f * t) * Mathf.Sin((t * 10f - 0.75f) * c4) + 1f;
        }
        
        #endregion
    }
    
    /// <summary>
    /// Direction for slide animations.
    /// </summary>
    public enum SlideDirection
    {
        Left,
        Right,
        Up,
        Down
    }
}
