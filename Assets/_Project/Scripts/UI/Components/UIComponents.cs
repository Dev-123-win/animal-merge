// ============================================================================
// ANIMAL MERGE: UI COMPONENTS
// Reusable UI component building blocks
// AAA-Quality Production Code
// ============================================================================

using System;
using UnityEngine;
using UnityEngine.UIElements;
using AnimalMerge.Core;

namespace AnimalMerge.UI.Components
{
    /// <summary>
    /// Custom button with AAA-quality styling and feedback.
    /// </summary>
    public class PremiumButton : Button
    {
        public new class UxmlFactory : UxmlFactory<PremiumButton, UxmlTraits> { }
        
        public new class UxmlTraits : Button.UxmlTraits
        {
            UxmlEnumAttributeDescription<ButtonStyle> _buttonStyle = new() { name = "button-style", defaultValue = ButtonStyle.Primary };
            
            public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
            {
                base.Init(ve, bag, cc);
                ((PremiumButton)ve).buttonStyle = _buttonStyle.GetValueFromBag(bag, cc);
            }
        }
        
        private ButtonStyle _buttonStyle = ButtonStyle.Primary;
        public ButtonStyle buttonStyle
        {
            get => _buttonStyle;
            set
            {
                _buttonStyle = value;
                ApplyStyle();
            }
        }
        
        public PremiumButton() : base()
        {
            RegisterCallback<PointerEnterEvent>(OnPointerEnter);
            RegisterCallback<PointerLeaveEvent>(OnPointerLeave);
            RegisterCallback<PointerDownEvent>(OnPointerDown);
            RegisterCallback<PointerUpEvent>(OnPointerUp);
            
            ApplyStyle();
        }
        
        private void ApplyStyle()
        {
            // Base styling
            style.borderTopLeftRadius = 12;
            style.borderTopRightRadius = 12;
            style.borderBottomLeftRadius = 12;
            style.borderBottomRightRadius = 12;
            style.paddingTop = 16;
            style.paddingBottom = 16;
            style.paddingLeft = 32;
            style.paddingRight = 32;
            style.fontSize = 18;
            style.unityFontStyleAndWeight = FontStyle.Bold;
            
            // Style-specific colors
            switch (_buttonStyle)
            {
                case ButtonStyle.Primary:
                    style.backgroundColor = Constants.COLOR_PRIMARY;
                    style.color = Color.white;
                    break;
                case ButtonStyle.Secondary:
                    style.backgroundColor = Constants.COLOR_SECONDARY;
                    style.color = Color.white;
                    break;
                case ButtonStyle.Success:
                    style.backgroundColor = Constants.COLOR_GREEN;
                    style.color = Color.white;
                    break;
                case ButtonStyle.Danger:
                    style.backgroundColor = Constants.COLOR_RED;
                    style.color = Color.white;
                    break;
                case ButtonStyle.Ghost:
                    style.backgroundColor = Color.clear;
                    style.color = Constants.COLOR_PRIMARY;
                    style.borderTopWidth = 2;
                    style.borderRightWidth = 2;
                    style.borderBottomWidth = 2;
                    style.borderLeftWidth = 2;
                    style.borderTopColor = Constants.COLOR_PRIMARY;
                    style.borderRightColor = Constants.COLOR_PRIMARY;
                    style.borderBottomColor = Constants.COLOR_PRIMARY;
                    style.borderLeftColor = Constants.COLOR_PRIMARY;
                    break;
            }
        }
        
        private void OnPointerEnter(PointerEnterEvent evt)
        {
            style.scale = new Scale(new Vector3(1.05f, 1.05f, 1f));
        }
        
        private void OnPointerLeave(PointerLeaveEvent evt)
        {
            style.scale = new Scale(Vector3.one);
        }
        
        private void OnPointerDown(PointerDownEvent evt)
        {
            style.scale = new Scale(new Vector3(0.95f, 0.95f, 1f));
        }
        
        private void OnPointerUp(PointerUpEvent evt)
        {
            style.scale = new Scale(Vector3.one);
        }
    }
    
    public enum ButtonStyle
    {
        Primary,
        Secondary,
        Success,
        Danger,
        Ghost
    }
    
    /// <summary>
    /// Star rating display component.
    /// </summary>
    public class StarRating : VisualElement
    {
        public new class UxmlFactory : UxmlFactory<StarRating, UxmlTraits> { }
        
        public new class UxmlTraits : VisualElement.UxmlTraits
        {
            UxmlIntAttributeDescription _stars = new() { name = "stars", defaultValue = 0 };
            UxmlIntAttributeDescription _maxStars = new() { name = "max-stars", defaultValue = 3 };
            
            public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
            {
                base.Init(ve, bag, cc);
                var sr = (StarRating)ve;
                sr._maxStars = _maxStars.GetValueFromBag(bag, cc);
                sr.Stars = _stars.GetValueFromBag(bag, cc);
            }
        }
        
        private int _stars;
        private int _maxStars = 3;
        private VisualElement[] _starElements;
        
        public int Stars
        {
            get => _stars;
            set
            {
                _stars = Mathf.Clamp(value, 0, _maxStars);
                UpdateStars();
            }
        }
        
        public StarRating()
        {
            style.flexDirection = FlexDirection.Row;
            style.justifyContent = Justify.Center;
            style.alignItems = Align.Center;
            
            CreateStars();
        }
        
        private void CreateStars()
        {
            Clear();
            _starElements = new VisualElement[_maxStars];
            
            for (int i = 0; i < _maxStars; i++)
            {
                var star = new VisualElement();
                star.AddToClassList("star");
                star.style.width = 40;
                star.style.height = 40;
                star.style.marginLeft = 4;
                star.style.marginRight = 4;
                star.style.backgroundColor = Color.gray;
                
                _starElements[i] = star;
                Add(star);
            }
            
            UpdateStars();
        }
        
        private void UpdateStars()
        {
            if (_starElements == null) return;
            
            for (int i = 0; i < _starElements.Length; i++)
            {
                bool isEarned = i < _stars;
                _starElements[i].style.backgroundColor = isEarned ? Constants.COLOR_GOLD : Color.gray;
                _starElements[i].style.opacity = isEarned ? 1f : 0.3f;
            }
        }
    }
    
    /// <summary>
    /// Currency display component (gems, coins).
    /// </summary>
    public class CurrencyDisplay : VisualElement
    {
        public new class UxmlFactory : UxmlFactory<CurrencyDisplay, UxmlTraits> { }
        
        public new class UxmlTraits : VisualElement.UxmlTraits
        {
            UxmlEnumAttributeDescription<CurrencyType> _type = new() { name = "currency-type", defaultValue = CurrencyType.Gems };
            UxmlIntAttributeDescription _value = new() { name = "value", defaultValue = 0 };
            
            public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
            {
                base.Init(ve, bag, cc);
                var cd = (CurrencyDisplay)ve;
                cd._currencyType = _type.GetValueFromBag(bag, cc);
                cd.Value = _value.GetValueFromBag(bag, cc);
            }
        }
        
        private CurrencyType _currencyType = CurrencyType.Gems;
        private int _value;
        private VisualElement _icon;
        private Label _valueLabel;
        
        public int Value
        {
            get => _value;
            set
            {
                _value = value;
                UpdateDisplay();
            }
        }
        
        public CurrencyDisplay()
        {
            style.flexDirection = FlexDirection.Row;
            style.alignItems = Align.Center;
            style.paddingLeft = 8;
            style.paddingRight = 12;
            style.paddingTop = 4;
            style.paddingBottom = 4;
            style.backgroundColor = new Color(0, 0, 0, 0.5f);
            style.borderTopLeftRadius = 16;
            style.borderTopRightRadius = 16;
            style.borderBottomLeftRadius = 16;
            style.borderBottomRightRadius = 16;
            
            // Icon
            _icon = new VisualElement();
            _icon.style.width = 24;
            _icon.style.height = 24;
            _icon.style.marginRight = 8;
            Add(_icon);
            
            // Value label
            _valueLabel = new Label("0");
            _valueLabel.style.fontSize = 18;
            _valueLabel.style.color = Color.white;
            _valueLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
            Add(_valueLabel);
            
            UpdateDisplay();
        }
        
        private void UpdateDisplay()
        {
            // Update icon color based on type
            Color iconColor = _currencyType switch
            {
                CurrencyType.Gems => Constants.COLOR_PURPLE,
                CurrencyType.Coins => Constants.COLOR_GOLD,
                CurrencyType.Lives => Constants.COLOR_RED,
                _ => Color.white
            };
            _icon.style.backgroundColor = iconColor;
            
            // Format value
            string formattedValue = _value >= 1000000 ? $"{_value / 1000000f:F1}M" :
                                    _value >= 1000 ? $"{_value / 1000f:F1}K" :
                                    _value.ToString();
            _valueLabel.text = formattedValue;
        }
    }
    
    public enum CurrencyType
    {
        Gems,
        Coins,
        Lives
    }
    
    /// <summary>
    /// Progress bar with custom styling.
    /// </summary>
    public class ProgressBarPremium : VisualElement
    {
        public new class UxmlFactory : UxmlFactory<ProgressBarPremium, UxmlTraits> { }
        
        public new class UxmlTraits : VisualElement.UxmlTraits
        {
            UxmlFloatAttributeDescription _value = new() { name = "value", defaultValue = 0 };
            UxmlFloatAttributeDescription _max = new() { name = "max", defaultValue = 100 };
            
            public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
            {
                base.Init(ve, bag, cc);
                var pb = (ProgressBarPremium)ve;
                pb._maxValue = _max.GetValueFromBag(bag, cc);
                pb.Value = _value.GetValueFromBag(bag, cc);
            }
        }
        
        private float _value;
        private float _maxValue = 100f;
        private VisualElement _fill;
        private Label _label;
        
        public float Value
        {
            get => _value;
            set
            {
                _value = Mathf.Clamp(value, 0, _maxValue);
                UpdateDisplay();
            }
        }
        
        public ProgressBarPremium()
        {
            style.height = 20;
            style.backgroundColor = new Color(0.2f, 0.2f, 0.2f, 0.8f);
            style.borderTopLeftRadius = 10;
            style.borderTopRightRadius = 10;
            style.borderBottomLeftRadius = 10;
            style.borderBottomRightRadius = 10;
            style.overflow = Overflow.Hidden;
            
            // Fill
            _fill = new VisualElement();
            _fill.style.position = Position.Absolute;
            _fill.style.top = 0;
            _fill.style.bottom = 0;
            _fill.style.left = 0;
            _fill.style.backgroundColor = Constants.COLOR_GREEN;
            _fill.style.borderTopLeftRadius = 10;
            _fill.style.borderBottomLeftRadius = 10;
            Add(_fill);
            
            // Label
            _label = new Label("0%");
            _label.style.position = Position.Absolute;
            _label.style.left = 0;
            _label.style.right = 0;
            _label.style.top = 0;
            _label.style.bottom = 0;
            _label.style.unityTextAlign = TextAnchor.MiddleCenter;
            _label.style.fontSize = 12;
            _label.style.color = Color.white;
            _label.style.unityFontStyleAndWeight = FontStyle.Bold;
            Add(_label);
            
            UpdateDisplay();
        }
        
        private void UpdateDisplay()
        {
            float percentage = _maxValue > 0 ? (_value / _maxValue) : 0f;
            _fill.style.width = Length.Percent(percentage * 100f);
            _label.text = $"{Mathf.RoundToInt(percentage * 100)}%";
        }
    }
    
    /// <summary>
    /// Goal item display component.
    /// </summary>
    public class GoalItem : VisualElement
    {
        public new class UxmlFactory : UxmlFactory<GoalItem, UxmlTraits> { }
        
        private VisualElement _icon;
        private Label _progressLabel;
        private VisualElement _checkmark;
        private ProgressBarPremium _progressBar;
        
        private int _current;
        private int _required;
        private bool _isComplete;
        
        public GoalItem()
        {
            style.flexDirection = FlexDirection.Row;
            style.alignItems = Align.Center;
            style.marginBottom = 8;
            style.paddingLeft = 8;
            style.paddingRight = 8;
            style.paddingTop = 8;
            style.paddingBottom = 8;
            style.backgroundColor = new Color(0, 0, 0, 0.3f);
            style.borderTopLeftRadius = 8;
            style.borderTopRightRadius = 8;
            style.borderBottomLeftRadius = 8;
            style.borderBottomRightRadius = 8;
            
            // Icon
            _icon = new VisualElement();
            _icon.style.width = 40;
            _icon.style.height = 40;
            _icon.style.marginRight = 12;
            _icon.style.borderTopLeftRadius = 8;
            _icon.style.borderTopRightRadius = 8;
            _icon.style.borderBottomLeftRadius = 8;
            _icon.style.borderBottomRightRadius = 8;
            _icon.style.backgroundColor = Color.gray;
            Add(_icon);
            
            // Progress section
            var progressSection = new VisualElement();
            progressSection.style.flexGrow = 1;
            
            _progressLabel = new Label("0/0");
            _progressLabel.style.fontSize = 14;
            _progressLabel.style.color = Color.white;
            _progressLabel.style.marginBottom = 4;
            progressSection.Add(_progressLabel);
            
            _progressBar = new ProgressBarPremium();
            _progressBar.style.height = 12;
            progressSection.Add(_progressBar);
            
            Add(progressSection);
            
            // Checkmark
            _checkmark = new VisualElement();
            _checkmark.style.width = 24;
            _checkmark.style.height = 24;
            _checkmark.style.marginLeft = 8;
            _checkmark.style.backgroundColor = Constants.COLOR_GREEN;
            _checkmark.style.borderTopLeftRadius = 12;
            _checkmark.style.borderTopRightRadius = 12;
            _checkmark.style.borderBottomLeftRadius = 12;
            _checkmark.style.borderBottomRightRadius = 12;
            _checkmark.style.display = DisplayStyle.None;
            Add(_checkmark);
        }
        
        public void SetProgress(int current, int required)
        {
            _current = current;
            _required = required;
            _isComplete = current >= required;
            
            _progressLabel.text = $"{current}/{required}";
            _progressBar.Value = (_required > 0) ? ((float)_current / _required * 100f) : 0f;
            
            _checkmark.style.display = _isComplete ? DisplayStyle.Flex : DisplayStyle.None;
            style.backgroundColor = _isComplete ? new Color(0.1f, 0.4f, 0.1f, 0.5f) : new Color(0, 0, 0, 0.3f);
        }
    }
}
