using QzUI.Common;
using QzUI.Common.ValidationStrategy;
using QzUI.Localization;
using System;
using System.ComponentModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;

namespace QzUI
{
    public class TimePicker : Control
    {
        private TextBox _textBox;
        private Button _clockButton;
        private Popup _popup;

        // Slider controls
        private Slider _hourSlider;
        private Slider _minuteSlider;
        private TextBlock _timeDisplay;
        private TextBlock _hourValue;
        private TextBlock _minuteValue;
        private ToggleButton _amButton;
        private ToggleButton _pmButton;

        // Dropdown controls
        private ComboBox _hourComboBox;
        private ComboBox _minuteComboBox;

        // Action buttons
        private Button _cancelButton;
        private Button _applyButton;

        private TimeSpan? _temporaryTime;
        private bool _isUpdating = false;
        private readonly TimeValidationStrategy _timeValidationStrategy = new TimeValidationStrategy();

        static TimePicker()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(TimePicker),
                new FrameworkPropertyMetadata(typeof(TimePicker)));
        }

        public TimePicker()
        {
            this.Loaded += OnLoaded;
            this.Unloaded += OnUnloaded;

            // Initialize with current culture
            Culture = CultureInfo.CurrentCulture;
            LocalizationManager.Instance.PropertyChanged += OnLocalizationChanged;
        }

        #region Dependency Properties

        public static readonly DependencyProperty SelectedTimeProperty =
            DependencyPropertyFactory.RegisterFramework<TimeSpan?>("SelectedTime", typeof(TimePicker), null, true, OnSelectedTimeChanged);

        public static readonly DependencyProperty CultureProperty =
            DependencyPropertyFactory.Register<CultureInfo>("Culture", typeof(TimePicker), CultureInfo.CurrentCulture, OnCultureChanged);

        public TimeSpan? SelectedTime
        {
            get { return (TimeSpan?)GetValue(SelectedTimeProperty); }
            set { SetValue(SelectedTimeProperty, value); }
        }

        public CultureInfo Culture
        {
            get { return (CultureInfo)GetValue(CultureProperty); }
            set { SetValue(CultureProperty, value); }
        }

        #endregion

        #region Events

        public static readonly RoutedEvent SelectedTimeChangedEvent =
            EventManager.RegisterRoutedEvent("SelectedTimeChanged", RoutingStrategy.Bubble,
                typeof(RoutedEventHandler), typeof(TimePicker));

        public event RoutedEventHandler SelectedTimeChanged
        {
            add { AddHandler(SelectedTimeChangedEvent, value); }
            remove { RemoveHandler(SelectedTimeChangedEvent, value); }
        }

        #endregion

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            // Get template parts
            _textBox = GetTemplateChild("PART_TextBox") as TextBox;
            _clockButton = GetTemplateChild("PART_ClockButton") as Button;
            _popup = GetTemplateChild("PART_Popup") as Popup;

            // Slider controls
            _hourSlider = GetTemplateChild("PART_HourSlider") as Slider;
            _minuteSlider = GetTemplateChild("PART_MinuteSlider") as Slider;
            _timeDisplay = GetTemplateChild("PART_TimeDisplay") as TextBlock;
            _hourValue = GetTemplateChild("PART_HourValue") as TextBlock;
            _minuteValue = GetTemplateChild("PART_MinuteValue") as TextBlock;

            // Dropdown controls
            _hourComboBox = GetTemplateChild("PART_HourComboBox") as ComboBox;
            _minuteComboBox = GetTemplateChild("PART_MinuteComboBox") as ComboBox;

            // AM/PM buttons (both styles use same names)
            _amButton = GetTemplateChild("PART_AMButton") as ToggleButton;
            _pmButton = GetTemplateChild("PART_PMButton") as ToggleButton;

            // Action buttons
            _cancelButton = GetTemplateChild("PART_CancelButton") as Button;
            _applyButton = GetTemplateChild("PART_ApplyButton") as Button;

            AttachEventHandlers();
            InitializeControls();
            UpdateCultureSpecificContent();
            UpdateDisplay();
        }

        private void AttachEventHandlers()
        {
            // Main control events
            if (_textBox != null)
            {
                _textBox.KeyDown += OnTextBoxKeyDown;
                _textBox.TextChanged += OnTextBoxTextChanged;
                _textBox.LostFocus += OnTextBoxLostFocus;
                _textBox.PreviewTextInput += OnPreviewTextInput;
            }
            if (_clockButton != null)
                _clockButton.Click += OnClockButtonClick;
            if (_popup != null)
                _popup.Opened += OnPopupOpened;

            // Slider events with mouse wheel support
            if (_hourSlider != null)
            {
                _hourSlider.ValueChanged += OnSliderValueChanged;
                _hourSlider.MouseWheel += OnHourSliderMouseWheel;
            }
            if (_minuteSlider != null)
            {
                _minuteSlider.ValueChanged += OnSliderValueChanged;
                _minuteSlider.MouseWheel += OnMinuteSliderMouseWheel;
            }

            // Dropdown events
            if (_hourComboBox != null)
                _hourComboBox.SelectionChanged += OnComboBoxSelectionChanged;
            if (_minuteComboBox != null)
                _minuteComboBox.SelectionChanged += OnComboBoxSelectionChanged;

            // AM/PM events
            if (_amButton != null)
                _amButton.Click += OnAmPmButtonClick;
            if (_pmButton != null)
                _pmButton.Click += OnAmPmButtonClick;

            // Action button events
            if (_cancelButton != null)
                _cancelButton.Click += OnCancelClick;
            if (_applyButton != null)
                _applyButton.Click += OnApplyClick;
        }

        private void DetachEventHandlers()
        {
            // Main control events
            if (_textBox != null)
            {
                _textBox.KeyDown -= OnTextBoxKeyDown;
                _textBox.TextChanged -= OnTextBoxTextChanged;
                _textBox.LostFocus -= OnTextBoxLostFocus;
                _textBox.PreviewTextInput -= OnPreviewTextInput;
            }
            if (_clockButton != null)
                _clockButton.Click -= OnClockButtonClick;
            if (_popup != null)
                _popup.Opened -= OnPopupOpened;

            // Slider events with mouse wheel support
            if (_hourSlider != null)
            {
                _hourSlider.ValueChanged -= OnSliderValueChanged;
                _hourSlider.MouseWheel -= OnHourSliderMouseWheel;
            }
            if (_minuteSlider != null)
            {
                _minuteSlider.ValueChanged -= OnSliderValueChanged;
                _minuteSlider.MouseWheel -= OnMinuteSliderMouseWheel;
            }

            // Dropdown events
            if (_hourComboBox != null)
                _hourComboBox.SelectionChanged -= OnComboBoxSelectionChanged;
            if (_minuteComboBox != null)
                _minuteComboBox.SelectionChanged -= OnComboBoxSelectionChanged;

            // AM/PM events
            if (_amButton != null)
                _amButton.Click -= OnAmPmButtonClick;
            if (_pmButton != null)
                _pmButton.Click -= OnAmPmButtonClick;

            // Action button events
            if (_cancelButton != null)
                _cancelButton.Click -= OnCancelClick;
            if (_applyButton != null)
                _applyButton.Click -= OnApplyClick;
        }

        private void InitializeControls()
        {
            // Initialize minute dropdown  ALL minutes from 0 to 59
            if (_minuteComboBox != null)
            {
                _minuteComboBox.Items.Clear();
                for (int i = 0; i < 60; i++)
                {
                    _minuteComboBox.Items.Add(i.ToString("00"));
                }
            }
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            Culture = CultureInfo.CurrentCulture;
            UpdateDisplay();

            // Establish binding for DataGrid template scenarios if needed
            var bindingExpression = this.GetBindingExpression(SelectedTimeProperty);
            if (bindingExpression == null && this.DataContext != null)
            {
                var binding = new Binding("Time") // Or whatever property name makes sense
                {
                    Mode = BindingMode.TwoWay,
                    UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
                };

                BindingOperations.SetBinding(this, SelectedTimeProperty, binding);
            }
        }

        private void OnTextBoxKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                ParseTextBoxTime();
                e.Handled = true;
            }
        }

        private void OnTextBoxTextChanged(object sender, TextChangedEventArgs e)
        {
            if (_textBox != null)
            {
                // Clear any previous error state when user starts typing
                ClearValidationErrorState();

                if (!string.IsNullOrEmpty(_textBox.Text))
                {
                    // Use TimeValidationStrategy to check if input format is potentially valid
                    bool isValidFormat = _timeValidationStrategy.IsValidInput(_textBox.Text);

                    if (!isValidFormat)
                    {
                        SetValidationErrorState(true, Properties.Resources.TimePicker_InvalidTimeFormat);
                    }
                }
            }
        }

        private void OnTextBoxLostFocus(object sender, RoutedEventArgs e)
        {
            // Validate and parse when user leaves the textbox
            ParseTextBoxTime();
        }

        private void OnPreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            // Use TimeValidationStrategy to validate just the characters being typed
            if (!_timeValidationStrategy.IsValidInput(e.Text))
            {
                e.Handled = true; // Block invalid characters
            }
        }

        private void OnClockButtonClick(object sender, RoutedEventArgs e)
        {
            if (_popup != null)
            {
                _popup.IsOpen = !_popup.IsOpen;
            }
        }

        private void OnPopupOpened(object sender, EventArgs e)
        {
            _temporaryTime = SelectedTime ?? new TimeSpan(12, 0, 0);
            UpdatePopupControls();
        }

        private void OnSliderValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (_isUpdating) return;
            UpdateTemporaryTimeFromSliders();
        }

        private void OnComboBoxSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_isUpdating) return;
            UpdateTemporaryTimeFromComboBoxes();
        }

        private void OnAmPmButtonClick(object sender, RoutedEventArgs e)
        {
            if (_isUpdating) return;

            var button = sender as ToggleButton;
            var culture = Culture ?? CultureInfo.CurrentCulture;
            bool isAM = button?.Content.ToString() == culture.DateTimeFormat.AMDesignator;

            _isUpdating = true;
            if (_amButton != null) _amButton.IsChecked = isAM;
            if (_pmButton != null) _pmButton.IsChecked = !isAM;
            _isUpdating = false;

            UpdateTemporaryTime();
        }

        private void OnCancelClick(object sender, RoutedEventArgs e)
        {
            if (_popup != null)
                _popup.IsOpen = false;
        }

        private void OnApplyClick(object sender, RoutedEventArgs e)
        {
            SelectedTime = _temporaryTime;
            if (_popup != null)
                _popup.IsOpen = false;
        }

        // Mouse wheel event handlers for sliders
        private void OnHourSliderMouseWheel(object sender, MouseWheelEventArgs e)
        {
            if (_hourSlider == null) return;

            double delta = e.Delta > 0 ? 1 : -1;
            double newValue = _hourSlider.Value + delta;
            newValue = Math.Max(_hourSlider.Minimum, Math.Min(_hourSlider.Maximum, newValue));
            _hourSlider.Value = newValue;

            // Mark event as handled so it doesn't bubble up
            e.Handled = true;
        }

        private void OnMinuteSliderMouseWheel(object sender, MouseWheelEventArgs e)
        {
            if (_minuteSlider == null) return;

            double delta = e.Delta > 0 ? 1 : -1;

            double newValue = _minuteSlider.Value + delta;
            newValue = Math.Max(_minuteSlider.Minimum, Math.Min(_minuteSlider.Maximum, newValue));

            _minuteSlider.Value = newValue;
            e.Handled = true;
        }

        private void UpdatePopupControls()
        {
            if (!_temporaryTime.HasValue) return;

            _isUpdating = true;
            var time = _temporaryTime.Value;
            var culture = Culture ?? CultureInfo.CurrentCulture;
            bool is24Hour = Is24HourFormat(culture);

            if (_hourSlider != null)
            {
                if (is24Hour)
                {
                    _hourSlider.Value = time.Hours;
                }
                else
                {
                    int displayHour = ConvertTo12HourDisplay(time.Hours);
                    _hourSlider.Value = displayHour;
                }
            }
            if (_minuteSlider != null)
                _minuteSlider.Value = time.Minutes;

            if (_hourComboBox != null)
            {
                if (is24Hour)
                {
                    _hourComboBox.SelectedItem = time.Hours.ToString("00");
                }
                else
                {
                    int displayHour = ConvertTo12HourDisplay(time.Hours);
                    _hourComboBox.SelectedItem = displayHour.ToString();
                }
            }
            if (_minuteComboBox != null)
            {
                _minuteComboBox.SelectedItem = time.Minutes.ToString("00");
            }

            if (!is24Hour)
            {
                bool isAM = time.Hours < 12;
                if (_amButton != null) _amButton.IsChecked = isAM;
                if (_pmButton != null) _pmButton.IsChecked = !isAM;
            }

            UpdateDisplays();
            _isUpdating = false;
        }

        private void UpdateTemporaryTimeFromSliders()
        {
            if (_hourSlider == null || _minuteSlider == null) return;

            int hour = (int)_hourSlider.Value;
            int minute = (int)_minuteSlider.Value;

            var culture = Culture ?? CultureInfo.CurrentCulture;
            bool is24Hour = Is24HourFormat(culture);

            if (!is24Hour)
            {
                // 12-hour format: convert to 24-hour
                bool isPM = _pmButton?.IsChecked == true;
                hour = ConvertTo24Hour(hour, isPM);
            }

            _temporaryTime = new TimeSpan(hour, minute, 0);
            UpdateDisplays();
        }

        private void UpdateTemporaryTimeFromComboBoxes()
        {
            if (_hourComboBox?.SelectedItem == null || _minuteComboBox?.SelectedItem == null) return;

            int hour = int.Parse(_hourComboBox.SelectedItem.ToString());
            int minute = int.Parse(_minuteComboBox.SelectedItem.ToString());

            var culture = Culture ?? CultureInfo.CurrentCulture;
            bool is24Hour = Is24HourFormat(culture);

            if (!is24Hour)
            {
                // 12-hour format: convert to 24-hour
                bool isPM = _pmButton?.IsChecked == true;
                hour = ConvertTo24Hour(hour, isPM);
            }

            _temporaryTime = new TimeSpan(hour, minute, 0);
        }

        private void UpdateTemporaryTime()
        {
            if (!_temporaryTime.HasValue) return;

            var time = _temporaryTime.Value;
            var culture = Culture ?? CultureInfo.CurrentCulture;
            bool is24Hour = Is24HourFormat(culture);

            if (!is24Hour)
            {
                // Only update for 12-hour format
                int hour = time.Hours;
                bool isPM = _pmButton?.IsChecked == true;
                int displayHour = ConvertTo12HourDisplay(hour);

                hour = ConvertTo24Hour(displayHour, isPM);

                _temporaryTime = new TimeSpan(hour, time.Minutes, 0);
            }
            // For 24-hour format, no conversion needed

            UpdateDisplays();
        }

        private void UpdateDisplays()
        {
            if (!_temporaryTime.HasValue) return;

            var time = _temporaryTime.Value;
            var dateTime = DateTime.Today.Add(time);
            var culture = Culture ?? CultureInfo.CurrentCulture;
            bool is24Hour = Is24HourFormat(culture);
            string timeString = dateTime.ToString("t", culture);

            if (_timeDisplay != null)
                _timeDisplay.Text = timeString;

            if (_hourValue != null)
            {
                if (is24Hour)
                {
                    _hourValue.Text = time.Hours.ToString("00", culture);
                }
                else
                {
                    int displayHour = ConvertTo12HourDisplay(time.Hours);
                    _hourValue.Text = displayHour.ToString(culture);
                }
            }

            if (_minuteValue != null)
                _minuteValue.Text = time.Minutes.ToString("00", culture);
        }

        private void UpdateDisplay()
        {
            if (_textBox != null)
            {
                if (SelectedTime.HasValue)
                {
                    var dateTime = DateTime.Today.Add(SelectedTime.Value);
                    var culture = Culture ?? CultureInfo.CurrentCulture;
                    _textBox.Text = dateTime.ToString("t", culture);
                }
                else
                {
                    _textBox.Text = string.Empty;
                }
            }
        }

        private void ParseTextBoxTime()
        {
            if (_textBox != null)
            {
                var culture = Culture ?? CultureInfo.CurrentCulture;

                try
                {
                    if (_timeValidationStrategy.TryParse(_textBox.Text, culture, out TimeSpan? parsedTime))
                    {
                        SelectedTime = parsedTime;
                        ClearValidationErrorState(); // Clear any existing error when parsing succeeds
                    }
                    else
                    {
                        // Invalid input - set error and revert to previous valid value
                        SetValidationErrorState(true, Properties.Resources.TimePicker_InvalidTimeFormat);
                        UpdateDisplay();
                    }
                }
                catch (Exception)
                {
                    SetValidationErrorState(true, Properties.Resources.TimePicker_InvalidTimeFormat);
                    UpdateDisplay();
                }
            }
        }

        private static void OnSelectedTimeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var timePicker = d as TimePicker;
            if (timePicker != null)
            {
                timePicker.UpdateDisplay();
                timePicker.RaiseEvent(new RoutedEventArgs(SelectedTimeChangedEvent));
            }
        }

        private static void OnCultureChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var timePicker = d as TimePicker;
            if (timePicker != null)
            {
                timePicker.UpdateCultureSpecificContent();
                timePicker.UpdateDisplay();
            }
        }

        private void UpdateCultureSpecificContent()
        {
            var culture = Culture ?? CultureInfo.CurrentCulture;
            bool is24HourFormat = Is24HourFormat(culture);

            // Update AM/PM button visibility and content
            if (_amButton != null)
            {
                _amButton.Content = culture.DateTimeFormat.AMDesignator;
                _amButton.Visibility = is24HourFormat ? Visibility.Collapsed : Visibility.Visible;
            }
            if (_pmButton != null)
            {
                _pmButton.Content = culture.DateTimeFormat.PMDesignator;
                _pmButton.Visibility = is24HourFormat ? Visibility.Collapsed : Visibility.Visible;
            }

            UpdateLocalizedButtonContent();
            UpdateHourRange(is24HourFormat);
        }

        private bool Is24HourFormat(CultureInfo culture)
        {
            string timePattern = culture.DateTimeFormat.ShortTimePattern;
            return !timePattern.Contains("t");
        }

        private void UpdateHourRange(bool is24Hour)
        {
            if (_hourComboBox != null)
            {
                _hourComboBox.Items.Clear();
                if (is24Hour)
                {
                    // 24-hour format: 0-23
                    for (int i = 0; i < 24; i++)
                    {
                        _hourComboBox.Items.Add(i.ToString("00"));
                    }
                }
                else
                {
                    // 12-hour format: 1-12
                    for (int i = 1; i <= 12; i++)
                    {
                        _hourComboBox.Items.Add(i.ToString());
                    }
                }
            }

            // Update slider range
            if (_hourSlider != null)
            {
                if (is24Hour)
                {
                    _hourSlider.Minimum = 0;
                    _hourSlider.Maximum = 23;
                }
                else
                {
                    _hourSlider.Minimum = 1;
                    _hourSlider.Maximum = 12;
                }
            }
        }

        private void OnUnloaded(object sender, RoutedEventArgs e)
        {
            LocalizationManager.Instance.PropertyChanged -= OnLocalizationChanged;
            DetachEventHandlers();
        }

        private void OnLocalizationChanged(object sender, PropertyChangedEventArgs e)
        {
            // Update button content when culture changes
            if (e.PropertyName == nameof(LocalizationManager.CurrentCulture) || string.IsNullOrEmpty(e.PropertyName))
            {
                // Update culture to current system culture when localization changes
                Culture = CultureInfo.CurrentCulture;
                UpdateLocalizedButtonContent();
                UpdateCultureSpecificContent();
            }
        }

        private void UpdateLocalizedButtonContent()
        {
            if (_cancelButton != null)
            {
                _cancelButton.Content = LocalizationManager.Instance.GetString("Common_Cancel");
                _cancelButton.Width = double.NaN;
                _cancelButton.MinWidth = 60;
            }
            if (_applyButton != null)
            {
                _applyButton.Content = LocalizationManager.Instance.GetString("Common_Apply");
                _applyButton.Width = double.NaN;
                _applyButton.MinWidth = 60;
            }
        }

        #region Helper Methods

        /// <summary>
        /// Converts 24-hour format to 12-hour display format (1-12)
        /// </summary>
        private int ConvertTo12HourDisplay(int hour24)
        {
            return hour24 == 0 ? 12 : (hour24 > 12 ? hour24 - 12 : hour24);
        }

        /// <summary>
        /// Converts 12-hour display format to 24-hour format
        /// </summary>
        private int ConvertTo24Hour(int hour12, bool isPM)
        {
            if (isPM && hour12 != 12) return hour12 + 12;
            if (!isPM && hour12 == 12) return 0;
            return hour12;
        }

        private void SetValidationErrorState(bool hasError, string errorMessage = null)
        {
            if (hasError)
            {
                // Use ValidationHelper to set error state that the XAML template recognizes
                ValidationHelper.SetErrorState(this, true, errorMessage);

                // Also set error state on the textbox for tooltip
                if (_textBox != null && !string.IsNullOrEmpty(errorMessage))
                {
                    _textBox.ToolTip = errorMessage;
                }
            }
            else
            {
                // Clear error state
                ValidationHelper.ClearErrorState(this);

                if (_textBox != null)
                {
                    _textBox.ToolTip = null;
                }
            }
        }

        /// <summary>
        /// Clears any validation error state
        /// </summary>
        private void ClearValidationErrorState()
        {
            SetValidationErrorState(false);
        }

        #endregion
    }
}