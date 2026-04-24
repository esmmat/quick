using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using QzUI.Common;

namespace QzUI
{
    /// <summary>
    /// A bell button control with a notification badge that displays unread notification count
    /// </summary>
    public class NotificationButton : Button
    {
        #region Dependency Properties

        public static readonly DependencyProperty NotificationCountProperty =
            DependencyPropertyFactory.Register<int>(
                nameof(NotificationCount),
                typeof(NotificationButton),
                0);

        public static readonly DependencyProperty IconFontFamilyProperty =
            DependencyPropertyFactory.Register<FontFamily>(
                nameof(IconFontFamily),
                typeof(NotificationButton),
                null);

        public FontFamily IconFontFamily
        {
            get => (FontFamily)GetValue(IconFontFamilyProperty);
            set => SetValue(IconFontFamilyProperty, value);
        }

        public int NotificationCount
        {
            get => (int)GetValue(NotificationCountProperty);
            set => SetValue(NotificationCountProperty, value);
        }

        /// <summary>
        /// The notification service to bind to (auto binds count)
        /// </summary>
        public static readonly DependencyProperty NotificationServiceProperty =
            DependencyPropertyFactory.Register<INotificationService>(
                nameof(NotificationService),
                typeof(NotificationButton),
                null,
                OnNotificationServiceChanged);

        public INotificationService NotificationService
        {
            get => (INotificationService)GetValue(NotificationServiceProperty);
            set => SetValue(NotificationServiceProperty, value);
        }

        public static readonly DependencyProperty TogglePanelCommandProperty =
            DependencyPropertyFactory.Register<ICommand>(
                nameof(TogglePanelCommand),
                typeof(NotificationButton),
                null);

        public ICommand TogglePanelCommand
        {
            get => (ICommand)GetValue(TogglePanelCommandProperty);
            set => SetValue(TogglePanelCommandProperty, value);
        }

        /// <summary>
        /// Icon glyph for the bell icon
        /// </summary>
        public static readonly DependencyProperty IconGlyphProperty =
            DependencyPropertyFactory.Register<string>(
                nameof(IconGlyph),
                typeof(NotificationButton),
                FluentIcons.Glyph_Ringer);

        public string IconGlyph
        {
            get => (string)GetValue(IconGlyphProperty);
            set => SetValue(IconGlyphProperty, value);
        }

        #endregion

        #region Constructor

        static NotificationButton()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(NotificationButton),
                new FrameworkPropertyMetadata(typeof(NotificationButton)));
        }

        public NotificationButton()
        {
            NotificationService = global::QzUI.NotificationService.Instance;
            IconFontFamily = IconFontHelper.IconFontFamily;
        }

        #endregion

        #region Private Methods

        private static void OnNotificationServiceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is NotificationButton button)
            {
                if (e.OldValue is INotificationService oldService)
                {
                    oldService.PropertyChanged -= button.OnServicePropertyChanged;
                }

                if (e.NewValue is INotificationService newService)
                {
                    newService.PropertyChanged += button.OnServicePropertyChanged;
                    button.NotificationCount = newService.NewNotificationCount;
                }
            }
        }

        private void OnServicePropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(INotificationService.NewNotificationCount))
            {
                if (NotificationService != null)
                {
                    if (Dispatcher.CheckAccess())
                    {
                        NotificationCount = NotificationService.NewNotificationCount;
                    }
                    else
                    {
                        Dispatcher.Invoke(() => NotificationCount = NotificationService.NewNotificationCount);
                    }
                }
            }
        }

        protected override void OnClick()
        {
            base.OnClick();

            if (TogglePanelCommand?.CanExecute(null) == true)
            {
                TogglePanelCommand.Execute(null);
            }
        }

        #endregion
    }
}
