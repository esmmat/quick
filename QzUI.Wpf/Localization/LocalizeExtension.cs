using System;
using System.ComponentModel;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Markup;

namespace QzUI.Localization
{
    /// <summary>
    /// XAML markup extension for localized strings.
    /// Usage: {loc:Localize Key=Common_OK}
    /// Usage with formatting: {loc:Localize Key=Validation_MinLength, Args={Binding MinLength}}
    /// </summary>
    [MarkupExtensionReturnType(typeof(BindingExpression))]
    public class LocalizeExtension : MarkupExtension
    {
        #region Properties

        /// <summary>
        /// The resource key to localize.
        /// </summary>
        public string Key { get; set; }

        /// <summary>
        /// Optional format arguments for string formatting.
        /// </summary>
        public object Args { get; set; }

        /// <summary>
        /// Optional culture override. If not specified, uses LocalizationManager.CurrentCulture.
        /// </summary>
        public string Culture { get; set; }

        #endregion

        #region Constructors

        /// <summary>
        /// Default constructor for XAML parsing.
        /// </summary>
        public LocalizeExtension()
        {
        }

        /// <summary>
        /// Constructor with resource key.
        /// </summary>
        /// <param name="key">The resource key</param>
        public LocalizeExtension(string key)
        {
            Key = key;
        }

        #endregion

        #region MarkupExtension Override

        /// <summary>
        /// Provides the localized value for the specified key.
        /// </summary>
        /// <param name="serviceProvider">Service provider from XAML parser</param>
        /// <returns>A binding expression that updates when culture changes</returns>
        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            if (string.IsNullOrEmpty(Key))
            {
                return "[Missing Key]";
            }

            // Get the target object and property for binding
            var target = serviceProvider.GetService(typeof(IProvideValueTarget)) as IProvideValueTarget;

            // If we're in design mode or no target, return static value
            if (target?.TargetObject == null || DesignerProperties.GetIsInDesignMode(new DependencyObject()))
            {
                return GetStaticValue();
            }

            // Create binding to LocalizationManager
            var binding = new Binding($"[{Key}]")
            {
                Source = LocalizationManager.Instance,
                Mode = BindingMode.OneWay
            };

            // Add converter for formatting if Args are provided
            if (Args != null)
            {
                binding.Converter = new LocalizationConverter();
                binding.ConverterParameter = Args;
            }

            // Override culture if specified
            if (!string.IsNullOrEmpty(Culture))
            {
                try
                {
                    binding.ConverterCulture = new CultureInfo(Culture);
                }
                catch (Exception)
                {
                    // Invalid culture error - consider implementing proper logging
                }
            }

            // Return the binding expression
            return binding.ProvideValue(serviceProvider);
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// Gets the static localized value (used in design mode).
        /// </summary>
        /// <returns>The localized string</returns>
        private string GetStaticValue()
        {
            try
            {
                var culture = !string.IsNullOrEmpty(Culture)
                    ? new CultureInfo(Culture)
                    : LocalizationManager.Instance.CurrentCulture;

                var value = LocalizationManager.Instance.GetString(Key, culture);

                // Apply formatting if Args are provided and it's a simple string
                if (Args != null && Args is string argString)
                {
                    return string.Format(culture, value, argString);
                }

                return value;
            }
            catch (Exception)
            {
                // Error getting static value - consider implementing proper logging
                return Key; // Return key as fallback
            }
        }

        #endregion
    }

    /// <summary>
    /// Value converter for formatting localized strings with parameters.
    /// </summary>
    public class LocalizationConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string formatString && parameter != null)
            {
                try
                {
                    // Handle different parameter types
                    if (parameter is object[] argsArray)
                    {
                        return string.Format(culture ?? CultureInfo.CurrentCulture, formatString, argsArray);
                    }
                    else
                    {
                        return string.Format(culture ?? CultureInfo.CurrentCulture, formatString, parameter);
                    }
                }
                catch (Exception)
                {
                    // Error formatting string - consider implementing proper logging
                    return formatString; // Return unformatted string as fallback
                }
            }

            return value;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException("LocalizationConverter does not support ConvertBack");
        }
    }
}