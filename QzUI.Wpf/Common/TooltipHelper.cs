using System.Windows;
using System.Windows.Controls;

namespace QzUI.Common
{
    /// <summary>
    /// Utility class to handle styled tooltips consistently across all controls.
    /// Eliminates duplicate tooltip styling code and provides centralized tooltip management.
    /// </summary>
    internal static class TooltipHelper
    {
        #region Attached Properties for Backup

        /// <summary>
        /// Attached property to store the original tooltip for restoration
        /// </summary>
        private static readonly DependencyProperty OriginalTooltipProperty =
            DependencyProperty.RegisterAttached("OriginalTooltip", typeof(object), typeof(TooltipHelper));

        internal static object GetOriginalTooltip(DependencyObject obj)
        {
            return obj.GetValue(OriginalTooltipProperty);
        }

        internal static void SetOriginalTooltip(DependencyObject obj, object value)
        {
            obj.SetValue(OriginalTooltipProperty, value);
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// Sets a styled tooltip on the specified control
        /// </summary>
        /// <param name="control">The control to set the tooltip on</param>
        /// <param name="message">The tooltip message to display</param>
        /// <param name="isError">Whether this is an error tooltip (uses error styling)</param>
        public static void SetStyledTooltip(Control control, string message, bool isError)
        {
            if (control == null) return;

            // Backup original tooltip only once
            if (GetOriginalTooltip(control) == null && control.ToolTip != null)
            {
                SetOriginalTooltip(control, control.ToolTip);
            }

            if (string.IsNullOrWhiteSpace(message))
            {
                // Clear styled tooltip
                control.ToolTip = GetOriginalTooltip(control);
                return;
            }

            // Create styled tooltip
            var tooltip = new System.Windows.Controls.ToolTip
            {
                Content = message,
                Style = GetTooltipStyle(control, isError)
            };

            control.ToolTip = tooltip;
        }

        /// <summary>
        /// Sets an error state tooltip and manages the backup/restore automatically
        /// </summary>
        /// <param name="control">The control to set the error tooltip on</param>
        /// <param name="errorMessage">The error message to display</param>
        public static void SetErrorTooltip(Control control, string errorMessage)
        {
            SetStyledTooltip(control, errorMessage, isError: true);
        }

        /// <summary>
        /// Clears error tooltip and restores original tooltip
        /// </summary>
        /// <param name="control">The control to clear the error tooltip from</param>
        public static void ClearErrorTooltip(Control control)
        {
            RestoreOriginalTooltip(control);
        }

        /// <summary>
        /// Clears any styled tooltip and restores the original tooltip
        /// </summary>
        /// <param name="control">The control to restore the original tooltip on</param>
        public static void RestoreOriginalTooltip(Control control)
        {
            if (control == null) return;

            control.ToolTip = GetOriginalTooltip(control);
        }

        /// <summary>
        /// Checks if the control currently has a styled error tooltip
        /// </summary>
        /// <param name="control">The control to check</param>
        /// <returns>True if the control has an error tooltip</returns>
        public static bool HasErrorTooltip(Control control)
        {
            if (control?.ToolTip is System.Windows.Controls.ToolTip tooltip)
            {
                var errorStyle = GetTooltipStyle(control, isError: true);
                return ReferenceEquals(tooltip.Style, errorStyle);
            }
            return false;
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// Gets the appropriate tooltip style resource
        /// </summary>
        /// <param name="control">The control to get the style for</param>
        /// <param name="isError">Whether to get error or normal style</param>
        /// <returns>The tooltip style</returns>
        private static Style GetTooltipStyle(FrameworkElement control, bool isError)
        {
            string resourceKey = isError ? ResourceKeys.ErrorTooltipStyle : ResourceKeys.NormalTooltipStyle;

            // Try to find the resource starting from the control up to application level
            var style = control.TryFindResource(resourceKey) as Style;

            // Fallback to application resources if not found locally
            if (style == null && Application.Current != null)
            {
                style = Application.Current.TryFindResource(resourceKey) as Style;
            }

            return style;
        }

        #endregion
    }
}