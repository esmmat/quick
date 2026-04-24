using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace QzUI.DataGrid.Factories
{
    /// <summary>
    /// Factory for creating text-based DataGrid columns
    /// </summary>
    public static class TextColumnFactory
    {
        /// <summary>
        /// Creates an editable text column with TextBlock display and TextBox editing
        /// (Like the Description column in your demo)
        /// </summary>
        /// <param name="header">Column header text</param>
        /// <param name="bindingPath">Property path to bind to</param>
        /// <param name="width">Column width</param>
        /// <param name="minWidth">Minimum column width</param>
        /// <param name="allowTextWrapping">Whether to enable text wrapping</param>
        /// <returns>Configured DataGridTemplateColumn</returns>
        public static DataGridTemplateColumn CreateEditableTextColumn(
            string header,
            string bindingPath,
            double width = 220,
            double minWidth = 180,
            bool allowTextWrapping = true)
        {
            var column = new DataGridTemplateColumn
            {
                Header = header,
                Width = new DataGridLength(width),
                MinWidth = minWidth,
                CellStyle = (Style)Application.Current.FindResource("QzUI.DataGridDescriptionCellStyle")
            };

            // Display template - TextBlock with wrapping
            var displayTemplate = new DataTemplate();
            var textBlockFactory = new FrameworkElementFactory(typeof(TextBlock));
            textBlockFactory.SetBinding(TextBlock.TextProperty, new Binding(bindingPath));
            textBlockFactory.SetValue(TextBlock.TextWrappingProperty, allowTextWrapping ? TextWrapping.Wrap : TextWrapping.NoWrap);
            textBlockFactory.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Stretch);
            textBlockFactory.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Stretch);
            textBlockFactory.SetValue(FrameworkElement.MarginProperty, new Thickness(0, 0, 0, 0));
            textBlockFactory.SetValue(TextBlock.PaddingProperty, new Thickness(4, 4, 4, 4));
            displayTemplate.VisualTree = textBlockFactory;
            column.CellTemplate = displayTemplate;

            // Editing template - TextBox with wrapping
            var editTemplate = new DataTemplate();
            var textBoxFactory = new FrameworkElementFactory(typeof(TextBox));
            textBoxFactory.SetBinding(TextBox.TextProperty, new Binding(bindingPath) { Mode = BindingMode.TwoWay });
            textBoxFactory.SetValue(TextBox.TextWrappingProperty, allowTextWrapping ? TextWrapping.Wrap : TextWrapping.NoWrap);
            textBoxFactory.SetValue(TextBox.AcceptsReturnProperty, allowTextWrapping);
            textBoxFactory.SetValue(ScrollViewer.VerticalScrollBarVisibilityProperty, ScrollBarVisibility.Disabled);
            textBoxFactory.SetValue(ScrollViewer.HorizontalScrollBarVisibilityProperty, ScrollBarVisibility.Disabled);
            textBoxFactory.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Stretch);
            textBoxFactory.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Stretch);
            textBoxFactory.SetValue(FrameworkElement.MarginProperty, new Thickness(0, 0, 0, 0));
            textBoxFactory.SetValue(TextBox.PaddingProperty, new Thickness(2, 4, 2, 4));
            textBoxFactory.SetValue(Control.BorderThicknessProperty, new Thickness(0, 0, 0, 0));
            textBoxFactory.SetValue(Control.BackgroundProperty, System.Windows.Media.Brushes.White);
            textBoxFactory.SetResourceReference(Control.ForegroundProperty, "QzUI.DataGridControlForegroundBrush");
            editTemplate.VisualTree = textBoxFactory;
            column.CellEditingTemplate = editTemplate;

            return column;
        }

        /// <summary>
        /// Creates a validated TextBox column (like the Comment column in your demo)
        /// Uses the original QzUI.DataGridCommentCellTemplate to preserve styling and validation
        /// </summary>
        /// <param name="header">Column header text</param>
        /// <param name="bindingPath">Property path to bind to (not used, template handles binding)</param>
        /// <param name="width">Column width</param>
        /// <param name="minWidth">Minimum column width</param>
        /// <returns>Configured DataGridTemplateColumn</returns>
        public static DataGridTemplateColumn CreateValidatedTextBoxColumn(
            string header,
            string bindingPath,
            double width = 220,
            double minWidth = 200)
        {
            var column = new DataGridTemplateColumn
            {
                Header = header,
                Width = new DataGridLength(width),
                MinWidth = minWidth
            };

            // Try to use the original resource template first
            try
            {
                column.CellTemplate = (DataTemplate)Application.Current.FindResource("QzUI.DataGridCommentCellTemplate");
                column.CellStyle = (Style)Application.Current.FindResource("QzUI.DataGridTransparentCellStyle");
            }
            catch
            {
                // Fallback to simple TextBox if resource not found
                var template = new DataTemplate();
                var textBoxFactory = new FrameworkElementFactory(typeof(TextBox));

                var binding = new Binding(bindingPath)
                {
                    Mode = BindingMode.TwoWay,
                    UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged,
                    ValidatesOnDataErrors = true,
                    NotifyOnValidationError = true
                };
                binding.ValidationRules.Add(new DataErrorValidationRule());
                textBoxFactory.SetBinding(TextBox.TextProperty, binding);

                textBoxFactory.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Stretch);
                textBoxFactory.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Stretch);
                textBoxFactory.SetValue(FrameworkElement.MarginProperty, new Thickness(0, 0, 0, 0));
                textBoxFactory.SetValue(Control.BorderThicknessProperty, new Thickness(0, 0, 0, 0));
                textBoxFactory.SetValue(Control.BackgroundProperty, System.Windows.Media.Brushes.Transparent);

                template.VisualTree = textBoxFactory;
                column.CellTemplate = template;
                column.CellStyle = (Style)Application.Current.FindResource("QzUI.DataGridTransparentCellStyle");
            }

            return column;
        }

        /// <summary>
        /// Creates a simple text column for display-only scenarios
        /// </summary>
        /// <param name="header">Column header text</param>
        /// <param name="bindingPath">Property path to bind to</param>
        /// <param name="width">Column width</param>
        /// <param name="minWidth">Minimum column width</param>
        /// <returns>Configured DataGridTemplateColumn</returns>
        public static DataGridTemplateColumn CreateReadOnlyTextColumn(
            string header,
            string bindingPath,
            double width = 150,
            double minWidth = 100)
        {
            var column = new DataGridTemplateColumn
            {
                Header = header,
                Width = new DataGridLength(width),
                MinWidth = minWidth
            };

            var template = new DataTemplate();
            var textBlockFactory = new FrameworkElementFactory(typeof(TextBlock));
            textBlockFactory.SetBinding(TextBlock.TextProperty, new Binding(bindingPath));
            textBlockFactory.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
            textBlockFactory.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Left);
            textBlockFactory.SetValue(FrameworkElement.MarginProperty, new Thickness(4, 2, 4, 2));
            template.VisualTree = textBlockFactory;
            column.CellTemplate = template;

            return column;
        }
    }
}
