using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace QzUI.Services
{
    public static class DataGridCopyPasteService
    {
        #region Copy Functionality

        /// <summary>
        /// Copies selected DataGrid rows to clipboard with Excel compatible tab separated format
        /// </summary>
        public static void CopySelectedRowsToClipboard(System.Windows.Controls.DataGrid dataGrid)
        {
            try
            {
                if (dataGrid.SelectedItems == null || dataGrid.SelectedItems.Count == 0)
                {
                    System.Windows.MessageBox.Show("No rows selected for copying.", "Copy", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                // Use tab-separated format which Excel handles perfectly
                var tsvData = ConvertRowsToTsv(dataGrid);

                if (!string.IsNullOrEmpty(tsvData))
                {
                    Clipboard.SetText(tsvData);
                    System.Windows.MessageBox.Show($"Copied {dataGrid.SelectedItems.Count} row(s) to clipboard. Excel will automatically format as a table.", "Copy Successful", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error copying data: {ex.Message}", "Copy Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }



        /// <summary>
        /// Converts selected DataGrid rows to CSV format
        /// </summary>
        //private static string ConvertRowsToCsv(DataGrid dataGrid)
        //{
        //    var sb = new StringBuilder();

        //    // Get visible columns only
        //    var visibleColumns = dataGrid.Columns.Where(c => c.Visibility == Visibility.Visible).ToList();

        //    // Add header row
        //    var headers = visibleColumns.Select(c => EscapeCsvValue(c.Header?.ToString() ?? "")).ToArray();
        //    sb.AppendLine(string.Join(",", headers));

        //    // Add data rows
        //    foreach (var item in dataGrid.SelectedItems)
        //    {
        //        var rowValues = new List<string>();

        //        foreach (var column in visibleColumns)
        //        {
        //            var cellValue = GetCellValue(item, column);
        //            rowValues.Add(EscapeCsvValue(cellValue));
        //        }

        //        sb.AppendLine(string.Join(",", rowValues));
        //    }

        //    return sb.ToString();
        //}



        /// <summary>
        /// Converts selected DataGrid rows to TSV (Tab Separated Values) format for Excel
        /// </summary>
        private static string ConvertRowsToTsv(System.Windows.Controls.DataGrid dataGrid)
        {
            var sb = new StringBuilder();

            // Get visible columns only
            var visibleColumns = dataGrid.Columns.Where(c => c.Visibility == Visibility.Visible).ToList();

            // Add header row
            var headers = visibleColumns.Select(c => c.Header?.ToString() ?? "").ToArray();
            sb.AppendLine(string.Join("\t", headers));

            // Add data rows
            foreach (var item in dataGrid.SelectedItems)
            {
                var rowValues = new List<string>();

                foreach (var column in visibleColumns)
                {
                    var cellValue = GetCellValue(item, column);
                    rowValues.Add(cellValue ?? "");
                }

                sb.AppendLine(string.Join("\t", rowValues));
            }

            return sb.ToString();
        }

        /// <summary>
        /// Gets the cell value for a specific column and item
        /// </summary>
        private static string GetCellValue(object item, DataGridColumn column)
        {
            try
            {
                if (column is DataGridBoundColumn boundColumn && boundColumn.Binding is System.Windows.Data.Binding binding)
                {
                    var propertyName = binding.Path.Path;
                    var property = item.GetType().GetProperty(propertyName);
                    if (property != null)
                    {
                        var value = property.GetValue(item);
                        return FormatValueForCsv(value);
                    }
                }
                else if (column is DataGridTemplateColumn templateColumn)
                {
                    var headerText = column.Header?.ToString();
                    var value = GetValueByColumnHeader(item, headerText);
                    return FormatValueForCsv(value);
                }
            }
            catch (ArgumentException)
            {
                // Invalid property access - return empty string
            }
            catch (System.Reflection.TargetException)
            {
                // Cannot read property - return empty string
            }
            catch (Exception)
            {
                // Error getting cell value - return empty string
            }

            return "";
        }

        /// <summary>
        /// Gets value by matching column header to property name
        /// </summary>
        private static object GetValueByColumnHeader(object item, string headerText)
        {
            if (string.IsNullOrEmpty(headerText)) return null;

            var type = item.GetType();


            // Try common mappings FIRST (prioritize over direct match)
            var propertyMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "Description", "Name" },
                { "Enabled", "IsEnabled" },
                { "Date", "Date" },
                { "Time", "Time" },
                { "Value", "Value" },
                { "Comment", "Description" },
                { "Rating", "Priority" }
            };

            if (propertyMappings.ContainsKey(headerText))
            {
                var mappedPropertyName = propertyMappings[headerText];
                var property = type.GetProperty(mappedPropertyName);
                if (property != null)
                {
                    var mappedValue = property.GetValue(item);
                    return mappedValue;
                }
            }

            // Try direct property name match as fallback
            var directProperty = type.GetProperty(headerText);
            if (directProperty != null)
            {
                var directValue = directProperty.GetValue(item);
                return directValue;
            }

            return null;
        }

        /// <summary>
        /// Formats a value for CSV output
        /// </summary>
        private static string FormatValueForCsv(object value)
        {
            if (value == null) return "";

            switch (value)
            {
                case DateTime dt:
                    return dt.ToString("M/d/yyyy", CultureInfo.InvariantCulture);
                case TimeSpan ts:
                    return ts.ToString(@"hh\:mm");
                case decimal dec:
                    return dec.ToString("F2", CultureInfo.InvariantCulture);
                case double dbl:
                    return dbl.ToString("F2", CultureInfo.InvariantCulture);
                case bool bl:
                    return bl ? "True" : "False";
                default:
                    return value.ToString();
            }
        }

        #endregion

        #region Paste Functionality

        /// <summary>
        /// Pastes CSV data from clipboard into DataGrid
        /// </summary>
        public static void PasteFromClipboard<T>(System.Windows.Controls.DataGrid dataGrid, System.Collections.ObjectModel.ObservableCollection<T> itemsSource) where T : class, new()
        {
            try
            {
                if (!Clipboard.ContainsText())
                {
                    System.Windows.MessageBox.Show("No text data found in clipboard.", "Paste", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                var clipboardText = Clipboard.GetText();
                if (string.IsNullOrWhiteSpace(clipboardText))
                {
                    System.Windows.MessageBox.Show("Clipboard is empty.", "Paste", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                var result = ParseCsvData<T>(clipboardText, dataGrid);
                if (result.Success)
                {
                    // Add new items to the collection
                    foreach (var item in result.Items)
                    {
                        itemsSource.Add(item);
                    }

                    System.Windows.MessageBox.Show($"Successfully pasted {result.Items.Count} row(s).", "Paste Successful", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    System.Windows.MessageBox.Show($"Cannot paste data. Errors found:\n\n{result.ErrorMessage}\n\nPlease ensure data matches the expected format.", "Paste Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error pasting data: {ex.Message}", "Paste Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Parses CSV data and validates it
        /// </summary>
        private static CsvParseResult<T> ParseCsvData<T>(string csvData, System.Windows.Controls.DataGrid _) where T : class, new()
        {
            var result = new CsvParseResult<T> { Items = new List<T>() };
            var lines = csvData.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

            if (lines.Length < 2) // Need at least header + 1 data row
            {
                result.ErrorMessage = "Invalid CSV format. Expected header row and at least one data row.";
                return result;
            }

            try
            {
                // Parse header  detect if it's tab separated (from Excel) or comma separated
                var headers = ParseDataLine(lines[0]);
                var columnMappings = CreateColumnMappings<T>(headers);

                if (columnMappings.Count == 0)
                {
                    result.ErrorMessage = $"No matching columns found. Expected columns: {GetExpectedColumns<T>()}";
                    return result;
                }

                var errors = new List<string>();

                // Parse data rows
                for (int i = 1; i < lines.Length; i++)
                {
                    var values = ParseDataLine(lines[i]);

                    if (values.Count != headers.Count)
                    {
                        errors.Add($"Row {i}: Column count mismatch. Expected {headers.Count}, got {values.Count}");
                        continue;
                    }

                    var item = new T();
                    var rowErrors = new List<string>();

                    // Set property values
                    for (int j = 0; j < headers.Count; j++)
                    {
                        var header = headers[j];
                        var value = values[j];

                        if (columnMappings.ContainsKey(header))
                        {
                            var propertyInfo = columnMappings[header];
                            var validationResult = ValidateAndSetProperty(item, propertyInfo, value, header);

                            if (!validationResult.Success)
                            {
                                rowErrors.Add($"Column '{header}': {validationResult.ErrorMessage}");
                            }
                        }
                    }

                    if (rowErrors.Count > 0)
                    {
                        errors.Add($"Row {i}: {string.Join(", ", rowErrors)}");
                    }
                    else
                    {
                        result.Items.Add(item);
                    }
                }

                if (errors.Count > 0)
                {
                    result.ErrorMessage = string.Join("\n", errors);
                    return result;
                }

                result.Success = true;
                return result;
            }
            catch (Exception ex)
            {
                result.ErrorMessage = $"Error parsing CSV data: {ex.Message}";
                return result;
            }
        }

        /// <summary>
        /// Parses a data line into individual values (handles both CSV and TSV from Excel)
        /// </summary>
        private static List<string> ParseDataLine(string line)
        {
            // Check if it's tab separated (from Excel) or comma separated
            if (line.Contains('\t'))
            {
                // Tab separated (from Excel)
                return line.Split('\t').ToList();
            }
            else
            {
                // Comma separated (CSV)
                return ParseCsvLine(line);
            }
        }

        /// <summary>
        /// Parses a CSV line into individual values
        /// </summary>
        private static List<string> ParseCsvLine(string line)
        {
            var values = new List<string>();
            var inQuotes = false;
            var currentValue = new StringBuilder();

            for (int i = 0; i < line.Length; i++)
            {
                var c = line[i];

                if (c == '"')
                {
                    if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                    {
                        currentValue.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = !inQuotes;
                    }
                }
                else if (c == ',' && !inQuotes)
                {
                    values.Add(currentValue.ToString());
                    currentValue.Clear();
                }
                else
                {
                    currentValue.Append(c);
                }
            }

            values.Add(currentValue.ToString());
            return values;
        }

        /// <summary>
        /// Creates mapping between CSV headers and object properties
        /// </summary>
        private static Dictionary<string, System.Reflection.PropertyInfo> CreateColumnMappings<T>(List<string> headers)
        {
            var mappings = new Dictionary<string, System.Reflection.PropertyInfo>(StringComparer.OrdinalIgnoreCase);
            var type = typeof(T);
            var properties = type.GetProperties();

            // Common property mappings for DataGridItem
            var propertyMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "Description", "Name" },
                { "Enabled", "IsEnabled" },
                { "Date", "Date" },
                { "Time", "Time" },
                { "Value", "Value" },
                { "Comment", "Description" },
                { "Rating", "Priority" }
            };

            foreach (var header in headers)
            {
                System.Reflection.PropertyInfo property = null;

                if (propertyMappings.ContainsKey(header))
                {
                    var mappedName = propertyMappings[header];
                    property = properties.FirstOrDefault(p => string.Equals(p.Name, mappedName, StringComparison.OrdinalIgnoreCase));
                }

                if (property == null)
                {
                    property = properties.FirstOrDefault(p => string.Equals(p.Name, header, StringComparison.OrdinalIgnoreCase));
                }

                if (property != null)
                {
                    mappings[header] = property;
                }
            }

            return mappings;
        }

        /// <summary>
        /// Validates and sets a property value from string
        /// </summary>
        private static ValidationResult ValidateAndSetProperty(object item, System.Reflection.PropertyInfo property, string value, string columnHeader = "")
        {
            try
            {
                if (string.IsNullOrWhiteSpace(value) && IsNullableProperty(property))
                {
                    property.SetValue(item, null);
                    return ValidationResult.CreateSuccess();
                }

                var propertyType = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;

                if (propertyType == typeof(string))
                {
                    property.SetValue(item, value);
                }
                else if (propertyType == typeof(int))
                {
                    if (int.TryParse(value, out var intValue))
                        property.SetValue(item, intValue);
                    else
                        return ValidationResult.CreateError($"Invalid integer value: {value}");
                }
                else if (propertyType == typeof(decimal))
                {
                    if (decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out var decimalValue))
                        property.SetValue(item, decimalValue);
                    else
                        return ValidationResult.CreateError($"Invalid decimal value: {value}");
                }
                else if (propertyType == typeof(double))
                {
                    if (double.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out var doubleValue))
                        property.SetValue(item, doubleValue);
                    else
                        return ValidationResult.CreateError($"Invalid number value: {value}");
                }
                else if (propertyType == typeof(DateTime))
                {
                    if (DateTime.TryParse(value, out var dateValue))
                        property.SetValue(item, dateValue);
                    else
                        return ValidationResult.CreateError($"Invalid date format: '{value}'. Please use a valid date format like MM/dd/yyyy or yyyy-MM-dd");
                }
                else if (propertyType == typeof(TimeSpan))
                {
                    if (TimeSpan.TryParse(value, out var timeValue))
                        property.SetValue(item, timeValue);
                    else
                        return ValidationResult.CreateError($"Invalid time format: '{value}'. Please use format like HH:mm or HH:mm:ss (example: 14:30)");
                }
                else if (propertyType == typeof(bool))
                {
                    if (bool.TryParse(value, out var boolValue))
                        property.SetValue(item, boolValue);
                    else if (value.Equals("1") || value.Equals("0"))
                        property.SetValue(item, value.Equals("1"));
                    else if (value.Equals("TRUE", StringComparison.OrdinalIgnoreCase) || value.Equals("FALSE", StringComparison.OrdinalIgnoreCase))
                        property.SetValue(item, value.Equals("TRUE", StringComparison.OrdinalIgnoreCase));
                    else
                        return ValidationResult.CreateError($"Invalid boolean value: '{value}'. Please use True/False, YES/NO, or 1/0");
                }
                else if (propertyType == typeof(string))
                {
                    // For string properties, check if it's a combo box field that needs validation
                    if (IsComboBoxField(property.Name, columnHeader))
                    {
                        var validOptions = GetValidComboBoxOptions(property.Name, columnHeader);

                        if (validOptions.Length > 0 && !string.IsNullOrWhiteSpace(value) && !validOptions.Contains(value.Trim(), StringComparer.OrdinalIgnoreCase))
                        {
                            return ValidationResult.CreateError($"'{value}' is not a valid option for {columnHeader}. Valid options are: {string.Join(", ", validOptions)}");
                        }
                    }

                    // Set string value
                    property.SetValue(item, value);
                }
                else
                {
                    // For other types, try direct conversion
                    var convertedValue = Convert.ChangeType(value, propertyType, CultureInfo.InvariantCulture);
                    property.SetValue(item, convertedValue);
                }

                return ValidationResult.CreateSuccess();
            }
            catch (Exception ex)
            {
                return ValidationResult.CreateError($"Error setting value: {ex.Message}");
            }
        }

        /// <summary>
        /// Checks if a property is nullable
        /// </summary>
        private static bool IsNullableProperty(System.Reflection.PropertyInfo property)
        {
            return Nullable.GetUnderlyingType(property.PropertyType) != null ||
                   !property.PropertyType.IsValueType;
        }

        /// <summary>
        /// Gets expected column names for error messages
        /// </summary>
        private static string GetExpectedColumns<T>()
        {
            var type = typeof(T);
            var properties = type.GetProperties().Where(p => p.CanWrite).Select(p => p.Name);
            return string.Join(", ", properties);
        }

        /// <summary>
        /// Checks if a field is a combo box/dropdown field that needs validation
        /// </summary>
        private static bool IsComboBoxField(string propertyName, string columnHeader)
        {
            // Check common combo box field names
            var comboBoxFields = new[] { "Priority", "Rating", "Category", "Status", "Type", "Level" };

            // Check both property name and column header
            var fieldToCheck = !string.IsNullOrEmpty(columnHeader) ? columnHeader : propertyName;
            return comboBoxFields.Any(field =>
                string.Equals(field, fieldToCheck, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(field, propertyName, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Gets valid options for combo box fields
        /// </summary>
        private static string[] GetValidComboBoxOptions(string propertyName, string columnHeader)
        {
            // Define valid options based on your DataGridItem properties
            var fieldName = !string.IsNullOrEmpty(columnHeader) ? columnHeader : propertyName;

            switch (fieldName.ToLower())
            {
                case "priority":
                case "rating":
                    return new[] { "Low Priority", "Medium Priority", "High Priority", "Critical", "Low", "Medium", "High" };

                case "category":
                    return new[] { "Bug Fix", "Feature", "Enhancement", "Documentation", "Maintenance" };

                case "status":
                    return new[] { "Active", "Inactive", "Pending", "Complete", "In Progress" };

                default:
                    return new string[0]; // No validation for unknown fields
            }
        }

        #endregion

        #region Helper Classes

        private class CsvParseResult<T>
        {
            public bool Success { get; set; }
            public List<T> Items { get; set; } = new List<T>();
            public string ErrorMessage { get; set; }
        }

        private class ValidationResult
        {
            public bool Success { get; set; }
            public string ErrorMessage { get; set; }

            public static ValidationResult CreateSuccess() => new ValidationResult { Success = true };
            public static ValidationResult CreateError(string message) => new ValidationResult { Success = false, ErrorMessage = message };
        }

        #endregion
    }
}