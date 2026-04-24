using QzUI.Common;
using QzUI.Common.ValidationStrategy;
using QzUI.Localization;
using System;
using System.ComponentModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;

namespace QzUI
{
    [TemplatePart(Name = "PART_TextBox", Type = typeof(TextBox))]
    [TemplatePart(Name = "PART_UpButton", Type = typeof(RepeatButton))]
    [TemplatePart(Name = "PART_DownButton", Type = typeof(RepeatButton))]
    public class NumericUpDown : Control
    {
        private TextBox _textBox;
        private RepeatButton _upButton;
        private RepeatButton _downButton;
        private DependencyPropertyDescriptor _valuePropertyDescriptor;
        private double _lastValidValue;

        static NumericUpDown()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(NumericUpDown),
                new FrameworkPropertyMetadata(typeof(NumericUpDown)));
        }

        public NumericUpDown()
        {
            this.Loaded += OnLoaded;
            this.Unloaded += OnUnloaded;
            Culture = CultureInfo.CurrentCulture;
            LocalizationManager.Instance.PropertyChanged += OnLocalizationChanged;
            _lastValidValue = 0.0;
        }

        #region Properties

        public static readonly DependencyProperty ValueProperty =
            DependencyPropertyFactory.RegisterFramework<double>("Value", typeof(NumericUpDown), 0.0,
                OnValueChanged, CoerceValue, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault);

        public double Value
        {
            get { return (double)GetValue(ValueProperty); }
            set { SetValue(ValueProperty, value); }
        }

        public static readonly DependencyProperty ValidationModeProperty =
            DependencyPropertyFactory.Register<ENumberValidationModes>(nameof(ValidationMode), typeof(NumericUpDown),
            ENumberValidationModes.Decimal, OnValidationModeChanged);

        public ENumberValidationModes ValidationMode
        {
            get { return (ENumberValidationModes)GetValue(ValidationModeProperty); }
            set { SetValue(ValidationModeProperty, value); }
        }

        public static readonly DependencyProperty MinimumProperty =
            DependencyPropertyFactory.Register<double>("Minimum", typeof(NumericUpDown), double.MinValue, OnMinimumChanged);

        public double Minimum
        {
            get { return (double)GetValue(MinimumProperty); }
            set { SetValue(MinimumProperty, value); }
        }

        public static readonly DependencyProperty MaximumProperty =
            DependencyPropertyFactory.Register<double>("Maximum", typeof(NumericUpDown), double.MaxValue, OnMaximumChanged);

        public double Maximum
        {
            get { return (double)GetValue(MaximumProperty); }
            set { SetValue(MaximumProperty, value); }
        }

        public static readonly DependencyProperty IncrementProperty =
            DependencyPropertyFactory.Register<double>("Increment", typeof(NumericUpDown), 1.0);

        public double Increment
        {
            get { return (double)GetValue(IncrementProperty); }
            set { SetValue(IncrementProperty, value); }
        }

        public static readonly DependencyProperty DecimalPlacesProperty =
            DependencyPropertyFactory.Register<int>("DecimalPlaces", typeof(NumericUpDown), 0, OnDecimalPlacesChanged);

        public int DecimalPlaces
        {
            get { return (int)GetValue(DecimalPlacesProperty); }
            set { SetValue(DecimalPlacesProperty, value); }
        }

        public static readonly DependencyProperty FormatStringProperty =
            DependencyPropertyFactory.Register<string>("FormatString", typeof(NumericUpDown), string.Empty, OnFormatStringChanged);

        public string FormatString
        {
            get { return (string)GetValue(FormatStringProperty); }
            set { SetValue(FormatStringProperty, value); }
        }

        public static readonly DependencyProperty IsReadOnlyProperty =
            DependencyPropertyFactory.Register<bool>("IsReadOnly", typeof(NumericUpDown), false, OnIsReadOnlyChanged);

        public bool IsReadOnly
        {
            get { return (bool)GetValue(IsReadOnlyProperty); }
            set { SetValue(IsReadOnlyProperty, value); }
        }

        public static readonly DependencyProperty ShowButtonsProperty =
            DependencyPropertyFactory.Register<bool>("ShowButtons", typeof(NumericUpDown), true);

        public bool ShowButtons
        {
            get { return (bool)GetValue(ShowButtonsProperty); }
            set { SetValue(ShowButtonsProperty, value); }
        }

        public static readonly DependencyProperty TextAlignmentProperty =
            DependencyPropertyFactory.Register<TextAlignment>("TextAlignment", typeof(NumericUpDown), TextAlignment.Right, OnTextAlignmentChanged);

        public TextAlignment TextAlignment
        {
            get { return (TextAlignment)GetValue(TextAlignmentProperty); }
            set { SetValue(TextAlignmentProperty, value); }
        }

        public static readonly DependencyProperty CultureProperty =
            DependencyPropertyFactory.Register<CultureInfo>("Culture", typeof(NumericUpDown), CultureInfo.CurrentCulture, OnCultureChanged);

        public CultureInfo Culture
        {
            get { return (CultureInfo)GetValue(CultureProperty); }
            set { SetValue(CultureProperty, value); }
        }

        public static readonly DependencyProperty UseThousandSeparatorProperty =
            DependencyPropertyFactory.Register<bool>("UseThousandSeparator", typeof(NumericUpDown), false, OnUseThousandSeparatorChanged);

        public bool UseThousandSeparator
        {
            get { return (bool)GetValue(UseThousandSeparatorProperty); }
            set { SetValue(UseThousandSeparatorProperty, value); }
        }

        public static readonly DependencyProperty AllowManualInputProperty =
            DependencyPropertyFactory.Register<bool>("AllowManualInput", typeof(NumericUpDown), true, OnAllowManualInputChanged);

        public bool AllowManualInput
        {
            get { return (bool)GetValue(AllowManualInputProperty); }
            set { SetValue(AllowManualInputProperty, value); }
        }

        public static readonly DependencyProperty AutoValidationProperty =
            DependencyPropertyFactory.Register<bool>("AutoValidation", typeof(NumericUpDown), false, OnAutoValidationChanged);

        public bool AutoValidation
        {
            get { return (bool)GetValue(AutoValidationProperty); }
            set { SetValue(AutoValidationProperty, value); }
        }

        public static readonly DependencyProperty AutoCorrectionModeProperty =
            DependencyPropertyFactory.Register<EAutoCorrectionModes>("AutoCorrectionMode", typeof(NumericUpDown),
            EAutoCorrectionModes.None, OnAutoCorrectionModeChanged);

        public EAutoCorrectionModes AutoCorrectionMode
        {
            get { return (EAutoCorrectionModes)GetValue(AutoCorrectionModeProperty); }
            set { SetValue(AutoCorrectionModeProperty, value); }
        }

        #endregion

        #region Events
        public static readonly RoutedEvent ValueChangedEvent = EventManager.RegisterRoutedEvent(
            "ValueChanged", RoutingStrategy.Bubble, typeof(RoutedPropertyChangedEventHandler<double>), typeof(NumericUpDown));

        public event RoutedPropertyChangedEventHandler<double> ValueChanged
        {
            add { AddHandler(ValueChangedEvent, value); }
            remove { RemoveHandler(ValueChangedEvent, value); }
        }

        public static readonly DependencyProperty ValidationErrorMessageProperty =
            DependencyPropertyFactory.Register<string>("ValidationErrorMessage", typeof(NumericUpDown), string.Empty);

        public string ValidationErrorMessage
        {
            get { return (string)GetValue(ValidationErrorMessageProperty); }
            set { SetValue(ValidationErrorMessageProperty, value); }
        }
        #endregion

        #region Override Methods
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            // Detach old event handlers
            DetachEventHandlers();

            // Get template parts
            _textBox = GetTemplateChild("PART_TextBox") as TextBox;
            _upButton = GetTemplateChild("PART_UpButton") as RepeatButton;
            _downButton = GetTemplateChild("PART_DownButton") as RepeatButton;

            // Attach new event handlers
            AttachEventHandlers();

            UpdateTextBoxText();
            UpdateManualInputState();
            UpdateTextAlignment();
        }
        #endregion

        #region Private Methods
        private void AttachEventHandlers()
        {
            if (_upButton != null)
                _upButton.Click += UpButton_Click;

            if (_downButton != null)
                _downButton.Click += DownButton_Click;

            if (_textBox != null)
            {
                _textBox.PreviewTextInput += TextBox_PreviewTextInput;
                _textBox.LostFocus += TextBox_LostFocus;
                _textBox.PreviewKeyDown += TextBox_PreviewKeyDown;
                _textBox.LostKeyboardFocus += TextBox_LostFocus;
                DataObject.AddPastingHandler(_textBox, TextBox_Pasting);

                if (AutoValidation)
                {
                    _textBox.TextChanged += TextBox_TextChanged;
                }
            }

            // Set up value property change notification for auto-validation
            if (AutoValidation && _valuePropertyDescriptor == null)
            {
                _valuePropertyDescriptor = DependencyPropertyDescriptor.FromProperty(ValueProperty, typeof(NumericUpDown));
                _valuePropertyDescriptor?.AddValueChanged(this, OnValueChangedForValidation);
            }
        }

        private void DetachEventHandlers()
        {
            if (_upButton != null)
                _upButton.Click -= UpButton_Click;

            if (_downButton != null)
                _downButton.Click -= DownButton_Click;

            if (_textBox != null)
            {
                _textBox.PreviewTextInput -= TextBox_PreviewTextInput;
                _textBox.LostFocus -= TextBox_LostFocus;
                _textBox.PreviewKeyDown -= TextBox_PreviewKeyDown;
                _textBox.LostKeyboardFocus -= TextBox_LostFocus;
                _textBox.TextChanged -= TextBox_TextChanged;
                DataObject.RemovePastingHandler(_textBox, TextBox_Pasting);
            }

            // Clean up value property change notification
            if (_valuePropertyDescriptor != null)
            {
                _valuePropertyDescriptor.RemoveValueChanged(this, OnValueChangedForValidation);
                _valuePropertyDescriptor = null;
            }
        }

        private static void OnValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is NumericUpDown control)
            {
                control.OnValueChanged((double)e.OldValue, (double)e.NewValue);
                control.UpdateTextBoxText();
            }
        }

        private static void OnMinimumChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is NumericUpDown control)
            {
                control.CoerceValue(ValueProperty);
                control.ValidateCurrentValue();
            }
        }

        private static void OnMaximumChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is NumericUpDown control)
            {
                control.CoerceValue(ValueProperty);
                control.ValidateCurrentValue();
            }
        }

        private static void OnDecimalPlacesChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is NumericUpDown control)
            {
                control.UpdateTextBoxText();
            }
        }

        private static void OnFormatStringChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is NumericUpDown control)
            {
                control.UpdateTextBoxText();
            }
        }

        private static void OnIsReadOnlyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is NumericUpDown control)
            {
                control.UpdateManualInputState();
            }
        }

        private static void OnTextAlignmentChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is NumericUpDown control)
            {
                control.UpdateTextAlignment();
            }
        }

        private static void OnAllowManualInputChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is NumericUpDown control)
            {
                control.UpdateManualInputState();
                control.AttachEventHandlers(); // Re-attach to update validation events
            }
        }

        private static void OnAutoValidationChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is NumericUpDown control)
            {
                control.AttachEventHandlers(); // Re-attach to update validation events
                control.ValidateCurrentValue();
            }
        }

        private static void OnAutoCorrectionModeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is NumericUpDown control)
            {
                // Initialize last valid value when RevertToLast mode is enabled
                if ((EAutoCorrectionModes)e.NewValue == EAutoCorrectionModes.RevertToLast)
                {
                    var currentValue = control.Value;
                    // Use static validation instead of instance method
                    if (!double.IsInfinity(currentValue) && !double.IsNaN(currentValue) &&
                        currentValue >= control.Minimum && currentValue <= control.Maximum)
                    {
                        control.SetValidValue(currentValue);
                    }
                    else
                    {
                        control.SetValidValue(control.Minimum);
                    }
                }
            }
        }

        private static void OnCultureChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is NumericUpDown control)
            {
                control.UpdateTextBoxText();
            }
        }

        private static void OnUseThousandSeparatorChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is NumericUpDown control)
            {
                control.UpdateTextBoxText();
            }
        }

        private static void OnValidationModeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is NumericUpDown control)
            {
                control.UpdateTextBoxText();
                control.ValidateCurrentValue();
            }
        }

        private static object CoerceValue(DependencyObject d, object baseValue)
        {
            if (d is NumericUpDown control && baseValue is double value)
            {
                // For auto-correction modes, we don't coerce here - let the events handle it
                // Only coerce for None mode to maintain original behavior for invalid input
                if (control.AutoCorrectionMode == EAutoCorrectionModes.None)
                {
                    return value; // Accept any value, let validation show errors
                }

                // For other modes, still validate the range but don't auto-correct here
                return value;
            }
            return baseValue;
        }

        private void OnValueChanged(double oldValue, double newValue)
        {
            // Track last valid value for auto-correction only when RevertToLast mode is active
            if (AutoCorrectionMode == EAutoCorrectionModes.RevertToLast)
            {
                // Only update if the new value is actually valid
                if (!double.IsInfinity(newValue) && !double.IsNaN(newValue) &&
                    newValue >= Minimum && newValue <= Maximum)
                {
                    _lastValidValue = newValue;
                }
            }

            // Always validate after value changes to show/hide error states
            ValidateCurrentValue();

            RoutedPropertyChangedEventArgs<double> args = new RoutedPropertyChangedEventArgs<double>(
                oldValue, newValue, ValueChangedEvent);
            RaiseEvent(args);
        }

        private void UpdateTextBoxText()
        {
            if (_textBox == null) return;

            var culture = Culture ?? CultureInfo.CurrentCulture;

            try
            {
                // Use custom format string if provided (highest priority)
                if (!string.IsNullOrEmpty(FormatString))
                {
                    _textBox.Text = Value.ToString(FormatString, culture);
                    return;
                }

                // Use ValidationMode-based formatting
                switch (ValidationMode)
                {
                    case ENumberValidationModes.Currency:
                        _textBox.Text = FormatAsCurrency(culture);
                        break;

                    case ENumberValidationModes.Percentage:
                        _textBox.Text = FormatAsPercentage(culture);
                        break;

                    case ENumberValidationModes.Integer:
                        _textBox.Text = FormatAsInteger(culture);
                        break;

                    case ENumberValidationModes.Decimal:
                    default:
                        _textBox.Text = FormatAsDecimal(culture);
                        break;
                }
            }
            catch (FormatException)
            {
                // Fallback to simple formatting if custom format fails
                _textBox.Text = Value.ToString(culture);
            }
        }

        private string FormatAsCurrency(CultureInfo culture)
        {
            string currencyFormat = DecimalPlaces > 0 ? $"C{DecimalPlaces}" : "C";
            return Value.ToString(currencyFormat, culture);
        }

        private string FormatAsPercentage(CultureInfo culture)
        {
            string percentFormat = $"P{DecimalPlaces}";
            return (Value / 100.0).ToString(percentFormat, culture);
        }

        private string FormatAsInteger(CultureInfo culture)
        {
            if (UseThousandSeparator)
            {
                return ((long)Value).ToString("N0", culture);
            }
            else
            {
                return ((long)Value).ToString(culture);
            }
        }

        private string FormatAsDecimal(CultureInfo culture)
        {
            if (DecimalPlaces > 0)
            {
                double factor = Math.Pow(10, DecimalPlaces);
                double truncatedValue = Math.Truncate(Value * factor) / factor;

                if (UseThousandSeparator)
                {
                    return truncatedValue.ToString($"N{DecimalPlaces}", culture);
                }
                else
                {
                    return truncatedValue.ToString($"F{DecimalPlaces}", culture);
                }
            }
            else
            {
                if (UseThousandSeparator)
                {
                    return ((long)Value).ToString("N0", culture);
                }
                else
                {
                    return ((long)Value).ToString(culture);
                }
            }
        }

        private void UpdateManualInputState()
        {
            if (_textBox != null)
            {
                _textBox.IsReadOnly = !AllowManualInput || IsReadOnly;
                _textBox.Background = new SolidColorBrush(Colors.Transparent);
            }
        }

        private void UpdateTextAlignment()
        {
            if (_textBox != null)
            {
                _textBox.TextAlignment = TextAlignment;
            }
        }

        private void ValidateCurrentValue()
        {
            // For None mode, we need to validate even if AutoValidation is false
            // because we need to show errors for invalid values
            if (AutoCorrectionMode == EAutoCorrectionModes.None || AutoValidation)
            {
                bool isValid = true;
                string errorMessage = null;
                double currentValue = Value;
                var culture = Culture ?? CultureInfo.CurrentCulture;

                // Check for invalid values
                if (double.IsInfinity(currentValue) || double.IsNaN(currentValue) ||
                    currentValue < Minimum || currentValue > Maximum)
                {
                    isValid = false;

                    // Use custom error message if provided, otherwise use default
                    if (!string.IsNullOrEmpty(ValidationErrorMessage))
                    {
                        errorMessage = ValidationErrorMessage;
                    }
                    else
                    {
                        if (double.IsInfinity(currentValue) || double.IsNaN(currentValue))
                        {
                            errorMessage = LocalizationManager.Instance.GetString("Validation_InvalidNumber");
                        }
                        else
                        {
                            var minValue = Minimum.ToString(culture);
                            var maxValue = Maximum.ToString(culture);
                            errorMessage = string.Format(
                                LocalizationManager.Instance.GetString("Validation_ValueRange"),
                                minValue, maxValue);
                        }
                    }
                }

                ValidationHelper.SetErrorState(this, !isValid, errorMessage);
            }
        }

        private void ValidateTextInput()
        {
            if (!AutoValidation || _textBox == null) return;

            bool isValid = true;
            string errorMessage = null;
            var culture = Culture ?? CultureInfo.CurrentCulture;

            // Use validation strategy for parsing instead of hardcoded logic
            var strategy = CreateValidationStrategy();
            if (!strategy.TryParse(_textBox.Text, culture, out double? value) || !value.HasValue)
            {
                isValid = false;
                errorMessage = LocalizationManager.Instance.GetString("Validation_InvalidNumber");
            }
            else
            {
                if (value.Value < Minimum || value.Value > Maximum)
                {
                    isValid = false;

                    if (!string.IsNullOrEmpty(ValidationErrorMessage))
                    {
                        errorMessage = ValidationErrorMessage;
                    }
                    else
                    {
                        var maxValue = Maximum.ToString(culture);
                        var minValue = Minimum.ToString(culture);
                        errorMessage = string.Format(
                            LocalizationManager.Instance.GetString("Validation_ValueRange"),
                            minValue, maxValue);
                    }
                }
            }

            ValidationHelper.SetErrorState(this, !isValid, errorMessage);
        }

        #endregion

        #region Event Handlers
        private void UpButton_Click(object sender, RoutedEventArgs e)
        {
            if (!IsReadOnly)
            {
                Value = Math.Min(Value + Increment, Maximum);
            }
        }

        private void DownButton_Click(object sender, RoutedEventArgs e)
        {
            if (!IsReadOnly)
            {
                Value = Math.Max(Value - Increment, Minimum);
            }
        }

        private void TextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = IsTextInput_Invalid(e.Text);
        }

        private bool IsTextInput_Invalid(string inputText)
        {
            if (string.IsNullOrEmpty(inputText) || _textBox == null)
                return false;

            // Use validation strategy to check if input characters are valid
            var strategy = CreateValidationStrategy();

            // Combine current text with new input to simulate the result
            string potentialText = _textBox.Text.Insert(_textBox.CaretIndex, inputText);

            // Check if the potential text would be valid for this strategy
            return !strategy.IsValidInput(potentialText);
        }

        private void TextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (_textBox == null) return;

            ProcessTextInput();
        }

        private void ProcessTextInput()
        {
            if (_textBox == null) return;

            var culture = Culture ?? CultureInfo.CurrentCulture;
            var strategy = CreateValidationStrategy();

            // Try to parse the current text
            bool canParse = strategy.TryParse(_textBox.Text, culture, out double? parsedValue);

            if (canParse && parsedValue.HasValue)
            {
                // Successfully parsed - check if it's in range
                if (IsValueInRange(parsedValue.Value))
                {
                    // Value is valid - set it and track for RevertToLast
                    SetValidValue(parsedValue.Value);
                }
                else
                {
                    // Value is out of range - apply auto-correction
                    HandleOutOfRangeValue(parsedValue.Value);
                }
            }
            else
            {
                // Parsing failed (e.g., "abc", empty string) - apply auto-correction
                HandleInvalidInput();
            }
        }

        private bool IsValueInRange(double value)
        {
            return !double.IsInfinity(value) && !double.IsNaN(value) &&
                   value >= Minimum && value <= Maximum;
        }

        private void SetValidValue(double value)
        {
            // Update last valid value for RevertToLast mode
            if (AutoCorrectionMode == EAutoCorrectionModes.RevertToLast)
            {
                _lastValidValue = value;
            }

            // Set the value
            Value = value;
        }

        private void HandleOutOfRangeValue(double invalidValue)
        {
            switch (AutoCorrectionMode)
            {
                case EAutoCorrectionModes.RevertToMinMax:
                    if (invalidValue < Minimum)
                        SetValidValue(Minimum);
                    else if (invalidValue > Maximum)
                        SetValidValue(Maximum);
                    break;

                case EAutoCorrectionModes.RevertToLast:
                    // Simply force the UI to display the current valid value
                    // The Value property already contains the correct value from binding
                    UpdateTextBoxText();
                    break;

                case EAutoCorrectionModes.Empty:
                    _textBox.Text = string.Empty;
                    // Don't change the Value property - this allows user to start fresh
                    break;

                case EAutoCorrectionModes.None:
                default:
                    // Set the invalid value and let validation show the error
                    Value = invalidValue;
                    break;
            }
        }

        private void HandleInvalidInput()
        {
            switch (AutoCorrectionMode)
            {
                case EAutoCorrectionModes.RevertToMinMax:
                    // For parsing failures, default to minimum
                    SetValidValue(Minimum);
                    break;

                case EAutoCorrectionModes.RevertToLast:
                    // Simply force the UI to display the current valid value
                    UpdateTextBoxText();
                    break;

                case EAutoCorrectionModes.Empty:
                    _textBox.Text = string.Empty;
                    break;

                case EAutoCorrectionModes.None:
                default:
                    // Revert text to show current valid value
                    UpdateTextBoxText();
                    break;
            }
        }

        private void TextBox_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            switch (e.Key)
            {
                case Key.Up:
                    UpButton_Click(this, new RoutedEventArgs());
                    e.Handled = true;
                    break;

                case Key.Down:
                    DownButton_Click(this, new RoutedEventArgs());
                    e.Handled = true;
                    break;

                case Key.Escape:
                    UpdateTextBoxText(); // Revert to current Value
                    e.Handled = true;
                    break;

                case Key.Enter:
                    ProcessTextInput(); // Use the same logic as LostFocus
                    e.Handled = true;
                    break;
            }
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ValidateTextInput();
        }

        private void TextBox_Pasting(object sender, DataObjectPastingEventArgs e)
        {
            if (e.DataObject.GetDataPresent(typeof(string)))
            {
                string pastedText = (string)e.DataObject.GetData(typeof(string));

                if (!IsValidPaste(pastedText))
                {
                    e.CancelCommand();
                }
            }
            else
            {
                e.CancelCommand();
            }
        }

        private bool IsValidPaste(string pastedText)
        {
            if (string.IsNullOrEmpty(pastedText) || _textBox == null)
                return false;

            var culture = Culture ?? CultureInfo.CurrentCulture;
            var strategy = CreateValidationStrategy();

            // Get the text that would result after paste
            int selectionStart = _textBox.SelectionStart;
            int selectionLength = _textBox.SelectionLength;
            string currentText = _textBox.Text ?? string.Empty;

            // Remove selected text and insert pasted text
            string textAfterPaste = currentText.Remove(selectionStart, selectionLength)
                                               .Insert(selectionStart, pastedText);

            if (!strategy.TryParse(textAfterPaste, culture, out double? parsedValue))
            {
                return false;
            }

            if (!parsedValue.HasValue)
            {
                return false;
            }

            if (!IsValueInRange(parsedValue.Value))
            {
                return false;
            }

            return true;
        }

        private void OnValueChangedForValidation(object sender, EventArgs e)
        {
            ValidateCurrentValue();
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            UpdateTextBoxText();
        }

        private void OnUnloaded(object sender, RoutedEventArgs e)
        {
            LocalizationManager.Instance.PropertyChanged -= OnLocalizationChanged;
            DetachEventHandlers();
        }

        private void OnLocalizationChanged(object sender, PropertyChangedEventArgs e)
        {
            UpdateTextBoxText();
        }
        #endregion

        private IInputValidationStrategy<double?> CreateValidationStrategy()
        {
            switch (ValidationMode)
            {
                case ENumberValidationModes.Decimal:
                    return new DecimalValidationStrategy();
                case ENumberValidationModes.Integer:
                    return new IntegerValidationStrategy();
                case ENumberValidationModes.Currency:
                    return new CurrencyValidationStrategy();
                case ENumberValidationModes.Percentage:
                    return new PercentageValidationStrategy();
                default:
                    return new DecimalValidationStrategy();
            }
        }
    }
}