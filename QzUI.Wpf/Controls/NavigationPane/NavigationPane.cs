using QzUI.Common;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace QzUI
{
    public class NavigationPane : ContentControl
    {
        static NavigationPane()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(NavigationPane),
                new FrameworkPropertyMetadata(typeof(NavigationPane)));
        }

        public NavigationPane()
        {
            IconFontFamily = IconFontHelper.IconFontFamily;
        }

        #region IsCollapsed Dependency Property

        public static readonly DependencyProperty IsCollapsedProperty =
            DependencyPropertyFactory.RegisterFramework<bool>(
                "IsCollapsed",
                typeof(NavigationPane),
                false,
                true,
                OnIsCollapsedChanged);

        public bool IsCollapsed
        {
            get => (bool)GetValue(IsCollapsedProperty);
            set => SetValue(IsCollapsedProperty, value);
        }

        private static void OnIsCollapsedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is NavigationPane pane)
            {
                pane.OnIsCollapsedChanged((bool)e.OldValue, (bool)e.NewValue);
            }
        }


        protected virtual void OnIsCollapsedChanged(bool oldValue, bool newValue)
        {
            // Trigger visual state change
            UpdateVisualState();
        }

        #endregion

        #region CollapsedWidth Dependency Property

        public static readonly DependencyProperty CollapsedWidthProperty =
            DependencyPropertyFactory.RegisterFramework<double>(
                "CollapsedWidth",
                typeof(NavigationPane),
                50.0,
                false,
                null);

        public double CollapsedWidth
        {
            get => (double)GetValue(CollapsedWidthProperty);
            set => SetValue(CollapsedWidthProperty, value);
        }

        #endregion

        #region ExpandedWidth Dependency Property

        public static readonly DependencyProperty ExpandedWidthProperty =
            DependencyPropertyFactory.RegisterFramework<double>(
                "ExpandedWidth",
                typeof(NavigationPane),
                250.0,
                false,
                null);

        public double ExpandedWidth
        {
            get => (double)GetValue(ExpandedWidthProperty);
            set => SetValue(ExpandedWidthProperty, value);
        }

        #endregion

        #region Header Dependency Property

        public static readonly DependencyProperty HeaderProperty =
            DependencyPropertyFactory.RegisterFramework<object>(
                "Header",
                typeof(NavigationPane),
                "Navigation",
                false,
                null);

        public object Header
        {
            get => GetValue(HeaderProperty);
            set => SetValue(HeaderProperty, value);
        }

        #endregion

        #region HeaderBackground Dependency Property

        public static readonly DependencyProperty HeaderBackgroundProperty =
            DependencyPropertyFactory.RegisterFramework<System.Windows.Media.Brush>(
                "HeaderBackground",
                typeof(NavigationPane),
                null,
                false,
                null);

        public System.Windows.Media.Brush HeaderBackground
        {
            get => (System.Windows.Media.Brush)GetValue(HeaderBackgroundProperty);
            set => SetValue(HeaderBackgroundProperty, value);
        }

        #endregion

        #region IconFontFamily Dependency Property

        public static readonly DependencyProperty IconFontFamilyProperty =
            DependencyPropertyFactory.RegisterFramework<FontFamily>(
                "IconFontFamily",
                typeof(NavigationPane),
                null,
                false,
                null);

        public FontFamily IconFontFamily
        {
            get => (FontFamily)GetValue(IconFontFamilyProperty);
            set => SetValue(IconFontFamilyProperty, value);
        }

        #endregion

        protected virtual void UpdateVisualState()
        {
            // Visual state changes are handled by the template
        }
    }
}
