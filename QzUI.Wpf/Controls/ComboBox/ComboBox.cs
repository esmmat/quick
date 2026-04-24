using QzUI.Common;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;

namespace QzUI
{
    /// <summary>
    /// Provides attached properties for ComboBox styling and behavior
    /// </summary>
    public static class ComboBoxExtensions
    {
        #region InstructionText Attached Property

        public static readonly DependencyProperty InstructionTextProperty =
            DependencyProperty.RegisterAttached(
                "InstructionText",
                typeof(string),
                typeof(ComboBoxExtensions),
                new PropertyMetadata(string.Empty, OnInstructionTextChanged));

        public static string GetInstructionText(DependencyObject obj)
        {
            return (string)obj.GetValue(InstructionTextProperty);
        }

        public static void SetInstructionText(DependencyObject obj, string value)
        {
            obj.SetValue(InstructionTextProperty, value);
        }

        private static void OnInstructionTextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is ComboBox comboBox)
            {
                // Unsubscribe from previous events to prevent memory leaks
                comboBox.Loaded -= ComboBox_Loaded_InstructionText;
                comboBox.Unloaded -= ComboBox_Unloaded_InstructionText;

                if (comboBox.IsLoaded)
                {
                    UpdateInstructionText(comboBox);
                }
                else
                {
                    comboBox.Loaded += ComboBox_Loaded_InstructionText;
                    comboBox.Unloaded += ComboBox_Unloaded_InstructionText;
                }
            }
        }

        private static void ComboBox_Loaded_InstructionText(object sender, RoutedEventArgs e)
        {
            if (sender is ComboBox comboBox)
            {
                UpdateInstructionText(comboBox);
            }
        }

        private static void ComboBox_Unloaded_InstructionText(object sender, RoutedEventArgs e)
        {
            if (sender is ComboBox comboBox)
            {
                comboBox.Loaded -= ComboBox_Loaded_InstructionText;
                comboBox.Unloaded -= ComboBox_Unloaded_InstructionText;
                comboBox.SelectionChanged -= ComboBox_InstructionText_SelectionChanged;
            }
        }

        private static void UpdateInstructionText(ComboBox comboBox)
        {
            if (comboBox.Template == null) return;

            if (comboBox.Template.FindName("InstructionTextBlock", comboBox) is TextBlock instructionTextBlock)
            {
                instructionTextBlock.Text = GetInstructionText(comboBox);
                instructionTextBlock.Visibility =
                    comboBox.SelectedItem == null ? Visibility.Visible : Visibility.Collapsed;

                // Add event to update visibility when selection changes
                comboBox.SelectionChanged -= ComboBox_InstructionText_SelectionChanged;
                comboBox.SelectionChanged += ComboBox_InstructionText_SelectionChanged;
            }
        }

        private static void ComboBox_InstructionText_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is ComboBox comboBox && comboBox.Template != null)
            {
                if (comboBox.Template.FindName("InstructionTextBlock", comboBox) is TextBlock instructionTextBlock)
                {
                    instructionTextBlock.Visibility =
                        comboBox.SelectedItem == null ? Visibility.Visible : Visibility.Collapsed;
                }
            }
        }

        #endregion

        #region EditablePlaceholderText Attached Property

        public static readonly DependencyProperty EditablePlaceholderTextProperty =
            DependencyProperty.RegisterAttached(
                "EditablePlaceholderText",
                typeof(string),
                typeof(ComboBoxExtensions),
                new PropertyMetadata(string.Empty, OnEditablePlaceholderTextChanged));

        public static string GetEditablePlaceholderText(DependencyObject obj)
        {
            return (string)obj.GetValue(EditablePlaceholderTextProperty);
        }

        public static void SetEditablePlaceholderText(DependencyObject obj, string value)
        {
            obj.SetValue(EditablePlaceholderTextProperty, value);
        }

        private static void OnEditablePlaceholderTextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is ComboBox comboBox)
            {
                // Unsubscribe from previous events to prevent memory leaks
                comboBox.Loaded -= ComboBox_Loaded_EditablePlaceholder;
                comboBox.Unloaded -= ComboBox_Unloaded_EditablePlaceholder;

                comboBox.Loaded += ComboBox_Loaded_EditablePlaceholder;
                comboBox.Unloaded += ComboBox_Unloaded_EditablePlaceholder;

                if (comboBox.IsLoaded)
                {
                    ConfigureEditableTextBox(comboBox);
                }
            }
        }

        private static void ComboBox_Loaded_EditablePlaceholder(object sender, RoutedEventArgs e)
        {
            if (sender is ComboBox comboBox)
            {
                ConfigureEditableTextBox(comboBox);
            }
        }

        private static void ComboBox_Unloaded_EditablePlaceholder(object sender, RoutedEventArgs e)
        {
            if (sender is ComboBox comboBox)
            {
                comboBox.Loaded -= ComboBox_Loaded_EditablePlaceholder;
                comboBox.Unloaded -= ComboBox_Unloaded_EditablePlaceholder;
            }
        }

        private static void ConfigureEditableTextBox(ComboBox comboBox)
        {
            if (!comboBox.IsEditable) return;

            SetInstructionText(comboBox, string.Empty);

            if (comboBox.Template?.FindName("PART_EditableTextBox", comboBox) is TextBox editableTextBox)
            {
                string placeholderText = GetEditablePlaceholderText(comboBox);

                if (editableTextBox is TextBox textBox)
                {
                    // Use ToolTip for placeholder functionality with standard TextBox
                    if (!string.IsNullOrEmpty(placeholderText))
                    {
                        textBox.Tag = placeholderText;

                        // Set up placeholder text behavior
                        if (string.IsNullOrEmpty(textBox.Text))
                        {
                            textBox.ToolTip = placeholderText;
                        }
                    }

                    // Set up binding to keep TextBox.Text and ComboBox.Text in sync
                    Binding textBinding = new Binding("Text")
                    {
                        Source = comboBox,
                        Mode = BindingMode.TwoWay,
                        UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
                    };
                    textBox.SetBinding(TextBox.TextProperty, textBinding);
                }
                else
                {
                    // For regular TextBox set up basic properties
                    if (!string.IsNullOrEmpty(placeholderText))
                    {
                        editableTextBox.Tag = placeholderText;
                    }
                }
            }
        }

        #endregion

        #region UseCustomStyle Attached Property

        public static readonly DependencyProperty UseCustomStyleProperty =
            DependencyProperty.RegisterAttached(
                "UseCustomStyle",
                typeof(bool),
                typeof(ComboBoxExtensions),
                new PropertyMetadata(false, OnUseCustomStyleChanged));

        public static bool GetUseCustomStyle(DependencyObject obj)
        {
            return (bool)obj.GetValue(UseCustomStyleProperty);
        }

        public static void SetUseCustomStyle(DependencyObject obj, bool value)
        {
            obj.SetValue(UseCustomStyleProperty, value);
        }

        private static void OnUseCustomStyleChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is ComboBox comboBox)
            {
                if ((bool)e.NewValue)
                {
                    comboBox.Style = (Style)comboBox.FindResource("QzUI.CustomComboBoxStyle");
                }
                else
                {
                    comboBox.Style = (Style)comboBox.FindResource("QzUI.ComboBoxStyle");
                }
            }
        }

        #endregion

        #region Validation Properties

        public static readonly DependencyProperty EnableEmptyValidationProperty =
            DependencyProperty.RegisterAttached(
                "EnableEmptyValidation",
                typeof(bool),
                typeof(ComboBoxExtensions),
                new PropertyMetadata(false, OnValidationOptionChanged));

        public static bool GetEnableEmptyValidation(DependencyObject obj)
        {
            return (bool)obj.GetValue(EnableEmptyValidationProperty);
        }

        public static void SetEnableEmptyValidation(DependencyObject obj, bool value)
        {
            obj.SetValue(EnableEmptyValidationProperty, value);
        }

        private static void OnValidationOptionChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is ComboBox comboBox)
            {
                // Set up validation
                comboBox.SelectionChanged -= ComboBox_Validation_SelectionChanged;
                comboBox.SelectionChanged += ComboBox_Validation_SelectionChanged;

                // Add Unloaded handler to cleanup
                comboBox.Unloaded -= ComboBox_Unloaded_Validation;
                comboBox.Unloaded += ComboBox_Unloaded_Validation;

                // Initial validation
                ValidateComboBoxSelection(comboBox);
            }
        }

        private static void ComboBox_Unloaded_Validation(object sender, RoutedEventArgs e)
        {
            if (sender is ComboBox comboBox)
            {
                comboBox.SelectionChanged -= ComboBox_Validation_SelectionChanged;
                comboBox.Unloaded -= ComboBox_Unloaded_Validation;
            }
        }

        private static void ComboBox_Validation_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is ComboBox comboBox)
            {
                ValidateComboBoxSelection(comboBox);
            }
        }

        private static void ValidateComboBoxSelection(ComboBox comboBox)
        {
            // Skip validation if disabled
            if (!comboBox.IsEnabled || comboBox.SelectedItem == null)
            {
                ClearValidationError(comboBox);
                return;
            }

            string content = GetSelectedItemContent(comboBox);

            // Check for empty validation
            if (GetEnableEmptyValidation(comboBox) && string.IsNullOrWhiteSpace(content))
            {
                SetValidationError(comboBox, Properties.Resources.ComboBox_ValueRequired);
                return;
            }

            ClearValidationError(comboBox);
        }

        private static string GetSelectedItemContent(ComboBox comboBox)
        {
            if (comboBox.SelectedItem is ComboBoxItem item)
            {
                return item.Content?.ToString() ?? string.Empty;
            }
            return comboBox.SelectedItem?.ToString() ?? string.Empty;
        }

        private static void SetValidationError(ComboBox comboBox, string errorMessage)
        {
            // Use ValidationHelper for both WPF validation and tooltip management
            ValidationHelper.SetValidationErrorWithTooltip(comboBox, ComboBox.SelectedItemProperty, errorMessage);

            // Apply visual error styling for non-binding scenarios
            ApplyComboBoxErrorStyling(comboBox);
        }

        private static void ClearValidationError(ComboBox comboBox)
        {
            // Use ValidationHelper for both WPF validation and tooltip clearing
            ValidationHelper.ClearValidationErrorWithTooltip(comboBox, ComboBox.SelectedItemProperty);

            // Clear visual error styling
            ClearComboBoxErrorStyling(comboBox);
        }

        private static void ApplyComboBoxErrorStyling(ComboBox comboBox)
        {
            // Only apply visual styling if no binding exists (ValidationHelper handles binding cases)
            var bindingExpression = BindingOperations.GetBindingExpression(comboBox, ComboBox.SelectedItemProperty);
            if (bindingExpression == null)
            {
                // Use exact same resources as the style trigger for consistency
                comboBox.BorderBrush = comboBox.TryFindResource("QzUI.Validation.ErrorElement") as Brush
                    ?? (Application.Current.TryFindResource("QzUI.Validation.ErrorElement") as Brush
                    ?? (Application.Current.TryFindResource("QzUI.SolidColorBrush.StatusRed") as SolidColorBrush ?? new SolidColorBrush(Colors.Red)));
                comboBox.Background = comboBox.TryFindResource("QzUI.Validation.ErrorElementFill") as Brush
                    ?? (Application.Current.TryFindResource("QzUI.Validation.ErrorElementFill") as Brush
                    ?? (Application.Current.TryFindResource("QzUI.SolidColorBrush.LightStatusRed") as SolidColorBrush ?? new SolidColorBrush(Color.FromArgb(38, 255, 0, 0))));
            }
        }

        private static void ClearComboBoxErrorStyling(ComboBox comboBox)
        {
            // Only clear visual styling if no binding exists (ValidationHelper handles binding cases)
            var bindingExpression = BindingOperations.GetBindingExpression(comboBox, ComboBox.SelectedItemProperty);
            if (bindingExpression == null)
            {
                // Reset border brush and background
                comboBox.ClearValue(ComboBox.BorderBrushProperty);
                comboBox.ClearValue(ComboBox.BackgroundProperty);
            }
        }

        #endregion
    }
}