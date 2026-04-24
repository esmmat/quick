using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using QzUI.Common;

namespace QzUI
{
    /// <summary>
    /// Panel control that displays a list of notifications with dismiss functionality
    /// </summary>
    public class NotificationPanel : Control
    {
        #region Routed Events
        public static readonly RoutedEvent CloseRequestedEvent =
            EventManager.RegisterRoutedEvent(
                nameof(CloseRequested),
                RoutingStrategy.Bubble,
                typeof(RoutedEventHandler),
                typeof(NotificationPanel));

        public event RoutedEventHandler CloseRequested
        {
            add => AddHandler(CloseRequestedEvent, value);
            remove => RemoveHandler(CloseRequestedEvent, value);
        }

        #endregion

        #region Dependency Properties

        public static readonly DependencyProperty NotificationServiceProperty =
            DependencyPropertyFactory.Register<INotificationService>(
                nameof(NotificationService),
                typeof(NotificationPanel),
                null);

        public INotificationService NotificationService
        {
            get => (INotificationService)GetValue(NotificationServiceProperty);
            set => SetValue(NotificationServiceProperty, value);
        }
        public static readonly DependencyProperty HeaderTextProperty =
            DependencyPropertyFactory.Register<string>(
                nameof(HeaderText),
                typeof(NotificationPanel),
                "Notifications");

        public string HeaderText
        {
            get => (string)GetValue(HeaderTextProperty);
            set => SetValue(HeaderTextProperty, value);
        }

        public static readonly DependencyProperty EmptyMessageProperty =
            DependencyPropertyFactory.Register<string>(
                nameof(EmptyMessage),
                typeof(NotificationPanel),
                "No notifications");

        public string EmptyMessage
        {
            get => (string)GetValue(EmptyMessageProperty);
            set => SetValue(EmptyMessageProperty, value);
        }

        public static readonly DependencyProperty DismissNotificationCommandProperty =
            DependencyPropertyFactory.Register<ICommand>(
                nameof(DismissNotificationCommand),
                typeof(NotificationPanel),
                null);

        public ICommand DismissNotificationCommand
        {
            get => (ICommand)GetValue(DismissNotificationCommandProperty);
            set => SetValue(DismissNotificationCommandProperty, value);
        }

        public static readonly DependencyProperty ClearAllCommandProperty =
            DependencyPropertyFactory.Register<ICommand>(
                nameof(ClearAllCommand),
                typeof(NotificationPanel),
                null);

        public ICommand ClearAllCommand
        {
            get => (ICommand)GetValue(ClearAllCommandProperty);
            set => SetValue(ClearAllCommandProperty, value);
        }

        public static readonly DependencyProperty CloseCommandProperty =
            DependencyPropertyFactory.Register<ICommand>(
                nameof(CloseCommand),
                typeof(NotificationPanel),
                null);

        public ICommand CloseCommand
        {
            get => (ICommand)GetValue(CloseCommandProperty);
            set => SetValue(CloseCommandProperty, value);
        }

        public static readonly DependencyProperty IconFontFamilyProperty =
            DependencyPropertyFactory.Register<FontFamily>(
                nameof(IconFontFamily),
                typeof(NotificationPanel),
                null);

        public FontFamily IconFontFamily
        {
            get => (FontFamily)GetValue(IconFontFamilyProperty);
            set => SetValue(IconFontFamilyProperty, value);
        }

        #endregion

        #region Constructor

        static NotificationPanel()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(NotificationPanel),
                new FrameworkPropertyMetadata(typeof(NotificationPanel)));
        }

        public NotificationPanel()
        {
            NotificationService = global::QzUI.NotificationService.Instance;
            IconFontFamily = IconFontHelper.IconFontFamily;

            DismissNotificationCommand = new RelayCommand<INotification>(DismissNotification);
            ClearAllCommand = new RelayCommand(ClearAll);
            CloseCommand = new RelayCommand(RequestClose);
        }

        #endregion

        #region Command Implementations

        private void DismissNotification(INotification notification)
        {
            NotificationService?.RemoveNotification(notification);
        }

        private void ClearAll()
        {
            NotificationService?.Clear();
        }

        private void RequestClose()
        {
            RaiseEvent(new RoutedEventArgs(CloseRequestedEvent, this));
        }

        #endregion
    }
}
