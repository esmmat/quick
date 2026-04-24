using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Threading;

namespace QzUI
{
    public class NotificationEventArgs : EventArgs
    {
        public INotification Notification { get; }

        public NotificationEventArgs(INotification notification)
        {
            Notification = notification;
        }
    }

    public interface INotificationService : INotifyPropertyChanged
    {
        ObservableCollection<INotification> Notifications { get; }

        int NewNotificationCount { get; }

        int TotalNotificationCount { get; }

        TimeSpan AutoDismissTimeout { get; set; }

        bool AutoDismissEnabled { get; set; }

        event EventHandler<NotificationEventArgs> NotificationAdded;

        event EventHandler<NotificationEventArgs> NotificationRemoved;

        INotification AddNotification(NotificationSeverity severity, string caption, string details = null, string category = null);

        void RemoveNotification(INotification notification);
        void RemoveNotification(Guid id);
        void Clear();
        void Flush();
    }

    public class NotificationService : INotificationService
    {
        private static readonly Lazy<NotificationService> _instance =
            new Lazy<NotificationService>(() => new NotificationService());

        private readonly Dispatcher _dispatcher;

        public static NotificationService Instance => _instance.Value;

        public event PropertyChangedEventHandler PropertyChanged;
        public event EventHandler<NotificationEventArgs> NotificationAdded;
        public event EventHandler<NotificationEventArgs> NotificationRemoved;

        public ObservableCollection<INotification> Notifications { get; }

        private TimeSpan _autoDismissTimeout = TimeSpan.FromSeconds(5);
        public TimeSpan AutoDismissTimeout
        {
            get => _autoDismissTimeout;
            set
            {
                if (_autoDismissTimeout != value)
                {
                    _autoDismissTimeout = value;
                    OnPropertyChanged();
                }
            }
        }

        private bool _autoDismissEnabled = false; 
        public bool AutoDismissEnabled
        {
            get => _autoDismissEnabled;
            set
            {
                if (_autoDismissEnabled != value)
                {
                    _autoDismissEnabled = value;
                    OnPropertyChanged();
                }
            }
        }

        public int NewNotificationCount => Notifications.Count(n => !n.IsRead);

        public int TotalNotificationCount => Notifications.Count;

        private NotificationService()
        {
            _dispatcher = Dispatcher.CurrentDispatcher;
            Notifications = new ObservableCollection<INotification>();
            Notifications.CollectionChanged += OnNotificationsCollectionChanged;
        }

        private void OnNotificationsCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            OnPropertyChanged(nameof(NewNotificationCount));
            OnPropertyChanged(nameof(TotalNotificationCount));

            if (e.NewItems != null)
            {
                foreach (INotification notification in e.NewItems)
                {
                    notification.PropertyChanged += OnNotificationPropertyChanged;
                }
            }

            if (e.OldItems != null)
            {
                foreach (INotification notification in e.OldItems)
                {
                    notification.PropertyChanged -= OnNotificationPropertyChanged;
                }
            }
        }

        private void OnNotificationPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(INotification.IsRead))
            {
                OnPropertyChanged(nameof(NewNotificationCount));
            }
        }

        public INotification AddNotification(NotificationSeverity severity, string caption, string details = null, string category = null)
        {
            var notification = new Notification(severity, caption, details, category);

            if (_dispatcher.CheckAccess())
            {
                AddNotificationInternal(notification);
            }
            else
            {
                _dispatcher.Invoke(() => AddNotificationInternal(notification));
            }

            return notification;
        }

        private void AddNotificationInternal(Notification notification)
        {
            Notifications.Insert(0, notification);
            NotificationAdded?.Invoke(this, new NotificationEventArgs(notification));

            if (AutoDismissEnabled &&
                (notification.Severity == NotificationSeverity.Info ||
                 notification.Severity == NotificationSeverity.Success))
            {
                ScheduleAutoDismiss(notification);
            }
        }

        private void ScheduleAutoDismiss(INotification notification)
        {
            var timer = new DispatcherTimer
            {
                Interval = AutoDismissTimeout
            };

            timer.Tick += (s, e) =>
            {
                timer.Stop();
                RemoveNotification(notification);
            };

            timer.Start();
        }

        public void RemoveNotification(INotification notification)
        {
            if (notification == null) return;

            if (_dispatcher.CheckAccess())
            {
                RemoveNotificationInternal(notification);
            }
            else
            {
                _dispatcher.Invoke(() => RemoveNotificationInternal(notification));
            }
        }

        private void RemoveNotificationInternal(INotification notification)
        {
            if (Notifications.Contains(notification))
            {
                Notifications.Remove(notification);
                NotificationRemoved?.Invoke(this, new NotificationEventArgs(notification));
            }
        }

        public void RemoveNotification(Guid id)
        {
            var notification = Notifications.FirstOrDefault(n => n.Id == id);
            if (notification != null)
            {
                RemoveNotification(notification);
            }
        }

        public void Clear()
        {
            if (_dispatcher.CheckAccess())
            {
                ClearInternal();
            }
            else
            {
                _dispatcher.Invoke(ClearInternal);
            }
        }

        private void ClearInternal()
        {
            var toRemove = Notifications.ToList();
            foreach (var notification in toRemove)
            {
                Notifications.Remove(notification);
                NotificationRemoved?.Invoke(this, new NotificationEventArgs(notification));
            }
        }

        public void Flush()
        {
            if (_dispatcher.CheckAccess())
            {
                FlushInternal();
            }
            else
            {
                _dispatcher.Invoke(FlushInternal);
            }
        }

        private void FlushInternal()
        {
            foreach (var notification in Notifications)
            {
                notification.IsRead = true;
            }
        }

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
