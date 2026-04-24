using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace QzUI.DataGrid.Factories
{
    /// <summary>
    /// Factory for creating CheckBox DataGrid columns
    /// </summary>
    public static class CheckBoxColumnFactory
    {
        /// <summary>
        /// Creates a CheckBox column (like the Enabled column in your demo)
        /// </summary>
        /// <param name="header">Column header text</param>
        /// <param name="bindingPath">Property path to bind to (should be bool or bool?)</param>
        /// <param name="width">Column width</param>
        /// <param name="minWidth">Minimum column width</param>
        /// <param name="isReadOnly">Whether the checkbox should be read-only</param>
        /// <returns>Configured DataGridTemplateColumn</returns>
        public static DataGridTemplateColumn CreateCheckBoxColumn(
            string header,
            string bindingPath,
            double width = 100,
            double minWidth = 100,
            bool isReadOnly = false)
        {
            var column = new DataGridTemplateColumn
            {
                Header = header,
                Width = new DataGridLength(width),
                MinWidth = minWidth,
                CellStyle = (Style)Application.Current.FindResource("QzUI.DataGridCheckBoxCellStyle")
            };

            // Template for both display and editing
            var template = new DataTemplate();
            var checkBoxFactory = new FrameworkElementFactory(typeof(CheckBox));

            // Set binding based on read-only mode
            var binding = new Binding(bindingPath)
            {
                Mode = isReadOnly ? BindingMode.OneWay : BindingMode.TwoWay,
                UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
            };
            checkBoxFactory.SetBinding(CheckBox.IsCheckedProperty, binding);

            // Apply the QzUI CheckBox style
            checkBoxFactory.SetResourceReference(FrameworkElement.StyleProperty, "QzUI.CheckedCheckBoxStyle");

            // Center the checkbox
            checkBoxFactory.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            checkBoxFactory.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
            checkBoxFactory.SetValue(FrameworkElement.MarginProperty, new Thickness(2, 2, 2, 2));

            // Set read-only if specified
            if (isReadOnly)
            {
                checkBoxFactory.SetValue(CheckBox.IsEnabledProperty, false);
            }

            template.VisualTree = checkBoxFactory;
            column.CellTemplate = template;

            return column;
        }

        /// <summary>
        /// Creates a three-state CheckBox column for nullable bool values
        /// </summary>
        /// <param name="header">Column header text</param>
        /// <param name="bindingPath">Property path to bind to (should be bool?)</param>
        /// <param name="width">Column width</param>
        /// <param name="minWidth">Minimum column width</param>
        /// <returns>Configured DataGridTemplateColumn</returns>
        public static DataGridTemplateColumn CreateThreeStateCheckBoxColumn(
            string header,
            string bindingPath,
            double width = 100,
            double minWidth = 100)
        {
            var column = new DataGridTemplateColumn
            {
                Header = header,
                Width = new DataGridLength(width),
                MinWidth = minWidth,
                CellStyle = (Style)Application.Current.FindResource("QzUI.DataGridCheckBoxCellStyle")
            };

            var template = new DataTemplate();
            var checkBoxFactory = new FrameworkElementFactory(typeof(CheckBox));
            checkBoxFactory.SetBinding(CheckBox.IsCheckedProperty, new Binding(bindingPath)
            {
                Mode = BindingMode.TwoWay,
                UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
            });
            checkBoxFactory.SetResourceReference(FrameworkElement.StyleProperty, "QzUI.CheckedCheckBoxStyle");
            checkBoxFactory.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            checkBoxFactory.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
            checkBoxFactory.SetValue(FrameworkElement.MarginProperty, new Thickness(2, 2, 2, 2));

            // Enable three-state mode
            checkBoxFactory.SetValue(CheckBox.IsThreeStateProperty, true);

            template.VisualTree = checkBoxFactory;
            column.CellTemplate = template;

            return column;
        }
    }
}
