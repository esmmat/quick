using System;
using System.Globalization;
using System.Windows.Data;
using QuickZeit.Core.Enums;

namespace QuickZeit.Core.Converters
{
    public class LockIconConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string status = value as string;
            return status == UserStatus.Locked.ToString() ? "" : "";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return Binding.DoNothing;
        }
    }
}
