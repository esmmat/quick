using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace QzUI
{
    public class StringNullOrEmptyToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string stringValue = value as string;
            bool invert = parameter?.ToString()?.ToLower() == "invert";

            if (invert)
            {
                // Returns Visible if string is null or empty, Collapsed otherwise
                return string.IsNullOrEmpty(stringValue) ? Visibility.Visible : Visibility.Collapsed;
            }
            else
            {
                // Returns Collapsed if string is null or empty, Visible otherwise
                return string.IsNullOrEmpty(stringValue) ? Visibility.Collapsed : Visibility.Visible;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}