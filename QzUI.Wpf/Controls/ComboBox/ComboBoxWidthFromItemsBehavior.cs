using System;
using System.Windows;
using System.Windows.Controls;

namespace QzUI
{
    public static class ComboBoxWidthFromItemsBehavior
    {
        #region Dependency Properties

        public static readonly DependencyProperty ComboBoxWidthFromItemsProperty =
            DependencyProperty.RegisterAttached(
                "ComboBoxWidthFromItems",
                typeof(bool),
                typeof(ComboBoxWidthFromItemsBehavior),
                new PropertyMetadata(false, OnComboBoxWidthFromItemsChanged));

        public static bool GetComboBoxWidthFromItems(DependencyObject obj)
        {
            return (bool)obj.GetValue(ComboBoxWidthFromItemsProperty);
        }

        public static void SetComboBoxWidthFromItems(DependencyObject obj, bool value)
        {
            obj.SetValue(ComboBoxWidthFromItemsProperty, value);
        }

        #endregion

        #region Event Handlers

        private static void OnComboBoxWidthFromItemsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (!(d is ComboBox comboBox)) return;

            // Remove old handlers to prevent memory leaks
            comboBox.Loaded -= ComboBox_Loaded;
            comboBox.DropDownOpened -= ComboBox_DropDownOpened;
            comboBox.Unloaded -= ComboBox_Unloaded;

            if ((bool)e.NewValue)
            {
                // Add handlers
                comboBox.Loaded += ComboBox_Loaded;
                comboBox.DropDownOpened += ComboBox_DropDownOpened;
                comboBox.Unloaded += ComboBox_Unloaded;

                // Update width immediately if already loaded
                if (comboBox.IsLoaded)
                {
                    UpdateComboBoxWidth(comboBox);
                }
            }
        }

        private static void ComboBox_Unloaded(object sender, RoutedEventArgs e)
        {
            if (sender is ComboBox comboBox)
            {
                // Cleanup all event handlers when ComboBox is unloaded
                comboBox.Loaded -= ComboBox_Loaded;
                comboBox.DropDownOpened -= ComboBox_DropDownOpened;
                comboBox.Unloaded -= ComboBox_Unloaded;
            }
        }

        private static void ComboBox_Loaded(object sender, RoutedEventArgs e)
        {
            if (sender is ComboBox comboBox)
            {
                UpdateComboBoxWidth(comboBox);
            }
        }

        private static void ComboBox_DropDownOpened(object sender, EventArgs e)
        {
            if (sender is ComboBox comboBox)
            {
                UpdateDropDownWidth(comboBox);
            }
        }

        #endregion

        #region Width Calculation and Update

        private static void UpdateComboBoxWidth(ComboBox comboBox)
        {
            if (comboBox.Items.Count == 0) return;

            // Create a TextBlock to measure item width
            var textBlock = new TextBlock
            {
                FontFamily = comboBox.FontFamily,
                FontSize = comboBox.FontSize,
                FontWeight = comboBox.FontWeight
            };

            double maxWidth = 0;
            foreach (object item in comboBox.Items)
            {
                string text;
                if (item is ComboBoxItem comboBoxItem)
                {
                    text = comboBoxItem.Content?.ToString() ?? string.Empty;
                }
                else
                {
                    text = item?.ToString() ?? string.Empty;
                }

                textBlock.Text = text;
                textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
                maxWidth = Math.Max(maxWidth, textBlock.DesiredSize.Width);
            }

            // Add some padding and button width
            double buttonWidth = 20;
            double padding = 10;
            comboBox.Width = maxWidth + buttonWidth + padding;
        }

        private static void UpdateDropDownWidth(ComboBox comboBox)
        {
            if (comboBox.Template == null) return;

            var popup = comboBox.Template.FindName("PART_Popup", comboBox) as System.Windows.Controls.Primitives.Popup;
            if (popup?.Child is FrameworkElement popupContent)
            {
                // ComboBox width exactly with calculations
                popupContent.Width = comboBox.ActualWidth + 0.5;


                popupContent.ClearValue(FrameworkElement.MinWidthProperty);

                // Update layout
                popupContent.UpdateLayout();
            }
        }

        #endregion
    }
}