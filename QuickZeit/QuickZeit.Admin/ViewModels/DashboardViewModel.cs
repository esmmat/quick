using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Timers;
using System.Windows;
using System.Windows.Media;
using QuickZeit.Core.Enums;
using QuickZeit.Core.Models;
using QuickZeit.Core.Services;
using QuickZeit.Core.ViewModels;

namespace QuickZeit.Admin.ViewModels
{
    public class DashboardViewModel : ViewModelBase
    {
        private readonly ITimeEntryService _timeEntryService;
        private readonly INotificationService _notificationService;
        private readonly Timer _refreshTimer;
        private int _currentUserId = UserSession.CurrentUser?.UserId ?? 0;

        private string _currentDate;
        public string CurrentDate
        {
            get => _currentDate;
            set => SetProperty(ref _currentDate, value);
        }

        private string _currentTime;
        public string CurrentTime
        {
            get => _currentTime;
            set => SetProperty(ref _currentTime, value);
        }

        private int _missingTimeEntries;
        public int MissingTimeEntries
        {
            get => _missingTimeEntries;
            set => SetProperty(ref _missingTimeEntries, value);
        }

        private int _onVacation;
        public int OnVacation
        {
            get => _onVacation;
            set => SetProperty(ref _onVacation, value);
        }

        private int _sickLeaves;
        public int SickLeaves
        {
            get => _sickLeaves;
            set => SetProperty(ref _sickLeaves, value);
        }

        private int _activeEmployees;
        public int ActiveEmployees
        {
            get => _activeEmployees;
            set => SetProperty(ref _activeEmployees, value);
        }

        private ObservableCollection<Notification> _notifications;
        public ObservableCollection<Notification> Notifications
        {
            get => _notifications;
            set => SetProperty(ref _notifications, value);
        }

        private ObservableCollection<TimeEntry> _timeEntries;
        public ObservableCollection<TimeEntry> TimeEntries
        {
            get => _timeEntries;
            set => SetProperty(ref _timeEntries, value);
        }

        public DashboardViewModel()
        {
            _timeEntryService = new TimeEntryService();
            _notificationService = new NotificationService();

            UpdateDateTime();
            _ = LoadDashboardMetricsAsync();
            _ = RefreshNotificationsAsync();

            _refreshTimer = new Timer(60000); // 60 seconds interval
            _refreshTimer.Elapsed += async (sender, e) =>
            {
                // Use Dispatcher to update UI properties on the UI thread
                await Application.Current.Dispatcher.InvokeAsync(async () =>
                {
                    UpdateDateTime();
                    await LoadDashboardMetricsAsync();
                    await RefreshNotificationsAsync();
                });
            };
            _refreshTimer.Start();
        }

        private void UpdateDateTime()
        {
            CurrentDate = DateTime.Now.ToString("dddd, d. MMMM yyyy", new System.Globalization.CultureInfo("de-DE"));
            CurrentTime = DateTime.Now.ToString("HH:mm") + " Uhr";
        }

        private static bool IsDebugUser =>
            UserSession.CurrentUser?.Email?.EndsWith("@debug.local") == true;

        private async Task LoadDashboardMetricsAsync()
        {
            if (_currentUserId == 0 || IsDebugUser) return;

            try
            {
                DateTime today = DateTime.Today;
                DateTime startOfYear = new DateTime(today.Year, 1, 1);

                var timeEntries = await _timeEntryService.LoadAllTimeEntriesByDateRangeAsync(startOfYear, today);

                int totalDays = (today - startOfYear).Days;
                MissingTimeEntries = totalDays - timeEntries.Select(te => te.Date.Date).Distinct().Count();

                OnVacation = timeEntries.Count(te => te.Status.Equals(UserStatus.Vacation.ToString(), StringComparison.OrdinalIgnoreCase));
                SickLeaves = timeEntries.Count(te => te.Status.Equals(UserStatus.Sick.ToString(), StringComparison.OrdinalIgnoreCase));
                ActiveEmployees = timeEntries.Where(te => te.Date.Date == today)
                                             .Select(te => te.UserId)
                                             .Distinct()
                                             .Count();

                TimeEntries = new ObservableCollection<TimeEntry>(timeEntries);
            }
            catch (Exception)
            {
                // DB unavailable — leave stats at 0
            }
        }

        private async Task RefreshNotificationsAsync()
        {
            if (IsDebugUser) return;

            try
            {
                var notifications = await _notificationService.GetAllUnreadNotificationsAsync();
                Notifications = new ObservableCollection<Notification>(notifications);
            }
            catch (Exception)
            {
            }
        }
    }
}
