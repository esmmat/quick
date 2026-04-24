using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace QzUI.Common.ValidationStrategy
{
    public class PercentageValidationStrategy : IInputValidationStrategy<double?>
    {
        public string[] GetCultureSpecificFormats(CultureInfo culture)
        {
            return new[]
            {
                "0'%'", "0.0'%'", "0.00'%'", "0.000'%'",  // Custom percentage formats with decimals
                "F1'%'", "F2'%'", "F3'%'",               // Fixed-point with % symbol  
                "N1", "N2", "N3",                        // Number formats for decimals
                "G", "F0", "F1", "F2"                    // General and fixed formats
            };
        }

        public bool IsValidInput(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return true;

            // Allow digits, decimal separators, minus sign, spaces, percentage symbol
            if (!Regex.IsMatch(input, @"^-?[\d\s\.,%-]*$"))
                return false;

            // Prevent multiple minus signs
            if (input.Count(c => c == '-') > 1)
                return false;

            // Prevent minus sign not at start
            if (input.Contains('-') && !input.StartsWith("-"))
                return false;

            // Prevent multiple percentage symbols
            if (input.Count(c => c == '%') > 1)
                return false;

            return true;
        }

        public string NormalizeInput(string input, CultureInfo culture)
        {
            if (string.IsNullOrWhiteSpace(input))
                return input;

            culture = culture ?? CultureInfo.CurrentCulture;
            string normalized = input.Trim();

            // Remove percentage symbol for parsing (we store the display value)
            var percentSymbol = culture.NumberFormat.PercentSymbol;
            if (!string.IsNullOrEmpty(percentSymbol) && normalized.Contains(percentSymbol))
            {
                normalized = normalized.Replace(percentSymbol, "").Trim();
            }

            // Handle culture-specific decimal separators for decimal percentages
            var decimalSeparator = culture.NumberFormat.NumberDecimalSeparator;
            if (decimalSeparator == ",")
            {
                // German culture: replace dots with commas for decimal separators
                // Only replace if it looks like a decimal (not a thousand separator)
                if (normalized.Contains(".") && !normalized.Contains(","))
                {
                    var lastDot = normalized.LastIndexOf(".");
                    if (lastDot != -1 && normalized.Length - lastDot <= 4) // Up to 3 decimal places
                    {
                        normalized = normalized.Substring(0, lastDot) + "," +
                                   normalized.Substring(lastDot + 1);
                    }
                }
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
                return true; // Allow null values for percentages

            culture = culture ?? CultureInfo.CurrentCulture;

            // Normalize input for consistent parsing
            var normalizedInput = NormalizeInput(input, culture);

            // Try parsing as decimal number (supports 45.5, 50, etc.)
            if (double.TryParse(normalizedInput, NumberStyles.Float, culture, out double parsed))
            {
                // Validate that it's a reasonable percentage value
                if (!double.IsInfinity(parsed) && !double.IsNaN(parsed))
                {
                    result = parsed;
                    return true;
                }
            }

            return false;
        }
    }
}
