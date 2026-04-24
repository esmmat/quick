using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using QuickZeit.Core.Models;
using QuickZeit.Core.Services;
using QuickZeit.User.Views;
using UserModel = QuickZeit.Core.Models.User;
using QuickZeit.Core.ViewModels;
using QuickZeit.Core.Enums;
using System.Collections.ObjectModel;
using Newtonsoft.Json;
using System.Linq;

namespace QuickZeit.User.ViewModels
{
    public class ProfileSettingsViewModel : ViewModelBase
    {
        private readonly ProfileSettingsView _view;
        private readonly UserService _userService;
        private readonly AuthService _authService;
        private readonly TimeEntryService _timeEntryService;
        private UserModel _currentUser;
        private string _name;
        private string _position;
        private string _selectedAvatar;
        private string _validationMessage;
        private bool _isPasswordChangeValid;
        private SolidColorBrush _validationMessageColor;
        private Visibility _validationMessageVisibility;
        private List<bool> _isAvatarSelected;

        private UserSettings _userSettings;
        public UserSettings UserSettings
        {
            get => _userSettings;
            set => SetProperty(ref _userSettings, value);
        }

        private double _weeklyHours;
        public double WeeklyHours
        {
            get => _weeklyHours;
            set => SetProperty(ref _weeklyHours, value);
        }

        private double _dailyHours;
        public double DailyHours
        {
            get => _dailyHours;
            set => SetProperty(ref _dailyHours, value);
        }

        private int _vacationDays;
        public int VacationDays
        {
            get => _vacationDays;
            set => SetProperty(ref _vacationDays, value);
        }

        private int _totalVacationDays;
        public int TotalVacationDays
        {
            get => _totalVacationDays;
            set => SetProperty(ref _totalVacationDays, value);
        }

        private int _usedVacationDays;
        public int UsedVacationDays
        {
            get => _usedVacationDays;
            set => SetProperty(ref _usedVacationDays, value);
        }

        private int _availableVacationDays;
        public int AvailableVacationDays
        {
            get => _availableVacationDays;
            set => SetProperty(ref _availableVacationDays, value);
        }

        private int _restVacationDays;
        public int RestVacationDays
        {
            get => _restVacationDays;
            set => SetProperty(ref _restVacationDays, value);
        }

        private ObservableCollection<WorkDayItem> _workingDays;
        public ObservableCollection<WorkDayItem> WorkingDays
        {
            get => _workingDays;
            set => SetProperty(ref _workingDays, value);
        }

        public ProfileSettingsViewModel(ProfileSettingsView view)
        {
            _view = view;
            _userService = new UserService();
            _authService = new AuthService();
            _timeEntryService = new TimeEntryService();
            _currentUser = UserSession.CurrentUser;

            // Initialisiere mit aktuellen Benutzerdaten
            _name = _currentUser.Name;
            _position = _currentUser.Position;

            // Initialize avatar selection states
            _isAvatarSelected = new List<bool> { false, false, false, false, false, false };

            // Setze den aktuell ausgewÃ¤hlten Avatar
            for (int i = 0; i < _isAvatarSelected.Count; i++)
            {
                _isAvatarSelected[i] = _selectedAvatar == $"ava{i + 1}.png";
            }

            // Initialisiere Befehle
            SelectAvatarCommand = new RelayCommand<string>(param => OnSelectAvatar(param));
            SaveChangesCommand = new RelayCommand(_ => OnSaveChanges(), _ => CanSaveChanges());

            // Initialisiere Validierungszustand
            ValidationMessageVisibility = Visibility.Collapsed;
            _validationMessageColor = new SolidColorBrush(Colors.Red);
            _isPasswordChangeValid = true;

            WorkingDays = new ObservableCollection<WorkDayItem>
            {
                new WorkDayItem { DayName = "Mo", IsSelected = false },
                new WorkDayItem { DayName = "Di", IsSelected = false },
                new WorkDayItem { DayName = "Mi", IsSelected = false },
                new WorkDayItem { DayName = "Do", IsSelected = false },
                new WorkDayItem { DayName = "Fr", IsSelected = false },
                new WorkDayItem { DayName = "Sa", IsSelected = false },
                new WorkDayItem { DayName = "So", IsSelected = false }
            };

            LoadAndSetUserSettings();
        }

        private async void LoadAndSetUserSettings()
        {
            if (_currentUser == null) return;

            UserSettings = await _userService.LoadUserSettingsAsync(_currentUser.UserId);

            if (UserSettings != null)
            {
                WeeklyHours = UserSettings.WeeklyWorkingHours;
                DailyHours = UserSettings.DailyWorkingHours;
                VacationDays = UserSettings.AnnualVacationDays;
                RestVacationDays = UserSettings.RemainingVacationDays;
                _selectedAvatar = UserSettings.AvatarName;

                // Parse the WorkingDays JSON string into a list of day names.
                try
                {
                    var days = JsonConvert.DeserializeObject<List<string>>(UserSettings.WorkingDays);
                    // For each available day, set IsSelected if it exists in the saved list.
                    foreach (var workDay in WorkingDays)
                    {
                        workDay.IsSelected = days != null && days.Contains(workDay.DayName);
                    }
                }
                catch
                {
                    // keep default selection (all false)
                }
            }
            else
            {
                // Set default values if no settings are found
                WeeklyHours = 40.0;
                DailyHours = 8.0;
                VacationDays = 20;
                RestVacationDays = 0;
            }

            TotalVacationDays = VacationDays + RestVacationDays;
            UsedVacationDays = await _timeEntryService.GetVacationCountForCurrentYearAsync(UserSession.CurrentUser.UserId);
            AvailableVacationDays = TotalVacationDays - UsedVacationDays;
        }


        // Eigenschaften
        public string Name
        {
            get => _name;
            set
            {
                if (_name != value)
                {
                    _name = value;
                    OnPropertyChanged();
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        public string Position
        {
            get => _position;
            set
            {
                if (_position != value)
                {
                    _position = value;
                    OnPropertyChanged();
                }
            }
        }

        public string CurrentAvatarPath => $"/Resources/Avatar/{_selectedAvatar}";

        public List<bool> IsAvatarSelected
        {
            get => _isAvatarSelected;
            set
            {
                if (_isAvatarSelected != value)
                {
                    _isAvatarSelected = value;
                    OnPropertyChanged();
                }
            }
        }

        public string ValidationMessage
        {
            get => _validationMessage;
            set
            {
                if (_validationMessage != value)
                {
                    _validationMessage = value;
                    OnPropertyChanged();
                }
            }
        }

        public SolidColorBrush ValidationMessageColor
        {
            get => _validationMessageColor;
            set
            {
                if (_validationMessageColor != value)
                {
                    _validationMessageColor = value;
                    OnPropertyChanged();
                }
            }
        }

        public Visibility ValidationMessageVisibility
        {
            get => _validationMessageVisibility;
            set
            {
                if (_validationMessageVisibility != value)
                {
                    _validationMessageVisibility = value;
                    OnPropertyChanged();
                }
            }
        }

        // Befehle
        public ICommand SelectAvatarCommand { get; }
        public ICommand SaveChangesCommand { get; }

        // Methoden
        private void OnSelectAvatar(string avatarName)
        {
            _selectedAvatar = avatarName;
            OnPropertyChanged(nameof(CurrentAvatarPath));

            // Aktualisiere die Auswahlliste
            int index = int.Parse(avatarName.Replace("ava", "").Replace(".png", "")) - 1;
            for (int i = 0; i < _isAvatarSelected.Count; i++)
            {
                _isAvatarSelected[i] = (i == index);
            }
            OnPropertyChanged(nameof(IsAvatarSelected));

            // Invalidiere Command, um zu prÃ¼fen, ob Ã„nderungen gespeichert werden kÃ¶nnen
            CommandManager.InvalidateRequerySuggested();
        }

        private bool CanSaveChanges()
        {
            // Lade aktuellen Avatar zum Vergleich
            string currentAvatar = UserSettings.AvatarName;

            // ÃœberprÃ¼ft, ob Ã„nderungen vorgenommen wurden und ob die PasswortÃ¤nderung gÃ¼ltig ist
            bool hasChanges = _name != _currentUser.Name ||
                             _position != _currentUser.Position ||
                             _selectedAvatar != currentAvatar ||
                             WeeklyHours != UserSettings.WeeklyWorkingHours ||
                             DailyHours != UserSettings.DailyWorkingHours ||
                             VacationDays != UserSettings.AnnualVacationDays ||
                             RestVacationDays != UserSettings.RemainingVacationDays ||
                             WorkingDaysHasChanged();

            // ÃœberprÃ¼fe auch, ob Passwortfelder ausgefÃ¼llt sind
            bool passwordChangeAttempted = !string.IsNullOrEmpty(_view.GetCurrentPassword()) &&
                                          !string.IsNullOrEmpty(_view.GetNewPassword()) &&
                                          !string.IsNullOrEmpty(_view.GetConfirmPassword());

            // Wenn eine PasswortÃ¤nderung versucht wird, muss sie gÃ¼ltig sein
            return hasChanges || passwordChangeAttempted;
        }

        // Helper to check if working days selection has changed
        private bool WorkingDaysHasChanged()
        {
            var savedDays = new List<string>();
            try
            {
                savedDays = JsonConvert.DeserializeObject<List<string>>(UserSettings.WorkingDays) ?? new List<string>();
            }
            catch { }

            var currentSelectedDays = new List<string>();
            foreach (var day in WorkingDays)
            {
                if (day.IsSelected)
                    currentSelectedDays.Add(day.DayName);
            }
            return !(savedDays.Count == currentSelectedDays.Count && !savedDays.Except(currentSelectedDays).Any());
        }

        private void OnSaveChanges()
        {
            try
            {
                bool hasProfileChanges = _name != _currentUser.Name ||
                             _position != _currentUser.Position;

                string currentAvatar = UserSettings.AvatarName;
                bool hasUserSettingChanges = _selectedAvatar != currentAvatar ||
                                            WeeklyHours != UserSettings.WeeklyWorkingHours ||
                                            DailyHours != UserSettings.DailyWorkingHours ||
                                            VacationDays != UserSettings.AnnualVacationDays ||
                                            RestVacationDays != UserSettings.RemainingVacationDays ||
                                            WorkingDaysHasChanged();

                // Aktualisiere Benutzerdaten in der Datenbank
                bool profileUpdated = hasProfileChanges && (_userService.UpdateUserProfileAsync(_currentUser.UserId, _name, _position)).Result;

                // Avatar speichern
                UserSettings.AvatarName = _selectedAvatar;
                UserSettings.WeeklyWorkingHours = WeeklyHours;
                UserSettings.DailyWorkingHours = DailyHours;
                UserSettings.AnnualVacationDays = VacationDays;
                UserSettings.RemainingVacationDays = RestVacationDays;

                // Serialize selected working days into JSON
                var selectedDays = new List<string>();
                foreach (var day in WorkingDays)
                {
                    if (day.IsSelected)
                        selectedDays.Add(day.DayName);
                }
                UserSettings.WorkingDays = JsonConvert.SerializeObject(selectedDays);

                bool userSettingsUpdated = hasUserSettingChanges && (_userService.UpdateUserSettingsAsync(UserSettings)).Result;

                if ((hasProfileChanges && !profileUpdated) || (hasUserSettingChanges && !userSettingsUpdated))
                {
                    ShowValidationMessage("Fehler beim Aktualisieren des Profils.", Colors.Red);
                    return;
                }

                bool passwordChangeAttempted = !string.IsNullOrEmpty(_view.GetCurrentPassword()) &&
                                          !string.IsNullOrEmpty(_view.GetNewPassword()) &&
                                          !string.IsNullOrEmpty(_view.GetConfirmPassword());

                if (passwordChangeAttempted) 
                {
                    // Passwort aktualisieren, wenn neue PasswÃ¶rter eingegeben wurden
                    string currentPassword = _view.GetCurrentPassword();
                    string newPassword = _view.GetNewPassword();
                    string confirmPassword = _view.GetConfirmPassword();

                    if (!string.IsNullOrEmpty(newPassword))
                    {
                        // ÃœberprÃ¼fe aktuelles Passwort und aktualisiere Passwort
                        if ((_userService.ChangePasswordAsync(_currentUser.UserId, currentPassword, newPassword)).Result)
                        {
                            ShowValidationMessage("Passwort erfolgreich aktualisiert.", Colors.Green);
                        }
                        else
                        {
                            ShowValidationMessage("Fehler beim Aktualisieren des Passworts. ÃœberprÃ¼fen Sie Ihr aktuelles Passwort.", Colors.Red);
                            return;
                        }
                    }
                }

                // Aktualisiere lokalen Benutzer und UI
                _currentUser.Name = _name;
                _currentUser.Position = _position;

                UserSession.Login(_currentUser);

                ShowValidationMessage("Profileinstellungen erfolgreich aktualisiert.", Colors.Green);
                _view.ClearPasswords();
            }
            catch (Exception ex)
            {
                ShowValidationMessage($"Fehler: {ex.Message}", Colors.Red);
            }
        }

        public void ValidatePasswords()
        {
            string currentPassword = _view.GetCurrentPassword();
            string newPassword = _view.GetNewPassword();
            string confirmPassword = _view.GetConfirmPassword();

            // Wenn alle leer sind, ist keine PasswortÃ¤nderung beabsichtigt
            if (string.IsNullOrEmpty(currentPassword) && string.IsNullOrEmpty(newPassword) &&
                string.IsNullOrEmpty(confirmPassword))
            {
                _isPasswordChangeValid = true;
                ValidationMessageVisibility = Visibility.Collapsed;
                CommandManager.InvalidateRequerySuggested();
                return;
            }

            // Wenn eines der Felder ausgefÃ¼llt ist, mÃ¼ssen alle ausgefÃ¼llt sein
            if (string.IsNullOrEmpty(currentPassword) || string.IsNullOrEmpty(newPassword) ||
                string.IsNullOrEmpty(confirmPassword))
            {
                _isPasswordChangeValid = false;
                ShowValidationMessage("FÃ¼r eine PasswortÃ¤nderung mÃ¼ssen alle Passwortfelder ausgefÃ¼llt sein.", Colors.Red);
                CommandManager.InvalidateRequerySuggested();
                return;
            }

            // ÃœberprÃ¼fe, ob neue PasswÃ¶rter Ã¼bereinstimmen
            if (newPassword != confirmPassword)
            {
                _isPasswordChangeValid = false;
                ShowValidationMessage("Die neuen PasswÃ¶rter stimmen nicht Ã¼berein.", Colors.Red);
                CommandManager.InvalidateRequerySuggested();
                return;
            }

            // ÃœberprÃ¼fe Passwortanforderungen (z.B. MindestlÃ¤nge)
            if (newPassword.Length < 6)
            {
                _isPasswordChangeValid = false;
                ShowValidationMessage("Das neue Passwort muss mindestens 6 Zeichen lang sein.", Colors.Red);
                CommandManager.InvalidateRequerySuggested();
                return;
            }

            // Alles OK
            _isPasswordChangeValid = true;
            ValidationMessageVisibility = Visibility.Collapsed;
            CommandManager.InvalidateRequerySuggested();
        }

        private void ShowValidationMessage(string message, Color color)
        {
            ValidationMessage = message;
            ValidationMessageColor = new SolidColorBrush(color);
            ValidationMessageVisibility = Visibility.Visible;
        }

        // INotifyPropertyChanged Implementation
        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }

    public class WorkDayItem : ViewModelBase
    {
        public string DayName { get; set; }
        private bool _isSelected;
        public bool IsSelected
        {
            get => _isSelected;
            set => SetProperty(ref _isSelected, value);
        }
    }
}
