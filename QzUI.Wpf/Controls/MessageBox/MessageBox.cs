using QzUI.Common;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace QzUI
{
    public enum MessageBoxType
    {
        Information,
        Warning,
        Error,
        Confirmation,
        CriticalConfirmation,
        Notification,
        Question
    }

    public enum MessageBoxButtons
    {
        OK,
        OKCancel,
        YesNo,
        YesNoCancel
    }

    public enum MessageBoxResult
    {
        None = 0,
        OK = 1,
        Cancel = 2,
        Yes = 6,
        No = 7
    }

    public enum MessageBoxDefaultButton
    {
        Button1,
        Button2,
        Button3
    }

    public class MessageBox : Window
    {
        private MessageBoxResult _result = MessageBoxResult.None;
        private bool _useCustomButtonTexts = false;

        static MessageBox()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(MessageBox),
                new FrameworkPropertyMetadata(typeof(MessageBox)));
        }

        public MessageBox()
        {
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            WindowStyle = WindowStyle.None;
            ResizeMode = ResizeMode.NoResize;
            ShowInTaskbar = false;
            SizeToContent = SizeToContent.WidthAndHeight;
            MinWidth = 400;
            MaxWidth = 700;
            IconFontFamily = IconFontHelper.IconFontFamily;
            this.Closed += MessageBox_Closed;
        }

        #region Dependency Properties

        public static readonly DependencyProperty MessageProperty =
            DependencyPropertyFactory.Register<string>(
                nameof(Message), typeof(MessageBox), string.Empty);

        public static readonly DependencyProperty DetailsProperty =
            DependencyPropertyFactory.Register<string>(
                nameof(Details), typeof(MessageBox), string.Empty);

        public static readonly DependencyProperty MessageTypeProperty =
            DependencyPropertyFactory.Register<MessageBoxType>(
                nameof(MessageType), typeof(MessageBox), MessageBoxType.Information, OnMessageTypeChanged);

        public static readonly DependencyProperty ButtonsProperty =
            DependencyPropertyFactory.Register<MessageBoxButtons>(
                nameof(Buttons), typeof(MessageBox), MessageBoxButtons.OK, OnButtonsChanged);

        public static readonly DependencyProperty DefaultButtonProperty =
            DependencyPropertyFactory.Register<MessageBoxDefaultButton>(
                nameof(DefaultButton), typeof(MessageBox), MessageBoxDefaultButton.Button1);

        public static readonly DependencyProperty IconBrushProperty =
            DependencyPropertyFactory.Register<Brush>(
                nameof(IconBrush), typeof(MessageBox));

        public static readonly DependencyProperty IconGlyphProperty =
            DependencyPropertyFactory.Register<string>(
             nameof(IconGlyph), typeof(MessageBox));

        public static readonly DependencyProperty IconFontFamilyProperty =
            DependencyPropertyFactory.Register<FontFamily>(
               nameof(IconFontFamily), typeof(MessageBox));

        public static readonly DependencyProperty Button1TextProperty =
            DependencyPropertyFactory.Register<string>(
                nameof(Button1Text), typeof(MessageBox), Properties.Resources.Common_OK);

        public static readonly DependencyProperty Button2TextProperty =
            DependencyPropertyFactory.Register<string>(
                nameof(Button2Text), typeof(MessageBox), Properties.Resources.Common_Cancel);

        public static readonly DependencyProperty Button3TextProperty =
            DependencyPropertyFactory.Register<string>(
                nameof(Button3Text), typeof(MessageBox), Properties.Resources.Common_No);

        public static readonly DependencyProperty Button1VisibilityProperty =
            DependencyPropertyFactory.Register<Visibility>(
                nameof(Button1Visibility), typeof(MessageBox), Visibility.Visible);

        public static readonly DependencyProperty Button2VisibilityProperty =
            DependencyPropertyFactory.Register<Visibility>(
                nameof(Button2Visibility), typeof(MessageBox), Visibility.Collapsed);

        public static readonly DependencyProperty Button3VisibilityProperty =
            DependencyPropertyFactory.Register<Visibility>(
                nameof(Button3Visibility), typeof(MessageBox), Visibility.Collapsed);

        #endregion

        #region Properties

        public string Message
        {
            get => (string)GetValue(MessageProperty);
            set => SetValue(MessageProperty, value);
        }

        public string Details
        {
            get => (string)GetValue(DetailsProperty);
            set => SetValue(DetailsProperty, value);
        }

        public MessageBoxType MessageType
        {
            get => (MessageBoxType)GetValue(MessageTypeProperty);
            set => SetValue(MessageTypeProperty, value);
        }

        public MessageBoxButtons Buttons
        {
            get => (MessageBoxButtons)GetValue(ButtonsProperty);
            set => SetValue(ButtonsProperty, value);
        }

        public MessageBoxDefaultButton DefaultButton
        {
            get => (MessageBoxDefaultButton)GetValue(DefaultButtonProperty);
            set => SetValue(DefaultButtonProperty, value);
        }

        public Brush IconBrush
        {
            get => (Brush)GetValue(IconBrushProperty);
            set => SetValue(IconBrushProperty, value);
        }

        public string IconGlyph
        {
            get => (string)GetValue(IconGlyphProperty);
            set => SetValue(IconGlyphProperty, value);
        }

        public FontFamily IconFontFamily
        {
            get => (FontFamily)GetValue(IconFontFamilyProperty);
            set => SetValue(IconFontFamilyProperty, value);
        }

        public string Button1Text
        {
            get => (string)GetValue(Button1TextProperty);
            set => SetValue(Button1TextProperty, value);
        }

        public string Button2Text
        {
            get => (string)GetValue(Button2TextProperty);
            set => SetValue(Button2TextProperty, value);
        }

        public string Button3Text
        {
            get => (string)GetValue(Button3TextProperty);
            set => SetValue(Button3TextProperty, value);
        }

        public Visibility Button1Visibility
        {
            get => (Visibility)GetValue(Button1VisibilityProperty);
            set => SetValue(Button1VisibilityProperty, value);
        }

        public Visibility Button2Visibility
        {
            get => (Visibility)GetValue(Button2VisibilityProperty);
            set => SetValue(Button2VisibilityProperty, value);
        }

        public Visibility Button3Visibility
        {
            get => (Visibility)GetValue(Button3VisibilityProperty);
            set => SetValue(Button3VisibilityProperty, value);
        }

        public MessageBoxResult Result => _result;

        #endregion

        #region Property Changed Handlers

        private static void OnMessageTypeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is MessageBox messageBox)
            {
                messageBox.UpdateIconForMessageType();
            }
        }

        private static void OnButtonsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is MessageBox messageBox)
            {
                messageBox.UpdateButtonsConfiguration();
            }
        }

        #endregion

        #region Private Fields

        private Button _button1;
        private Button _button2;
        private Button _button3;

        #endregion

        #region Public Methods

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            _button1 = GetTemplateChild("Button1") as Button;
            if (_button1 != null)
            {
                _button1.Click += Button1_Click;
            }

            _button2 = GetTemplateChild("Button2") as Button;
            if (_button2 != null)
            {
                _button2.Click += Button2_Click;
            }

            _button3 = GetTemplateChild("Button3") as Button;
            if (_button3 != null)
            {
                _button3.Click += Button3_Click;
            }

            UpdateIconForMessageType();
            UpdateButtonsConfiguration();
            SetDefaultButton();
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                _result = MessageBoxResult.Cancel;
                Close();
                e.Handled = true;
            }
            else if (e.Key == Key.Enter)
            {
                HandleDefaultButtonClick();
                e.Handled = true;
            }

            base.OnKeyDown(e);
        }

        #endregion

        #region Private Methods

        private void UpdateIconForMessageType()
        {
            // https://learn.microsoft.com/en-us/windows/apps/design/style/segoe-fluent-icons-font

            switch (MessageType)
            {
                case MessageBoxType.Information:
                case MessageBoxType.Notification:
                    IconBrush = TryFindResource("QzUI.SolidColorBrush.QzUIBlue") as Brush;
                    IconGlyph = FluentIcons.Glyph_Info;
                    break;

                case MessageBoxType.Warning:
                    IconBrush = TryFindResource("QzUI.SolidColorBrush.StatusYellow") as Brush;
                    IconGlyph = FluentIcons.Glyph_Warning;
                    break;

                case MessageBoxType.Error:
                    IconBrush = Application.Current.TryFindResource("QzUI.SolidColorBrush.StatusRed") as SolidColorBrush;
                    IconGlyph = FluentIcons.Glyph_Error;
                    break;


                case MessageBoxType.Confirmation:
                case MessageBoxType.CriticalConfirmation:
                    IconBrush = TryFindResource("QzUI.SolidColorBrush.StatusGreen") as Brush;
                    IconGlyph = FluentIcons.Glyph_StatusCircleCheckmark;
                    break;

                case MessageBoxType.Question:
                    IconBrush = TryFindResource("QzUI.SolidColorBrush.QzUIBlue") as Brush;
                    IconGlyph = FluentIcons.Glyph_StatusCircleQuestionMark;
                    break;
            }
        }

        public void EnableCustomButtonTexts()
        {
            _useCustomButtonTexts = true;
        }

        private void UpdateButtonsConfiguration()
        {
            switch (Buttons)
            {
                case MessageBoxButtons.OK:
                    if (!_useCustomButtonTexts) Button1Text = Properties.Resources.Common_OK;
                    Button1Visibility = Visibility.Visible;
                    Button2Visibility = Visibility.Collapsed;
                    Button3Visibility = Visibility.Collapsed;
                    break;

                case MessageBoxButtons.OKCancel:
                    if (!_useCustomButtonTexts)
                    {
                        Button1Text = Properties.Resources.Common_OK;
                        Button2Text = Properties.Resources.Common_Cancel;
                    }
                    Button1Visibility = Visibility.Visible;
                    Button2Visibility = Visibility.Visible;
                    Button3Visibility = Visibility.Collapsed;
                    break;

                case MessageBoxButtons.YesNo:
                    if (!_useCustomButtonTexts)
                    {
                        Button1Text = Properties.Resources.Common_Yes;
                        Button2Text = Properties.Resources.Common_No;
                    }
                    Button1Visibility = Visibility.Visible;
                    Button2Visibility = Visibility.Visible;
                    Button3Visibility = Visibility.Collapsed;
                    break;

                case MessageBoxButtons.YesNoCancel:
                    if (!_useCustomButtonTexts)
                    {
                        Button1Text = Properties.Resources.Common_Yes;
                        Button2Text = Properties.Resources.Common_No;
                        Button3Text = Properties.Resources.Common_Cancel;
                    }
                    Button1Visibility = Visibility.Visible;
                    Button2Visibility = Visibility.Visible;
                    Button3Visibility = Visibility.Visible;
                    break;
            }
        }

        private void SetDefaultButton()
        {
            var button1 = GetTemplateChild("Button1") as Button;
            var button2 = GetTemplateChild("Button2") as Button;
            var button3 = GetTemplateChild("Button3") as Button;

            if (button1 != null) button1.IsDefault = false;
            if (button2 != null) button2.IsDefault = false;
            if (button3 != null) button3.IsDefault = false;

            Button defaultBtn = null;

            switch (DefaultButton)
            {
                case MessageBoxDefaultButton.Button1:
                    defaultBtn = button1;
                    break;
                case MessageBoxDefaultButton.Button2:
                    defaultBtn = button2;
                    break;
                case MessageBoxDefaultButton.Button3:
                    defaultBtn = button3;
                    break;
            }

            if (defaultBtn != null && defaultBtn.Visibility == Visibility.Visible)
            {
                defaultBtn.IsDefault = true;
                defaultBtn.Focus();
            }
        }

        private void HandleDefaultButtonClick()
        {
            switch (DefaultButton)
            {
                case MessageBoxDefaultButton.Button1:
                    Button1_Click(null, null);
                    break;
                case MessageBoxDefaultButton.Button2:
                    Button2_Click(null, null);
                    break;
                case MessageBoxDefaultButton.Button3:
                    Button3_Click(null, null);
                    break;
            }
        }

        #endregion

        #region Event Handlers

        private void Button1_Click(object sender, RoutedEventArgs e)
        {
            switch (Buttons)
            {
                case MessageBoxButtons.OK:
                case MessageBoxButtons.OKCancel:
                    _result = MessageBoxResult.OK;
                    break;
                case MessageBoxButtons.YesNo:
                case MessageBoxButtons.YesNoCancel:
                    _result = MessageBoxResult.Yes;
                    break;
            }
            Close();
        }

        private void Button2_Click(object sender, RoutedEventArgs e)
        {
            switch (Buttons)
            {
                case MessageBoxButtons.OKCancel:
                    _result = MessageBoxResult.Cancel;
                    break;
                case MessageBoxButtons.YesNo:
                case MessageBoxButtons.YesNoCancel:
                    _result = MessageBoxResult.No;
                    break;
            }
            Close();
        }

        private void Button3_Click(object sender, RoutedEventArgs e)
        {
            _result = MessageBoxResult.Cancel;
            Close();
        }

        private void MessageBox_Closed(object sender, EventArgs e)
        {
            this.Closed -= MessageBox_Closed;

            if (_button3 != null)
            {
                _button3.Click -= Button3_Click;
            }

            if (_button2 != null)
            {
                _button2.Click -= Button2_Click;
            }

            if (_button1 != null)
            {
                _button1.Click -= Button1_Click;
            }
        }

        #endregion
    }
}