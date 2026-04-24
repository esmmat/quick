using QzUI.Localization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace QzUI.DataGrid.Factories
{
    /// <summary>
    /// Factory for creating Date and Time picker DataGrid columns
    /// </summary>
    public static class DateTimeColumnFactory
    {
        /// <summary>
        /// Creates a DatePicker column (like the Date column in your demo)
        /// </summary>
        /// <param name="header">Column header text</param>
        /// <param name="bindingPath">Property path to bind to (should be DateTime or DateTime?)</param>
        /// <param name="width">Column width</param>
        /// <param name="minWidth">Minimum column width</param>
        /// <param name="isReadOnly">Whether the DatePicker should be read-only</param>
        /// <returns>Configured DataGridTemplateColumn</returns>
        public static DataGridTemplateColumn CreateDatePickerColumn(
            string header,
            string bindingPath,
            double width = 150,
            double minWidth = 140,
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
            var datePickerFactory = new FrameworkElementFactory(typeof(QzUI.DatePicker));

            // Set the DatePicker style
            datePickerFactory.SetResourceReference(FrameworkElement.StyleProperty, "QzUI.DefaultDatePickerStyle");

            // Bind to the date property
            var binding = new Binding(bindingPath)
            {
                Mode = isReadOnly ? BindingMode.OneWay : BindingMode.TwoWay,
                UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
            };
            datePickerFactory.SetBinding(QzUI.DatePicker.SelectedDateProperty, binding);

            // Bind to localization culture
            var cultureBinding = new Binding("CurrentCulture")
            {
                Source = LocalizationManager.Instance
            };
            datePickerFactory.SetBinding(QzUI.DatePicker.CultureProperty, cultureBinding);

            // Set layout properties
            datePickerFactory.SetValue(FrameworkElement.MarginProperty, new Thickness(0, 0, 0, 0));
            datePickerFactory.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Stretch);
            datePickerFactory.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Stretch);
            datePickerFactory.SetValue(Control.BorderThicknessProperty, new Thickness(0, 0, 0, 0));
            datePickerFactory.SetValue(Control.BackgroundProperty, System.Windows.Media.Brushes.Transparent);

            // Set read-only if specified
            if (isReadOnly)
            {
                datePickerFactory.SetValue(DatePicker.IsEnabledProperty, false);
            }

            template.VisualTree = datePickerFactory;
            column.CellTemplate = template;

            return column;
        }

        /// <summary>
        /// Creates a TimePicker column (like the Time column in your demo)
        /// </summary>
        /// <param name="header">Column header text</param>
        /// <param name="bindingPath">Property path to bind to (should be TimeSpan or TimeSpan?)</param>
        /// <param name="width">Column width</param>
        /// <param name="minWidth">Minimum column width</param>
        /// <param name="isReadOnly">Whether the TimePicker should be read-only</param>
        /// <returns>Configured DataGridTemplateColumn</returns>
        public static DataGridTemplateColumn CreateTimePickerColumn(
            string header,
            string bindingPath,
            double width = 150,
            double minWidth = 140,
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
            var timePickerFactory = new FrameworkElementFactory(typeof(QzUI.TimePicker));

            // Set the TimePicker style
            timePickerFactory.SetResourceReference(FrameworkElement.StyleProperty, "QzUI.SliderTimePickerStyle");

            // Bind to the time property
            var binding = new Binding(bindingPath)
            {
                Mode = isReadOnly ? BindingMode.OneWay : BindingMode.TwoWay,
                UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
            };
            timePickerFactory.SetBinding(QzUI.TimePicker.SelectedTimeProperty, binding);

            // Bind to localization culture
            var cultureBinding = new Binding("CurrentCulture")
            {
                Source = LocalizationManager.Instance
            };
            timePickerFactory.SetBinding(QzUI.TimePicker.CultureProperty, cultureBinding);

            // Set layout properties
            timePickerFactory.SetValue(FrameworkElement.MarginProperty, new Thickness(0, 0, 0, 0));
            timePickerFactory.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Stretch);
            timePickerFactory.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Stretch);
            timePickerFactory.SetValue(Control.BorderThicknessProperty, new Thickness(0, 0, 0, 0));
            timePickerFactory.SetValue(Control.BackgroundProperty, System.Windows.Media.Brushes.Transparent);

            // Set read-only if specified
            if (isReadOnly)
            {
                timePickerFactory.SetValue(UIElement.IsEnabledProperty, false);
            }

            template.VisualTree = timePickerFactory;
            column.CellTemplate = template;

            return column;
        }

        /// <summary>
        /// Creates a combined DateTime column with both date and time selection
        /// </summary>
        /// <param name="header">Column header text</param>
        /// <param name="bindingPath">Property path to bind to (should be DateTime or DateTime?)</param>
        /// <param name="width">Column width</param>
        /// <param name="minWidth">Minimum column width</param>
        /// <param name="showTime">Whether to show time selection or just date</param>
        /// <returns>Configured DataGridTemplateColumn</returns>
        public static DataGridTemplateColumn CreateDateTimeColumn(
            string header,
            string bindingPath,
            double width = 200,
            double minWidth = 180,
            bool showTime = true)
        {
            var column = new DataGridTemplateColumn
            {
                Header = header,
                Width = new DataGridLength(width),
                MinWidth = minWidth,
                CellStyle = (Style)Application.Current.FindResource("QzUI.DataGridTransparentCellStyle")
            };

            var template = new DataTemplate();

            if (showTime)
            {
                // Create a StackPanel with both DatePicker and TimePicker
                var stackPanelFactory = new FrameworkElementFactory(typeof(StackPanel));
                stackPanelFactory.SetValue(StackPanel.OrientationProperty, Orientation.Horizontal);

                // DatePicker
                var datePickerFactory = new FrameworkElementFactory(typeof(QzUI.DatePicker));
                datePickerFactory.SetResourceReference(FrameworkElement.StyleProperty, "QzUI.DefaultDatePickerStyle");
                datePickerFactory.SetBinding(QzUI.DatePicker.SelectedDateProperty, new Binding(bindingPath)
                {
                    Mode = BindingMode.TwoWay,
                    UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
                });
                datePickerFactory.SetValue(FrameworkElement.WidthProperty, width * 0.6);
                datePickerFactory.SetValue(Control.BorderThicknessProperty, new Thickness(0, 0, 0, 0));
                stackPanelFactory.AppendChild(datePickerFactory);

                // TimePicker
                var timePickerFactory = new FrameworkElementFactory(typeof(QzUI.TimePicker));
                timePickerFactory.SetResourceReference(FrameworkElement.StyleProperty, "QzUI.SliderTimePickerStyle");
                timePickerFactory.SetBinding(QzUI.TimePicker.SelectedTimeProperty, new Binding(bindingPath + ".TimeOfDay")
                {
                    Mode = BindingMode.TwoWay,
                    UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
                });
                timePickerFactory.SetValue(FrameworkElement.WidthProperty, width * 0.4);
                timePickerFactory.SetValue(Control.BorderThicknessProperty, new Thickness(0, 0, 0, 0));
                stackPanelFactory.AppendChild(timePickerFactory);

                template.VisualTree = stackPanelFactory;
            }
            else
            {
                // Just a DatePicker
                var datePickerFactory = new FrameworkElementFactory(typeof(QzUI.DatePicker));
                datePickerFactory.SetResourceReference(FrameworkElement.StyleProperty, "QzUI.DefaultDatePickerStyle");
                datePickerFactory.SetBinding(QzUI.DatePicker.SelectedDateProperty, new Binding(bindingPath)
                {
                    Mode = BindingMode.TwoWay,
                    UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
                });
                datePickerFactory.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Stretch);
                datePickerFactory.SetValue(Control.BorderThicknessProperty, new Thickness(0, 0, 0, 0));
                template.VisualTree = datePickerFactory;
            }

            column.CellTemplate = template;
            return column;
        }
    }
}
