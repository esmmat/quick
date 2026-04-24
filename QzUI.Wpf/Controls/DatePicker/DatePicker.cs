using QzUI.Common;
using QzUI.Common.ValidationStrategy;
using QzUI.Localization;
using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;

namespace QzUI
{
    public class DatePicker : Control
    {
        private TextBox _textBox;
        private Button _calendarButton;
        private Popup _popup;
        private System.Windows.Controls.Calendar _calendar;
        private readonly DateValidationStrategy _dateStrategy = new DateValidationStrategy();

        static DatePicker()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(DatePicker),
                new FrameworkPropertyMetadata(typeof(DatePicker)));
        }

        public DatePicker()
        {
            this.Loaded += OnLoaded;
            this.Unloaded += OnUnloaded;
            Culture = CultureInfo.CurrentCulture;
            SelectedDate = DateTime.Today;
            LocalizationManager.Instance.PropertyChanged += OnLocalizationChanged;
        }

        #region Dependency Properties

        public static readonly DependencyProperty SelectedDateProperty =
            DependencyPropertyFactory.RegisterFramework<DateTime?>(nameof(SelectedDate), typeof(DatePicker), null, true, OnSelectedDateChanged);

        public static readonly DependencyProperty IsReadOnlyProperty =
            DependencyPropertyFactory.Register<bool>(nameof(IsReadOnly), typeof(DatePicker), false);

        public static readonly DependencyProperty CultureProperty =
            DependencyProperty.Register(nameof(Culture), typeof(CultureInfo), typeof(DatePicker),
                new PropertyMetadata(CultureInfo.CurrentCulture, OnCultureChanged));

        public DateTime? SelectedDate
        {
            get { return (DateTime?)GetValue(SelectedDateProperty); }
            set { SetValue(SelectedDateProperty, value); }
        }

        public bool IsReadOnly
        {
            get { return (bool)GetValue(IsReadOnlyProperty); }
            set { SetValue(IsReadOnlyProperty, value); }
        }

        public CultureInfo Culture
        {
            get { return (CultureInfo)GetValue(CultureProperty); }
            set { SetValue(CultureProperty, value); }
        }

        #endregion

        #region Routed Events

        public static readonly RoutedEvent SelectedDateChangedEvent =
            EventManager.RegisterRoutedEvent(nameof(SelectedDateChanged), RoutingStrategy.Bubble,
                typeof(RoutedEventHandler), typeof(DatePicker));

        public event RoutedEventHandler SelectedDateChanged
        {
            add { AddHandler(SelectedDateChangedEvent, value); }
            remove { RemoveHandler(SelectedDateChangedEvent, value); }
        }

        #endregion

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            _textBox = GetTemplateChild("PART_TextBox") as TextBox;
            _calendarButton = GetTemplateChild("PART_CalendarButton") as Button;
            _popup = GetTemplateChild("PART_Popup") as Popup;
            _calendar = GetTemplateChild("PART_Calendar") as System.Windows.Controls.Calendar;

            if (_textBox != null)
            {
                _textBox.KeyDown += OnTextBoxKeyDown;
                _textBox.TextChanged += OnTextBoxTextChanged;
                _textBox.LostFocus += OnTextBoxLostFocus;
                _textBox.PreviewTextInput += OnPreviewTextInput;
            }

            if (_calendarButton != null)
            {
                _calendarButton.Click += OnCalendarButtonClick;
            }

            if (_calendar != null)
            {
                _calendar.SelectedDatesChanged += OnCalendarSelectedDatesChanged;
            }

            if (_popup != null)
            {
                _popup.Opened += OnPopupOpened;
                _popup.Closed += OnPopupClosed;
            }

            UpdateTextBox();
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            Culture = CultureInfo.CurrentCulture;
            UpdateTextBox();

            // Establish binding for DataGrid template scenarios if needed
            var bindingExpression = this.GetBindingExpression(SelectedDateProperty);
            if (bindingExpression == null && this.DataContext != null)
            {
                var binding = new Binding("Date")
                {
                    Mode = BindingMode.TwoWay,
                    UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
                };

                BindingOperations.SetBinding(this, SelectedDateProperty, binding);
            }
        }

        private void OnUnloaded(object sender, RoutedEventArgs e)
        {
            LocalizationManager.Instance.PropertyChanged -= OnLocalizationChanged;

            // Clean up template control event handlers
            if (_popup != null)
            {
                _popup.Closed -= OnPopupClosed;
                _popup.Opened -= OnPopupOpened;
            }

            if (_calendar != null)
            {
                _calendar.SelectedDatesChanged -= OnCalendarSelectedDatesChanged;
            }

            if (_calendarButton != null)
            {
                _calendarButton.Click -= OnCalendarButtonClick;
            }

            if (_textBox != null)
            {
                _textBox.KeyDown -= OnTextBoxKeyDown;
                _textBox.TextChanged -= OnTextBoxTextChanged;
                _textBox.LostFocus -= OnTextBoxLostFocus;
                _textBox.PreviewTextInput -= OnPreviewTextInput;
            }
        }

        private void OnLocalizationChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(LocalizationManager.CurrentCulture) || string.IsNullOrEmpty(e.PropertyName))
            {
                Culture = CultureInfo.CurrentCulture;
                UpdateTextBox();
            }
        }

        private void OnTextBoxKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                ParseTextBoxDate();
                e.Handled = true;
            }
            else if (e.Key == Key.Escape)
            {
                UpdateTextBox();
                e.Handled = true;
            }
        }

        private void OnTextBoxLostFocus(object sender, RoutedEventArgs e)
        {
            if (!IsReadOnly)
            {
                ParseTextBoxDate();
            }
        }

        private void OnCalendarButtonClick(object sender, RoutedEventArgs e)
        {
            if (_popup != null && _calendar != null)
            {
                if (!_popup.IsOpen)
                {
                    _calendar.SelectedDate = SelectedDate;
                    _calendar.DisplayDate = SelectedDate ?? DateTime.Today;

                    this.Dispatcher.BeginInvoke(new Action(() =>
                    {
                        if (_popup != null && !_popup.IsOpen)
                        {
                            _popup.IsOpen = true;
                        }
                    }), System.Windows.Threading.DispatcherPriority.Render);
                }
                else
                {
                    _popup.IsOpen = false;
                }
            }
        }

        private void OnCalendarSelectedDatesChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_calendar != null && _calendar.SelectedDate.HasValue)
            {
                SelectedDate = _calendar.SelectedDate.Value;

                if (_popup != null)
                {
                    _popup.IsOpen = false;
                }
            }
        }

        private void OnPopupOpened(object sender, EventArgs e)
        {
            if (_calendar != null)
            {
                _calendar.SelectedDate = SelectedDate;
                _calendar.DisplayDate = SelectedDate ?? DateTime.Today;
                var culture = Culture ?? CultureInfo.CurrentCulture;
                _calendar.Language = System.Windows.Markup.XmlLanguage.GetLanguage(culture.Name);
            }
        }

        private void OnPopupClosed(object sender, EventArgs e)
        {
            if (_textBox != null)
            {
                _textBox.Focus();
            }
        }

        private void ParseTextBoxDate()
        {
            if (_textBox != null)
            {
                var culture = Culture ?? CultureInfo.CurrentCulture;

                try
                {
                    if (_dateStrategy.TryParse(_textBox.Text, culture, out DateTime? parsedDate))
                    {
                        SelectedDate = parsedDate;
                        this.SetValidationErrorState(false); // Clear any existing error when parsing succeeds
                    }
                    else
                    {
                        // Invalid input - set error and revert to previous valid value
                        SetValidationErrorState(true, Properties.Resources.DatePicker_InvalidDate);
                        UpdateTextBox();
                    }
                }
                catch (Exception)
                {
                    SetValidationErrorState(true, Properties.Resources.DatePicker_InvalidDate);
                    UpdateTextBox();
                }
            }
        }

        private void UpdateTextBox()
        {
            if (_textBox != null)
            {
                var culture = Culture ?? CultureInfo.CurrentCulture;
                string newText = SelectedDate?.ToString("d", culture) ?? string.Empty;
                _textBox.Text = newText;
            }
        }

        private void OnTextBoxTextChanged(object sender, TextChangedEventArgs e)
        {
            if (_textBox != null)
            {
                // Clear any previous error state when user starts typing
                this.SetValidationErrorState(false);

                if (!string.IsNullOrEmpty(_textBox.Text))
                {
                    // Use DateValidationStrategy to check if input format is potentially valid
                    bool isValidFormat = _dateStrategy.IsValidInput(_textBox.Text);

                    if (!isValidFormat)
                    {
                        SetValidationErrorState(true, Properties.Resources.DatePicker_InvalidDate);
                    }
                }
            }
        }

        private void OnPreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            // Use DateValidationStrategy to validate just the characters being typed
            if (!_dateStrategy.IsValidInput(e.Text))
            {
                e.Handled = true; // Block invalid characters
            }
        }

        private static void OnSelectedDateChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var datePicker = d as DatePicker;
            if (datePicker != null)
            {
                datePicker.UpdateTextBox();
                datePicker.RaiseEvent(new RoutedEventArgs(SelectedDateChangedEvent));
            }
        }

        private static void OnCultureChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var datePicker = d as DatePicker;
            if (datePicker != null)
            {
                var culture = (CultureInfo)e.NewValue ?? CultureInfo.CurrentCulture;

                datePicker.UpdateTextBox();

                // Update calendar language if it exists
                if (datePicker._calendar != null)
                {
                    datePicker._calendar.Language = System.Windows.Markup.XmlLanguage.GetLanguage(culture.Name);
                }
            }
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
    }
}
