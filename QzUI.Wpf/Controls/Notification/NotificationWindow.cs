using System;
using System.Windows;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace QzUI
{
    /// <summary>
    /// A slide out window 
    /// </summary>
    public class NotificationWindow : Window
    {
        #region Private Fields

        private NotificationPanel _panel;
        private DispatcherTimer _autoHideTimer;
        private bool _isAnimating;
        private FrameworkElement _anchorElement;

        #endregion

        #region Dependency Properties

        /// <summary>
        /// The notification service to use
        /// </summary>
        public static readonly DependencyProperty NotificationServiceProperty =
            DependencyProperty.Register(
                nameof(NotificationService),
                typeof(INotificationService),
                typeof(NotificationWindow),
                new PropertyMetadata(null));

        public INotificationService NotificationService
        {
            get => (INotificationService)GetValue(NotificationServiceProperty);
            set => SetValue(NotificationServiceProperty, value);
        }

        #endregion

        #region Constructor

        static NotificationWindow()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(NotificationWindow),
                new FrameworkPropertyMetadata(typeof(NotificationWindow)));
        }

        public NotificationWindow()
        {
            // Window configuration
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = System.Windows.Media.Brushes.Transparent;
            ShowInTaskbar = false;
            Topmost = true;
            ResizeMode = ResizeMode.NoResize;
            Width = 332;
            SizeToContent = SizeToContent.Height;

            NotificationService = global::QzUI.NotificationService.Instance;
            _panel = new NotificationPanel();
            _panel.CloseRequested += OnPanelCloseRequested;
            Content = _panel;
            Loaded += OnWindowLoaded;
            Deactivated += OnWindowDeactivated;
            MouseEnter += OnWindowMouseEnter;
            MouseLeave += OnWindowMouseLeave;


            _autoHideTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(500)
            };
            _autoHideTimer.Tick += OnAutoHideTimerTick;
        }

        #endregion

        #region Public Methods
        public void ShowRelativeTo(FrameworkElement anchor)
        {
            if (anchor == null) return;

            _anchorElement = anchor;

            // Get the anchor's position in screen coordinates
            var anchorWindow = Window.GetWindow(anchor);
            if (anchorWindow == null) return;

            var point = anchor.TransformToAncestor(anchorWindow)
                              .Transform(new Point(0, 0));

            var screenPoint = anchorWindow.PointToScreen(point);
            var workArea = SystemParameters.WorkArea;
            Left = workArea.Right - Width;
            var maxHeight = workArea.Height * 0.8;
            MaxHeight = maxHeight;
            Top = screenPoint.Y - 10;

            // Ensure it fits on screen
            if (Top + ActualHeight > workArea.Bottom)
                Top = workArea.Bottom - ActualHeight - 50;
            if (Top < workArea.Top)
                Top = workArea.Top + 10;

            NotificationService?.Flush();

            Show();
            SlideIn();
        }

        /// <summary>
        /// Performs the slide in animation
        /// </summary>
        public void SlideIn()
        {
            if (_isAnimating) return;
            _isAnimating = true;

            var animation = new ThicknessAnimation
            {
                From = new Thickness(0, 0, -Width, 0),
                To = new Thickness(0, 0, 0, 0),
                Duration = TimeSpan.FromMilliseconds(300),
                DecelerationRatio = 0.9
            };

            var opacityAnimation = new DoubleAnimation
            {
                From = 0,
                To = 1,
                Duration = TimeSpan.FromMilliseconds(300),
                DecelerationRatio = 0.9
            };

            animation.Completed += (s, e) =>
            {
                _isAnimating = false;
            };

            _panel.BeginAnimation(MarginProperty, animation);
            _panel.BeginAnimation(OpacityProperty, opacityAnimation);
        }

        /// <summary>
        /// Performs the slide out animation and closes the window
        /// </summary>
        public void SlideOut()
        {
            if (_isAnimating) return;
            _isAnimating = true;
            _autoHideTimer.Stop();

            var animation = new ThicknessAnimation
            {
                From = new Thickness(0, 0, 0, 0),
                To = new Thickness(0, 0, -Width, 0),
                Duration = TimeSpan.FromMilliseconds(300),
                DecelerationRatio = 0.9
            };

            var opacityAnimation = new DoubleAnimation
            {
                From = 1,
                To = 0,
                Duration = TimeSpan.FromMilliseconds(300),
                DecelerationRatio = 0.9
            };

            animation.Completed += (s, e) =>
            {
                _isAnimating = false;
                Close();
            };

            _panel.BeginAnimation(MarginProperty, animation);
            _panel.BeginAnimation(OpacityProperty, opacityAnimation);
        }

        #endregion

        #region Event Handlers

        private void OnWindowLoaded(object sender, RoutedEventArgs e)
        {
            if (_panel != null && NotificationService != null)
            {
                _panel.NotificationService = NotificationService;
            }
        }

        private void OnPanelCloseRequested(object sender, RoutedEventArgs e)
        {
            SlideOut();
        }

        private void OnWindowDeactivated(object sender, EventArgs e)
        {
            if (!_isAnimating)
            {
                _autoHideTimer.Start();
            }
        }

        private void OnWindowMouseEnter(object sender, System.Windows.Input.MouseEventArgs e)
        {
            _autoHideTimer.Stop();
        }

        private void OnWindowMouseLeave(object sender, System.Windows.Input.MouseEventArgs e)
        {
            if (!IsActive && !_isAnimating)
            {
                _autoHideTimer.Start();
            }
        }

        private void OnAutoHideTimerTick(object sender, EventArgs e)
        {
            _autoHideTimer.Stop();
            SlideOut();
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);

            _autoHideTimer.Stop();
            if (_panel != null)
            {
                _panel.CloseRequested -= OnPanelCloseRequested;
            }
        }

        #endregion
    }
}
