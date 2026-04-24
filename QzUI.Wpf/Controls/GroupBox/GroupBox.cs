using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace QzUI
{
    /// <summary>
    /// Converter for creating a gap mask in the GroupBox border around the header
    /// </summary>
    public class BorderGapMaskConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values == null || values.Length != 3)
                return null;

            if (!(values[0] is double headerWidth) ||
                !(values[1] is double borderWidth) ||
                !(values[2] is double borderHeight))
                return null;

            if (borderWidth == 0 || borderHeight == 0 || headerWidth == 0)
                return null;

            double.TryParse(parameter?.ToString(), out double cornerRadius);

            var drawingGroup = new DrawingGroup();
            var fullRect = new RectangleGeometry(new Rect(0, 0, borderWidth, borderHeight));
            //  gap rectangle (where the header text is)
            var gapRect = new RectangleGeometry(new Rect(cornerRadius, 0, headerWidth, borderHeight / 2));

            var combinedGeometry = new CombinedGeometry(GeometryCombineMode.Exclude, fullRect, gapRect);

            var geometryDrawing = new GeometryDrawing(Application.Current.TryFindResource("QzUI.SolidColorBrush.Black") as SolidColorBrush ??
                new SolidColorBrush(Colors.Black), null, combinedGeometry);
            drawingGroup.Children.Add(geometryDrawing);

            //  drawing brush
            var drawingBrush = new DrawingBrush(drawingGroup)
            {
                Stretch = Stretch.None,
                AlignmentX = AlignmentX.Left,
                AlignmentY = AlignmentY.Top,
                ViewboxUnits = BrushMappingMode.Absolute,
                Viewbox = new Rect(0, 0, borderWidth, borderHeight)
            };

            return drawingBrush;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            return new object[] { Binding.DoNothing };
        }
    }
}