using QzUI.Common;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace QzUI
{
    [TemplatePart(Name = "PART_SpectrumImage", Type = typeof(Image))]
    [TemplatePart(Name = "PART_BrightnessImage", Type = typeof(Image))]
    [TemplatePart(Name = "PART_SpectrumCanvas", Type = typeof(Canvas))]
    [TemplatePart(Name = "PART_BrightnessCanvas", Type = typeof(Canvas))]
    [TemplatePart(Name = "PART_SpectrumSelector", Type = typeof(FrameworkElement))]
    [TemplatePart(Name = "PART_BrightnessSelector", Type = typeof(FrameworkElement))]
    [TemplatePart(Name = "PART_HexTextBox", Type = typeof(TextBox))]
    [TemplatePart(Name = "PART_ModeComboBox", Type = typeof(ComboBox))]
    [TemplatePart(Name = "PART_Input1", Type = typeof(TextBox))]
    [TemplatePart(Name = "PART_Input2", Type = typeof(TextBox))]
    [TemplatePart(Name = "PART_Input3", Type = typeof(TextBox))]
    [TemplatePart(Name = "PART_Label1", Type = typeof(TextBlock))]
    [TemplatePart(Name = "PART_Label2", Type = typeof(TextBlock))]
    [TemplatePart(Name = "PART_Label3", Type = typeof(TextBlock))]
    [TemplatePart(Name = "PART_ColorPreview", Type = typeof(Border))]
    public class ColorPicker : Control
    {
        private Image _spectrumImage;
        private Image _brightnessImage;
        private Canvas _spectrumCanvas;
        private Canvas _brightnessCanvas;
        private FrameworkElement _spectrumSelector;
        private FrameworkElement _brightnessSelector;
        private TextBox _hexTextBox;
        private ComboBox _modeComboBox;
        private TextBox _input1;
        private TextBox _input2;
        private TextBox _input3;
        private TextBlock _label1;
        private TextBlock _label2;
        private TextBlock _label3;
        private Border _colorPreview;

        private bool _isUpdating;
        private bool _isDraggingSpectrum;
        private bool _isDraggingBrightness;

        private double _hue;        // 0-360
        private double _saturation; // 0-1
        private double _brightness; // 0-1

        static ColorPicker()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(ColorPicker),
                new FrameworkPropertyMetadata(typeof(ColorPicker)));
        }

        public ColorPicker()
        {
            _hue = 0;
            _saturation = 1;
            _brightness = 1;
            this.Loaded += OnLoaded;
        }

        #region Dependency Properties

        public static readonly DependencyProperty SelectedColorProperty =
            DependencyPropertyFactory.RegisterFramework<Color>("SelectedColor", typeof(ColorPicker),
                Colors.Red, OnSelectedColorChanged, null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault);

        public Color SelectedColor
        {
            get { return (Color)GetValue(SelectedColorProperty); }
            set { SetValue(SelectedColorProperty, value); }
        }

        public static readonly DependencyProperty ColorModeProperty =
            DependencyPropertyFactory.Register<EColorMode>("ColorMode", typeof(ColorPicker),
                EColorMode.RGB, OnColorModeChanged);

        public EColorMode ColorMode
        {
            get { return (EColorMode)GetValue(ColorModeProperty); }
            set { SetValue(ColorModeProperty, value); }
        }

        public static readonly DependencyProperty ThemeProperty =
            DependencyPropertyFactory.Register<EColorPickerTheme>("Theme", typeof(ColorPicker),
                EColorPickerTheme.Dark, OnThemeChanged);

        public EColorPickerTheme Theme
        {
            get { return(EColorPickerTheme)GetValue(ThemeProperty);}
            set { SetValue(ThemeProperty, value); }
        }

        #endregion

        #region Routed Events

        public static readonly RoutedEvent SelectedColorChangedEvent = EventManager.RegisterRoutedEvent(
            "SelectedColorChanged", RoutingStrategy.Bubble,
            typeof(RoutedPropertyChangedEventHandler<Color>), typeof(ColorPicker));

        public event RoutedPropertyChangedEventHandler<Color> SelectedColorChanged
        {
            add { AddHandler(SelectedColorChangedEvent, value); }
            remove { RemoveHandler(SelectedColorChangedEvent, value); }
        }

        #endregion

        #region Override Methods

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            DetachEventHandlers();

            _spectrumImage = GetTemplateChild("PART_SpectrumImage") as Image;
            _brightnessImage = GetTemplateChild("PART_BrightnessImage") as Image;
            _spectrumCanvas = GetTemplateChild("PART_SpectrumCanvas") as Canvas;
            _brightnessCanvas = GetTemplateChild("PART_BrightnessCanvas") as Canvas;
            _spectrumSelector = GetTemplateChild("PART_SpectrumSelector") as FrameworkElement;
            _brightnessSelector = GetTemplateChild("PART_BrightnessSelector") as FrameworkElement;
            _hexTextBox = GetTemplateChild("PART_HexTextBox") as TextBox;
            _modeComboBox = GetTemplateChild("PART_ModeComboBox") as ComboBox;
            _input1 = GetTemplateChild("PART_Input1") as TextBox;
            _input2 = GetTemplateChild("PART_Input2") as TextBox;
            _input3 = GetTemplateChild("PART_Input3") as TextBox;
            _label1 = GetTemplateChild("PART_Label1") as TextBlock;
            _label2 = GetTemplateChild("PART_Label2") as TextBlock;
            _label3 = GetTemplateChild("PART_Label3") as TextBlock;
            _colorPreview = GetTemplateChild("PART_ColorPreview") as Border;

            AttachEventHandlers();

            if (_modeComboBox != null)
            {
                _modeComboBox.SelectedIndex = (int)ColorMode;
            }

            UpdateFromColor(SelectedColor);
            RenderSpectrum();
            RenderBrightness();
            UpdateInputLabels();
            UpdateInputValues();
            UpdateColorPreview();
            UpdateHexText();
        }

        #endregion

        #region Event Handlers Setup

        private void AttachEventHandlers()
        {
            if (_spectrumCanvas != null)
            {
                _spectrumCanvas.MouseLeftButtonDown += SpectrumCanvas_MouseLeftButtonDown;
                _spectrumCanvas.MouseMove += SpectrumCanvas_MouseMove;
                _spectrumCanvas.MouseLeftButtonUp += SpectrumCanvas_MouseLeftButtonUp;
                _spectrumCanvas.SizeChanged += SpectrumCanvas_SizeChanged;
            }

            if (_brightnessCanvas != null)
            {
                _brightnessCanvas.MouseLeftButtonDown += BrightnessCanvas_MouseLeftButtonDown;
                _brightnessCanvas.MouseMove += BrightnessCanvas_MouseMove;
                _brightnessCanvas.MouseLeftButtonUp += BrightnessCanvas_MouseLeftButtonUp;
                _brightnessCanvas.SizeChanged += BrightnessCanvas_SizeChanged;
            }

            if (_hexTextBox != null)
            {
                _hexTextBox.LostFocus += HexTextBox_LostFocus;
                _hexTextBox.PreviewKeyDown += HexTextBox_PreviewKeyDown;
            }

            if (_modeComboBox != null)
            {
                _modeComboBox.SelectionChanged += ModeComboBox_SelectionChanged;
            }

            if (_input1 != null)
            {
                _input1.LostFocus += InputTextBox_LostFocus;
                _input1.PreviewKeyDown += InputTextBox_PreviewKeyDown;
                _input1.PreviewTextInput += InputTextBox_PreviewTextInput;
                DataObject.AddPastingHandler(_input1, InputTextBox_Pasting);
            }
            if (_input2 != null)
            {
                _input2.LostFocus += InputTextBox_LostFocus;
                _input2.PreviewKeyDown += InputTextBox_PreviewKeyDown;
                _input2.PreviewTextInput += InputTextBox_PreviewTextInput;
                DataObject.AddPastingHandler(_input2, InputTextBox_Pasting);
            }
            if (_input3 != null)
            {
                _input3.LostFocus += InputTextBox_LostFocus;
                _input3.PreviewKeyDown += InputTextBox_PreviewKeyDown;
                _input3.PreviewTextInput += InputTextBox_PreviewTextInput;
                DataObject.AddPastingHandler(_input3, InputTextBox_Pasting);
            }
        }

        private void DetachEventHandlers()
        {
            if (_spectrumCanvas != null)
            {
                _spectrumCanvas.MouseLeftButtonDown -= SpectrumCanvas_MouseLeftButtonDown;
                _spectrumCanvas.MouseMove -= SpectrumCanvas_MouseMove;
                _spectrumCanvas.MouseLeftButtonUp -= SpectrumCanvas_MouseLeftButtonUp;
                _spectrumCanvas.SizeChanged -= SpectrumCanvas_SizeChanged;
            }

            if (_brightnessCanvas != null)
            {
                _brightnessCanvas.MouseLeftButtonDown -= BrightnessCanvas_MouseLeftButtonDown;
                _brightnessCanvas.MouseMove -= BrightnessCanvas_MouseMove;
                _brightnessCanvas.MouseLeftButtonUp -= BrightnessCanvas_MouseLeftButtonUp;
                _brightnessCanvas.SizeChanged -= BrightnessCanvas_SizeChanged;
            }

            if (_hexTextBox != null)
            {
                _hexTextBox.LostFocus -= HexTextBox_LostFocus;
                _hexTextBox.PreviewKeyDown -= HexTextBox_PreviewKeyDown;
            }

            if (_modeComboBox != null)
            {
                _modeComboBox.SelectionChanged -= ModeComboBox_SelectionChanged;
            }

            if (_input1 != null)
            {
                _input1.LostFocus -= InputTextBox_LostFocus;
                _input1.PreviewKeyDown -= InputTextBox_PreviewKeyDown;
                _input1.PreviewTextInput -= InputTextBox_PreviewTextInput;
                DataObject.RemovePastingHandler(_input1, InputTextBox_Pasting);
            }
            if (_input2 != null)
            {
                _input2.LostFocus -= InputTextBox_LostFocus;
                _input2.PreviewKeyDown -= InputTextBox_PreviewKeyDown;
                _input2.PreviewTextInput -= InputTextBox_PreviewTextInput;
                DataObject.RemovePastingHandler(_input2, InputTextBox_Pasting);
            }
            if (_input3 != null)
            {
                _input3.LostFocus -= InputTextBox_LostFocus;
                _input3.PreviewKeyDown -= InputTextBox_PreviewKeyDown;
                _input3.PreviewTextInput -= InputTextBox_PreviewTextInput;
                DataObject.RemovePastingHandler(_input3, InputTextBox_Pasting);
            }
        }

        #endregion

        #region Spectrum Interaction

        private void SpectrumCanvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            _isDraggingSpectrum = true;
            _spectrumCanvas.CaptureMouse();
            UpdateSpectrumFromMouse(e.GetPosition(_spectrumCanvas));
        }

        private void SpectrumCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (_isDraggingSpectrum)
            {
                UpdateSpectrumFromMouse(e.GetPosition(_spectrumCanvas));
            }
        }

        private void SpectrumCanvas_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            _isDraggingSpectrum = false;
            _spectrumCanvas.ReleaseMouseCapture();
            RenderBrightness();
        }

        private void SpectrumCanvas_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            RenderSpectrum();
            UpdateSpectrumSelectorPosition();
        }

        private void UpdateSpectrumFromMouse(Point position)
        {
            if (_spectrumCanvas == null) return;

            double width = _spectrumCanvas.ActualWidth;
            double height = _spectrumCanvas.ActualHeight;
            if (width <= 0 || height <= 0) return;

            double x = Math.Max(0, Math.Min(position.X, width));
            double y = Math.Max(0, Math.Min(position.Y, height));

            _hue = (x / width) * 360.0;
            _saturation = 1.0 - (y / height);

            _isUpdating = true;
            try
            {
                var color = HsvToColor(_hue, _saturation, _brightness);
                SelectedColor = color;
                UpdateSpectrumSelectorPosition();
                UpdateHexText();
                UpdateInputValues();
                UpdateColorPreview();
            }
            finally
            {
                _isUpdating = false;
            }
        }

        #endregion

        #region Brightness Interaction

        private void BrightnessCanvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            _isDraggingBrightness = true;
            _brightnessCanvas.CaptureMouse();
            UpdateBrightnessFromMouse(e.GetPosition(_brightnessCanvas));
        }

        private void BrightnessCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (_isDraggingBrightness)
            {
                UpdateBrightnessFromMouse(e.GetPosition(_brightnessCanvas));
            }
        }

        private void BrightnessCanvas_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            _isDraggingBrightness = false;
            _brightnessCanvas.ReleaseMouseCapture();
        }

        private void BrightnessCanvas_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            RenderBrightness();
            UpdateBrightnessSelectorPosition();
        }

        private void UpdateBrightnessFromMouse(Point position)
        {
            if (_brightnessCanvas == null) return;

            double height = _brightnessCanvas.ActualHeight;
            if (height <= 0) return;

            double y = Math.Max(0, Math.Min(position.Y, height));
            _brightness = 1.0 - (y / height);
   
            _isUpdating = true;
            try
            {
                var color = HsvToColor(_hue, _saturation, _brightness);
                SelectedColor = color;
                UpdateBrightnessSelectorPosition();
                UpdateHexText();
                UpdateInputValues();
                UpdateColorPreview();
            }
            finally
            {
                _isUpdating = false;
            }
        }

        #endregion

        #region Text Input Handlers

        private void HexTextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            ApplyHexInput();
        }

        private void HexTextBox_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                ApplyHexInput();
                e.Handled = true;
            }
        }

        private void ApplyHexInput()
        {
            if (_hexTextBox == null || _isUpdating) return;

            string hex = _hexTextBox.Text.Trim();
            if (!hex.StartsWith("#"))
                hex = "#" + hex;

            try
            {
                var color = (Color)ColorConverter.ConvertFromString(hex);
                SelectedColor = color;
            }
            catch (FormatException)
            {
                // Revert to current color
                UpdateHexText();
            }
        }

        private void ModeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_modeComboBox == null || _isUpdating) return;

            ColorMode = (EColorMode)_modeComboBox.SelectedIndex;
        }

        private void InputTextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            ApplyInputValues();
        }

        private void InputTextBox_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                ApplyInputValues();
                e.Handled = true;
            }
        }
        private void InputTextBox_PreviewTextInput(object sender, System.Windows.Input.TextCompositionEventArgs e)
        {
            foreach (char c in e.Text)
            {
                if (!char.IsDigit(c))
                {
                    e.Handled = true;
                    return;
                }
            }
        }

        private void InputTextBox_Pasting(object sender, DataObjectPastingEventArgs e)
        {
            if (e.DataObject.GetDataPresent(typeof(string)))
            {
                string text = (string)e.DataObject.GetData(typeof(string));
                foreach (char c in text)
                {
                    if (!char.IsDigit(c))
                    {
                        e.CancelCommand();
                        return;
                    }
                }
            }
            else
            {
                e.CancelCommand();
            }
        }

        private void ApplyInputValues()
        {
            if (_isUpdating) return;
            if (_input1 == null || _input2 == null || _input3 == null) return;

            if (!int.TryParse(_input1.Text, out int v1) ||
                !int.TryParse(_input2.Text, out int v2) ||
                !int.TryParse(_input3.Text, out int v3))
            {
                UpdateInputValues();
                return;
            }

            if (ColorMode == EColorMode.RGB)
            {
                byte r = (byte)Math.Max(0, Math.Min(255, v1));
                byte g = (byte)Math.Max(0, Math.Min(255, v2));
                byte b = (byte)Math.Max(0, Math.Min(255, v3));
                SelectedColor = Color.FromRgb(r, g, b);
                UpdateInputValues();
            }
            else
            {
                _hue = Math.Max(0, Math.Min(360, v1));
                _saturation = Math.Max(0, Math.Min(100, v2)) / 100.0;
                _brightness = Math.Max(0, Math.Min(100, v3)) / 100.0;
                UpdateColorFromHSV();
                UpdateInputValues();
            }
        }

        #endregion

        #region Property Changed Callbacks

        private static void OnSelectedColorChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is ColorPicker picker)
            {
                var oldColor = (Color)e.OldValue;
                var newColor = (Color)e.NewValue;

                if (!picker._isUpdating)
                {
                    picker.UpdateFromColor(newColor);
                    picker.RenderBrightness();
                    picker.UpdateSpectrumSelectorPosition();
                    picker.UpdateBrightnessSelectorPosition();
                    picker.UpdateHexText();
                    picker.UpdateInputValues();
                    picker.UpdateColorPreview();
                    picker.RaiseEvent(new RoutedPropertyChangedEventArgs<Color>(oldColor, newColor, SelectedColorChangedEvent));
                }
            }
        }

        private static void OnColorModeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is ColorPicker picker)
            {
                picker.UpdateInputLabels();
                picker.UpdateInputValues();
            }
        }

        private static void OnThemeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is ColorPicker picker)
                picker.ApplyThemeResources();
        }

        private void ApplyThemeResources()
        {
            if (Theme == EColorPickerTheme.Light)
            {
                Resources["QzUI.ColorPicker.BackgroundBrush"] = Freeze(Color.FromRgb(0xFF, 0xFF, 0xFF));
                Resources["QzUI.ColorPicker.InputBackgroundBrush"] = Freeze(Color.FromRgb(0xFF, 0xFF, 0xFF));
                Resources["QzUI.ColorPicker.InputBorderBrush"] = Freeze(Color.FromRgb(0xD0, 0xD0, 0xD0));
                Resources["QzUI.ColorPicker.ForegroundBrush"] = Freeze(Color.FromRgb(0x20, 0x20, 0x20));
                Resources["QzUI.ColorPicker.SelectorStrokeBrush"] = Freeze(Color.FromRgb(0x40, 0x40, 0x40));
                Resources["QzUI.ColorPicker.HoverBorderBrush"] = Freeze(Color.FromRgb(0x99, 0x99, 0x99));
                Resources["QzUI.ColorPicker.SelectedItemBackgroundBrush"] = Freeze(Color.FromRgb(0x4A, 0x6F, 0xA5));
            }
            else
            {
                Resources.Remove("QzUI.ColorPicker.BackgroundBrush");
                Resources.Remove("QzUI.ColorPicker.InputBackgroundBrush");
                Resources.Remove("QzUI.ColorPicker.InputBorderBrush");
                Resources.Remove("QzUI.ColorPicker.ForegroundBrush");
                Resources.Remove("QzUI.ColorPicker.SelectorStrokeBrush");
                Resources.Remove("QzUI.ColorPicker.HoverBorderBrush");
                Resources.Remove("QzUI.ColorPicker.SelectedItemBackgroundBrush");
            }
        }
        private static SolidColorBrush Freeze(Color color)
        {
            var brush = new SolidColorBrush(color);
            brush.Freeze();
            return brush;
        }

        #endregion

        #region Rendering

        private void RenderSpectrum()
        {
            if (_spectrumImage == null || _spectrumCanvas == null) return;

            int width = (int)_spectrumCanvas.ActualWidth;
            int height = (int)_spectrumCanvas.ActualHeight;
            if (width <= 0 || height <= 0) return;

            var bitmap = new WriteableBitmap(width, height, 96, 96, PixelFormats.Bgra32, null);
            byte[] pixels = new byte[width * height * 4];

            for (int y = 0; y < height; y++)
            {
                double sat = 1.0 - ((double)y / height);
                for (int x = 0; x < width; x++)
                {
                    double hue = ((double)x / width) * 360.0;
                    var color = HsvToColor(hue, sat, 1.0);
                    int offset = (y * width + x) * 4;
                    pixels[offset + 0] = color.B; // Blue
                    pixels[offset + 1] = color.G; // Green
                    pixels[offset + 2] = color.R; // Red
                    pixels[offset + 3] = 255;     // Alpha
                }
            }

            bitmap.WritePixels(new Int32Rect(0, 0, width, height), pixels, width * 4, 0);
            _spectrumImage.Source = bitmap;
        }

        private void RenderBrightness()
        {
            if (_brightnessImage == null || _brightnessCanvas == null) return;

            int width = (int)_brightnessCanvas.ActualWidth;
            int height = (int)_brightnessCanvas.ActualHeight;
            if (width <= 0 || height <= 0) return;

            var bitmap = new WriteableBitmap(width, height, 96, 96, PixelFormats.Bgra32, null);
            byte[] pixels = new byte[width * height * 4];

            for (int y = 0; y < height; y++)
            {
                double val = 1.0 - ((double)y / height);
                var color = HsvToColor(_hue, _saturation, val);
                for (int x = 0; x < width; x++)
                {
                    int offset = (y * width + x) * 4;
                    pixels[offset + 0] = color.B;
                    pixels[offset + 1] = color.G;
                    pixels[offset + 2] = color.R;
                    pixels[offset + 3] = 255;
                }
            }

            bitmap.WritePixels(new Int32Rect(0, 0, width, height), pixels, width * 4, 0);
            _brightnessImage.Source = bitmap;
        }

        #endregion

        #region Update Methods

        private void UpdateColorFromHSV()
        {
            _isUpdating = true;
            try
            {
                var color = HsvToColor(_hue, _saturation, _brightness);
                SelectedColor = color;
                RenderBrightness();
                UpdateSpectrumSelectorPosition();
                UpdateBrightnessSelectorPosition();
                UpdateHexText();
                UpdateInputValues();
                UpdateColorPreview();
            }
            finally
            {
                _isUpdating = false;
            }
        }

        private void UpdateFromColor(Color color)
        {
            ColorToHsv(color, out double h, out double s, out double v);
            _hue = h;
            _saturation = s;
            _brightness = v;
        }

        private void UpdateSpectrumSelectorPosition()
        {
            if (_spectrumSelector == null || _spectrumCanvas == null) return;

            double width = _spectrumCanvas.ActualWidth;
            double height = _spectrumCanvas.ActualHeight;
            if (width <= 0 || height <= 0) return;

            double x = (_hue / 360.0) * width;
            double y = (1.0 - _saturation) * height;

            double selectorWidth = _spectrumSelector.ActualWidth > 0 ? _spectrumSelector.ActualWidth : 14;
            double selectorHeight = _spectrumSelector.ActualHeight > 0 ? _spectrumSelector.ActualHeight : 14;

            double left = Math.Max(0, Math.Min(x - selectorWidth / 2, width - selectorWidth));
            double top = Math.Max(0, Math.Min(y - selectorHeight / 2, height - selectorHeight));

            Canvas.SetLeft(_spectrumSelector, left);
            Canvas.SetTop(_spectrumSelector, top);
        }

        private void UpdateBrightnessSelectorPosition()
        {
            if (_brightnessSelector == null || _brightnessCanvas == null) return;

            double height = _brightnessCanvas.ActualHeight;
            double width = _brightnessCanvas.ActualWidth;
            if (height <= 0) return;

            double y = (1.0 - _brightness) * height;

            double selectorHeight = _brightnessSelector.ActualHeight > 0 ? _brightnessSelector.ActualHeight : 14;

            double selectorWidth = _brightnessSelector.ActualWidth > 0 ? _brightnessSelector.ActualWidth : 14;

            double left = Math.Max(0, Math.Min((width / 2) - selectorWidth / 2, width - selectorWidth));
            double top = Math.Max(0, Math.Min(y - selectorHeight / 2, height - selectorHeight));

            Canvas.SetLeft(_brightnessSelector, left);
            Canvas.SetTop(_brightnessSelector, top);
        }

        private void UpdateHexText()
        {
            if (_hexTextBox == null) return;
            var color = SelectedColor;
            _hexTextBox.Text = $"#{color.R:X2}{color.G:X2}{color.B:X2}";
        }

        private void UpdateInputLabels()
        {
            if (_label1 == null || _label2 == null || _label3 == null) return;

            if (ColorMode == EColorMode.RGB)
            {
                _label1.Text = "Red";
                _label2.Text = "Green";
                _label3.Text = "Blue";
            }
            else
            {
                _label1.Text = "Hue";
                _label2.Text = "Saturation";
                _label3.Text = "Brightness";
            }
        }

        private void UpdateInputValues()
        {
            if (_input1 == null || _input2 == null || _input3 == null) return;

            _isUpdating = true;
            try
            {
                if (ColorMode == EColorMode.RGB)
                {
                    var color = SelectedColor;
                    _input1.Text = color.R.ToString();
                    _input2.Text = color.G.ToString();
                    _input3.Text = color.B.ToString();
                }
                else
                {
                    _input1.Text = ((int)Math.Round(_hue)).ToString();
                    _input2.Text = ((int)Math.Round(_saturation * 100)).ToString();
                    _input3.Text = ((int)Math.Round(_brightness * 100)).ToString();
                }
            }
            finally
            {
                _isUpdating = false;
            }
        }

        private void UpdateColorPreview()
        {
            if (_colorPreview == null) return;
            _colorPreview.Background = new SolidColorBrush(SelectedColor);
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            ApplyThemeResources();
            RenderSpectrum();
            RenderBrightness();
            UpdateSpectrumSelectorPosition();
            UpdateBrightnessSelectorPosition();
            UpdateColorPreview();
            UpdateHexText();
            UpdateInputValues();
        }

        #endregion

        #region HSV Conversion

        private static Color HsvToColor(double hue, double saturation, double value)
        {
            hue = hue % 360;
            if (hue < 0) hue += 360;

            double c = value * saturation;
            double x = c * (1 - Math.Abs((hue / 60) % 2 - 1));
            double m = value - c;

            double r, g, b;

            if (hue < 60) { r = c; g = x; b = 0; }
            else if (hue < 120) { r = x; g = c; b = 0; }
            else if (hue < 180) { r = 0; g = c; b = x; }
            else if (hue < 240) { r = 0; g = x; b = c; }
            else if (hue < 300) { r = x; g = 0; b = c; }
            else { r = c; g = 0; b = x; }

            return Color.FromRgb(
                (byte)Math.Round((r + m) * 255),
                (byte)Math.Round((g + m) * 255),
                (byte)Math.Round((b + m) * 255));
        }

        private static void ColorToHsv(Color color, out double hue, out double saturation, out double value)
        {
            double r = color.R / 255.0;
            double g = color.G / 255.0;
            double b = color.B / 255.0;

            double max = Math.Max(r, Math.Max(g, b));
            double min = Math.Min(r, Math.Min(g, b));
            double delta = max - min;

            // Value
            value = max;

            // Saturation
            saturation = max == 0 ? 0 : delta / max;

            // Hue
            if (delta == 0)
            {
                hue = 0;
            }
            else if (max == r)
            {
                hue = 60 * (((g - b) / delta) % 6);
            }
            else if (max == g)
            {
                hue = 60 * (((b - r) / delta) + 2);
            }
            else
            {
                hue = 60 * (((r - g) / delta) + 4);
            }

            if (hue < 0) hue += 360;
        }

        #endregion
    }

}
