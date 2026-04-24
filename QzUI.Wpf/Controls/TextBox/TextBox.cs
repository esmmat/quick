using QzUI.Common;
using QzUI.Common.ValidationStrategy;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace QzUI
{
    /// <summary>
    /// A custom text box control
    /// </summary>
    public class TextBox : System.Windows.Controls.TextBox
    {
        #region Dependency Properties

        /// <summary>
        /// Identifies the Watermark dependency property
        /// </summary>
        public static readonly DependencyProperty WatermarkProperty =
            DependencyPropertyFactory.RegisterFramework<string>(nameof(Watermark), typeof(TextBox), string.Empty, false, OnWatermarkPropertyChanged);

        /// <summary>
        /// Identifies the WatermarkForeground dependency property
        /// </summary>
        public static readonly DependencyProperty WatermarkForegroundProperty =
            DependencyPropertyFactory.RegisterFramework<Brush>(nameof(WatermarkForeground), typeof(TextBox), new SolidColorBrush(Colors.Gray));

        /// <summary>
        /// Gets or sets the watermark text shown when the textbox is empty and not focused
        /// </summary>
        public string Watermark
        {
            get { return (string)GetValue(WatermarkProperty); }
            set { SetValue(WatermarkProperty, value); }
        }

        /// <summary>
        /// Gets or sets the foreground brush used for the watermark text
        /// </summary>
        public Brush WatermarkForeground
        {
            get { return (Brush)GetValue(WatermarkForegroundProperty); }
            set { SetValue(WatermarkForegroundProperty, value); }
        }

        /// <summary>
        /// Identifies the AutoCorrectionMode dependency property
        /// </summary>
        public static readonly DependencyProperty AutoCorrectionModeProperty =
            DependencyPropertyFactory.Register<EAutoCorrectionModes>(nameof(AutoCorrectionMode), typeof(TextBox),
            EAutoCorrectionModes.None, OnAutoCorrectionModeChanged);

        /// <summary>
        /// Gets or sets the auto-correction mode for invalid input
        /// </summary>
        public EAutoCorrectionModes AutoCorrectionMode
        {
            get { return (EAutoCorrectionModes)GetValue(AutoCorrectionModeProperty); }
            set { SetValue(AutoCorrectionModeProperty, value); }
        }

        /// <summary>
        /// Identifies the DefaultValue dependency property
        /// </summary>
        public static readonly DependencyProperty DefaultValueProperty =
            DependencyPropertyFactory.Register<string>(nameof(DefaultValue), typeof(TextBox), string.Empty);

        /// <summary>
        /// Gets or sets the default value to use when auto-correction is applied
        /// </summary>
        public string DefaultValue
        {
            get { return (string)GetValue(DefaultValueProperty); }
            set { SetValue(DefaultValueProperty, value); }
        }

        public static readonly DependencyProperty ValidationModeProperty =
            DependencyPropertyFactory.Register<ETextValidationModes>(nameof(ValidationMode), typeof(TextBox),
            ETextValidationModes.None, OnValidationModeChanged);

        public ETextValidationModes ValidationMode
        {
            get { return (ETextValidationModes)GetValue(ValidationModeProperty); }
            set { SetValue(ValidationModeProperty, value); }
        }

        public string Pattern
        {
            get => (string)GetValue(PatternProperty);
            set => SetValue(PatternProperty, value);
        }

        public static readonly DependencyProperty PatternProperty =
            DependencyProperty.Register(nameof(Pattern), typeof(string), typeof(TextBox),
                new PropertyMetadata(null));

        #endregion

        #region Private Fields

        private bool _isShowingWatermark;
        private Brush _originalForeground;
        private string _lastValidValue = string.Empty;

        #endregion

        #region Constructors

        static TextBox()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(TextBox),
                new FrameworkPropertyMetadata(typeof(TextBox)));
        }

        /// <summary>
        /// Creates a new instance of the TextBox control
        /// </summary>
        public TextBox() : base()
        {
            Loaded += TextBox_Loaded;
            Unloaded += TextBox_Unloaded;
            GotFocus += TextBox_GotFocus;
            LostFocus += TextBox_LostFocus;
            TextChanged += TextBox_TextChanged;
            PreviewTextInput += QzUITextbox_PreviewTextInput;
            PreviewKeyDown += TextBox_PreviewKeyDown;
        }

        #endregion

        #region Property Change Handlers

        private static void OnWatermarkPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is TextBox textBox)
            {
                if (!string.Equals(e.OldValue as string, e.NewValue as string))
                {
                    textBox.UpdateWatermark();
                }
            }
        }

        private static void OnAutoCorrectionModeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is TextBox textBox)
            {
                // For TextBox, we can initialize any mode-specific setup here if needed
                // Most logic will be in the strategy selection during LostFocus
            }
        }

        private static void OnValidationModeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is NumericUpDown control)
            {
                // update textbox text
                // validate current value
            }
        }

        #endregion

        #region Event Handlers

        private void TextBox_Loaded(object sender, RoutedEventArgs e)
        {
            if (_originalForeground == null)
            {
                try
                {
                    _originalForeground = Foreground ?? (Brush)FindResource(ResourceKeys.DarkGrayBrush);
                }
                catch
                {
                    _originalForeground = new SolidColorBrush(Colors.Black);
                }
            }

            UpdateWatermark();
        }

        private void TextBox_Unloaded(object sender, RoutedEventArgs e)
        {
            Loaded -= TextBox_Loaded;
            Unloaded -= TextBox_Unloaded;
            GotFocus -= TextBox_GotFocus;
            LostFocus -= TextBox_LostFocus;
            TextChanged -= TextBox_TextChanged;
            PreviewTextInput -= QzUITextbox_PreviewTextInput;
            PreviewKeyDown -= TextBox_PreviewKeyDown;
        }

        private void TextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (_isShowingWatermark)
            {
                _isShowingWatermark = false;
                Text = string.Empty;
                Foreground = _originalForeground;
            }
        }

        private void QzUITextbox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            // Skip validation if showing watermark
            if (_isShowingWatermark)
                return;

            var strategy = CreateValidationStrategy();
            if (strategy != null)
            {
                // Simulate what the text would look like after this input
                string newText = Text.Insert(CaretIndex, e.Text);

                // Use the strategy's IsValidInput method for real-time validation
                if (!strategy.IsValidInput(newText))
                {
                    // Block invalid input
                    e.Handled = true;
                }
            }
        }

        private void TextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            UpdateWatermark();
            ProcessValidationAndFormatting();
        }

        private void TextBox_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && !_isShowingWatermark)
            {
                // Process the same formatting logic as LostFocus
                ProcessValidationAndFormatting();

                // Force binding update
                var binding = GetBindingExpression(TextProperty);
                binding?.UpdateSource();

                // Mark event as handled to prevent beep sound
                e.Handled = true;
            }
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (IsFocused)
            {
                if (!_isShowingWatermark && !string.IsNullOrEmpty(Text))
                {
                    _originalForeground = Foreground;
                }
                else if (string.IsNullOrEmpty(Text) && !_isShowingWatermark)
                {
                    Foreground = _originalForeground;
                }
            }
        }

        #endregion

        #region Watermark Management

        /// <summary>
        /// Updates the watermark display based on current text and focus state
        /// </summary>
        private void UpdateWatermark()
        {
            if (string.IsNullOrEmpty(Text) && !IsFocused && !string.IsNullOrEmpty(Watermark))
            {
                if (!_isShowingWatermark)
                {
                    _originalForeground = Foreground;
                }

                _isShowingWatermark = true;
                Text = Watermark;
                Foreground = WatermarkForeground;
            }
            else if (_isShowingWatermark && (IsFocused || string.IsNullOrEmpty(Watermark)))
            {
                _isShowingWatermark = false;
                Text = string.Empty;
                Foreground = _originalForeground;
            }
        }

        #endregion

        #region Validation Properties

        /// <summary>
        /// Gets whether this control has validation errors
        /// </summary>
        public bool HasError
        {
            get { return System.Windows.Controls.Validation.GetHasError(this); }
        }

        #endregion

        #region Overrides

        protected override void OnGotFocus(RoutedEventArgs e)
        {
            base.OnGotFocus(e);
            if (HasError)
            {
                VisualStateManager.GoToState(this, "InvalidFocused", true);
            }
        }

        protected override void OnLostFocus(RoutedEventArgs e)
        {
            base.OnLostFocus(e);
            if (HasError)
            {
                VisualStateManager.GoToState(this, "InvalidUnfocused", true);
            }
        }

        #region Validation Strategy Selection

        private IInputValidationStrategy<string> CreateValidationStrategy()
        {
            switch (ValidationMode)
            {
                case ETextValidationModes.Pattern:
                    return CheckIsValidRegex(Pattern)
                        ? new PatternValidationStrategy(Pattern, true, "pattern")
                        : new PatternValidationStrategy("^.*$", true, "any");
                case ETextValidationModes.LettersOnly:
                    return new PatternValidationStrategy(@"^[a-zA-Z]+$", true, "letters only");
                case ETextValidationModes.DigitsOnly:
                    return new PatternValidationStrategy(@"^\d+$", true, "digits only");
                case ETextValidationModes.Currency:
                    var culture = System.Globalization.CultureInfo.CurrentCulture;
                    var currencySymbol = System.Text.RegularExpressions.Regex.Escape(culture.NumberFormat.CurrencySymbol);
                    var decimalSep = System.Text.RegularExpressions.Regex.Escape(culture.NumberFormat.CurrencyDecimalSeparator);
                    var groupSep = System.Text.RegularExpressions.Regex.Escape(culture.NumberFormat.CurrencyGroupSeparator);
                    // Allow: optional minus, optional currency symbol, digits with optional grouping, optional decimals, optional trailing currency symbol
                    return new PatternValidationStrategy(
                        $@"^-?({currencySymbol}\s*)?[\d{groupSep}]*({decimalSep}\d{{0,2}})?(\s*{currencySymbol})?$",
                        true,
                        "currency format");
                case ETextValidationModes.Percentage:
                    // Allow digits, optional decimal with 1-2 places, optional % symbol
                    return new PatternValidationStrategy(@"^\d{0,3}(\.\d{0,2})?%?$", true, "percentage (0-100%)");
                case ETextValidationModes.Date:
                    var dateCulture = System.Globalization.CultureInfo.CurrentCulture;
                    var dateSep = System.Text.RegularExpressions.Regex.Escape(dateCulture.DateTimeFormat.DateSeparator);
                    // Allow flexible date input: d/m/y, dd/mm/yyyy, etc.
                    return new PatternValidationStrategy(
                        $@"^\d{{0,4}}({dateSep}?\d{{0,2}})?({dateSep}?\d{{0,4}})?$",
                        true,
                        "date format");
                case ETextValidationModes.Time:
                    var timeSep = System.Text.RegularExpressions.Regex.Escape(System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat.TimeSeparator);
                    // Allow time input: h:m, hh:mm, hh:mm:ss
                    return new PatternValidationStrategy(
                        $@"^\d{{0,2}}({timeSep}?\d{{0,2}})?({timeSep}?\d{{0,2}})?$",
                        true,
                        "time format");
                case ETextValidationModes.None:
                default:
                    return null;
            }
        }

        private void ProcessValidationAndFormatting()
        {
            if (_isShowingWatermark) return;

            var culture = System.Globalization.CultureInfo.CurrentCulture;

            switch (ValidationMode)
            {
                case ETextValidationModes.Currency:
                    var currencyStrategy = new CurrencyValidationStrategy();
                    if (currencyStrategy.TryParse(Text, culture, out double? currencyResult) && currencyResult.HasValue)
                    {
                        Text = currencyResult.Value.ToString("C", culture);
                        _lastValidValue = Text;
                    }
                    break;

                case ETextValidationModes.Percentage:
                    if (double.TryParse(Text.Replace("%", ""), out double percentValue))
                    {
                        // Ensure it's in valid percentage range
                        percentValue = Math.Max(0, Math.Min(100, percentValue));
                        Text = percentValue.ToString("F1") + "%";
                        _lastValidValue = Text;
                    }
                    break;

                case ETextValidationModes.Date:
                    if (DateTime.TryParse(Text, culture, System.Globalization.DateTimeStyles.None, out DateTime dateResult))
                    {
                        Text = dateResult.ToString("d", culture); // Short date pattern
                        _lastValidValue = Text;
                    }
                    break;

                case ETextValidationModes.Time:
                    if (DateTime.TryParseExact(Text, new[] { "H:m", "HH:mm", "H:mm", "HH:m", "H:m:s", "HH:mm:ss" },
                        culture, System.Globalization.DateTimeStyles.None, out DateTime timeResult))
                    {
                        Text = timeResult.ToString("t", culture); // Short time pattern
                        _lastValidValue = Text;
                    }
                    break;
            }
        }

        private static bool CheckIsValidRegex(string pattern)
        {
            if (string.IsNullOrEmpty(pattern))
                return false;
            try
            {
                // Try to create a Regex; will throw if invalid
                var _ = new System.Text.RegularExpressions.Regex(pattern);
                return true;
            }
            catch
            {
                return false;
            }
        }

        protected override void OnPreviewTextInput(TextCompositionEventArgs e)
        {
            base.OnPreviewTextInput(e);
            var strategy = CreateValidationStrategy();
            if (strategy != null)
            {
                string newText = Text.Insert(CaretIndex, e.Text);
                if (!strategy.IsValidInput(newText))
                {
                    e.Handled = true;
                }
            }
        }

        #endregion

        #endregion
    }
}