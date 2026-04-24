using QzUI.Common;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;

namespace QzUI
{
    /// <summary>
    /// Provides attached properties for BusyIndicator control
    /// </summary>
    public static class BusyIndicatorExtensions
    {
        #region IsBusy Attached Property

        public static readonly DependencyProperty IsBusyProperty =
            DependencyPropertyFactory.RegisterAttached<bool>(
                "IsBusy",
                typeof(BusyIndicatorExtensions),
                false,
                OnIsBusyChanged);

        public static bool GetIsBusy(DependencyObject obj)
        {
            return (bool)obj.GetValue(IsBusyProperty);
        }

        public static void SetIsBusy(DependencyObject obj, bool value)
        {
            obj.SetValue(IsBusyProperty, value);
        }

        private static void OnIsBusyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is FrameworkElement element)
            {
                if (!element.Dispatcher.CheckAccess())
                {
                    element.Dispatcher.BeginInvoke(new Action(() => OnIsBusyChanged(d, e)));
                    return;
                }

                if ((bool)e.NewValue)
                {
                    ShowBusyIndicator(element);
                }
                else
                {
                    HideBusyIndicator(element);
                }
            }
        }

        #endregion

        #region BusyMessage Attached Property

        public static readonly DependencyProperty BusyMessageProperty =
            DependencyPropertyFactory.RegisterAttached<string>(
                "BusyMessage",
                typeof(BusyIndicatorExtensions),
                Properties.Resources.BusyIndicator_Wait,
                OnBusyMessageChanged);

        public static string GetBusyMessage(DependencyObject obj)
        {
            return (string)obj.GetValue(BusyMessageProperty);
        }

        public static void SetBusyMessage(DependencyObject obj, string value)
        {
            obj.SetValue(BusyMessageProperty, value);
        }

        private static void OnBusyMessageChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is FrameworkElement element)
            {
                if (!element.Dispatcher.CheckAccess())
                {
                    element.Dispatcher.BeginInvoke(new Action(() => OnBusyMessageChanged(d, e)));
                    return;
                }

                var busyIndicator = GetBusyIndicatorInstance(element);
                if (busyIndicator != null)
                {
                    busyIndicator.BusyMessage = (string)e.NewValue;
                }
            }
        }

        #endregion

        #region BusyType Attached Property

        public static readonly DependencyProperty BusyTypeProperty =
            DependencyPropertyFactory.RegisterAttached<BusyIndicatorType>(
                "BusyType",
                typeof(BusyIndicatorExtensions),
                BusyIndicatorType.Basic,
                OnBusyTypeAttachedChanged);

        public static BusyIndicatorType GetBusyType(DependencyObject obj)
        {
            return (BusyIndicatorType)obj.GetValue(BusyTypeProperty);
        }

        public static void SetBusyType(DependencyObject obj, BusyIndicatorType value)
        {
            obj.SetValue(BusyTypeProperty, value);
        }

        private static void OnBusyTypeAttachedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is FrameworkElement element)
            {
                if (!element.Dispatcher.CheckAccess())
                {
                    element.Dispatcher.BeginInvoke(new Action(() => OnBusyTypeAttachedChanged(d, e)));
                    return;
                }

                var busyIndicator = GetBusyIndicatorInstance(element);
                if (busyIndicator != null)
                {
                    busyIndicator.BusyType = (BusyIndicatorType)e.NewValue;
                }
            }
        }

        #endregion

        #region ProgressPercentage Attached Property

        public static readonly DependencyProperty ProgressPercentageProperty =
            DependencyPropertyFactory.RegisterAttached<double>(
                "ProgressPercentage",
                typeof(BusyIndicatorExtensions),
                0.0,
                OnProgressPercentageAttachedChanged);

        public static double GetProgressPercentage(DependencyObject obj)
        {
            return (double)obj.GetValue(ProgressPercentageProperty);
        }

        public static void SetProgressPercentage(DependencyObject obj, double value)
        {
            obj.SetValue(ProgressPercentageProperty, value);
        }

        private static void OnProgressPercentageAttachedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is FrameworkElement element)
            {
                if (!element.Dispatcher.CheckAccess())
                {
                    element.Dispatcher.BeginInvoke(new Action(() => OnProgressPercentageAttachedChanged(d, e)));
                    return;
                }

                var busyIndicator = GetBusyIndicatorInstance(element);
                if (busyIndicator != null)
                {
                    busyIndicator.ProgressPercentage = (double)e.NewValue;
                }
            }
        }

        #endregion

        #region CancelCommand Attached Property

        public static readonly DependencyProperty CancelCommandProperty =
            DependencyPropertyFactory.RegisterAttached<ICommand>(
                "CancelCommand",
                typeof(BusyIndicatorExtensions),
                null,
                OnCancelCommandChanged);

        public static ICommand GetCancelCommand(DependencyObject obj)
        {
            return (ICommand)obj.GetValue(CancelCommandProperty);
        }

        public static void SetCancelCommand(DependencyObject obj, ICommand value)
        {
            obj.SetValue(CancelCommandProperty, value);
        }

        private static void OnCancelCommandChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is FrameworkElement element)
            {
                if (!element.Dispatcher.CheckAccess())
                {
                    element.Dispatcher.BeginInvoke(new Action(() => OnCancelCommandChanged(d, e)));
                    return;
                }

                var busyIndicator = GetBusyIndicatorInstance(element);
                if (busyIndicator != null)
                {
                    busyIndicator.CancelCommand = (ICommand)e.NewValue;
                }
            }
        }

        #endregion

        #region UseCustomStyle Attached Property

        public static readonly DependencyProperty UseCustomStyleProperty =
            DependencyPropertyFactory.RegisterAttached<bool>(
                "UseCustomStyle",
                typeof(BusyIndicatorExtensions),
                false,
                OnUseCustomStyleChanged);

        public static bool GetUseCustomStyle(DependencyObject obj)
        {
            return (bool)obj.GetValue(UseCustomStyleProperty);
        }

        public static void SetUseCustomStyle(DependencyObject obj, bool value)
        {
            obj.SetValue(UseCustomStyleProperty, value);
        }

        private static void OnUseCustomStyleChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is FrameworkElement element)
            {
                if (!element.Dispatcher.CheckAccess())
                {
                    element.Dispatcher.BeginInvoke(new Action(() => OnUseCustomStyleChanged(d, e)));
                    return;
                }

                var busyIndicator = GetBusyIndicatorInstance(element);
                if (busyIndicator != null)
                {
                    busyIndicator.UseCustomStyle = (bool)e.NewValue;
                }
            }
        }

        #endregion

        #region Private Storage Properties

        private static readonly DependencyProperty BusyIndicatorInstanceProperty =
            DependencyPropertyFactory.RegisterAttached<BusyIndicator>(
                "BusyIndicatorInstance",
                typeof(BusyIndicatorExtensions));

        private static readonly DependencyProperty BusyAdornerProperty =
            DependencyPropertyFactory.RegisterAttached<BusyAdorner>(
                "BusyAdorner",
                typeof(BusyIndicatorExtensions));

        #endregion

        #region Helper Methods

        private static BusyIndicator GetBusyIndicatorInstance(FrameworkElement element)
        {
            return (BusyIndicator)element.GetValue(BusyIndicatorInstanceProperty);
        }

        private static void SetBusyIndicatorInstance(FrameworkElement element, BusyIndicator busyIndicator)
        {
            element.SetValue(BusyIndicatorInstanceProperty, busyIndicator);
        }

        private static BusyAdorner GetBusyAdorner(FrameworkElement element)
        {
            return (BusyAdorner)element.GetValue(BusyAdornerProperty);
        }

        private static void SetBusyAdorner(FrameworkElement element, BusyAdorner adorner)
        {
            element.SetValue(BusyAdornerProperty, adorner);
        }

        #endregion

        #region Show/Hide Methods - ADORNER APPROACH 

        private static void ShowBusyIndicator(FrameworkElement element)
        {
            try
            {
                if (!element.Dispatcher.CheckAccess())
                {
                    element.Dispatcher.BeginInvoke(new Action(() => ShowBusyIndicator(element)));
                    return;
                }

                var existingAdorner = GetBusyAdorner(element);
                if (existingAdorner != null)
                {
                    return;
                }

                var window = GetMainWindow(element);
                if (window == null) return;

                var contentElement = window.Content as FrameworkElement;
                if (contentElement == null) return;

                var busyIndicator = CreateBusyIndicator(element);
                SetBusyIndicatorInstance(element, busyIndicator);

                // Create and add adorner
                var adornerLayer = AdornerLayer.GetAdornerLayer(contentElement);
                if (adornerLayer != null)
                {
                    var busyAdorner = new BusyAdorner(contentElement, busyIndicator);
                    adornerLayer.Add(busyAdorner);
                    SetBusyAdorner(element, busyAdorner);
                }
            }
            catch (Exception)
            {

            }
        }

        private static void HideBusyIndicator(FrameworkElement element)
        {
            try
            {
                if (!element.Dispatcher.CheckAccess())
                {
                    element.Dispatcher.BeginInvoke(new Action(() => HideBusyIndicator(element)));
                    return;
                }

                var busyAdorner = GetBusyAdorner(element);
                if (busyAdorner != null)
                {
                    var adornerLayer = AdornerLayer.GetAdornerLayer(busyAdorner.AdornedElement);
                    if (adornerLayer != null)
                    {
                        adornerLayer.Remove(busyAdorner);
                    }
                }

                // Clear references
                element.ClearValue(BusyIndicatorInstanceProperty);
                element.ClearValue(BusyAdornerProperty);
            }
            catch (Exception)
            {

            }
        }

        private static Window GetMainWindow(FrameworkElement element)
        {
            var window = Window.GetWindow(element);
            if (window != null) return window;

            if (Application.Current?.MainWindow != null)
                return Application.Current.MainWindow;

            return null;
        }

        private static BusyIndicator CreateBusyIndicator(FrameworkElement element)
        {
            var busyIndicator = new BusyIndicator();

            busyIndicator.BusyMessage = GetBusyMessage(element);
            busyIndicator.BusyType = GetBusyType(element);
            busyIndicator.ProgressPercentage = GetProgressPercentage(element);
            busyIndicator.CancelCommand = GetCancelCommand(element);
            busyIndicator.UseCustomStyle = GetUseCustomStyle(element);

            var style = element.TryFindResource("QzUI.BusyIndicatorStyle") as Style;
            if (style != null)
            {
                busyIndicator.Style = style;
            }

            return busyIndicator;
        }

        #endregion
    }

    /// <summary>
    /// Adorner aproch that display a busy indicator
    /// </summary>
    public class BusyAdorner : Adorner
    {
        private readonly BusyIndicator _busyIndicator;

        public BusyAdorner(UIElement adornedElement, BusyIndicator busyIndicator) : base(adornedElement)
        {
            _busyIndicator = busyIndicator;
            this.AddVisualChild(_busyIndicator);
            this.IsHitTestVisible = true;
        }

        protected override int VisualChildrenCount => 1;

        protected override Visual GetVisualChild(int index)
        {
            if (index == 0)
                return _busyIndicator;
            throw new ArgumentOutOfRangeException(nameof(index));
        }

        protected override Size MeasureOverride(Size constraint)
        {
            _busyIndicator.Measure(constraint);
            return constraint;
        }

        protected override Size ArrangeOverride(Size finalSize)
        {
            _busyIndicator.Arrange(new Rect(finalSize));
            return finalSize;
        }
    }

    /// <summary>
    /// Enum for different types of busy indicators
    /// </summary>
    public enum BusyIndicatorType
    {
        Basic,
        Cancelable,
        WithInterruptor,
        WithPercentage
    }

    /// <summary>
    /// BusyIndicator control for showing loading states
    /// </summary>
    public class BusyIndicator : ContentControl
    {
        #region Dependency Properties

        public static readonly DependencyProperty BusyMessageProperty =
            DependencyPropertyFactory.Register<string>(
                nameof(BusyMessage),
                typeof(BusyIndicator),
                Properties.Resources.BusyIndicator_Wait);

        public string BusyMessage
        {
            get { return (string)GetValue(BusyMessageProperty); }
            set { SetValue(BusyMessageProperty, value); }
        }

        public static readonly DependencyProperty BusyTypeProperty =
            DependencyPropertyFactory.Register<BusyIndicatorType>(
                nameof(BusyType),
                typeof(BusyIndicator),
                BusyIndicatorType.Basic,
                OnBusyTypeChanged);

        public BusyIndicatorType BusyType
        {
            get { return (BusyIndicatorType)GetValue(BusyTypeProperty); }
            set { SetValue(BusyTypeProperty, value); }
        }

        public static readonly DependencyProperty ProgressPercentageProperty =
            DependencyPropertyFactory.Register<double>(
                nameof(ProgressPercentage),
                typeof(BusyIndicator),
                0.0,
                OnProgressPercentageChanged);

        public double ProgressPercentage
        {
            get { return (double)GetValue(ProgressPercentageProperty); }
            set { SetValue(ProgressPercentageProperty, Math.Max(0, Math.Min(100, value))); }
        }

        public static readonly DependencyProperty CancelCommandProperty =
            DependencyPropertyFactory.Register<ICommand>(
                nameof(CancelCommand),
                typeof(BusyIndicator));

        public ICommand CancelCommand
        {
            get { return (ICommand)GetValue(CancelCommandProperty); }
            set { SetValue(CancelCommandProperty, value); }
        }

        public static readonly DependencyProperty UseCustomStyleProperty =
            DependencyPropertyFactory.Register<bool>(
                nameof(UseCustomStyle),
                typeof(BusyIndicator),
                false,
                OnUseCustomStyleChanged);

        public bool UseCustomStyle
        {
            get { return (bool)GetValue(UseCustomStyleProperty); }
            set { SetValue(UseCustomStyleProperty, value); }
        }

        #endregion

        #region Constructor

        static BusyIndicator()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(BusyIndicator),
                new FrameworkPropertyMetadata(typeof(BusyIndicator)));
        }

        public BusyIndicator()
        {
            this.Loaded += BusyIndicator_Loaded;
            this.Unloaded += BusyIndicator_Unloaded;
            this.HorizontalAlignment = HorizontalAlignment.Stretch;
            this.VerticalAlignment = VerticalAlignment.Stretch;

            try
            {
                var style = (Style)this.TryFindResource("QzUI.BusyIndicatorStyle");
                if (style != null)
                {
                    this.Style = style;
                }
                else
                {
                    if (this.Template == null)
                    {
                        this.Template = CreateDefaultTemplate();
                    }
                }
            }
            catch
            {
                if (this.Template == null)
                {
                    this.Template = CreateDefaultTemplate();
                }
            }
        }

        private static ControlTemplate CreateDefaultTemplate()
        {
            var template = new ControlTemplate(typeof(BusyIndicator));

            var border = new FrameworkElementFactory(typeof(Border));
            border.SetValue(Border.BackgroundProperty, new SolidColorBrush(Color.FromArgb(128, 0, 0, 0)));
            border.SetValue(Border.HorizontalAlignmentProperty, HorizontalAlignment.Stretch);
            border.SetValue(Border.VerticalAlignmentProperty, VerticalAlignment.Stretch);

            var mainGrid = new FrameworkElementFactory(typeof(Grid));
            border.AppendChild(mainGrid);

            var contentGrid = new FrameworkElementFactory(typeof(Grid));
            contentGrid.SetValue(Grid.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            contentGrid.SetValue(Grid.VerticalAlignmentProperty, VerticalAlignment.Center);
            mainGrid.AppendChild(contentGrid);

            var textBlock = new FrameworkElementFactory(typeof(TextBlock));
            var messageBinding = new Binding("BusyMessage")
            {
                RelativeSource = new RelativeSource(RelativeSourceMode.TemplatedParent)
            };
            textBlock.SetBinding(TextBlock.TextProperty, messageBinding);
            textBlock.SetValue(TextBlock.ForegroundProperty, Application.Current.TryFindResource("QzUI.SolidColorBrush.White") as SolidColorBrush ?? new SolidColorBrush(Colors.White));
            textBlock.SetValue(TextBlock.FontSizeProperty, 16.0);
            textBlock.SetValue(TextBlock.FontWeightProperty, FontWeights.Medium);
            textBlock.SetValue(TextBlock.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            textBlock.SetValue(TextBlock.VerticalAlignmentProperty, VerticalAlignment.Center);
            textBlock.SetValue(TextBlock.TextAlignmentProperty, TextAlignment.Center);
            contentGrid.AppendChild(textBlock);

            var progressBlock = new FrameworkElementFactory(typeof(TextBlock));
            progressBlock.SetValue(TextBlock.TextProperty, "● ● ● ● ●");
            progressBlock.SetValue(TextBlock.ForegroundProperty, Application.Current.TryFindResource("QzUI.SolidColorBrush.White") as SolidColorBrush ?? new SolidColorBrush(Colors.White));
            progressBlock.SetValue(TextBlock.FontSizeProperty, 24.0);
            progressBlock.SetValue(TextBlock.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            progressBlock.SetValue(TextBlock.VerticalAlignmentProperty, VerticalAlignment.Center);
            progressBlock.SetValue(TextBlock.TextAlignmentProperty, TextAlignment.Center);
            progressBlock.SetValue(TextBlock.MarginProperty, new Thickness(0, -50, 0, 0));
            contentGrid.AppendChild(progressBlock);

            template.VisualTree = border;
            return template;
        }

        #endregion

        #region Event Handlers

        private void BusyIndicator_Loaded(object sender, RoutedEventArgs e)
        {
            UpdateVisualStates();
        }

        private void BusyIndicator_Unloaded(object sender, RoutedEventArgs e)
        {
            // Clean up event to memory leaks
            this.Unloaded -= BusyIndicator_Unloaded;
            this.Loaded -= BusyIndicator_Loaded;
        }

        private static void OnBusyTypeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is BusyIndicator indicator)
            {
                if (!indicator.Dispatcher.CheckAccess())
                {
                    indicator.Dispatcher.BeginInvoke(new Action(() => OnBusyTypeChanged(d, e)));
                    return;
                }

                indicator.UpdateVisualStates();
            }
        }

        private static void OnProgressPercentageChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is BusyIndicator indicator && indicator.BusyType == BusyIndicatorType.WithPercentage)
            {
                if (!indicator.Dispatcher.CheckAccess())
                {
                    indicator.Dispatcher.BeginInvoke(new Action(() => OnProgressPercentageChanged(d, e)));
                    return;
                }

                indicator.UpdateProgressMessage();
            }
        }

        private static void OnUseCustomStyleChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is BusyIndicator indicator)
            {
                if (!indicator.Dispatcher.CheckAccess())
                {
                    indicator.Dispatcher.BeginInvoke(new Action(() => OnUseCustomStyleChanged(d, e)));
                    return;
                }

                var style = (Style)indicator.TryFindResource("QzUI.BusyIndicatorStyle");
                if (style != null)
                {
                    indicator.Style = style;
                }
            }
        }

        #endregion

        #region Private Methods

        private void UpdateVisualStates()
        {
            if (!this.Dispatcher.CheckAccess())
            {
                this.Dispatcher.BeginInvoke(new Action(UpdateVisualStates));
                return;
            }

            switch (BusyType)
            {
                case BusyIndicatorType.Basic:
                    VisualStateManager.GoToState(this, "BasicState", true);
                    break;
                case BusyIndicatorType.Cancelable:
                    VisualStateManager.GoToState(this, "CancelableState", true);
                    break;
                case BusyIndicatorType.WithInterruptor:
                    VisualStateManager.GoToState(this, "InterruptorState", true);
                    break;
                case BusyIndicatorType.WithPercentage:
                    VisualStateManager.GoToState(this, "PercentageState", true);
                    UpdateProgressMessage();
                    break;
            }
        }

        private void UpdateProgressMessage()
        {
            if (!this.Dispatcher.CheckAccess())
            {
                this.Dispatcher.BeginInvoke(new Action(UpdateProgressMessage));
                return;
            }

            if (BusyType == BusyIndicatorType.WithPercentage)
            {
                BusyMessage = string.Format(Properties.Resources.BusyIndicator_Completed, ProgressPercentage);
            }
        }

        #endregion
    }
}
