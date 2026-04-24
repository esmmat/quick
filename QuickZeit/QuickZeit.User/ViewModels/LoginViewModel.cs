using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using QuickZeit.Core.Services;
using QuickZeit.Core.ViewModels;
using QuickZeit.User.Views;

namespace QuickZeit.User.ViewModels
{
    public class LoginViewModel : ViewModelBase
    {
        private readonly AuthService _authService;
        private string _username;
        private string _errorMessage;

        public string Username
        {
            get => _username;
            set => SetProperty(ref _username, value);
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        public ICommand LoginCommand { get; }
        public ICommand ShowRegisterCommand { get; }
        public ICommand ShowForgotPasswordCommand { get; }

        public Action OnAdminLogin { get; set; }

        public LoginViewModel()
        {
            _authService = new AuthService();
            LoginCommand = new RelayCommand(ExecuteLogin);
            ShowRegisterCommand = new RelayCommand(ExecuteShowRegister);
            ShowForgotPasswordCommand = new RelayCommand(ExecuteShowForgotPassword);
        }

        // ---------------------------------------------------------------
        // DEBUG LOGIN — hardcoded users, no database lookup
        // admin  / admin123  → role: admin
        // user   / user123   → role: employee
        // Remove or disable this block before production.
        // ---------------------------------------------------------------
        private static readonly (string Username, string Password, string Role, string Name)[] DebugUsers =
        {
            ("admin", "admin123", "admin",    "Admin User"),
            ("user",  "user123",  "employee", "Test User"),
        };

        private QuickZeit.Core.Models.User TryDebugLogin(string username, string password)
        {
            foreach (var entry in DebugUsers)
            {
                if (entry.Username == username && entry.Password == password)
                {
                    return new QuickZeit.Core.Models.User
                    {
                        UserId   = 1,
                        Name     = entry.Name,
                        Email    = username + "@debug.local",
                        Role     = entry.Role,
                        Status   = "Active",
                        Position = "Debug"
                    };
                }
            }
            return null;
        }
        // ---------------------------------------------------------------

        private async void ExecuteLogin(object parameter)
        {
            // PasswordBox als Parameter erhalten
            var passwordBox = parameter as System.Windows.Controls.PasswordBox;
            if (passwordBox == null)
            {
                ErrorMessage = "Interner Fehler: PasswordBox konnte nicht gefunden werden.";
                return;
            }

            string password = passwordBox.Password;
            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(password))
            {
                ErrorMessage = "Bitte E-Mail und Passwort eingeben.";
                return;
            }

            // Check debug credentials first — skips database entirely
            var user = TryDebugLogin(Username, password);

            // Fallback: authenticate via database
            if (user == null)
            {
                try
                {
                    user = await _authService.AuthenticateAsync(Username, password);
                }
                catch (Exception)
                {
                    ErrorMessage = "Datenbankfehler. Bitte Debug-Zugangsdaten verwenden: admin / admin123";
                    return;
                }
            }

            if (user != null)
            {
                // Save user information (for session)
                UserSession.Login(user);

                // Switch to loading view
                var loginWindow = Application.Current.MainWindow as LoginWindow;
                if (loginWindow != null)
                {
                    if (user.Role == "employee")
                    {
                        // Show loading screen
                        loginWindow.MainContent.Content = new LoadingView();

                        // Wait for 3 seconds to display loading screen
                        await Task.Delay(3000);

                        // Open main window and close login window
                        var mainWindow = new MainWindow(OnAdminLogin);
                        mainWindow.Show();

                        // Close the current window (LoginWindow)
                        Application.Current.MainWindow = mainWindow;
                        loginWindow.Close();
                    }
                    else if (user.Role == "admin")
                    {
                        OnAdminLogin?.Invoke();
                        loginWindow.Close();
                    }
                }
            }
            else
            {
                ErrorMessage = "Ungültige E-Mail oder Passwort.";
            }
        }

        private void ExecuteShowRegister(object parameter)
        {
            // Use the ContentControl in LoginWindow
            var loginWindow = Application.Current.MainWindow as LoginWindow;
            if (loginWindow != null)
            {
                loginWindow.MainContent.Content = new RegisterView();
            }
        }

        private void ExecuteShowForgotPassword(object parameter)
        {
            // Use the ContentControl in LoginWindow
            var loginWindow = Application.Current.MainWindow as LoginWindow;
            if (loginWindow != null)
            {
                loginWindow.MainContent.Content = new ForgotPasswordView();
            }
        }
    }
}