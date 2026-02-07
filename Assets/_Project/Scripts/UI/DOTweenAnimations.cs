// ============================================================================
// ANIMAL MERGE: UI - DOTWEEN ANIMATIONS
// Premium animations using DOTween for AAA-quality feedback
// ============================================================================

using UnityEngine;
using System;
using DG.Tweening;

namespace AnimalMerge.UI
{
    /// <summary>
    /// DOTween-based animations for premium UI effects.
    /// Implements GDD animation timing standards.
    /// </summary>
    public static class DOTweenAnimations
    {
        #region Configuration
        
        private static bool _isInitialized = false;
        
        /// <summary>
        /// Initialize DOTween with optimal settings.
        /// Call once at game start.
        /// </summary>
        public static void Initialize()
        {
            if (_isInitialized) return;
            
            DOTween.SetTweensCapacity(500, 50);
            DOTween.defaultAutoPlay = AutoPlay.All;
            DOTween.defaultAutoKill = true;
            _isInitialized = true;
        }
        
        #endregion
        
        #region Button Animations
        
        /// <summary>
        /// Premium button press animation (scale down + bounce back).
        /// </summary>
        public static Sequence ButtonPress(Transform button, Action onComplete = null)
        {
            button.DOKill();
            
            return DOTween.Sequence()
                .Append(button.DOScale(0.9f, 0.08f).SetEase(Ease.OutQuad))
                .Append(button.DOScale(1f, 0.15f).SetEase(Ease.OutBack))
                .OnComplete(() => onComplete?.Invoke())
                .SetAutoKill(true);
        }
        
        /// <summary>
        /// Breathing animation for idle UI elements.
        /// </summary>
        public static Tween Breathe(Transform element, float minScale = 0.98f, float maxScale = 1.02f, float duration = 2f)
        {
            element.DOKill();
            
            return element.DOScale(maxScale, duration / 2)
                .SetLoops(-1, LoopType.Yoyo)
                .SetEase(Ease.InOutSine)
                .From(minScale);
        }
        
        /// <summary>
        /// Play button specific pulsing animation.
        /// </summary>
        public static Sequence PlayButtonPulse(Transform button)
        {
            button.DOKill();
            
            return DOTween.Sequence()
                .Append(button.DOScale(1.05f, 1f).SetEase(Ease.OutQuad))
                .Append(button.DOScale(1f, 1f).SetEase(Ease.InQuad))
                .SetLoops(-1)
                .SetAutoKill(false);
        }
        
        #endregion
        
        #region Screen Transitions
        
        /// <summary>
        /// Fade in a canvas group.
        /// </summary>
        public static Tween FadeIn(CanvasGroup group, float duration = 0.3f)
        {
            group.DOKill();
            group.alpha = 0;
            group.gameObject.SetActive(true);
            
            return group.DOFade(1f, duration).SetEase(Ease.OutQuad);
        }
        
        /// <summary>
        /// Fade out a canvas group.
        /// </summary>
        public static Tween FadeOut(CanvasGroup group, float duration = 0.3f)
        {
            group.DOKill();
            
            return group.DOFade(0f, duration)
                .SetEase(Ease.InQuad)
                .OnComplete(() => group.gameObject.SetActive(false));
        }
        
        /// <summary>
        /// Slide in from direction.
        /// </summary>
        public static Tween SlideIn(RectTransform element, Direction direction, float duration = 0.4f)
        {
            element.DOKill();
            
            Vector2 startOffset = GetDirectionOffset(direction, 1000);
            Vector2 endPos = element.anchoredPosition;
            element.anchoredPosition = endPos + startOffset;
            
            return element.DOAnchorPos(endPos, duration).SetEase(Ease.OutCubic);
        }
        
        /// <summary>
        /// Slide out to direction.
        /// </summary>
        public static Tween SlideOut(RectTransform element, Direction direction, float duration = 0.4f)
        {
            element.DOKill();
            
            Vector2 offset = GetDirectionOffset(direction, 1000);
            
            return element.DOAnchorPos(element.anchoredPosition + offset, duration)
                .SetEase(Ease.InCubic);
        }
        
        /// <summary>
        /// Popup scale animation.
        /// </summary>
        public static Sequence PopupShow(Transform popup, float duration = 0.4f)
        {
            popup.DOKill();
            popup.localScale = Vector3.zero;
            popup.gameObject.SetActive(true);
            
            return DOTween.Sequence()
                .Append(popup.DOScale(1.1f, duration * 0.7f).SetEase(Ease.OutBack))
                .Append(popup.DOScale(1f, duration * 0.3f).SetEase(Ease.OutQuad));
        }
        
        /// <summary>
        /// Popup hide animation.
        /// </summary>
        public static Sequence PopupHide(Transform popup, float duration = 0.3f, Action onComplete = null)
        {
            popup.DOKill();
            
            return DOTween.Sequence()
                .Append(popup.DOScale(1.05f, duration * 0.3f).SetEase(Ease.OutQuad))
                .Append(popup.DOScale(0f, duration * 0.7f).SetEase(Ease.InBack))
                .OnComplete(() =>
                {
                    popup.gameObject.SetActive(false);
                    onComplete?.Invoke();
                });
        }
        
        private static Vector2 GetDirectionOffset(Direction dir, float distance)
        {
            return dir switch
            {
                Direction.Up => new Vector2(0, distance),
                Direction.Down => new Vector2(0, -distance),
                Direction.Left => new Vector2(-distance, 0),
                Direction.Right => new Vector2(distance, 0),
                _ => Vector2.zero
            };
        }
        
        #endregion
        
        #region Merge Animations (GDD Section 3.2)
        
        /// <summary>
        /// Pre-merge anticipation hover animation.
        /// </summary>
        public static Sequence AnticipationHover(Transform animal, float height = 0.15f)
        {
            animal.DOKill();
            
            return DOTween.Sequence()
                .Append(animal.DOLocalMoveY(animal.localPosition.y + height, 0.15f).SetEase(Ease.OutQuad))
                .Join(animal.DOScale(1.1f, 0.15f).SetEase(Ease.OutQuad));
        }
        
        /// <summary>
        /// Merge moment squash animation.
        /// </summary>
        public static Sequence MergeSquash(Transform animal)
        {
            animal.DOKill();
            
            return DOTween.Sequence()
                .Append(animal.DOScale(0.8f, 0.16f).SetEase(Ease.InQuad));
        }
        
        /// <summary>
        /// New animal spawn animation with overshoot.
        /// </summary>
        public static Sequence SpawnBounce(Transform animal)
        {
            animal.DOKill();
            animal.localScale = Vector3.zero;
            
            return DOTween.Sequence()
                .Append(animal.DOScale(1.2f, 0.2f).SetEase(Ease.OutQuad))
                .Append(animal.DOScale(0.95f, 0.1f).SetEase(Ease.InQuad))
                .Append(animal.DOScale(1f, 0.1f).SetEase(Ease.OutQuad));
        }
        
        /// <summary>
        /// Rare merge slow motion effect.
        /// </summary>
        public static Sequence RareSlowMo(float duration = 0.5f)
        {
            return DOTween.Sequence()
                .Append(DOTween.To(() => Time.timeScale, x => Time.timeScale = x, 0.3f, 0.1f))
                .AppendInterval(duration)
                .Append(DOTween.To(() => Time.timeScale, x => Time.timeScale = x, 1f, 0.2f));
        }
        
        #endregion
        
        #region Celebration Animations
        
        /// <summary>
        /// Star reveal animation for level complete.
        /// </summary>
        public static Sequence StarReveal(Transform star, int index)
        {
            star.DOKill();
            star.localScale = Vector3.zero;
            
            float delay = index * 0.3f;
            
            return DOTween.Sequence()
                .AppendInterval(delay)
                .Append(star.DOScale(1.3f, 0.3f).SetEase(Ease.OutBack))
                .Append(star.DOScale(1f, 0.2f).SetEase(Ease.OutBounce))
                .Join(star.DORotate(new Vector3(0, 0, 15), 0.1f).SetLoops(4, LoopType.Yoyo));
        }
        
        /// <summary>
        /// Gem/coin collect animation flying to counter.
        /// </summary>
        public static Tween CurrencyFly(Transform currency, Vector3 target, float duration = 0.5f)
        {
            currency.DOKill();
            
            Vector3 midPoint = Vector3.Lerp(currency.position, target, 0.5f) + Vector3.up * 2f;
            Vector3[] path = { currency.position, midPoint, target };
            
            return currency.DOPath(path, duration, PathType.CatmullRom)
                .SetEase(Ease.InQuad)
                .OnComplete(() => currency.gameObject.SetActive(false));
        }
        
        /// <summary>
        /// Number counting animation.
        /// </summary>
        public static Tween CountTo(UnityEngine.UI.Text text, int from, int to, float duration = 1f, string format = "N0")
        {
            return DOTween.To(
                () => from,
                x => text.text = x.ToString(format),
                to,
                duration
            ).SetEase(Ease.OutQuad);
        }
        
        /// <summary>
        /// Number counting animation for TMP.
        /// </summary>
        public static Tween CountTo(TMPro.TMP_Text text, int from, int to, float duration = 1f, string format = "N0")
        {
            return DOTween.To(
                () => from,
                x => text.text = x.ToString(format),
                to,
                duration
            ).SetEase(Ease.OutQuad);
        }
        
        /// <summary>
        /// Victory shake animation.
        /// </summary>
        public static Tween VictoryShake(Transform element, float intensity = 10f, float duration = 0.5f)
        {
            element.DOKill();
            return element.DOShakePosition(duration, intensity, 20, 90, false, true);
        }
        
        #endregion
        
        #region Feedback Animations
        
        /// <summary>
        /// Error shake animation.
        /// </summary>
        public static Sequence ErrorShake(Transform element)
        {
            element.DOKill();
            
            return DOTween.Sequence()
                .Append(element.DOLocalMoveX(element.localPosition.x - 10, 0.05f))
                .Append(element.DOLocalMoveX(element.localPosition.x + 10, 0.05f))
                .Append(element.DOLocalMoveX(element.localPosition.x - 10, 0.05f))
                .Append(element.DOLocalMoveX(element.localPosition.x, 0.05f));
        }
        
        /// <summary>
        /// Success pulse animation.
        /// </summary>
        public static Sequence SuccessPulse(Transform element)
        {
            element.DOKill();
            
            return DOTween.Sequence()
                .Append(element.DOScale(1.2f, 0.1f).SetEase(Ease.OutQuad))
                .Append(element.DOScale(1f, 0.2f).SetEase(Ease.OutElastic));
        }
        
        /// <summary>
        /// Attention wobble animation.
        /// </summary>
        public static Tween AttentionWobble(Transform element)
        {
            element.DOKill();
            
            return element.DORotate(new Vector3(0, 0, 5), 0.1f)
                .SetLoops(6, LoopType.Yoyo)
                .SetEase(Ease.InOutSine);
        }
        
        #endregion
        
        #region Utility
        
        /// <summary>
        /// Kill all tweens on an object.
        /// </summary>
        public static void KillTweens(Transform target)
        {
            target.DOKill();
        }
        
        /// <summary>
        /// Pause all tweens globally.
        /// </summary>
        public static void PauseAll()
        {
            DOTween.PauseAll();
        }
        
        /// <summary>
        /// Resume all tweens globally.
        /// </summary>
        public static void ResumeAll()
        {
            DOTween.PlayAll();
        }
        
        #endregion
    }
    
    /// <summary>
    /// Direction enum for slide animations.
    /// </summary>
    public enum Direction
    {
        Up,
        Down,
        Left,
        Right
    }
}
