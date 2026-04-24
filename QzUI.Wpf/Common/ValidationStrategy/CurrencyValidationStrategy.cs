using System.Globalization;
using System.Text.RegularExpressions;

namespace QzUI.Common.ValidationStrategy
{
    public class CurrencyValidationStrategy : IInputValidationStrategy<double?>
    {
        public string[] GetCultureSpecificFormats(CultureInfo culture)
        {
            return new[]
            {
                "C", "C0", "C1", "C2", "C3", "C4",        // Standard currency formats
                "F2", "F3",                               // Fixed-point for currency amounts  
                "N2", "N3",                               // Number with decimals
                "G"                                       // General format
            };
        }

        public bool IsValidInput(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return true;

            // Allow digits, common currency symbols, decimal separators, minus sign, spaces
            return Regex.IsMatch(input, @"^-?[\d\s\.,€$£¥]*$");
        }

        public string NormalizeInput(string input, CultureInfo culture)
        {
            if (string.IsNullOrWhiteSpace(input))
                return input;

            culture = culture ?? CultureInfo.CurrentCulture;
            string normalized = input.Trim();

            // Get culture-specific currency formatting info
            var currencyInfo = culture.NumberFormat;
            var currencySymbol = currencyInfo.CurrencySymbol;
            var decimalSeparator = currencyInfo.CurrencyDecimalSeparator;
            var groupSeparator = currencyInfo.CurrencyGroupSeparator;

            // Handle currency symbol positioning - ensure it's in the right place
            if (!string.IsNullOrEmpty(currencySymbol) && normalized.Contains(currencySymbol))
            {
                // Remove extra spaces around currency symbol
                normalized = normalized.Replace($" {currencySymbol} ", currencySymbol);
                normalized = normalized.Replace($" {currencySymbol}", currencySymbol);
                normalized = normalized.Replace($"{currencySymbol} ", currencySymbol);

                // Ensure currency symbol is positioned correctly based on culture pattern
                var currencyPattern = currencyInfo.CurrencyPositivePattern;
                normalized = FormatWithCurrencySymbol(normalized.Replace(currencySymbol, "").Trim(), currencySymbol, currencyPattern);
            }

            // Handle decimal separators for different cultures
            if (decimalSeparator != "." && normalized.Contains("."))
            {
                // Replace dots with culture-specific decimal separator if different
                var lastDot = normalized.LastIndexOf(".");
                if (lastDot != -1 && normalized.Length - lastDot <= 3) // Likely decimal separator
                {
                    normalized = normalized.Substring(0, lastDot) + decimalSeparator +
                               normalized.Substring(lastDot + 1);
                }
            }

            return normalized;
        }

        private string FormatWithCurrencySymbol(string value, string currencySymbol, int pattern)
        {
            // Currency positive patterns:
            // 0: $n   1: n$   2: $ n   3: n $
            switch (pattern)
            {
                case 0: return currencySymbol + value;      // $n
                case 1: return value + currencySymbol;      // n$
                case 2: return currencySymbol + " " + value; // $ n
                case 3: return value + " " + currencySymbol; // n $
                default: return currencySymbol + value;     // Default to $n
            }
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
                return true; // Allow null values for currency

            culture = culture ?? CultureInfo.CurrentCulture;

            // Normalize input for consistent parsing
            var normalizedInput = NormalizeInput(input, culture);

            // Try currency parsing first - this is the main currency parsing
            if (double.TryParse(normalizedInput, NumberStyles.Currency, culture, out double parsed))
            {
                // Check for valid numbers (not infinity or NaN)
                if (!double.IsInfinity(parsed) && !double.IsNaN(parsed))
                {
                    result = parsed;
                    return true;
                }
            }

            // Try with different currency number styles for more flexibility
            var numberStyles = GetCurrencyNumberStyles();
            foreach (var style in numberStyles)
            {
                if (double.TryParse(normalizedInput, style, culture, out parsed))
                {
                    if (!double.IsInfinity(parsed) && !double.IsNaN(parsed))
                    {
                        result = parsed;
                        return true;
                    }
                }
            }

            return false;
        }

        private NumberStyles[] GetCurrencyNumberStyles()
        {
            return new[]
            {
                NumberStyles.Currency,
                NumberStyles.Currency | NumberStyles.AllowThousands,
                NumberStyles.Float | NumberStyles.AllowCurrencySymbol,
                NumberStyles.Float | NumberStyles.AllowCurrencySymbol | NumberStyles.AllowThousands,
                NumberStyles.Number | NumberStyles.AllowCurrencySymbol
            };
        }
    }
}
