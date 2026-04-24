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

namespace QuickZeit.Admin.ViewModels
{
    public class RegisterViewModel : ViewModelBase
    {
        private readonly IProjectsService _projectsService;

        private string _name;
        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        private string _email;
        public string Email
        {
            get => _email;
            set => SetProperty(ref _email, value);
        }

        private string _position;
        public string Position
        {
            get => _position;
            set => SetProperty(ref _position, value);
        }

        private string _errorMessage;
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

        private User _user;
        public User User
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

        public RegisterViewModel()
        {
            _projectsService = new ProjectsService();

            RegisterCommand = new RelayCommand<PasswordBox>(ExecuteRegisterAsync);
            EditCommand = new RelayCommand<object>(_ => ExecuteEditAsync());

            Title = "Neuer Mitarbeiter";
            IsEmailEnabled = true;
            EditVisibility = Visibility.Visible;
            RegisterVisibility = Visibility.Collapsed;

            Projects = new ObservableCollection<Project>(_projectsService.LoadAllProjectsAsync().Result);
            SelectedProject = null;
        }

        public RegisterViewModel(User user)
        {
            _projectsService = new ProjectsService();

            RegisterCommand = new RelayCommand<PasswordBox>(ExecuteRegisterAsync);
            EditCommand = new RelayCommand<object>(_ => ExecuteEditAsync());

            Title = "Mitarbeiter bearbeiten";
            User = user;
            IsEmailEnabled = false;
            EditVisibility = Visibility.Collapsed;
            RegisterVisibility = Visibility.Visible;

            Name = user.Name;
            Email = user.Email;
            Position = user.Position;

            Projects = new ObservableCollection<Project>(_projectsService.LoadAllProjectsAsync().Result);
            if (user.UserProjects != null && user.UserProjects.Count > 0)
                SelectedProject = Projects.FirstOrDefault(s => s.ProjectId == user.UserProjects?.FirstOrDefault()?.Project?.ProjectId);
        }

        private async void ExecuteRegisterAsync(PasswordBox passwordBox)
        {
            if (string.IsNullOrWhiteSpace(Name))
            {
                ErrorMessage = "Bitte einen Namen eingeben.";
                return;
            }

            if (string.IsNullOrWhiteSpace(Email) || !Email.Contains("@"))
            {
                ErrorMessage = "Bitte eine gültige E-Mail-Adresse eingeben.";
                return;
            }

            if (passwordBox == null || string.IsNullOrWhiteSpace(passwordBox.Password))
            {
                ErrorMessage = "Bitte ein Passwort eingeben.";
                return;
            }

            if (SelectedProject == null)
            {
                ErrorMessage = "Bitte wählen Sie ein Projekt für den Mitarbeiter aus.";
                return;
            }

            try
            {
                var authService = new AuthService();
                var projects = new List<Project> { SelectedProject };
                bool success = await authService.RegisterUserAsync(Email, Name, passwordBox.Password, Position, projects);

                if (success)
                {
                    MessageBox.Show("Mitarbeiter erfolgreich erstellt!", "Erfolg", MessageBoxButton.OK, MessageBoxImage.Information);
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
                var projects = new List<Project> { SelectedProject };
                bool success = await authService.UpdateUserProfileAsync(User, projects);

                if (success)
                {
                    MessageBox.Show("Mitarbeiter erfolgreich aktualisiert!", "Erfolg", MessageBoxButton.OK, MessageBoxImage.Information);
                    CloseWindow?.Invoke();
                }
                else
                {
                    ErrorMessage = "Fehler beim Speichern der Änderungen.";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Fehler beim Bearbeiten: {ex.Message}";
            }
        }
    }
}
