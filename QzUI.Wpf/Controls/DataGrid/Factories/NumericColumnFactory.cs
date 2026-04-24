using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace QzUI.DataGrid.Factories
{
    /// <summary>
    /// Factory for creating Numeric DataGrid columns
    /// </summary>
    public static class NumericColumnFactory
    {
        /// <summary>
        /// Creates a NumericUpDown column with validation (like the Value column in your demo)
        /// </summary>
        /// <param name="header">Column header text</param>
        /// <param name="bindingPath">Property path to bind to (should be decimal, double, int, etc.)</param>
        /// <param name="minimum">Minimum allowed value</param>
        /// <param name="maximum">Maximum allowed value</param>
        /// <param name="decimalPlaces">Number of decimal places</param>
        /// <param name="increment">Increment/decrement step</param>
        /// <param name="width">Column width</param>
        /// <param name="minWidth">Minimum column width</param>
        /// <param name="enableValidation">Whether to enable validation</param>
        /// <returns>Configured DataGridTemplateColumn</returns>
        public static DataGridTemplateColumn CreateNumericUpDownColumn(
            string header,
            string bindingPath,
            double minimum = 0.0,
            double maximum = 999999.0,
            int decimalPlaces = 2,
            double increment = 0.1,
            double width = 120,
            double minWidth = 120,
            bool enableValidation = true)
        {
            var column = new DataGridTemplateColumn
            {
                Header = header,
                Width = new DataGridLength(width),
                MinWidth = minWidth,
                CellStyle = enableValidation
                    ? (Style)Application.Current.FindResource("QzUI.DataGridValidationCellStyle")
                    : (Style)Application.Current.FindResource("QzUI.DataGridTransparentCellStyle")
            };

            var template = new DataTemplate();
            var numericFactory = new FrameworkElementFactory(typeof(NumericUpDown));

            // Set the NumericUpDown style
            numericFactory.SetResourceReference(FrameworkElement.StyleProperty, "QzUI.DataGridNumericUpDownStyle");

            // Set numeric properties
            numericFactory.SetValue(NumericUpDown.MinimumProperty, minimum);
            numericFactory.SetValue(NumericUpDown.MaximumProperty, maximum);
            numericFactory.SetValue(NumericUpDown.DecimalPlacesProperty, decimalPlaces);
            numericFactory.SetValue(NumericUpDown.IncrementProperty, increment);

            // Set layout properties
            numericFactory.SetValue(FrameworkElement.MarginProperty, new Thickness(0, 0, 0, 0));
            numericFactory.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Stretch);
            numericFactory.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Stretch);
            numericFactory.SetValue(Control.BorderThicknessProperty, new Thickness(0, 0, 0, 0));
            numericFactory.SetValue(Control.BackgroundProperty, System.Windows.Media.Brushes.Transparent);

            // Disable auto-validation (let DataGrid handle it)
            numericFactory.SetValue(NumericUpDown.AutoValidationProperty, false);

            // Create binding with or without validation
            Binding valueBinding;
            if (enableValidation)
            {
                valueBinding = new Binding(bindingPath)
                {
                    Mode = BindingMode.TwoWay,
                    UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged,
                    ValidatesOnDataErrors = true,
                    NotifyOnValidationError = true,
                    NotifyOnTargetUpdated = true
                };

                // Add validation rule
                valueBinding.ValidationRules.Add(new DataErrorValidationRule { ValidatesOnTargetUpdated = true });
            }
            else
            {
                valueBinding = new Binding(bindingPath)
                {
                    Mode = BindingMode.TwoWay,
                    UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
                };
            }

            numericFactory.SetBinding(NumericUpDown.ValueProperty, valueBinding);

            template.VisualTree = numericFactory;
            column.CellTemplate = template;

            return column;
        }

        /// <summary>
        /// Creates a simple numeric TextBox column for basic number input
        /// </summary>
        /// <param name="header">Column header text</param>
        /// <param name="bindingPath">Property path to bind to</param>
        /// <param name="width">Column width</param>
        /// <param name="minWidth">Minimum column width</param>
        /// <param name="numberFormat">Number format string (e.g., "F2" for 2 decimal places)</param>
        /// <returns>Configured DataGridTemplateColumn</returns>
        public static DataGridTemplateColumn CreateNumericTextColumn(
            string header,
            string bindingPath,
            double width = 100,
            double minWidth = 80,
            string numberFormat = "F2")
        {
            var column = new DataGridTemplateColumn
            {
                Header = header,
                Width = new DataGridLength(width),
                MinWidth = minWidth
            };

            // Display template - TextBlock with formatting
            var displayTemplate = new DataTemplate();
            var textBlockFactory = new FrameworkElementFactory(typeof(TextBlock));
            var binding = new Binding(bindingPath) { StringFormat = $"{{0:{numberFormat}}}" };
            textBlockFactory.SetBinding(TextBlock.TextProperty, binding);
            textBlockFactory.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Right);
            textBlockFactory.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
            textBlockFactory.SetValue(FrameworkElement.MarginProperty, new Thickness(4, 2, 4, 2));
            displayTemplate.VisualTree = textBlockFactory;
            column.CellTemplate = displayTemplate;

            // Editing template - TextBox
            var editTemplate = new DataTemplate();
            var textBoxFactory = new FrameworkElementFactory(typeof(TextBox));
            textBoxFactory.SetBinding(TextBox.TextProperty, new Binding(bindingPath) { Mode = BindingMode.TwoWay });
            textBoxFactory.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Stretch);
            textBoxFactory.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Stretch);
            textBoxFactory.SetValue(Control.BorderThicknessProperty, new Thickness(0, 0, 0, 0));
            textBoxFactory.SetValue(TextBox.TextAlignmentProperty, TextAlignment.Right);
            editTemplate.VisualTree = textBoxFactory;
            column.CellEditingTemplate = editTemplate;

            return column;
        }

        /// <summary>
        /// Creates a currency column with proper formatting
        /// </summary>
        /// <param name="header">Column header text</param>
        /// <param name="bindingPath">Property path to bind to</param>
        /// <param name="width">Column width</param>
        /// <param name="minWidth">Minimum column width</param>
        /// <param name="minimum">Minimum allowed value</param>
        /// <param name="maximum">Maximum allowed value</param>
        /// <param name="enableValidation">Whether to enable validation</param>
        /// <returns>Configured DataGridTemplateColumn</returns>
        public static DataGridTemplateColumn CreateCurrencyColumn(
            string header,
            string bindingPath,
            double width = 120,
            double minWidth = 100,
            double minimum = 0.0,
            double maximum = 999999999.0,
            bool enableValidation = true)
        {
            return CreateNumericUpDownColumn(
                header,
                bindingPath,
                minimum,
                maximum,
                decimalPlaces: 2,
                increment: 1.0,
                width,
                minWidth,
                enableValidation);
        }

        /// <summary>
        /// Creates a percentage column (0-100 range)
        /// </summary>
        /// <param name="header">Column header text</param>
        /// <param name="bindingPath">Property path to bind to</param>
        /// <param name="width">Column width</param>
        /// <param name="minWidth">Minimum column width</param>
        /// <param name="decimalPlaces">Number of decimal places</param>
        /// <returns>Configured DataGridTemplateColumn</returns>
        public static DataGridTemplateColumn CreatePercentageColumn(
            string header,
            string bindingPath,
            double width = 100,
            double minWidth = 80,
            int decimalPlaces = 1)
        {
            return CreateNumericUpDownColumn(
                header,
                bindingPath,
                minimum: 0,
                maximum: 100,
                decimalPlaces: decimalPlaces,
                increment: 1.0,
                width,
                minWidth,
                enableValidation: true);
        }

        /// <summary>
        /// Creates an integer-only column (no decimal places)
        /// </summary>
        /// <param name="header">Column header text</param>
        /// <param name="bindingPath">Property path to bind to</param>
        /// <param name="minimum">Minimum allowed value</param>
        /// <param name="maximum">Maximum allowed value</param>
        /// <param name="width">Column width</param>
        /// <param name="minWidth">Minimum column width</param>
        /// <returns>Configured DataGridTemplateColumn</returns>
        public static DataGridTemplateColumn CreateIntegerColumn(
            string header,
            string bindingPath,
            int minimum = 0,
            int maximum = 999999,
            double width = 100,
            double minWidth = 80)
        {
            return CreateNumericUpDownColumn(
                header,
                bindingPath,
                minimum: minimum,
                maximum: maximum,
                decimalPlaces: 0,
                increment: 1.0,
                width,
                minWidth,
                enableValidation: true);
        }
    }
}
