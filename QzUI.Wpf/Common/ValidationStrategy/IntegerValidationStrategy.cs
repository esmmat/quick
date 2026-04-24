using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace QzUI.Common.ValidationStrategy
{
    public class IntegerValidationStrategy : IInputValidationStrategy<double?>
    {
        public double? Parse(string input, CultureInfo culture)
        {
            if (TryParse(input, culture, out double? result))
                return result;
            return null;
        }

        public bool TryParse(string input, CultureInfo culture, out double? result)
        {
            result = null;

            if (string.IsNullOrWhiteSpace(input))
                return true; // Allow null values

            culture = culture ?? CultureInfo.CurrentCulture;

            // Normalize input for consistent parsing
            var normalizedInput = NormalizeInput(input, culture);

            // Try integer parsing first - but return as double for consistency
            if (long.TryParse(normalizedInput, NumberStyles.Integer | NumberStyles.AllowThousands, culture, out long intResult))
            {
                // Add range validation for integer values
                if (intResult >= long.MinValue && intResult <= long.MaxValue)
                {
                    result = (double)intResult;
                    return true;
                }
            }

            return false;
        }

        public string NormalizeInput(string input, CultureInfo culture)
        {
            if (string.IsNullOrWhiteSpace(input))
                return input;

            culture = culture ?? CultureInfo.CurrentCulture;
            string normalized = input.Trim();

            // Handle thousand separators properly for integers
            var groupSeparator = culture.NumberFormat.NumberGroupSeparator;

            // Only remove thousand separators if they're in valid positions
            if (!string.IsNullOrEmpty(groupSeparator))
            {
                // Remove thousand separators, but validate their positions first
                normalized = ValidateAndRemoveThousandSeparators(normalized, groupSeparator);
            }

            // Remove any decimal separators since this is integer-only
            var decimalSeparator = culture.NumberFormat.NumberDecimalSeparator;
            if (normalized.Contains(decimalSeparator))
            {
                // For integers, truncate at decimal point (don't round)
                int decimalIndex = normalized.IndexOf(decimalSeparator);
                normalized = normalized.Substring(0, decimalIndex);
            }

            return normalized;
        }

        public string[] GetCultureSpecificFormats(CultureInfo culture)
        {
            return new[]
            {
                "D", "D0", "D1", "D2", "D3", "D4", "D5",
                "N0",  // Integer format with thousand separators
                "G",   // General format
                "F0",  // Fixed-point with 0 decimal places
                "#,##0", // Custom integer format with thousand separators
                "#,###"  // Alternative thousand separator format
            };
        }

        public bool IsValidInput(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return true;

            // Basic character validation for integers during typing:
            // - Allow digits
            // - Allow minus sign (only at start)  
            // - Allow spaces
            // - Allow common separators (structure validation happens later)
            if (!Regex.IsMatch(input, @"^-?[\d\s\.,]*$"))
                return false;

            // Prevent obviously wrong patterns we can detect immediately:
            // 1. Multiple minus signs
            if (input.Count(c => c == '-') > 1)
                return false;

            // 2. Minus sign not at start
            if (input.Contains('-') && !input.StartsWith("-"))
                return false;

            return true;
        }

        private string ValidateAndRemoveThousandSeparators(string input, string groupSeparator)
        {
            if (string.IsNullOrEmpty(groupSeparator) || !input.Contains(groupSeparator))
                return input;

            // Pattern: thousands separators should separate groups of exactly 3 digits
            // Examples: "1,234", "12,345", "1,234,567"
            string pattern = $@"(\d{{1,3}})({Regex.Escape(groupSeparator)}\d{{3}})*$";

            if (Regex.IsMatch(input.TrimStart('-'), pattern))
            {
                return input.Replace(groupSeparator, "");
            }

            // If pattern doesn't match, still try to remove separators but be cautious
            return input.Replace(groupSeparator, "");
        }
    }
}
