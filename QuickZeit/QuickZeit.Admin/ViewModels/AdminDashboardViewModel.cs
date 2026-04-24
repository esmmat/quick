using System;
using System.Windows.Input;
using QuickZeit.Core.Services;
using QuickZeit.Core.ViewModels;

namespace QuickZeit.Admin.ViewModels
{
    public class AdminDashboardViewModel : ViewModelBase
    {
        private object _currentView;
        public object CurrentView
        {
            get => _currentView;
            set => SetProperty(ref _currentView, value);
        }

        private string _adminName;
        public string AdminName
        {
            get => _adminName;
            set => SetProperty(ref _adminName, value);
        }

        private string _adminPosition;
        public string AdminPosition
        {
            get => _adminPosition;
            set => SetProperty(ref _adminPosition, value);
        }

        private string _adminInitials;
        public string AdminInitials
        {
            get => _adminInitials;
            set => SetProperty(ref _adminInitials, value);
        }

        private string _pageTitle;
        public string PageTitle
        {
            get => _pageTitle;
            set => SetProperty(ref _pageTitle, value);
        }

        public Action RequestClose { get; set; }

        public ICommand DashboardCommand { get; }
        public ICommand UserOverviewCommand { get; }
        public ICommand ReportExportCommand { get; }
        public ICommand SettingsCommand { get; }
        public ICommand LogoutCommand { get; }

        public AdminDashboardViewModel()
        {
            DashboardCommand = new RelayCommand(param => ShowDashboardView());
            UserOverviewCommand = new RelayCommand(param => ShowUserOverviewView());
            ReportExportCommand = new RelayCommand(param => ShowReportExportView());
            SettingsCommand = new RelayCommand(param => ShowSettingsView());
            LogoutCommand = new RelayCommand(param => Logout());

            AdminName = UserSession.CurrentUser?.Name;
            AdminPosition = UserSession.CurrentUser?.Position;
            AdminInitials = GetInitials(AdminName);

            ShowDashboardView();
        }

        private void ShowDashboardView()
        {
            PageTitle = "Dashboard";
            CurrentView = new DashboardViewModel();
        }

        private void ShowUserOverviewView()
        {
            PageTitle = "Mitarbeiter-Übersicht";
            CurrentView = new UserOverviewViewModel();
        }

        private void ShowReportExportView()
        {
            PageTitle = "Report & Export";
            CurrentView = new ReportExportViewModel();
        }

        private void ShowSettingsView()
        {
            PageTitle = "Einstellungen";
            CurrentView = new SettingsViewModel();
        }

        private static string GetInitials(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return "?";
            var parts = name.Trim().Split(' ');
            if (parts.Length >= 2)
                return $"{parts[0][0]}{parts[parts.Length - 1][0]}".ToUpper();
            return name.Substring(0, Math.Min(2, name.Length)).ToUpper();
        }

        private void Logout()
        {
            UserSession.Logout();
            RequestClose?.Invoke();
        }
    }
}
