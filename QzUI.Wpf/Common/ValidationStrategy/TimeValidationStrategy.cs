using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace QzUI.Common.ValidationStrategy
{
    public class TimeValidationStrategy : IInputValidationStrategy<TimeSpan?>
    {
        public TimeSpan? Parse(string input, CultureInfo culture)
        {
            if (TryParse(input, culture, out TimeSpan? result))
                return result;
            return null;
        }

        public bool TryParse(string input, CultureInfo culture, out TimeSpan? result)
        {
            result = null;

            if (string.IsNullOrWhiteSpace(input))
                return true; // Allow null times

            culture = culture ?? CultureInfo.CurrentCulture;

            // Normalize input for consistent parsing
            var normalizedInput = NormalizeInput(input, culture);

            // Try to parse flexible time formats with culture awareness
            if (TryParseFlexibleTime(normalizedInput, culture, out TimeSpan parsedTime))
            {
                result = parsedTime;
                return true;
            }

            // Try standard parsing
            if (TimeSpan.TryParse(normalizedInput, culture, out parsedTime))
            {
                result = parsedTime;
                return true;
            }

            // Try DateTime parsing and extract time component
            if (DateTime.TryParse(normalizedInput, culture, DateTimeStyles.None, out DateTime dateTime))
            {
                result = dateTime.TimeOfDay;
                return true;
            }

            // Try specific time formats
            var formats = GetCultureSpecificFormats(culture);
            foreach (var format in formats)
            {
                if (DateTime.TryParseExact(normalizedInput, format, culture, DateTimeStyles.None, out dateTime))
                {
                    result = dateTime.TimeOfDay;
                    return true;
                }
            }

            return false;
        }

        private bool TryParseFlexibleTime(string input, CultureInfo culture, out TimeSpan result)
        {
            result = TimeSpan.Zero;

            // Determine if culture uses 24-hour format
            bool is24HourCulture = Is24HourFormat(culture);

            // Handle various flexible formats
            if (TryParseSimpleFormats(input, culture, out result))
                return true;

            if (TryParseWithAmPmAssumptions(input, culture, is24HourCulture, out result))
                return true;

            if (TryParseNumericFormats(input, culture, is24HourCulture, out result))
                return true;

            return false;
        }

        private bool TryParseSimpleFormats(string input, CultureInfo culture, out TimeSpan result)
        {
            result = TimeSpan.Zero;

            // Pattern for H:mm or HH:mm format (works for both 12 and 24-hour)
            var match = Regex.Match(input, @"^(\d{1,2})[:.](\d{2})$");
            if (match.Success)
            {
                if (int.TryParse(match.Groups[1].Value, out int hours) &&
                    int.TryParse(match.Groups[2].Value, out int minutes))
                {
                    if (hours >= 0 && hours <= 23 && minutes >= 0 && minutes <= 59)
                    {
                        result = new TimeSpan(hours, minutes, 0);
                        return true;
                    }
                }
            }

            // Pattern for H:mm:ss or HH:mm:ss format
            match = Regex.Match(input, @"^(\d{1,2})[:.](\d{2})[:.](\d{2})$");
            if (match.Success)
            {
                if (int.TryParse(match.Groups[1].Value, out int hours) &&
                    int.TryParse(match.Groups[2].Value, out int minutes) &&
                    int.TryParse(match.Groups[3].Value, out int seconds))
                {
                    if (hours >= 0 && hours <= 23 && minutes >= 0 && minutes <= 59 && seconds >= 0 && seconds <= 59)
                    {
                        result = new TimeSpan(hours, minutes, seconds);
                        return true;
                    }
                }
            }

            return false;
        }

        private bool TryParseWithAmPmAssumptions(string input, CultureInfo culture, bool is24HourCulture, out TimeSpan result)
        {
            result = TimeSpan.Zero;

            var amDesignator = culture.DateTimeFormat.AMDesignator.ToLowerInvariant();
            var pmDesignator = culture.DateTimeFormat.PMDesignator.ToLowerInvariant();

            // Check if AM/PM is explicitly specified
            bool hasAmPm = input.ToLowerInvariant().Contains(amDesignator) ||
                          input.ToLowerInvariant().Contains(pmDesignator);
            bool isPm = input.ToLowerInvariant().Contains(pmDesignator);

            // Remove AM/PM indicators for parsing
            string cleanInput = Regex.Replace(input, @"\s*(AM|PM|am|pm)\s*$", "", RegexOptions.IgnoreCase).Trim();

            // Pattern for h:mm or hh:mm without AM/PM
            var match = Regex.Match(cleanInput, @"^(\d{1,2})[:.](\d{2})$");
            if (match.Success)
            {
                if (int.TryParse(match.Groups[1].Value, out int hours) &&
                    int.TryParse(match.Groups[2].Value, out int minutes))
                {
                    if (minutes >= 0 && minutes <= 59)
                    {
                        // Apply culture-specific logic
                        if (!hasAmPm)
                        {
                            // No AM/PM specified - use culture-specific assumptions
                            if (is24HourCulture)
                            {
                                // In 24-hour cultures, accept hours 0-23 as-is
                                if (hours >= 0 && hours <= 23)
                                {
                                    result = new TimeSpan(hours, minutes, 0);
                                    return true;
                                }
                            }
                            else
                            {
                                // In 12-hour cultures, assume AM for hours 1-12
                                if (hours >= 1 && hours <= 12)
                                {
                                    if (hours == 12) hours = 0; // 12 AM = 0 hours
                                    result = new TimeSpan(hours, minutes, 0);
                                    return true;
                                }
                                else if (hours >= 0 && hours <= 23)
                                {
                                    // Still allow 24-hour format in 12-hour cultures
                                    result = new TimeSpan(hours, minutes, 0);
                                    return true;
                                }
                            }
                        }
                        else
                        {
                            // AM/PM is specified - use 12-hour logic
                            if (hours >= 1 && hours <= 12)
                            {
                                if (isPm && hours != 12)
                                {
                                    hours += 12; // Convert PM to 24-hour (except 12 PM)
                                }
                                else if (!isPm && hours == 12)
                                {
                                    hours = 0; // 12 AM = 0 hours
                                }

                                result = new TimeSpan(hours, minutes, 0);
                                return true;
                            }
                        }
                    }
                }
            }

            // Pattern for single digit hour (e.g., "5" -> "5:00 AM")
            match = Regex.Match(cleanInput, @"^(\d{1,2})$");
            if (match.Success)
            {
                if (int.TryParse(match.Groups[1].Value, out int hours))
                {
                    if (!hasAmPm)
                    {
                        // Use culture-specific assumptions for single digit hours
                        if (is24HourCulture)
                        {
                            // In 24-hour cultures, accept hours 0-23 as-is
                            if (hours >= 0 && hours <= 23)
                            {
                                result = new TimeSpan(hours, 0, 0);
                                return true;
                            }
                        }
                        else
                        {
                            // In 12-hour cultures, assume AM for hours 1-12
                            if (hours >= 1 && hours <= 12)
                            {
                                if (hours == 12) hours = 0; // 12 = 12 AM = 0 hours
                                result = new TimeSpan(hours, 0, 0);
                                return true;
                            }
                            else if (hours >= 0 && hours <= 23)
                            {
                                // Still allow 24-hour format
                                result = new TimeSpan(hours, 0, 0);
                                return true;
                            }
                        }
                    }
                    else
                    {
                        // Handle AM/PM
                        if (hours >= 1 && hours <= 12)
                        {
                            if (isPm && hours != 12)
                            {
                                hours += 12;
                            }
                            else if (!isPm && hours == 12)
                            {
                                hours = 0;
                            }

                            result = new TimeSpan(hours, 0, 0);
                            return true;
                        }
                    }
                }
            }

            return false;
        }

        private bool TryParseNumericFormats(string input, CultureInfo culture, bool is24HourCulture, out TimeSpan result)
        {
            result = TimeSpan.Zero;

            // Handle formats like "230" -> "2:30", "1430" -> "14:30"
            // Culture awareness is key here!
            if (Regex.IsMatch(input, @"^\d{3,4}$"))
            {
                if (input.Length == 3)
                {
                    // "230" -> "2:30"
                    int hours = int.Parse(input.Substring(0, 1));
                    int minutes = int.Parse(input.Substring(1, 2));

                    if (minutes >= 0 && minutes <= 59)
                    {
                        if (is24HourCulture)
                        {
                            // In 24-hour cultures, accept hours 0-9 as-is
                            if (hours >= 0 && hours <= 9)
                            {
                                result = new TimeSpan(hours, minutes, 0);
                                return true;
                            }
                        }
                        else
                        {
                            // In 12-hour cultures, assume AM for single digit hours
                            if (hours >= 1 && hours <= 9)
                            {
                                result = new TimeSpan(hours, minutes, 0);
                                return true;
                            }
                        }
                    }
                }
                else if (input.Length == 4)
                {
                    // "1430" -> "14:30" - This is the key case for German culture!
                    int hours = int.Parse(input.Substring(0, 2));
                    int minutes = int.Parse(input.Substring(2, 2));

                    if (hours >= 0 && hours <= 23 && minutes >= 0 && minutes <= 59)
                    {
                        if (is24HourCulture)
                        {
                            // In 24-hour cultures (like German), this is natural
                            result = new TimeSpan(hours, minutes, 0);
                            return true;
                        }
                        else
                        {
                            // In 12-hour cultures, still allow but convert if needed
                            if (hours <= 12)
                            {
                                result = new TimeSpan(hours, minutes, 0);
                                return true;
                            }
                            else
                            {
                                // Hours > 12 in 12-hour culture - treat as 24-hour format
                                result = new TimeSpan(hours, minutes, 0);
                                return true;
                            }
                        }
                    }
                }
            }

            return false;
        }

        private bool Is24HourFormat(CultureInfo culture)
        {
            string timePattern = culture.DateTimeFormat.ShortTimePattern;
            return !timePattern.Contains("t"); // 't' indicates AM/PM marker
        }

        public string NormalizeInput(string input, CultureInfo culture = null)
        {
            if (string.IsNullOrWhiteSpace(input))
                return input;

            culture = culture ?? CultureInfo.CurrentCulture;

            // Remove extra whitespace
            string normalized = input.Trim();

            // Standardize AM/PM indicators to culture-specific ones
            var amDesignator = culture.DateTimeFormat.AMDesignator;
            var pmDesignator = culture.DateTimeFormat.PMDesignator;

            normalized = Regex.Replace(normalized, @"\s*([APap])\.?[Mm]\.?\s*",
                m => " " + (m.Value.ToUpperInvariant().Contains("A") ? amDesignator : pmDesignator),
                RegexOptions.IgnoreCase);

            // Use culture's time separator consistently
            var timeSeparator = culture.DateTimeFormat.TimeSeparator;
            if (timeSeparator != ":")
            {
                normalized = normalized.Replace(":", timeSeparator);
            }

            // Remove multiple spaces
            normalized = Regex.Replace(normalized, @"\s+", " ").Trim();

            return normalized;
        }

        public string[] GetCultureSpecificFormats(CultureInfo culture)
        {
            // Use only culture-specific time patterns
            var formats = new List<string>();

            // Add culture-specific time patterns
            var cultureFormats = culture.DateTimeFormat.GetAllDateTimePatterns('t').ToList();
            cultureFormats.AddRange(culture.DateTimeFormat.GetAllDateTimePatterns('T'));
            formats.AddRange(cultureFormats);

            // Add basic format based on culture's time separator
            var separator = culture.DateTimeFormat.TimeSeparator;
            if (Is24HourFormat(culture))
            {
                formats.AddRange(new[]
                {
                    $"H{separator}mm",
                    $"HH{separator}mm",
                    $"H{separator}mm{separator}ss",
                    $"HH{separator}mm{separator}ss"
                });
            }
            else
            {
                formats.AddRange(new[]
                {
                    $"h{separator}mm tt",
                    $"hh{separator}mm tt",
                    $"h{separator}mm{separator}ss tt",
                    $"hh{separator}mm{separator}ss tt"
                });
            }

            return formats.Distinct().ToArray();
        }

        public bool IsValidPartialInput(string currentInput, string newCharacter)
        {
            // First check if the new character itself is allowed
            if (!IsValidInput(newCharacter))
                return false;

            // Then check if the combined input would still be potentially valid
            string combinedInput = currentInput + newCharacter;
            return IsValidInput(combinedInput);
        }

        public bool IsValidInput(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return true;

            // Allow digits, colons, dots, spaces, and AM/PM indicators
            return Regex.IsMatch(input, @"^[\d\s\.:APMapm]+$", RegexOptions.IgnoreCase);
        }
    }
}