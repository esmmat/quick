using System.Windows.Media;

namespace QzUI.PlotControl
{
    /// <summary>
    /// Represents a data series for plotting
    /// </summary>
    public class PlotSeries
    {
        public string Name { get; set; }
        public double[] XData { get; set; }
        public double[] YData { get; set; }
        public Color Color { get; set; }
        public double LineWidth { get; set; }
        public bool IsVisible { get; set; }
        public DashStyle LinePattern { get; set; }

        public PlotSeries()
        {
            Name = string.Empty;
            Color = Colors.Blue;
            LineWidth = 2.0;
            IsVisible = true;
            LinePattern = DashStyles.Solid;
        }
    }
}
