using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using QuickZeit.Core.Enums;
using QuickZeit.Core.Models;
using QuickZeit.Core.Services;
using QuickZeit.Core.ViewModels;


namespace QuickZeit.User.ViewModels
{
    public class MonthlyOverviewViewModel : ViewModelBase
    {
        private readonly DatabaseService _databaseService;
        private readonly TimeEntryService _timeEntryService;
        private readonly UserService _userService;
        private readonly ExportService _exportService;
        private DateTime _currentDate = DateTime.Today;
        private ObservableCollection<TimeEntry> _allTimeEntries;
        private ObservableCollection<TimeEntry> _timeEntries;
        private DateTime? _selectedStartDate;
        private DateTime? _selectedEndDate;
        private double _overtimeBalance;
        private SolidColorBrush _overtimeColor;


        public DateTime CurrentDate
        {
            get => _currentDate;
            set
            {
                if (SetProperty(ref _currentDate, value))
                {
                    LoadTimeEntries();
                }
            }
        }

        public DateTime? SelectedStartDate
        {
            get => _selectedStartDate;
            set
            {
                if (SetProperty(ref _selectedStartDate, value))
                {
                    
                }
            }
        }

        public DateTime? SelectedEndDate
        {
            get => _selectedEndDate;
            set
            {
                if (SetProperty(ref _selectedEndDate, value))
                {
                    
                }
            }
        }

        public ObservableCollection<TimeEntry> TimeEntries
        {
            get => _timeEntries;
            private set => SetProperty(ref _timeEntries, value);
        }

        public double OvertimeBalance
        {
            get => _overtimeBalance;
            private set
            {
                if (SetProperty(ref _overtimeBalance, value))
                {
                    UpdateOvertimeColor();
                    OnPropertyChanged(nameof(OvertimeColor));
                }
            }
        }

        public SolidColorBrush OvertimeColor
        {
            get => _overtimeColor;
            private set => SetProperty(ref _overtimeColor, value);
        }

        // Berechnete Eigenschaften
        public double TotalWorkingHours => TimeEntries?.Where(s => s.Status != UserStatus.Vacation.ToString() && s.Status != UserStatus.Sick.ToString())?.Sum(e => e.WorkingHours) ?? 0;
        public int WorkingDays => TimeEntries?.Where(s => s.Status != UserStatus.Vacation.ToString() && s.Status != UserStatus.Sick.ToString())?.Count() ?? 0;

        // Überarbeitete Überstunden-Berechnung
        public double OvertimeHours
        {
            get
            {
                var userSettings = _userService.LoadUserSettingsAsync(UserSession.CurrentUser.UserId);
                double standardHoursPerDay = userSettings.Result.DailyWorkingHours;
                double totalOvertime = 0;

                var entries = TimeEntries?.Where(s => s.Status != UserStatus.Vacation.ToString() && s.Status != UserStatus.Sick.ToString());

                if (entries == null) return 0;

                foreach (var entry in entries)
                {
                    double dailyDifference = entry.WorkingHours - standardHoursPerDay;
                    totalOvertime += dailyDifference; // Addiert positive und negative Differenzen
                }

                // Aktualisiert den Überstunden-Balance
                OvertimeBalance = totalOvertime;

                return totalOvertime;
            }
        }

        // Commands
        public ICommand RefreshCommand { get; }
        public ICommand ExportCommand { get; }
        public ICommand DeleteEntryCommand { get; }
        public ICommand ApplyDateFilterCommand { get; }

        public MonthlyOverviewViewModel(DatabaseService databaseService)
        {
            _databaseService = databaseService ?? throw new ArgumentNullException(nameof(databaseService));
            _exportService = new ExportService();
            _timeEntryService = new TimeEntryService();
            _userService = new UserService();

            _allTimeEntries = new ObservableCollection<TimeEntry>();
            _timeEntries = new ObservableCollection<TimeEntry>();



            // Initialisiere die Überstunden-Farbe
            _overtimeColor = new SolidColorBrush(Colors.Green);

            // Commands initialisieren
            RefreshCommand = new RelayCommand(_ =>
            {
                // Filter zurücksetzen
                SelectedStartDate = null;
                SelectedEndDate = null;

                // Aktuelles Datum auf heute setzen
                CurrentDate = DateTime.Today;

                // Daten neu laden
                LoadTimeEntries();
            });
            ExportCommand = new RelayCommand(ExecuteExport);
            DeleteEntryCommand = new RelayCommand<int>(ExecuteDeleteEntry);
            ApplyDateFilterCommand = new RelayCommand(ExecuteApplyDateFilter);

            // Initial laden
            LoadTimeEntries();
        }

        private void UpdateOvertimeColor()
        {
            OvertimeColor = OvertimeBalance >= 0
                ? new SolidColorBrush(Colors.Green)
                : new SolidColorBrush(Colors.Red);
        }

        private void LoadTimeEntries()
        {
            if ((SelectedStartDate != null && SelectedStartDate.HasValue) && (SelectedEndDate != null && SelectedEndDate.HasValue))
            {
                TimeEntries = new ObservableCollection<TimeEntry>((_timeEntryService.LoadTimeEntriesByDateRangeAsync(UserSession.CurrentUser.UserId, SelectedStartDate, SelectedEndDate)).Result);
            }
            else
            {
                TimeEntries = new ObservableCollection<TimeEntry>((_timeEntryService.LoadTimeEntriesByDateRangeAsync(UserSession.CurrentUser.UserId)).Result);
            }

            UpdateCalculatedProperties();
        }

        private void UpdateCalculatedProperties()
        {
            OnPropertyChanged(nameof(TotalWorkingHours));
            OnPropertyChanged(nameof(WorkingDays));
            OnPropertyChanged(nameof(OvertimeHours));
        }

        private void ExecuteExport(object obj)
        {
            try
            {
                if (!TimeEntries.Any())
                {
                    MessageBox.Show("Keine Daten zum Exportieren vorhanden.", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                var dialog = new Microsoft.Win32.SaveFileDialog
                {
                    Filter = "Excel Files|*.xlsx",
                    FileName = $"Zeiterfassung_{CurrentDate:yyyy-MM}"
                };

                if (dialog.ShowDialog() == true)
                {
                    _exportService.ExportToExcel(dialog.FileName);
                    MessageBox.Show("Export erfolgreich abgeschlossen!", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fehler beim Export: {ex.Message}", "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        private void ExecuteApplyDateFilter(object parameter)
        {
            // Aktualisiere beide DatePicker Bindings
            var elements = parameter as UIElementCollection;
            foreach (var element in elements)
            {
                if (element is DatePicker datePicker)
                {
                    BindingExpression binding = datePicker.GetBindingExpression(DatePicker.SelectedDateProperty);
                    binding.UpdateSource();
                }
            }

            // Führe dann die eigentliche Filterung durch
            LoadTimeEntries();
        }

        private async void ExecuteDeleteEntry(int id)
        {
            var result = MessageBox.Show(
                "Möchten Sie diesen Eintrag wirklich löschen?",
                "Eintrag löschen",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    if((_timeEntryService.DeleteTimeEntryAsync(id)).Result)
                    {
                        MessageBox.Show(
                            "Eintrag wurde erfolgreich gelöscht.",
                            "Information",
                            MessageBoxButton.OK,
                            MessageBoxImage.Information);

                        LoadTimeEntries();
                    }
                    else
                    {
                        MessageBox.Show(
                            "Eintrag konnte nicht gelöscht werden.",
                            "Fehler",
                            MessageBoxButton.OK,
                            MessageBoxImage.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"Fehler beim Löschen: {ex.Message}",
                        "Fehler",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                }
            }
        }
    }
}