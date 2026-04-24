using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace QuickZeit.Core.Converters
{
    public class StatusToForegroundConverter : IValueConverter
    {
        // Converts a status string to a foreground Brush.
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string status)
            {
                switch (status.ToLowerInvariant())
                {
                    case "active":
                        return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#059669"));
                    case "inactive":
                        return new SolidColorBrush(Colors.Gray);
                    case "locked":
                        return new SolidColorBrush(Colors.White);
                    case "homeoffice":
                        return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2563EB"));
                    case "sick":
                        return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#DC2626"));
                    case "vacation":
                        return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#047857"));
                    default:
                        return new SolidColorBrush(Colors.Black);
                }
            }
            return new SolidColorBrush(Colors.Black);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
