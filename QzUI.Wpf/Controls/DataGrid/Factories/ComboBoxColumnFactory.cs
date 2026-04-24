using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace QzUI.DataGrid.Factories
{
    /// <summary>
    /// Factory for creating ComboBox DataGrid columns
    /// </summary>
    public static class ComboBoxColumnFactory
    {
        /// <summary>
        /// Creates a ComboBox column (like the Rating column in your demo)
        /// </summary>
        /// <param name="header">Column header text</param>
        /// <param name="bindingPath">Property path to bind SelectedItem to</param>
        /// <param name="itemsSourcePath">Binding path for ItemsSource (relative to DataContext)</param>
        /// <param name="width">Column width</param>
        /// <param name="minWidth">Minimum column width</param>
        /// <param name="isReadOnly">Whether the ComboBox should be read-only</param>
        /// <returns>Configured DataGridTemplateColumn</returns>
        public static DataGridTemplateColumn CreateComboBoxColumn(
            string header,
            string bindingPath,
            string itemsSourcePath,
            double width = 120,
            double minWidth = 110,
            bool isReadOnly = false)
        {
            var column = new DataGridTemplateColumn
            {
                Header = header,
                Width = new DataGridLength(width),
                MinWidth = minWidth,
                CellStyle = (Style)Application.Current.FindResource("QzUI.DataGridTransparentCellStyle")
            };

            var template = new DataTemplate();
            var comboBoxFactory = new FrameworkElementFactory(typeof(ComboBox));

            // Bind SelectedItem to the data property
            var selectedBinding = new Binding(bindingPath)
            {
                Mode = isReadOnly ? BindingMode.OneWay : BindingMode.TwoWay,
                UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
            };
            comboBoxFactory.SetBinding(ComboBox.SelectedItemProperty, selectedBinding);

            // Bind ItemsSource - use the provided path
            Binding itemsBinding;
            if (string.IsNullOrEmpty(itemsSourcePath))
            {
                // Default to StatusOptions for backward compatibility
                itemsBinding = new Binding("DataContext.StatusOptions")
                {
                    RelativeSource = new RelativeSource(RelativeSourceMode.FindAncestor, typeof(UserControl), 1)
                };
            }
            else if (itemsSourcePath.StartsWith("DataContext."))
            {
                // Full path provided
                itemsBinding = new Binding(itemsSourcePath)
                {
                    RelativeSource = new RelativeSource(RelativeSourceMode.FindAncestor, typeof(UserControl), 1)
                };
            }
            else
            {
                // Property name only - add DataContext prefix
                itemsBinding = new Binding("DataContext." + itemsSourcePath)
                {
                    RelativeSource = new RelativeSource(RelativeSourceMode.FindAncestor, typeof(UserControl), 1)
                };
            }
            comboBoxFactory.SetBinding(ComboBox.ItemsSourceProperty, itemsBinding);

            // Apply the QzUI ComboBox style
            comboBoxFactory.SetResourceReference(FrameworkElement.StyleProperty, "QzUI.ComboBoxStyle");

            // Set layout properties
            comboBoxFactory.SetValue(FrameworkElement.MarginProperty, new Thickness(0, 0, 0, 0));
            comboBoxFactory.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Stretch);
            comboBoxFactory.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Stretch);
            comboBoxFactory.SetValue(Control.BorderThicknessProperty, new Thickness(0, 0, 0, 0));
            comboBoxFactory.SetValue(Control.BackgroundProperty, System.Windows.Media.Brushes.Transparent);

            // Set read-only if specified
            if (isReadOnly)
            {
                comboBoxFactory.SetValue(ComboBox.IsEnabledProperty, false);
            }

            template.VisualTree = comboBoxFactory;
            column.CellTemplate = template;

            return column;
        }

        /// <summary>
        /// Creates a ComboBox column with static items (no data binding for ItemsSource)
        /// </summary>
        /// <param name="header">Column header text</param>
        /// <param name="bindingPath">Property path to bind SelectedItem to</param>
        /// <param name="items">Static list of items for the ComboBox</param>
        /// <param name="width">Column width</param>
        /// <param name="minWidth">Minimum column width</param>
        /// <param name="isReadOnly">Whether the ComboBox should be read-only</param>
        /// <returns>Configured DataGridTemplateColumn</returns>
        public static DataGridTemplateColumn CreateStaticComboBoxColumn(
            string header,
            string bindingPath,
            string[] items,
            double width = 120,
            double minWidth = 110,
            bool isReadOnly = false)
        {
            var column = new DataGridTemplateColumn
            {
                Header = header,
                Width = new DataGridLength(width),
                MinWidth = minWidth,
                CellStyle = (Style)Application.Current.FindResource("QzUI.DataGridTransparentCellStyle")
            };

            var template = new DataTemplate();
            var comboBoxFactory = new FrameworkElementFactory(typeof(ComboBox));

            // Bind SelectedItem to the data property
            var binding = new Binding(bindingPath)
            {
                Mode = isReadOnly ? BindingMode.OneWay : BindingMode.TwoWay,
                UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
            };
            comboBoxFactory.SetBinding(ComboBox.SelectedItemProperty, binding);

            // Set static items
            foreach (var item in items)
            {
                var itemFactory = new FrameworkElementFactory(typeof(ComboBoxItem));
                itemFactory.SetValue(ComboBoxItem.ContentProperty, item);
                comboBoxFactory.AppendChild(itemFactory);
            }

            // Apply the QzUI ComboBox style
            comboBoxFactory.SetResourceReference(FrameworkElement.StyleProperty, "QzUI.ComboBoxStyle");

            // Set layout properties
            comboBoxFactory.SetValue(FrameworkElement.MarginProperty, new Thickness(0, 0, 0, 0));
            comboBoxFactory.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Stretch);
            comboBoxFactory.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Stretch);
            comboBoxFactory.SetValue(Control.BorderThicknessProperty, new Thickness(0, 0, 0, 0));
            comboBoxFactory.SetValue(Control.BackgroundProperty, System.Windows.Media.Brushes.Transparent);

            // Set read-only if specified
            if (isReadOnly)
            {
                comboBoxFactory.SetValue(ComboBox.IsEnabledProperty, false);
            }

            template.VisualTree = comboBoxFactory;
            column.CellTemplate = template;

            return column;
        }

        /// <summary>
        /// Creates a ComboBox column with display/value separation (like ID/Name scenarios)
        /// </summary>
        /// <param name="header">Column header text</param>
        /// <param name="selectedValuePath">Property path for SelectedValue (e.g., "Id")</param>
        /// <param name="displayMemberPath">Property path for display text (e.g., "Name")</param>
        /// <param name="itemsSourcePath">Binding path for ItemsSource</param>
        /// <param name="bindingPath">Property path to bind SelectedValue to</param>
        /// <param name="width">Column width</param>
        /// <param name="minWidth">Minimum column width</param>
        /// <returns>Configured DataGridTemplateColumn</returns>
        public static DataGridTemplateColumn CreateValueComboBoxColumn(
            string header,
            string selectedValuePath,
            string displayMemberPath,
            string itemsSourcePath,
            string bindingPath,
            double width = 150,
            double minWidth = 120)
        {
            var column = new DataGridTemplateColumn
            {
                Header = header,
                Width = new DataGridLength(width),
                MinWidth = minWidth,
                CellStyle = (Style)Application.Current.FindResource("QzUI.DataGridTransparentCellStyle")
            };

            var template = new DataTemplate();
            var comboBoxFactory = new FrameworkElementFactory(typeof(ComboBox));

            // Set the value and display paths
            comboBoxFactory.SetValue(ComboBox.SelectedValuePathProperty, selectedValuePath);
            comboBoxFactory.SetValue(ComboBox.DisplayMemberPathProperty, displayMemberPath);

            // Bind SelectedValue to the data property
            var valueBinding = new Binding(bindingPath)
            {
                Mode = BindingMode.TwoWay,
                UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
            };
            comboBoxFactory.SetBinding(ComboBox.SelectedValueProperty, valueBinding);

            // Bind ItemsSource
            var itemsBinding = new Binding(itemsSourcePath)
            {
                RelativeSource = new RelativeSource(RelativeSourceMode.FindAncestor, typeof(UserControl), 1)
            };
            comboBoxFactory.SetBinding(ComboBox.ItemsSourceProperty, itemsBinding);

            // Apply the QzUI ComboBox style
            comboBoxFactory.SetResourceReference(FrameworkElement.StyleProperty, "QzUI.ComboBoxStyle");

            // Set layout properties
            comboBoxFactory.SetValue(FrameworkElement.MarginProperty, new Thickness(0, 0, 0, 0));
            comboBoxFactory.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Stretch);
            comboBoxFactory.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Stretch);
            comboBoxFactory.SetValue(Control.BorderThicknessProperty, new Thickness(0, 0, 0, 0));
            comboBoxFactory.SetValue(Control.BackgroundProperty, System.Windows.Media.Brushes.Transparent);

            template.VisualTree = comboBoxFactory;
            column.CellTemplate = template;

            return column;
        }

        /// <summary>
        /// Creates a ComboBox column that shows as TextBlock when not editing (editable ComboBox)
        /// </summary>
        /// <param name="header">Column header text</param>
        /// <param name="bindingPath">Property path to bind to</param>
        /// <param name="itemsSourcePath">Binding path for ItemsSource</param>
        /// <param name="width">Column width</param>
        /// <param name="minWidth">Minimum column width</param>
        /// <returns>Configured DataGridTemplateColumn</returns>
        public static DataGridTemplateColumn CreateEditableComboBoxColumn(
            string header,
            string bindingPath,
            string itemsSourcePath,
            double width = 120,
            double minWidth = 110)
        {
            var column = new DataGridTemplateColumn
            {
                Header = header,
                Width = new DataGridLength(width),
                MinWidth = minWidth
            };

            // Display template - TextBlock
            var displayTemplate = new DataTemplate();
            var textBlockFactory = new FrameworkElementFactory(typeof(TextBlock));
            textBlockFactory.SetBinding(TextBlock.TextProperty, new Binding(bindingPath));
            textBlockFactory.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
            textBlockFactory.SetValue(FrameworkElement.MarginProperty, new Thickness(4, 2, 4, 2));
            displayTemplate.VisualTree = textBlockFactory;
            column.CellTemplate = displayTemplate;

            // Editing template - ComboBox
            var editTemplate = new DataTemplate();
            var comboBoxFactory = new FrameworkElementFactory(typeof(ComboBox));

            var selectedBinding = new Binding(bindingPath)
            {
                Mode = BindingMode.TwoWay,
                UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
            };
            comboBoxFactory.SetBinding(ComboBox.SelectedItemProperty, selectedBinding);

            var itemsBinding = new Binding(itemsSourcePath)
            {
                RelativeSource = new RelativeSource(RelativeSourceMode.FindAncestor, typeof(UserControl), 1)
            };
            comboBoxFactory.SetBinding(ComboBox.ItemsSourceProperty, itemsBinding);

            comboBoxFactory.SetResourceReference(FrameworkElement.StyleProperty, "QzUI.ComboBoxStyle");
            comboBoxFactory.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Stretch);
            comboBoxFactory.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Stretch);
            editTemplate.VisualTree = comboBoxFactory;
            column.CellEditingTemplate = editTemplate;

            return column;
        }
    }
}
