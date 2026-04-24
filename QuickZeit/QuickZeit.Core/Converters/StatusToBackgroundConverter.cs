using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace QuickZeit.Core.Converters
{
    public class StatusToBackgroundConverter : IValueConverter
    {
        // Converts a status string to a background Brush.
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string status)
            {
                switch (status.ToLowerInvariant())
                {
                    case "active":
                        return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#DCFCE7"));
                    case "inactive":
                        return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F3F4F6"));
                    case "locked":
                        return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#EF4444"));
                    case "homeoffice":
                        return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#DBEAFE"));
                    case "sick":
                        return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FEE2E2"));
                    case "vacation":
                        return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#D1FAE5"));
                    default:
                        return new SolidColorBrush(Colors.Transparent);
                }
            }
            return new SolidColorBrush(Colors.Transparent);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
