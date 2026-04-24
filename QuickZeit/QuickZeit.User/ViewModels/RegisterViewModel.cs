using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using QuickZeit.Core.Models;
using QuickZeit.Core.Services;
using QuickZeit.Core.ViewModels;
using QuickZeit.User.Views;
using UserModel = QuickZeit.Core.Models.User;

namespace QuickZeit.User.ViewModels
{
    public class RegisterViewModel : ViewModelBase
    {
        private readonly IProjectsService _projectsService;

        private string _name;
        private string _email;
        private string _position;
        private string _errorMessage;

        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        public string Email
        {
            get => _email;
            set => SetProperty(ref _email, value);
        }

        public string Position
        {
            get => _position;
            set => SetProperty(ref _position, value);
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        private string _title;

        public string Title
        {
            get => _title;
            set => SetProperty(ref _title, value);
        }

        private Visibility _editVisibility;

        public Visibility EditVisibility
        {
            get => _editVisibility;
            set => SetProperty(ref _editVisibility, value);
        }

        private Visibility _registerVisibility;

        public Visibility RegisterVisibility
        {
            get => _registerVisibility;
            set => SetProperty(ref _registerVisibility, value);
        }

        private UserModel _user;

        public UserModel User
        {
            get => _user;
            set => SetProperty(ref _user, value);
        }

        private bool _isEmailEnabled;

        public bool IsEmailEnabled
        {
            get => _isEmailEnabled;
            set => SetProperty(ref _isEmailEnabled, value);
        }

        private Project _selectedProject;
        public Project SelectedProject
        {
            get => _selectedProject;
            set => SetProperty(ref _selectedProject, value);
        }

        public ObservableCollection<Project> Projects { get; private set; } = new ObservableCollection<Project>();

        public Action CloseWindow { get; set; }

        public ICommand RegisterCommand { get; }

        public ICommand EditCommand { get; }
        
        public ICommand BackToLoginCommand { get; }

        public RegisterViewModel()
        {
            _projectsService = new ProjectsService();

            RegisterCommand = new RelayCommand<PasswordBox>(ExecuteRegisterAsync);
            EditCommand = new RelayCommand<object>(_ => ExecuteEditAsync());
            BackToLoginCommand = new RelayCommand<object>(_ => NavigateToLogin());

            Title = "Konto erstellen";
            IsEmailEnabled = true;

            EditVisibility = Visibility.Visible;
            RegisterVisibility = Visibility.Collapsed;

            Projects = new ObservableCollection<Project>((_projectsService.LoadAllProjectsAsync()).Result);
            SelectedProject = null;
        }

        public RegisterViewModel(UserModel user)
        {
            _projectsService = new ProjectsService();

            RegisterCommand = new RelayCommand<PasswordBox>(ExecuteRegisterAsync);
            BackToLoginCommand = new RelayCommand<object>(_ => NavigateToLogin());
            EditCommand = new RelayCommand<object>(_ => ExecuteEditAsync());

            Title = "Konto bearbeiten";
            User = user;
            IsEmailEnabled = false;

            EditVisibility = Visibility.Collapsed;
            RegisterVisibility = Visibility.Visible;

            Name = user.Name;
            Email = user.Email;
            Position = user.Position;

            Projects = new ObservableCollection<Project>((_projectsService.LoadAllProjectsAsync()).Result);
            if(user.UserProjects != null && user.UserProjects.Count > 0)
                SelectedProject = Projects.FirstOrDefault(s => s.ProjectId == user.UserProjects?.FirstOrDefault()?.Project?.ProjectId);
        }

        private async void ExecuteRegisterAsync(PasswordBox passwordBox)
        {
            // Validiere Eingaben
            if (string.IsNullOrWhiteSpace(Name))
            {
                ErrorMessage = "Bitte einen Namen eingeben.";
                return;
            }

            if (string.IsNullOrWhiteSpace(Email) || !Email.Contains("@"))
            {
                ErrorMessage = "Bitte eine gÃ¼ltige E-Mail-Adresse eingeben.";
                return;
            }

            if (passwordBox == null || string.IsNullOrWhiteSpace(passwordBox.Password))
            {
                ErrorMessage = "Bitte ein Passwort eingeben.";
                return;
            }

            if(SelectedProject == null)
            {
                ErrorMessage = "Bitte wÃ¤hlen Sie Projekt(e) fÃ¼r den Benutzer aus!";
                return;
            }

            try
            {
                var authService = new AuthService();
                var projects = new List<Project>();
                projects.Add(SelectedProject);
                bool success = await authService.RegisterUserAsync(Email, Name, passwordBox.Password, Position, projects);

                if (success)
                {
                    MessageBox.Show("Registrierung erfolgreich!", "Erfolg", MessageBoxButton.OK, MessageBoxImage.Information);
                    CloseWindow?.Invoke();
                }
                else
                {
                    ErrorMessage = "Diese E-Mail wird bereits verwendet.";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Fehler bei der Registrierung: {ex.Message}";
            }
        }

        private async void ExecuteEditAsync()
        {
            // Validiere Eingaben
            if (string.IsNullOrWhiteSpace(Name))
            {
                ErrorMessage = "Bitte einen Namen eingeben.";
                return;
            }

            try
            {
                User.Name = Name;
                User.Position = Position;

                var authService = new AuthService();
                var projects = new List<Project>();
                projects.Add(SelectedProject);
                bool success = await authService.UpdateUserProfileAsync(User, projects);

                if (success)
                {
                    MessageBox.Show("Bearbeitung erfolgreich!", "Erfolg", MessageBoxButton.OK, MessageBoxImage.Information);
                    CloseWindow?.Invoke();
                }
                else
                {
                    ErrorMessage = "Diese E-Mail wird bereits verwendet.";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Fehler bei der Bearbeitung: {ex.Message}";
            }
        }


        private void NavigateToLogin()
        {
            var loginWindow = Application.Current.Windows.OfType<LoginWindow>().FirstOrDefault();
            if (loginWindow != null)
            {
                // Setze einen neuen LoginView als Content
                loginWindow.MainContent.Content = new LoginView();
            }
        }
    }
}
