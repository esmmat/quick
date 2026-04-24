using System;
using System.Windows;
using System.Windows.Input;
using QuickZeit.Core.Services;
using QuickZeit.Core.ViewModels;
using QuickZeit.User.Views;

namespace QuickZeit.User.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly DatabaseService _databaseService;
        private readonly ExportService _exportService;
        private object _currentView;
        private string _userName;
        private string _userPosition;
        private string _profileImagePath;

        public object CurrentView
        {
            get => _currentView;
            set => SetProperty(ref _currentView, value);
        }

        public string UserName
        {
            get => _userName;
            set => SetProperty(ref _userName, value);
        }

        public string ProfileImagePath
        {
            get => _profileImagePath;
            set => SetProperty(ref _profileImagePath, value);
        }

        public string UserPosition
        {
            get => _userPosition;
            set => SetProperty(ref _userPosition, value);
        }

        public ICommand NavigateCommand { get; private set; }
        public ICommand ExitCommand { get; private set; }
        public ICommand ExportCommand { get; private set; }
        public ICommand ShowHolidaysCommand { get; }

        private readonly Action _onAdminLogin;

        public MainViewModel(Action onAdminLogin = null)
        {
            _onAdminLogin = onAdminLogin;
            _databaseService = new DatabaseService(UserSession.CurrentUser.UserId);
            _exportService = new ExportService();
            NavigateCommand = new RelayCommand(Navigate);
            ExitCommand = new RelayCommand(ExecuteExit);
            ExportCommand = new RelayCommand(ExecuteExport);
            ShowHolidaysCommand = new RelayCommand(ExecuteShowHolidays);

            // Benutzerinformationen setzen
            if (UserSession.CurrentUser != null)
            {
                UserName = UserSession.CurrentUser.Name;
                UserPosition = UserSession.CurrentUser.Position;
            }

            // Start mit Zeiterfassung
            Navigate("TimeTracking");
        }

        private void ExecuteShowHolidays(object parameter)
        {
            try
            {
                // UserControl für Feiertage erstellen und als CurrentView setzen
                CurrentView = new HolidaysView();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fehler beim Laden der Feiertage-Ansicht: {ex.Message}",
                               "Fehler",
                               MessageBoxButton.OK,
                               MessageBoxImage.Error);
            }
        }

        private void Navigate(object parameter)
        {
            string viewName = parameter?.ToString();

            try
            {
               
                // Aktualisiere Benutzerdaten bei der Navigation (falls sie sich geändert haben)
                if (UserSession.CurrentUser != null)
                {
                    UserName = UserSession.CurrentUser.Name;
                    UserPosition = UserSession.CurrentUser.Position;
                    UpdateUserData();
                }

                switch (viewName)
                {
                    case "TimeTracking":
                        CurrentView = new TimeTrackingViewModel(_databaseService, _exportService);
                        break;
                    case "MonthlyOverview":
                        CurrentView = new MonthlyOverviewViewModel(_databaseService);
                        break;
                    case "HolidayRequest":
                        CurrentView = new HolidayRequestView();
                        break;
                    case "Holidays":
                        CurrentView = new HolidaysView();
                        break;
                    case "ProfileSettings":
                        // Neue Profileinstellungen View
                        CurrentView = new ProfileSettingsView();
                        break;
                    default:
                        // Fallback zur Zeiterfassung
                        CurrentView = new TimeTrackingViewModel(_databaseService, _exportService);
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fehler beim Navigieren zu {viewName}: {ex.Message}",
                               "Fehler",
                               MessageBoxButton.OK,
                               MessageBoxImage.Error);
            }
        }

        private void ExecuteExport(object obj)
        {
            // Exportlogik implementieren
            MessageBox.Show("Export-Funktion wird implementiert...", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ExecuteExit(object obj)
        {
            UserSession.Logout();

            var loginWindow = new LoginWindow();
            loginWindow.SetContent(new LoginView(_onAdminLogin));

            Window currentWindow = Application.Current.MainWindow;
            Application.Current.MainWindow = loginWindow;
            loginWindow.Show();
            currentWindow.Close();
        }

        private async void UpdateUserData()
        {
            if (UserSession.CurrentUser != null)
            {
                // Aktualisiere Benutzernamen und Position
                UserName = UserSession.CurrentUser.Name;
                UserPosition = UserSession.CurrentUser.Position;

                // Aktualisiere Profilbild
                var authService = new AuthService();
                string avatarName = await authService.GetUserAvatarAsync(UserSession.CurrentUser.UserId);
                ProfileImagePath = $"/Resources/Avatar/{avatarName}";
            }
        }
    }
}