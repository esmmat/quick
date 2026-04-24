using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace QzUI
{
    /// <summary>
    /// Converter for creating left margin based on tree level
    /// </summary>
    public class LeftMarginMultiplierConverter : IValueConverter
    {
        /// <summary>
        /// The multiplier length for each tree level
        /// </summary>
        public double Length { get; set; } = 20.0;

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int level)
            {
                return level * Length;
            }
            return 0.0;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return DependencyProperty.UnsetValue;
        }
    }
}
