using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using QuickZeit.Core.Enums;
using QuickZeit.Core.Models;
using QuickZeit.Core.Services;
using QuickZeit.Core.ViewModels;

namespace QuickZeit.Admin.ViewModels
{
    public class ReportExportViewModel : ViewModelBase
    {
        private readonly ITimeEntryService _timeEntryService;
        private readonly IProjectsService _projectsService;
        private readonly IUserService _userService;
        private readonly IExportService _exportService;
        private int _currentUserId = UserSession.CurrentUser?.UserId ?? 0;

        private DateTime _startDate;
        public DateTime StartDate
        {
            get => _startDate;
            set
            {
                if (SetProperty(ref _startDate, value) && SelectedDateRange == DateRange.Custom)
                {
                    LoadReportData(null);
                }
            }
        }

        private DateTime _endDate;
        public DateTime EndDate
        {
            get => _endDate;
            set
            {
                if (SetProperty(ref _endDate, value) && SelectedDateRange == DateRange.Custom)
                {
                    LoadReportData(null);
                }
            }
        }

        private ObservableCollection<TimeEntry> _timeEntries = new ObservableCollection<TimeEntry>();
        public ObservableCollection<TimeEntry> TimeEntries
        {
            get => _timeEntries;
            set => SetProperty(ref _timeEntries, value);
        }

        private DateRange _selectedDateRange;
        public DateRange SelectedDateRange
        {
            get => _selectedDateRange;
            set
            {
                if (SetProperty(ref _selectedDateRange, value))
                {
                    SetDateRange();
                    OnPropertyChanged(nameof(IsCustomDateRange));
                    LoadReportData(null);
                }
            }
        }

        public ObservableCollection<DateRange> DateRanges { get; } = new ObservableCollection<DateRange>
        {
            DateRange.LastWeek, DateRange.LastMonth, DateRange.LastQuarter, DateRange.Custom
        };

        private Project _selectedProject;
        public Project SelectedProject
        {
            get => _selectedProject;
            set
            {
                if (SetProperty(ref _selectedProject, value))
                {
                    LoadReportData(null);
                }
            }
        }

        public ObservableCollection<Project> Projects { get; private set; } = new ObservableCollection<Project>();

        private User _selectedEmployee;
        public User SelectedEmployee
        {
            get => _selectedEmployee;
            set
            {
                if (SetProperty(ref _selectedEmployee, value))
                {
                    LoadReportData(null);
                }
            }
        }

        public ObservableCollection<User> Employees { get; private set; } = new ObservableCollection<User>();

        private ExportFormat _selectedExportFormat;
        public ExportFormat SelectedExportFormat
        {
            get => _selectedExportFormat;
            set => SetProperty(ref _selectedExportFormat, value);
        }

        public ObservableCollection<ExportFormat> ExportFormats { get; } = new ObservableCollection<ExportFormat>
        {
            ExportFormat.Excel
        };

        public bool IsCustomDateRange => SelectedDateRange == DateRange.Custom;

        public ICommand RefreshCommand { get; }
        public ICommand ExportCommand { get; }

        public ReportExportViewModel()
        {
            _timeEntryService = new TimeEntryService();
            _userService = new UserService();
            _projectsService = new ProjectsService();
            _exportService = new ExportService();

            StartDate = DateTime.Now.AddDays(-7);
            EndDate = DateTime.Now;

            SelectedDateRange = DateRange.LastWeek;
            SelectedExportFormat = ExportFormat.Excel;

            RefreshCommand = new RelayCommand(LoadReportData);
            ExportCommand = new RelayCommand(ExportReport);

            LoadReportData(null);
            LoadProjects();
            LoadEmployees();
        }

        private async void LoadReportData(object obj)
        {
            if (_currentUserId == 0) return;

            var entries = await _timeEntryService.LoadAllTimeEntriesByDateRangeAsync(StartDate, EndDate);

            if (SelectedProject?.ProjectId > 0)
            {
                entries = entries.Where(e => e.Project.ProjectId == SelectedProject.ProjectId).ToList();
            }

            if (SelectedEmployee?.UserId > 0)
            {
                entries = entries.Where(e => e.User.UserId == SelectedEmployee.UserId).ToList();
            }

            TimeEntries = new ObservableCollection<TimeEntry>(entries);
        }

        private void SetDateRange()
        {
            switch (SelectedDateRange)
            {
                case DateRange.LastWeek:
                    StartDate = DateTime.Now.AddDays(-7);
                    EndDate = DateTime.Now;
                    break;
                case DateRange.LastMonth:
                    StartDate = DateTime.Now.AddMonths(-1);
                    EndDate = DateTime.Now;
                    break;
                case DateRange.LastQuarter:
                    StartDate = DateTime.Now.AddMonths(-3);
                    EndDate = DateTime.Now;
                    break;
                case DateRange.Custom:
                    break;
            }
        }

        private async void LoadProjects()
        {
            var projects = await _projectsService.LoadAllProjectsAsync();

            // Add "All" selection
            Projects.Add(new Project { ProjectId = 0, Name = "All" });

            foreach (var project in projects)
            {
                Projects.Add(project);
            }

            SelectedProject = Projects.FirstOrDefault();
        }


        private async void LoadEmployees()
        {
            var users = await _userService.LoadUsersAsync();

            // Add "All" selection
            Employees.Add(new User { UserId = 0, Name = "All" });

            foreach (var user in users)
            {
                Employees.Add(user);
            }

            SelectedEmployee = Employees.FirstOrDefault();
        }

        private void ExportReport(object obj)
        {
            if (SelectedEmployee == null || SelectedEmployee.UserId == 0)
            {
                MessageBox.Show("Bitte wählen Sie einen Mitarbeiter aus, bevor Sie exportieren.", "Exportfehler", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (SelectedExportFormat == ExportFormat.Excel)
            {
                var saveFileDialog = new Microsoft.Win32.SaveFileDialog
                {
                    Filter = "Excel-Dateien|*.xlsx",
                    Title = "Excel-Bericht speichern",
                    FileName = $"Zeiterfassung_{SelectedEmployee.Name}.xlsx"
                };

                if (saveFileDialog.ShowDialog() == true)
                {
                    try
                    {
                        // Export to Excel
                        int? projectId = null;
                        if (SelectedProject?.ProjectId != 0) projectId = SelectedProject?.ProjectId;

                        _exportService.ExportToExcel(saveFileDialog.FileName, SelectedEmployee.UserId, projectId, true);
                        MessageBox.Show("Export erfolgreich abgeschlossen!", "Export", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Export fehlgeschlagen: {ex.Message}", "Exportfehler", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }
    }
}