using System.Globalization;
using System.Text.RegularExpressions;

namespace QzUI.Common.ValidationStrategy
{
    public class DecimalValidationStrategy : IInputValidationStrategy<double?>
    {
        public string[] GetCultureSpecificFormats(CultureInfo culture)
        {
            // For basic decimal validation, we don't need complex formats
            return new[]
            {
                "F", "F0", "F1", "F2", "F3", "F4", "F5",
                "N", "N0", "N1", "N2", "N3", "N4", "N5",
                "G"
            };
        }

        public bool IsValidInput(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return true;

            // Allow digits, decimal separators, minus sign, and basic separators
            return Regex.IsMatch(input, @"^[0-9\.,\-\s]*$");
        }

        public string NormalizeInput(string input, CultureInfo culture)
        {
            if (string.IsNullOrWhiteSpace(input))
                return input;

            culture = culture ?? CultureInfo.CurrentCulture;
            string normalized = input.Trim();

            // Handle different decimal separators for basic decimal numbers
            var decimalSeparator = culture.NumberFormat.NumberDecimalSeparator;

            // Simple normalization - just handle basic decimal separators
            if (decimalSeparator == ",")
            {
                // German-style: replace lone dots with commas (but preserve thousands dots)
                normalized = Regex.Replace(normalized, @"\.(?!\d{3})", ",");
            }

            return normalized;
        }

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

            // Try standard parsing first (fastest path)
            if (double.TryParse(normalizedInput, NumberStyles.Float | NumberStyles.AllowThousands, culture, out double parsed))
            {
                result = parsed;
                return true;
            }

            // Try with different number styles
            var numberStyles = GetNumberStyles();
            foreach (var style in numberStyles)
            {
                if (double.TryParse(normalizedInput, style, culture, out parsed))
                {
                    result = parsed;
                    return true;
                }
            }

            return false;
        }

        private NumberStyles[] GetNumberStyles()
        {
            return new[]
            {
                NumberStyles.Float,
                NumberStyles.Float | NumberStyles.AllowThousands,
                NumberStyles.Number,
                NumberStyles.Any & ~NumberStyles.AllowCurrencySymbol
            };
        }
    }
}
