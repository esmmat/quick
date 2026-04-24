using System;
using System.Globalization;
using System.Text.RegularExpressions;

/*
 // Phone number (US format)
var phoneStrategy = new PatternValidationStrategy(
    @"^\(\d{3}\) \d{3}-\d{4}$", 
    allowPartialMatch: true, 
    description: "phone number in format (123) 456-7890");

// Email address (basic)
var emailStrategy = new PatternValidationStrategy(
    @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$", 
    allowPartialMatch: true, 
    description: "valid email address");

// License plate (format ABC-1234)
var licenseStrategy = new PatternValidationStrategy(
    @"^[A-Z]{3}-\d{4}$", 
    allowPartialMatch: true, 
    description: "license plate in format ABC-1234");

// Credit card number (simplified)
var creditCardStrategy = new PatternValidationStrategy(
    @"^\d{4} \d{4} \d{4} \d{4}$", 
    allowPartialMatch: true, 
    description: "credit card number in format 1234 5678 9012 3456");

// Letters only (like your existing name validation)
var lettersOnlyStrategy = new PatternValidationStrategy(
    @"^[a-zA-Z]+$", 
    allowPartialMatch: true, 
    description: "letters only");
 */

/* usage
 // In TextBox or your demo
var patternStrategy = new PatternValidationStrategy(
    @"^[a-zA-Z]+$", // Letters only
    allowPartialMatch: true, 
    description: "letters only"
);

// Use with your existing validation infrastructure
if (!patternStrategy.IsValidInput(userInput))
{
    // Block invalid characters during typing
    e.Handled = true;
}
 */

namespace QzUI.Common.ValidationStrategy
{
    /// <summary>
    /// Validation strategy for pattern-based input validation using regular expressions
    /// Useful for enforcing input patterns like phone numbers, postal codes, license plates, etc.
    /// </summary>
    public class PatternValidationStrategy : IInputValidationStrategy<string>
    {
        private readonly Regex _pattern;
        private readonly string _patternString;
        private readonly bool _allowPartialMatch;

        /// <summary>
        /// Creates a pattern validation strategy with a regex pattern
        /// </summary>
        /// <param name="pattern">Regex pattern to validate against</param>
        /// <param name="allowPartialMatch">If true, allows partial matches during typing (useful for progressive input)</param>
        /// <param name="description">Human-readable description of the pattern (for error messages)</param>
        public PatternValidationStrategy(string pattern, bool allowPartialMatch = true, string description = null)
        {
            if (string.IsNullOrEmpty(pattern))
                throw new ArgumentException(Properties.Resources.Validation_PatternStrategy_Null_Empty, nameof(pattern));

            _patternString = pattern;
            _allowPartialMatch = allowPartialMatch;

            try
            {
                _pattern = new Regex(pattern, RegexOptions.Compiled | RegexOptions.CultureInvariant);
            }
            catch (ArgumentException ex)
            {
                throw new ArgumentException(string.Format(Properties.Resources.Validation_PatternStrategy_Regex, pattern), nameof(pattern), ex);
            }
        }

        /// <summary>
        /// Creates a pattern validation strategy with a compiled regex
        /// </summary>
        /// <param name="regex">Compiled regex pattern</param>
        /// <param name="allowPartialMatch">If true, allows partial matches during typing</param>
        /// <param name="description">Human-readable description of the pattern</param>
        public PatternValidationStrategy(Regex regex, bool allowPartialMatch = true, string description = null)
        {
            _pattern = regex ?? throw new ArgumentNullException(nameof(regex));
            _patternString = regex.ToString();
            _allowPartialMatch = allowPartialMatch;
        }

        public string[] GetCultureSpecificFormats(CultureInfo culture)
        {
            // Pattern validation doesn't use culture-specific formatting
            return new[] { "G" };
        }

        public bool IsValidInput(string input)
        {
            if (string.IsNullOrEmpty(input))
                return true; // Allow empty input

            try
            {
                if (_allowPartialMatch)
                {
                    // For partial matching, check if the input could be the beginning of a valid pattern
                    // This is useful for real-time validation during typing
                    return IsPartialMatch(input) || _pattern.IsMatch(input);
                }
                else
                {
                    // Strict matching - input must fully match the pattern
                    return _pattern.IsMatch(input);
                }
            }
            catch (RegexMatchTimeoutException)
            {
                return false;
            }
        }

        public string NormalizeInput(string input, CultureInfo culture)
        {
            if (string.IsNullOrEmpty(input))
                return input;

            // Basic normalization - trim whitespace
            // Override this method in derived classes for pattern-specific normalization
            return input.Trim();
        }

        public string Parse(string input, CultureInfo culture)
        {
            if (TryParse(input, culture, out string result))
                return result;

            return null; // Return null for invalid patterns (matches existing strategy pattern)
        }

        public bool TryParse(string input, CultureInfo culture, out string result)
        {
            result = NormalizeInput(input, culture);

            if (string.IsNullOrEmpty(result))
            {
                return true; // Allow empty values
            }

            try
            {
                // For final validation, always use strict matching
                bool isValid = _pattern.IsMatch(result);
                return isValid;
            }
            catch (RegexMatchTimeoutException)
            {
                return false;
            }
        }

        /// <summary>
        /// Checks if the input could be a partial match (beginning of a valid pattern)
        /// This enables friendly real-time validation during typing
        /// </summary>
        private bool IsPartialMatch(string input)
        {
            try
            {
                // Create a pattern that allows the input to be a prefix of a valid match
                string partialPattern = $"^{_patternString.TrimStart('^')}";

                // For patterns that don't start with ^, we need to be more careful
                if (!_patternString.StartsWith("^"))
                {
                    partialPattern = _patternString;
                }

                // Test if any string that starts with the input could match the full pattern
                // This is a simplified approach - could be enhanced for more complex patterns
                var testStrings = GenerateTestCompletions(input);

                foreach (var testString in testStrings)
                {
                    if (_pattern.IsMatch(testString))
                    {
                        return true;
                    }
                }

                return false;
            }
            catch
            {
                // If partial matching fails, fall back to strict matching
                return _pattern.IsMatch(input);
            }
        }

        /// <summary>
        /// Generates possible completions for partial input to test against the pattern
        /// Override this for pattern-specific intelligent completion testing
        /// </summary>
        protected virtual string[] GenerateTestCompletions(string input)
        {
            // Basic approach: try appending common characters/digits
            var completions = new[]
            {
                input, // Test as-is
                input + "0", // Try with digit
                input + "a", // Try with letter
                input + " ", // Try with space
                input + "-", // Try with dash
                input + ".", // Try with dot
                input + "00000", // Try with multiple digits
                input + "aaaaa"  // Try with multiple letters
            };

            return completions;
        }

        /// <summary>
        /// Gets the regex pattern string
        /// </summary>
        public string GetPattern()
        {
            return _patternString;
        }

        /// <summary>
        /// Gets whether partial matching is enabled
        /// </summary>
        public bool AllowsPartialMatch()
        {
            return _allowPartialMatch;
        }
    }
}