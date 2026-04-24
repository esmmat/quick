using System.Windows.Controls;
using QzUI.DataGrid.Factories;

namespace QzUI.DataGrid
{
    public static class DataGridColumnFactory
    {
        #region Text Columns
        /// <summary>
        /// Creates an editable text column with TextBlock display and TextBox editing
        /// </summary>
        public static DataGridTemplateColumn CreateText(string header, string bindingPath, double width = 150, double minWidth = 100)
        {
            return TextColumnFactory.CreateEditableTextColumn(header, bindingPath, width, minWidth);
        }

        /// <summary>
        /// Creates a validated text column with validation support
        /// </summary>
        public static DataGridTemplateColumn CreateValidatedText(string header, string bindingPath, double width = 220, double minWidth = 200)
        {
            return TextColumnFactory.CreateValidatedTextBoxColumn(header, bindingPath, width, minWidth);
        }

        /// <summary>
        /// Creates a read-only text column
        /// </summary>
        public static DataGridTemplateColumn CreateReadOnlyText(string header, string bindingPath, double width = 150, double minWidth = 100)
        {
            return TextColumnFactory.CreateReadOnlyTextColumn(header, bindingPath, width, minWidth);
        }
        #endregion

        #region Control Columns
        /// <summary>
        /// Creates a checkbox column
        /// </summary>
        public static DataGridTemplateColumn CreateCheckBox(string header, string bindingPath, double width = 100, bool readOnly = false)
        {
            return CheckBoxColumnFactory.CreateCheckBoxColumn(header, bindingPath, width, width, readOnly);
        }

        /// <summary>
        /// Creates a date picker column
        /// </summary>
        public static DataGridTemplateColumn CreateDatePicker(string header, string bindingPath, double width = 150, bool readOnly = false)
        {
            return DateTimeColumnFactory.CreateDatePickerColumn(header, bindingPath, width, width - 10, readOnly);
        }

        /// <summary>
        /// Creates a time picker column
        /// </summary>
        public static DataGridTemplateColumn CreateTimePicker(string header, string bindingPath, double width = 150, bool readOnly = false)
        {
            return DateTimeColumnFactory.CreateTimePickerColumn(header, bindingPath, width, width - 10, readOnly);
        }

        /// <summary>
        /// Creates a numeric up/down column with validation
        /// </summary>
        public static DataGridTemplateColumn CreateNumeric(string header, string bindingPath, double min = 0, double max = 999999, int decimalPlaces = 2, double width = 120)
        {
            return NumericColumnFactory.CreateNumericUpDownColumn(header, bindingPath, min, max, decimalPlaces, 0.1, width, width, true);
        }

        /// <summary>
        /// Creates a currency column (pre-configured numeric)
        /// </summary>
        public static DataGridTemplateColumn CreateCurrency(string header, string bindingPath, double width = 120)
        {
            return NumericColumnFactory.CreateCurrencyColumn(header, bindingPath, width, width - 20);
        }

        /// <summary>
        /// Creates a combobox column
        /// </summary>
        public static DataGridTemplateColumn CreateComboBox(string header, string bindingPath, string itemsSourcePath, double width = 120)
        {
            return ComboBoxColumnFactory.CreateComboBoxColumn(header, bindingPath, itemsSourcePath, width, width - 10);
        }
        #endregion

        #region Custom Columns 
        /// <summary>
        /// Access to individual factories for custom column creation
        /// </summary>
        public static class Advanced
        {
            public static class Text
            {
                public static DataGridTemplateColumn CreateEditableTextColumn(string header, string bindingPath, double width = 220, double minWidth = 180, bool allowTextWrapping = true)
                {
                    return TextColumnFactory.CreateEditableTextColumn(header, bindingPath, width, minWidth, allowTextWrapping);
                }

                public static DataGridTemplateColumn CreateValidatedTextBoxColumn(string header, string bindingPath, double width = 220, double minWidth = 200)
                {
                    return TextColumnFactory.CreateValidatedTextBoxColumn(header, bindingPath, width, minWidth);
                }

                public static DataGridTemplateColumn CreateReadOnlyTextColumn(string header, string bindingPath, double width = 150, double minWidth = 100)
                {
                    return TextColumnFactory.CreateReadOnlyTextColumn(header, bindingPath, width, minWidth);
                }
            }

            public static class CheckBox
            {
                public static DataGridTemplateColumn CreateCheckBoxColumn(string header, string bindingPath, double width = 100, double minWidth = 100, bool isReadOnly = false)
                {
                    return CheckBoxColumnFactory.CreateCheckBoxColumn(header, bindingPath, width, minWidth, isReadOnly);
                }

                public static DataGridTemplateColumn CreateThreeStateCheckBoxColumn(string header, string bindingPath, double width = 100, double minWidth = 100)
                {
                    return CheckBoxColumnFactory.CreateThreeStateCheckBoxColumn(header, bindingPath, width, minWidth);
                }
            }

            public static class DateTime
            {
                public static DataGridTemplateColumn CreateDatePickerColumn(string header, string bindingPath, double width = 150, double minWidth = 140, bool isReadOnly = false)
                {
                    return DateTimeColumnFactory.CreateDatePickerColumn(header, bindingPath, width, minWidth, isReadOnly);
                }

                public static DataGridTemplateColumn CreateTimePickerColumn(string header, string bindingPath, double width = 150, double minWidth = 140, bool isReadOnly = false)
                {
                    return DateTimeColumnFactory.CreateTimePickerColumn(header, bindingPath, width, minWidth, isReadOnly);
                }
            }

            public static class Numeric
            {
                public static DataGridTemplateColumn CreateNumericUpDownColumn(string header, string bindingPath, double minimum = 0.0, double maximum = 999999.0, int decimalPlaces = 2, double increment = 0.1, double width = 120, double minWidth = 120, bool enableValidation = true)
                {
                    return NumericColumnFactory.CreateNumericUpDownColumn(header, bindingPath, minimum, maximum, decimalPlaces, increment, width, minWidth, enableValidation);
                }

                public static DataGridTemplateColumn CreateCurrencyColumn(string header, string bindingPath, double width = 120, double minWidth = 100, double minimum = 0.0, double maximum = 999999999.0, bool enableValidation = true)
                {
                    return NumericColumnFactory.CreateCurrencyColumn(header, bindingPath, width, minWidth, minimum, maximum, enableValidation);
                }
            }

            public static class ComboBox
            {
                public static DataGridTemplateColumn CreateComboBoxColumn(string header, string bindingPath, string itemsSourcePath, double width = 120, double minWidth = 110, bool isReadOnly = false)
                {
                    return ComboBoxColumnFactory.CreateComboBoxColumn(header, bindingPath, itemsSourcePath, width, minWidth, isReadOnly);
                }
            }
        }
        #endregion
    }
}