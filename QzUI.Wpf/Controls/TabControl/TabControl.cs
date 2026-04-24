using QzUI.Common;
using System.Windows;
using System.Windows.Controls;

namespace QzUI
{
    /// <summary>
    /// Attached properties for QzUI TabControl and TabItem matching the standard style
    /// </summary>
    public static class TabControlExtensions
    {
        #region HasError Attached Property (NEW)
        /// <summary>
        /// Attached property to indicate if a tab has an error state
        /// </summary>
        public static readonly DependencyProperty HasErrorProperty =
            DependencyPropertyFactory.RegisterAttachedFramework<bool>(
                "HasError",
                typeof(TabControlExtensions),
                false,
                null,
                FrameworkPropertyMetadataOptions.AffectsRender);

        public static bool GetHasError(DependencyObject obj)
        {
            return (bool)obj.GetValue(HasErrorProperty);
        }

        public static void SetHasError(DependencyObject obj, bool value)
        {
            obj.SetValue(HasErrorProperty, value);
        }
        #endregion
    }

    /// <summary>
    /// Helper methods for TabControl functionality matching your style design
    /// </summary>
    public static class TabControlHelper
    {

        /// <summary>
        /// Sets the error state for a specific tab 
        /// </summary>
        public static void SetTabErrorState(TabItem tabItem, bool hasError)
        {
            if (tabItem == null) return;

            TabControlExtensions.SetHasError(tabItem, hasError);
        }

        /// <summary>
        /// Gets the error state for a specific tab 
        /// </summary>
        public static bool GetTabErrorState(TabItem tabItem)
        {
            if (tabItem == null) return false;
            return TabControlExtensions.GetHasError(tabItem);
        }

        /// <summary>
        /// Toggles error state for the currently selected tab 
        /// </summary>
        public static void ToggleSelectedTabErrorState(TabControl tabControl)
        {
            if (tabControl?.SelectedItem is TabItem selectedTab)
            {
                bool currentErrorState = GetTabErrorState(selectedTab);
                SetTabErrorState(selectedTab, !currentErrorState);
            }
        }

        /// <summary>
        /// Clears error state from all tabs 
        /// </summary>
        public static void ClearAllTabErrors(TabControl tabControl)
        {
            if (tabControl?.Items == null) return;

            foreach (var item in tabControl.Items)
            {
                if (item is TabItem tabItem)
                {
                    SetTabErrorState(tabItem, false);
                }
            }
        }
    }
}
