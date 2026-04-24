using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using QzUI.Common;

namespace QzUI.Converters
{
    /// <summary>
    /// Converts notification severity to the appropriate icon glyph
    /// </summary>
    public class SeverityToIconConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is NotificationSeverity severity)
            {
                switch (severity)
                {
                    case NotificationSeverity.Info:
                        return FluentIcons.Glyph_Info;
                    case NotificationSeverity.Success:
                        return FluentIcons.Glyph_StatusCircleCheckmark;
                    case NotificationSeverity.Warning:
                        return FluentIcons.Glyph_Warning;
                    case NotificationSeverity.Error:
                        return FluentIcons.Glyph_Error;
                    default:
                        return FluentIcons.Glyph_Info;
                }
            }
            return FluentIcons.Glyph_Info;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// Converts notification severity to the appropriate icon foreground brush
    /// </summary>
    public class SeverityToIconBrushConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is NotificationSeverity severity)
            {
                string resourceKey;
                switch (severity)
                {
                    case NotificationSeverity.Info:
                        resourceKey = "QzUI.SolidColorBrush.QzUIBlue";
                        break;
                    case NotificationSeverity.Success:
                        resourceKey = "QzUI.SolidColorBrush.StatusGreen";
                        break;
                    case NotificationSeverity.Warning:
                        resourceKey = "QzUI.SolidColorBrush.StatusYellow";
                        break;
                    case NotificationSeverity.Error:
                        resourceKey = "QzUI.SolidColorBrush.StatusRed";
                        break;
                    default:
                        resourceKey = "QzUI.SolidColorBrush.QzUIBlue";
                        break;
                }

                return Application.Current?.TryFindResource(resourceKey) as Brush ?? Brushes.Gray;
            }
            return Brushes.Gray;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// Converts notification severity to the appropriate background brush
    /// </summary>
    public class SeverityToBackgroundConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is NotificationSeverity severity)
            {
                string resourceKey;
                switch (severity)
                {
                    case NotificationSeverity.Info:
                        resourceKey = "QzUI.SolidColorBrush.White";
                        break;
                    case NotificationSeverity.Success:
                        resourceKey = "QzUI.SolidColorBrush.LightStatusGreen";
                        break;
                    case NotificationSeverity.Warning:
                        resourceKey = "QzUI.SolidColorBrush.LightStatusYellow";
                        break;
                    case NotificationSeverity.Error:
                        resourceKey = "QzUI.SolidColorBrush.LightStatusRed";
                        break;
                    default:
                        resourceKey = "QzUI.SolidColorBrush.White";
                        break;
                }

                return Application.Current?.TryFindResource(resourceKey) as Brush ?? Brushes.White;
            }
            return Brushes.White;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// Converts notification count to visibility
    /// </summary>
    public class CountToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int count)
            {
                return count > 0 ? Visibility.Visible : Visibility.Collapsed;
            }
            return Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class TimeStampToRelativeTimeConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is DateTime timestamp)
            {
                return timestamp.ToString("hh:mm tt");
            }
            return string.Empty;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class CountToDisplayTextConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int count)
            {
                return count > 99 ? "99+" : count.ToString();
            }
            return "0";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class EmptyCollectionToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int count)
            {
                bool invert = parameter?.ToString() == "Invert";
                bool isEmpty = count == 0;

                if (invert)
                    return isEmpty ? Visibility.Collapsed : Visibility.Visible;
                return isEmpty ? Visibility.Visible : Visibility.Collapsed;
            }
            return Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
