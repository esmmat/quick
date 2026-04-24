using System;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace QzUI.Common.ValidationStrategy
{
    public class DateValidationStrategy : IInputValidationStrategy<DateTime?>
    {
        public DateTime? Parse(string input, CultureInfo culture)
        {
            if (TryParse(input, culture, out DateTime? result))
                return result;
            return null;
        }

        public bool TryParse(string input, CultureInfo culture, out DateTime? result)
        {
            result = null;

            if (string.IsNullOrWhiteSpace(input))
                return true; // Allow null dates

            // Normalize and handle two-digit years - now passing culture
            var normalizedInput = NormalizeInput(input, culture);
            normalizedInput = HandleTwoDigitYears(normalizedInput, culture);

            // Try standard parsing first (fastest)
            if (DateTime.TryParse(normalizedInput, culture, DateTimeStyles.None, out DateTime parsed))
            {
                result = parsed;
                return true;
            }

            // Try flexible parsing with various formats
            var formats = GetCultureSpecificFormats(culture);

            foreach (var format in formats)
            {
                if (DateTime.TryParseExact(normalizedInput, format, culture, DateTimeStyles.None, out parsed))
                {
                    result = parsed;
                    return true;
                }
            }

            return false;
        }

        public string NormalizeInput(string input, CultureInfo culture = null)
        {
            if (string.IsNullOrWhiteSpace(input))
                return input;

            // Use the provided culture or fall back to current culture
            culture = culture ?? CultureInfo.CurrentCulture;

            // Get the culture-specific date separator
            var dateSeparator = culture.DateTimeFormat.DateSeparator;

            // Remove extra whitespace
            string normalized = input.Trim();

            // Replace various separators with the culture-specific separator for consistent parsing
            string pattern;
            if (dateSeparator == "/")
            {
                pattern = @"[\.\-\s]+";
            }
            else if (dateSeparator == ".")
            {
                pattern = @"[/\-\s]+";
            }
            else if (dateSeparator == "-")
            {
                pattern = @"[\./\s]+";
            }
            else
            {
                // For unusual separators, replace all common ones
                pattern = @"[\.\-/\s]+";
            }

            normalized = Regex.Replace(normalized, pattern, dateSeparator);

            // Remove trailing separator if present
            if (normalized.EndsWith(dateSeparator))
            {
                normalized = normalized.TrimEnd(dateSeparator.ToCharArray());
            }

            // Handle cases like "1{sep}5" to mean current year
            var shortDatePattern = $@"^\d{{1,2}}{Regex.Escape(dateSeparator)}\d{{1,2}}$";
            if (Regex.IsMatch(normalized, shortDatePattern))
            {
                normalized += dateSeparator + DateTime.Now.Year;
            }

            return normalized;
        }

        private string HandleTwoDigitYears(string input, CultureInfo culture = null)
        {
            if (string.IsNullOrWhiteSpace(input))
                return input;

            culture = culture ?? CultureInfo.CurrentCulture;
            var dateSeparator = culture.DateTimeFormat.DateSeparator;
            var escapedSeparator = Regex.Escape(dateSeparator);

            // Pattern to match dates with 2-digit years at the end
            // Examples: "01/05/14", "1.5.14", "01-05-14"
            var twoDigitYearPattern = $@"^(\d{{1,2}}{escapedSeparator}\d{{1,2}}{escapedSeparator})(\d{{2}})$";
            var match = Regex.Match(input, twoDigitYearPattern);

            if (match.Success)
            {
                var datePart = match.Groups[1].Value; // "01/05/" or "01.05." or "01-05-"
                var yearPart = match.Groups[2].Value; // "14"

                // Convert two-digit year to current century
                var currentCentury = (DateTime.Now.Year / 100) * 100; // 2000 for year 2024
                var fullYear = currentCentury + int.Parse(yearPart);

                return datePart + fullYear; // "01/05/2014" or "01.05.2014" or "01-05-2014"
            }

            return input;
        }

        public string[] GetCultureSpecificFormats(CultureInfo culture)
        {
            // Use only culture-specific formats, no generic international formats
            var cultureFormats = culture.DateTimeFormat.GetAllDateTimePatterns('d').ToList();

            // Add short date pattern variations
            var shortDatePattern = culture.DateTimeFormat.ShortDatePattern;
            cultureFormats.Add(shortDatePattern);

            // Add some basic variations based on the culture's date separator
            var separator = culture.DateTimeFormat.DateSeparator;
            cultureFormats.AddRange(new[]
            {
                $"d{separator}M{separator}yyyy",
                $"dd{separator}MM{separator}yyyy",
                $"d{separator}MM{separator}yyyy",
                $"dd{separator}M{separator}yyyy"
            });

            return cultureFormats.Distinct().ToArray();
        }

        public bool IsValidInput(string input)
        {
            return !string.IsNullOrEmpty(input) &&
                   Regex.IsMatch(input, @"^[\d\./\-\s]+$");
        }
    }
}