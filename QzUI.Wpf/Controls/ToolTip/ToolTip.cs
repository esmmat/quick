using System.Windows;

namespace QzUI.ToolTip
{
    /// <summary>
    /// A custom tooltip control with QzUI styling
    /// </summary>
    public class ToolTip : System.Windows.Controls.ToolTip
    {
        static ToolTip()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(ToolTip),
                new FrameworkPropertyMetadata(typeof(ToolTip)));
        }
    }
}