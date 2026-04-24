using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using QuickZeit.Core.Enums;
using QuickZeit.Core.Models;
using QuickZeit.Core.Services;
using QuickZeit.Core.ViewModels;

namespace QuickZeit.User.ViewModels
{
    public class TimeTrackingViewModel : ViewModelBase
    {
        private readonly DatabaseService _databaseService;
        private readonly IProjectsService _projectsService;
        private readonly ITimeEntryService _timeEntryService;
        private DateTime _currentDate = DateTime.Today;
        private string _startTime = string.Empty;
        private string _endTime = string.Empty;
        private string _breakDuration = "0";
        private ObservableCollection<TimeEntry> _monthlyEntries;
        private string _project = string.Empty;
        // Property für Bemerkungen
        private string _comments = string.Empty;

        public DateTime CurrentDate
        {
            get => _currentDate;
            set
            {
                // Prevent selecting future dates
                if (value.Date > DateTime.Today)
                {
                    MessageBox.Show("Sie können keine Einträge für zukünftige Tage erstellen.",
                        "Ungültiges Datum",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                if (SetProperty(ref _currentDate, value))
                {
                    LoadUserTimeEntries();
                }
            }
        }

        private ObservableCollection<Project> _userProjects;
        private Project _selectedProject;

        public ObservableCollection<Project> UserProjects
        {
            get => _userProjects;
            set => SetProperty(ref _userProjects, value);
        }

        public Project SelectedProject
        {
            get => _selectedProject;
            set => SetProperty(ref _selectedProject, value);
        }

        public string StartTime
        {
            get => _startTime;
            set => SetProperty(ref _startTime, value);
        }

        public string EndTime
        {
            get => _endTime;
            set => SetProperty(ref _endTime, value);
        }

        public string BreakDuration
        {
            get => _breakDuration;
            set => SetProperty(ref _breakDuration, value);
        }

        private bool _isNotVacation;
        public bool IsNotVacation
        {
            get => _isNotVacation;
            set => SetProperty(ref _isNotVacation, value);
        }

        private UserStatus _selectedStatus;
        public UserStatus SelectedStatus
        {
            get => _selectedStatus;
            set
            {
                SetProperty(ref _selectedStatus, value);
                IsNotVacation = (SelectedStatus != UserStatus.Vacation && SelectedStatus != UserStatus.Sick);
            }
        }

        public ObservableCollection<UserStatus> Statuses { get; set; }

        public string Comments
        {
            get => _comments;
            set => SetProperty(ref _comments, value);
        }

        private ObservableCollection<TimeEntry> _timeEntries;

        public ObservableCollection<TimeEntry> TimeEntries
        {
            get => _timeEntries;
            set => SetProperty(ref _timeEntries, value);
        }

        public ICommand AddTimeEntryCommand { get; }
        public ICommand DeleteEntryCommand { get; }

        public TimeTrackingViewModel(DatabaseService databaseService = null, ExportService exportService = null)
        {
            // Erstelle eine benutzerspezifische Datenbank-Service-Instanz
            _databaseService = databaseService ?? new DatabaseService(UserSession.CurrentUser.UserId);
            _projectsService = new ProjectsService();
            _timeEntryService = new TimeEntryService();

            TimeEntries = new ObservableCollection<TimeEntry>();
            _monthlyEntries = new ObservableCollection<TimeEntry>((_timeEntryService.LoadTimeEntriesByDateRangeAsync(UserSession.CurrentUser?.UserId ?? 0)).Result);

            Statuses = new ObservableCollection<UserStatus>(
                Enum.GetValues(typeof(UserStatus))
                    .Cast<UserStatus>()
                    .Where(status => status != UserStatus.All && status != UserStatus.Locked && status != UserStatus.InActive)
            );

            // SelectedStatus will be the current user's status
            if (Enum.TryParse(UserSession.CurrentUser.Status, out UserStatus parsedStatus) && Enum.IsDefined(typeof(UserStatus), parsedStatus))
            {
                SelectedStatus = parsedStatus;
            }
            else
            {
                SelectedStatus = UserStatus.Active; // Default value if parsing fails
            }

            IsNotVacation = (SelectedStatus != UserStatus.Vacation && SelectedStatus != UserStatus.Sick);

            LoadUserProjects();

            AddTimeEntryCommand = new RelayCommand(ExecuteAddTimeEntry, CanExecuteAddTimeEntry);
            DeleteEntryCommand = new RelayCommand<int>(ExecuteDeleteEntry);

            LoadUserTimeEntries();
        }

        private async void LoadUserProjects()
        {
            if (UserSession.CurrentUser == null) return;

            var projects = await _projectsService.LoadUserProjectsAsync(UserSession.CurrentUser.UserId);
            UserProjects = new ObservableCollection<Project>(projects);

            // Auto-select the project if only one is available
            SelectedProject = UserProjects.Count == 1 ? UserProjects.First() : null;
        }

        private async void LoadUserTimeEntries()
        {
            if (UserSession.CurrentUser == null) return;

            var entries = await _timeEntryService.LoadTimeEntriesByUserIdAsync(UserSession.CurrentUser.UserId, CurrentDate);

            TimeEntries = new ObservableCollection<TimeEntry>(entries);
        }


        private bool HasExistingEntryForDate(DateTime date)
        {
            return TimeEntries.Any(entry => entry.Date.Date == date.Date);
        }

        private bool IsDateValid(DateTime date)
        {
            return date.Date <= DateTime.Today;
        }

        private async void ExecuteAddTimeEntry(object obj)
        {
            try
            {
                // Check if the selected date is in the future
                if (!IsDateValid(CurrentDate))
                {
                    MessageBox.Show("Sie können keine Einträge für zukünftige Tage erstellen.",
                        "Ungültiges Datum",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                if (SelectedProject ==  null)
                {
                    MessageBox.Show("Projekt nicht ausgewählt", "Projekt nicht ausgewählt",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                var entry = new TimeEntry
                {
                    Date = CurrentDate,
                    StartTime = IsNotVacation? TimeSpan.Parse(StartTime) : TimeSpan.Parse("08:00"),
                    EndTime = IsNotVacation? TimeSpan.Parse(EndTime) : TimeSpan.Parse("16:00"),
                    BreakDuration = IsNotVacation? int.Parse(BreakDuration) : 60,
                    Status = SelectedStatus.ToString(),
                    Comments = Comments, // Bemerkungen hinzufügen
                    UserId = UserSession.CurrentUser.UserId,
                    ProjectId = SelectedProject.ProjectId
                };

                var res = _timeEntryService.SaveTimeEntryAsync(entry);
                if (res != null && res.Result)
                {
                    INotificationService notificationService = new NotificationService();
                    var notification = new Notification
                    {
                        NotificationType = "TimeEntryAdded",
                        Message = $"Neuer Zeiteintrag am {entry.Date.ToShortDateString()} für Projekt '{SelectedProject.Name}' hinzugefügt.",
                        UserId = UserSession.CurrentUser.UserId,
                        ProjectId = SelectedProject.ProjectId,
                        IsRead = false,
                        CreatedAt = DateTime.Now
                    };
                    await notificationService.AddNotificationAsync(notification);
                }
                
                LoadUserTimeEntries();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fehler beim Speichern: {ex.Message}");
            }
        }

        private bool CanExecuteAddTimeEntry(object obj)
        {
            bool res = false;
            if (IsNotVacation)
            {
                res = !string.IsNullOrWhiteSpace(SelectedStatus.ToString()) &&
                       !string.IsNullOrWhiteSpace(StartTime) &&
                       !string.IsNullOrWhiteSpace(EndTime) &&
                       SelectedProject != null &&
                       IsDateValid(CurrentDate);
            }
            else
            {
                res = !string.IsNullOrWhiteSpace(SelectedStatus.ToString()) &&
                    SelectedProject != null &&
                    IsDateValid(CurrentDate);
            }

            return res;
        }

        public double TotalPresentHours
        {
            get => _monthlyEntries
                .Where(e => e.Status == UserStatus.Active.ToString())
                .Sum(e => e.WorkingHours);
        }

        public double TotalHomeOfficeHours
        {
            get => _monthlyEntries
                .Where(e => e.Status == UserStatus.Homeoffice.ToString())
                .Sum(e => e.WorkingHours);
        }

        public double TotalSickHours
        {
            get => _monthlyEntries
                .Where(e => e.Status == UserStatus.Sick.ToString())
                .Sum(e => e.WorkingHours);
        }

        public double TotalVacationHours
        {
            get => _monthlyEntries
                .Where(e => e.Status == UserStatus.Vacation.ToString())
                .Sum(e => e.WorkingHours);
        }

        private void ExecuteDeleteEntry(int id)
        {
            if (MessageBox.Show("Eintrag wirklich löschen?", "Löschen",
                MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                _databaseService.DeleteTimeEntry(id);
                LoadUserTimeEntries();
            }
        }

        private void ClearInputs()
        {
            StartTime = string.Empty;
            EndTime = string.Empty;
            BreakDuration = "0";
            if (Enum.TryParse(UserSession.CurrentUser.Status, out UserStatus parsedStatus) && Enum.IsDefined(typeof(UserStatus), parsedStatus))
            {
                SelectedStatus = parsedStatus;
            }
            else
            {
                SelectedStatus = UserStatus.Active; // Default value if parsing fails
            }
            SelectedProject = null; // Ausgewähltes Projekt zurücksetzen
            Comments = string.Empty; // Bemerkungen zurücksetzen
        }


    }
}