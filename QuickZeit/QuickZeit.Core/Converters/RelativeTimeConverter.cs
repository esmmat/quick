using System;
using System.Globalization;
using System.Windows.Data;

namespace QuickZeit.Core.Converters
{
    public class RelativeTimeConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is DateTime dt)
            {
                TimeSpan diff = DateTime.Now - dt;
                if (diff.TotalMinutes < 1)
                    return "Gerade eben";
                if (diff.TotalMinutes < 60)
                    return $"Vor {Math.Floor(diff.TotalMinutes)} Minuten";
                if (diff.TotalHours < 24)
                    return $"Vor {Math.Floor(diff.TotalHours)} Stunden";
                if (diff.TotalDays < 7)
                    return $"Vor {Math.Floor(diff.TotalDays)} Tagen";
                return dt.ToString("dd.MM.yyyy HH:mm");
            }
            return "";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
