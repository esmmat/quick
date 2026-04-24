using System.Collections.ObjectModel;
using System.Windows.Input;
using QuickZeit.Core.ViewModels;
using System.Linq;
using QuickZeit.Admin.Views;
using System.Windows;
using QuickZeit.Core.Models;
using System;
using QuickZeit.Core.Services;
using QuickZeit.Core.Enums;

namespace QuickZeit.Admin.ViewModels
{
    public class UserOverviewViewModel : ViewModelBase
    {
        // Eigenschaften
        private ObservableCollection<User> _users;
        public ObservableCollection<User> Users
        {
            get => _users;
            set => SetProperty(ref _users, value);
        }

        private string _searchText;
        public string SearchText
        {
            get => _searchText;
            set
            {
                if (SetProperty(ref _searchText, value))
                {
                    // Automatische Suche bei Änderung des Textes
                    FilterUsers();
                }
            }
        }

        private UserStatus _selectedStatus;
        public UserStatus SelectedStatus
        {
            get => _selectedStatus;
            set
            {
                if (SetProperty(ref _selectedStatus, value))
                {
                    FilterUsers();
                }
            }
        }

        public ObservableCollection<UserStatus> Statuses { get; set; }

        // Statistiken
        public int TotalEmployees => AllUsers?.Count ?? 0;
        public int ActiveEmployees => AllUsers?.Count(u => u.Status == "Aktiv") ?? 0;
        public int VacationEmployees => AllUsers?.Count(u => u.Status == "Urlaub") ?? 0;
        public int SickEmployees => AllUsers?.Count(u => u.Status == "Krank") ?? 0;

        // Befehle
        public ICommand AddUserCommand { get; }
        public ICommand EditUserCommand { get; }
        public ICommand ViewUserDetailsCommand { get; }
        public ICommand DeleteUserCommand { get; }
        public ICommand LockUserCommand { get; }

        // Private Hilfsvariablen
        private ObservableCollection<User> AllUsers { get; set; }

        // Konstruktor
        public UserOverviewViewModel()
        {
            // Initialisieren von Befehlen
            AddUserCommand = new RelayCommand(param => AddUser());
            EditUserCommand = new RelayCommand(param => EditUser(param as User));
            DeleteUserCommand = new RelayCommand(param => ExecuteDeleteAsync(param as User));
            LockUserCommand = new RelayCommand(param => LockUser(param as User));
            ViewUserDetailsCommand = new RelayCommand(param => ViewUserDetails(param as User));

            Statuses = new ObservableCollection<UserStatus>(
                Enum.GetValues(typeof(UserStatus)).Cast<UserStatus>()
            );
            SelectedStatus = UserStatus.All;

            // Daten laden
            LoadUserData();
        }

        private static bool IsDebugUser =>
            UserSession.CurrentUser?.Email?.EndsWith("@debug.local") == true;

        private async void LoadUserData()
        {
            if (IsDebugUser) return;

            try
            {
                IUserService userService = new UserService();

                var loadedUsers = await userService.LoadUsersAsync();

                AllUsers = new ObservableCollection<User>(loadedUsers);

                Users = new ObservableCollection<User>(AllUsers);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Fehler beim Laden der Benutzer: " + ex.Message);
            }
        }

        private void FilterUsers()
        {
            var filteredUsers = AllUsers;

            // Filter by search text (if provided)
            if (!string.IsNullOrEmpty(SearchText))
            {
                string searchLower = SearchText.ToLower();
                filteredUsers = new ObservableCollection<User>(
                    filteredUsers.Where(u =>
                        (!string.IsNullOrEmpty(u.Name) && u.Name.ToLower().Contains(searchLower)) ||
                        (!string.IsNullOrEmpty(u.Email) && u.Email.ToLower().Contains(searchLower)) ||
                        (!string.IsNullOrEmpty(u.Position) && u.Position.ToLower().Contains(searchLower)) ||
                        (!string.IsNullOrEmpty(u.Role) && u.Role.ToLower().Contains(searchLower)) ||
                        (!string.IsNullOrEmpty(u.Status) && u.Status.ToLower().Contains(searchLower))
                    )
                );
            }

            // Filter by selected status if it's not "All"
            if (SelectedStatus != UserStatus.All)
            {
                filteredUsers = new ObservableCollection<User>(
                    filteredUsers.Where(u =>
                        !string.IsNullOrEmpty(u.Status) &&
                        u.Status.Equals(SelectedStatus.ToString(), StringComparison.OrdinalIgnoreCase))
                );
            }

            Users = filteredUsers;
        }


        private void AddUser()
        {
            Window window = new Window
            {
                Width = 400,
                Height = 600,
                WindowStartupLocation = WindowStartupLocation.CenterScreen
            };

            var view = new RegisterView();
            var viewModel = new RegisterViewModel();

            viewModel.CloseWindow = () => window.Close();

            view.DataContext = viewModel;
            window.Content = view;

            window.ShowDialog();

            LoadUserData();
        }

        private async void ExecuteDeleteAsync(User user)
        {
            try
            {
                var result = MessageBox.Show(
                    "Sind Sie sicher, dass Sie den Benutzer löschen möchten?",
                    "Benutzer löschen",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result != MessageBoxResult.Yes)
                    return;

                IUserService userService = new UserService();
                bool success = await userService.DeleteUserAsync(user.UserId);

                if (success)
                {
                    MessageBox.Show("Benutzer erfolgreich gelöscht!", "Erfolg", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadUserData();
                }
            }
            catch (Exception)
            {
                
            }
        }

        private void EditUser(User user)
        {
            // Logik zum Bearbeiten eines Benutzers
            Window window = new Window
            {
                Width = 400,
                Height = 500,
                WindowStartupLocation = WindowStartupLocation.CenterScreen
            };

            var view = new RegisterView();
            var viewModel = new RegisterViewModel(user);

            viewModel.CloseWindow = () => window.Close();

            view.DataContext = viewModel;
            window.Content = view;

            window.ShowDialog();

            LoadUserData();
        }

        private async void LockUser(User user)
        {
            if (user == null) return;

            try
            {
                IUserService userService = new UserService();
                bool success;

                if (user.Status == UserStatus.Locked.ToString())
                {
                    // Unlock the user
                    var result = MessageBox.Show(
                        "Soll der Benutzer entsperrt werden?",
                        "Benutzer entsperren",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Question);

                    if (result != MessageBoxResult.Yes)
                        return;

                    success = await userService.UnlockUserAsync(user.UserId);
                    if (success)
                    {
                        user.Status = UserStatus.Active.ToString();
                        MessageBox.Show("Benutzer erfolgreich entsperrt!", "Erfolg", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
                else
                {
                    // Lock the user
                    var result = MessageBox.Show(
                        "Soll der Benutzer gesperrt werden?",
                        "Benutzer sperren",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Warning);

                    if (result != MessageBoxResult.Yes)
                        return;

                    success = await userService.LockUserAsync(user.UserId);
                    if (success)
                    {
                        user.Status = UserStatus.Locked.ToString();
                        MessageBox.Show("Benutzer erfolgreich gesperrt!", "Erfolg", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }

                LoadUserData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fehler beim Sperren/Entsperren: {ex.Message}", "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ViewUserDetails(User user)
        {
            // Logik zum Anzeigen der Benutzerdetails
        }
    }
}