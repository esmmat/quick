using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace QzUI
{
    public enum NotificationSeverity
    {
        Info,
        Success,
        Warning,
        Error
    }

    public interface INotification : INotifyPropertyChanged
    {
        Guid Id { get; }
        NotificationSeverity Severity { get; }
        string Category { get; }
        string Caption { get; }
        string Details { get; }
        DateTime TimeStamp { get; }
        bool IsRead { get; set; }
    }

    public class Notification : INotification
    {
        private bool _isRead;

        public event PropertyChangedEventHandler PropertyChanged;

        public Notification(NotificationSeverity severity, string caption, string details = null, string category = null)
        {
            Id = Guid.NewGuid();
            Severity = severity;
            Caption = caption ?? throw new ArgumentNullException(nameof(caption));
            Details = details;
            Category = category;
            TimeStamp = DateTime.Now;
            IsRead = false;
        }

        public Guid Id { get; }
        public NotificationSeverity Severity { get; }
        public string Category { get; }
        public string Caption { get; }
        public string Details { get; }
        public DateTime TimeStamp { get; }
        public bool IsRead
        {
            get => _isRead;
            set
            {
                if (_isRead != value)
                {
                    _isRead = value;
                    OnPropertyChanged();
                }
            }
        }

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
