using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using QuickZeit.Core.Enums;
using QuickZeit.Core.Models;
using QuickZeit.Core.Services;
using QuickZeit.Core.ViewModels;

namespace QuickZeit.Admin.ViewModels
{
    public class SettingsViewModel : ViewModelBase
    {
        private readonly ProjectsService _projectsService;

        private ObservableCollection<Project> _projects;
        public ObservableCollection<Project> Projects
        {
            get => _projects;
            set => SetProperty(ref _projects, value);
        }

        private ObservableCollection<Project> _allProjects;
        public ObservableCollection<Project> AllProjects
        {
            get => _allProjects;
            set => SetProperty(ref _allProjects, value);
        }

        public ObservableCollection<ProjectStatus> ProjectStatuses { get; private set; }

        private ProjectStatus _selectedProjectStatus;
        public ProjectStatus SelectedProjectStatus
        {
            get => _selectedProjectStatus;
            set
            {
                if (SetProperty(ref _selectedProjectStatus, value))
                {
                    FilterProjects();
                }
            }
        }

        private string _newProjectName;
        public string NewProjectName
        {
            get => _newProjectName;
            set => SetProperty(ref _newProjectName, value);
        }

        public ICommand AddProjectCommand { get; }

        public ICommand UpdateProjectCommand { get; }

        public ICommand DeleteProjectCommand { get; }

        public ICommand CompleteProjectCommand { get; }

        private Project _selectedProject;
        public Project SelectedProject
        {
            get => _selectedProject;
            set => SetProperty(ref _selectedProject, value);
        }

        public SettingsViewModel()
        {
            _projectsService = new ProjectsService();

            AddProjectCommand = new RelayCommand(ExecuteAddProject);
            UpdateProjectCommand = new RelayCommand(ExecuteUpdateProject, CanExecuteUpdateProject);
            CompleteProjectCommand = new RelayCommand(ExecuteCompleteProject, CanExecuteCompleteProject);
            DeleteProjectCommand = new RelayCommand(ExecuteDeleteProject, CanExecuteDeleteProject);

            LoadAllProjects();
            LoadProjectStatuses();
        }

        private static bool IsDebugUser =>
            UserSession.CurrentUser?.Email?.EndsWith("@debug.local") == true;

        private async void LoadAllProjects()
        {
            if (IsDebugUser) return;

            try
            {
                var projects = await _projectsService.LoadAllProjectsAsync();
                AllProjects = new ObservableCollection<Project>(projects);
                Projects = new ObservableCollection<Project>(projects);
            }
            catch (Exception)
            {
                // DB unavailable
            }
        }

        private void LoadProjectStatuses()
        {
            ProjectStatuses = new ObservableCollection<ProjectStatus>(
                Enum.GetValues(typeof(ProjectStatus)) as ProjectStatus[]
            );

            SelectedProjectStatus = ProjectStatus.All; 
        }

        private void FilterProjects()
        {
            if (SelectedProjectStatus == ProjectStatus.All)
            {
                Projects = new ObservableCollection<Project>(AllProjects);
            }
            else
            {
                Projects = new ObservableCollection<Project>(
                    AllProjects.Where(p => p.Status == SelectedProjectStatus.ToString()).ToList()
                );
            }
        }

        private async void ExecuteAddProject(object parameter)
        {
            bool isCreated = await _projectsService.CreateProjectAsync(NewProjectName);

            if (isCreated)
            {
                MessageBox.Show("Projekt erfolgreich erstellt!", "Erfolg", MessageBoxButton.OK, MessageBoxImage.Information);
                NewProjectName = string.Empty;
                LoadAllProjects();
            }
        }

        private async void ExecuteUpdateProject(object parameter)
        {
            if (SelectedProject == null) return;

            bool isUpdated = await _projectsService.UpdateProjectDetailsAsync(SelectedProject.ProjectId, SelectedProject.Name);

            if (isUpdated)
            {
                MessageBox.Show("Projekt erfolgreich aktualisiert!", "Erfolg", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadAllProjects();
            }
        }

        private async void ExecuteCompleteProject(object parameter)
        {
            if (SelectedProject == null) return;

            bool isMarked = await _projectsService.MarkProjectAsCompleteAsync(SelectedProject.ProjectId);

            if (isMarked)
            {
                MessageBox.Show("Projekt erfolgreich abgeschlossen!", "Erfolg", MessageBoxButton.OK, MessageBoxImage.Information); 
                LoadAllProjects();
            }
        }

        private async void ExecuteDeleteProject(object parameter)
        {
            if (SelectedProject == null) return;

            MessageBoxResult result = MessageBox.Show(
                $"Sind Sie sicher, dass Sie das Projekt '{SelectedProject.Name}' löschen möchten?",
                "Löschung bestätigen",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning
            );

            if (result == MessageBoxResult.Yes)
            {
                bool isDeleted = await _projectsService.SoftDeleteProjectAsync(SelectedProject.ProjectId);

                if (isDeleted)
                {
                    MessageBox.Show("Projekt erfolgreich gelöscht!", "Erfolg", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadAllProjects();
                }
                else
                {
                    MessageBox.Show("Das Projekt konnte nicht gelöscht werden. Bitte versuchen Sie es erneut.", "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }


        private bool CanExecuteDeleteProject(object parameter)
        {
            return SelectedProject != null;
        }

        private bool CanExecuteCompleteProject(object parameter)
        {
            return SelectedProject != null;
        }

        private bool CanExecuteUpdateProject(object parameter)
        {
            return SelectedProject != null && !string.IsNullOrWhiteSpace(SelectedProject.Name);
        }
    }
}
