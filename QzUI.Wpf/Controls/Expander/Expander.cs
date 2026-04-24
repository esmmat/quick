using QzUI.Common;
using System.Windows;

namespace QzUI
{
    /// <summary>
    /// Attached properties for QzUI Expander 
    /// </summary>
    public static class ExpanderExtensions
    {
        #region ExpanderHeaderStyle Attached Property (Required for template switching)

        /// <summary>
        /// Attached property for ExpanderHeaderStyle 
        /// </summary>
        public static readonly DependencyProperty ExpanderHeaderStyleProperty =
            DependencyPropertyFactory.RegisterAttachedFramework<Style>(
                "ExpanderHeaderStyle",
                typeof(ExpanderExtensions),
                null,
                null,
                FrameworkPropertyMetadataOptions.AffectsRender);

        /// <summary>
        /// Gets the ExpanderHeaderStyle
        /// </summary>
        public static Style GetExpanderHeaderStyle(DependencyObject obj)
        {
            return (Style)obj.GetValue(ExpanderHeaderStyleProperty);
        }

        /// <summary>
        /// Sets the ExpanderHeaderStyle attached property
        /// </summary>
        public static void SetExpanderHeaderStyle(DependencyObject obj, Style value)
        {
            obj.SetValue(ExpanderHeaderStyleProperty, value);
        }

        #endregion
    }
}