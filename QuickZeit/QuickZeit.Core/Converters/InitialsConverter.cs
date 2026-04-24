using System;
using System.Globalization;
using System.Linq;
using System.Windows.Data;

namespace QuickZeit.Core.Converters
{
    public class InitialsConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string name && !string.IsNullOrWhiteSpace(name))
            {
                var parts = name.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                // If we have at least two parts, take first and last parts
                if (parts.Length >= 2)
                {
                    var firstInitial = parts[0].Substring(0, 1);
                    var lastInitial = parts[parts.Length - 1].Substring(0, 1);
                    return (firstInitial + lastInitial).ToUpper();
                }
                // If there's only one name part, just take its first letter
                else if (parts.Length == 1)
                {
                    return parts[0].Substring(0, 1).ToUpper();
                }
            }
            return string.Empty;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
