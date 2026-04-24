using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Security;
using System.Threading.Tasks;
using System.Windows.Input;
using QzUI.Common;

namespace QzUI.LoginDialog
{
    public enum LoginAttemptResult
    {
        None,
        LoginSucceeded,
        LoginFailed,
        Cancelled
    }

    public class DesignTime_LoginWindowViewModel : LoginWindowViewModel
    {
        public DesignTime_LoginWindowViewModel()
        {
            this.WindowTitle = "Login to Your Account";
            this.IsLogoProvided = false;
            this.EnteredUserName = "testuser";
            this.DefaultServerId = "1";

            this.AvailableServers = new ObservableCollection<LoginWindowServerViewModel>
            {
                new LoginWindowServerViewModel
                {
                    ServerId = "1",
                    Name = "Server A",
                    Description = "Primary Production Server",
                    ConnectionAddress = "prod-server-a.example.com",
                    IpOrHostname = "192.168.1.10",
                    IsLoginRequired = true,
                    IsDomainRequired = true,
                    AvailableDomains = new ObservableCollection<string> { "Domain X", "Domain Y" },
                    SelectedDomainID = "Domain X"
                },
                new LoginWindowServerViewModel
                {
                    ServerId = "2",
                    Name = "Server B",
                    Description = "Secondary Backup Server",
                    ConnectionAddress = "backup-server-b.example.com",
                    IpOrHostname = "192.168.1.20",
                    IsLoginRequired = true,
                    IsDomainRequired = false,
                    AvailableDomains = new ObservableCollection<string>(),
                    SelectedDomainID = null
                }
            };

            this.SelectedServer = this.AvailableServers.First();
        }
    }

    public class LoginWindowViewModel : ViewModelBase
    {
        public LoginWindowViewModel()
        {
            this._loginCommand = new RelayCommand(this.ExecuteLogin, this.CanExecuteLogin);
            this._cancelCommand = new RelayCommand(this.ExecuteCancel);
        }

        public delegate Task<(bool Success, string ErrorMessage)> LoginCallback(LoginWindowViewModel viewModel);

        public event EventHandler<bool?> RequestClose;

        private LoginCallback _loginCallback;
        public LoginCallback LoginCallbackProperty
        {
            get { return this._loginCallback; }
            set { this.SetProperty(ref this._loginCallback, value); }
        }

        private LoginAttemptResult _loginAttemptResult = LoginAttemptResult.None;
        public LoginAttemptResult LoginAttemptResult
        {
            get { return this._loginAttemptResult; }
            set { this.SetProperty(ref this._loginAttemptResult, value); }
        }

        private bool _displayErrorMessage;
        public bool DisplayErrorMessage
        {
            get { return this._displayErrorMessage; }
            set { this.SetProperty(ref this._displayErrorMessage, value); }
        }

        private string _errorMessage = string.Empty;
        public string ErrorMessage
        {
            get { return this._errorMessage; }
            set { this.SetProperty(ref this._errorMessage, value); }
        }

        private bool _isLoginInProgress;
        public bool IsLoginInProgress
        {
            get { return this._isLoginInProgress; }
            set
            {
                if (this.SetProperty(ref this._isLoginInProgress, value))
                {
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        private double _windowWidth;
        public double WindowWidth
        {
            get { return this._windowWidth; }
            set { this.SetProperty(ref this._windowWidth, value); }
        }

        private ObservableCollection<LoginWindowServerViewModel> _availableServers = new ObservableCollection<LoginWindowServerViewModel>();
        public ObservableCollection<LoginWindowServerViewModel> AvailableServers
        {
            get { return this._availableServers; }
            set { this.SetProperty(ref this._availableServers, value); }
        }

        private string _defaultServerId;
        public string DefaultServerId
        {
            get { return this._defaultServerId; }
            set { this.SetProperty(ref this._defaultServerId, value); }
        }

        private string _enteredUserName;
        public string EnteredUserName
        {
            get { return this._enteredUserName; }
            set { this.SetProperty(ref this._enteredUserName, value); }
        }

        private SecureString _enteredPassword;
        public SecureString EnteredPassword
        {
            get { return this._enteredPassword; }
            set { this.SetProperty(ref this._enteredPassword, value); }
        }

        private LoginWindowServerViewModel _selectedServer;
        public LoginWindowServerViewModel SelectedServer
        {
            get { return this._selectedServer; }
            set { this.SetProperty(ref this._selectedServer, value); }
        }

        private string _windowTitle;
        public string WindowTitle
        {
            get { return this._windowTitle; }
            set { this.SetProperty(ref this._windowTitle, value); }
        }

        private string _logoPath;
        public string LogoPath
        {
            get { return this._logoPath; }
            set { this.SetProperty(ref this._logoPath, value); }
        }

        private bool _isLogoProvided;
        public bool IsLogoProvided
        {
            get { return this._isLogoProvided; }
            set { this.SetProperty(ref this._isLogoProvided, value); }
        }

        private ICommand _loginCommand;
        public ICommand LoginCommand
        {
            get { return this._loginCommand; }
        }

        private ICommand _cancelCommand;
        public ICommand CancelCommand
        {
            get { return this._cancelCommand; }
            set { this.SetProperty(ref this._cancelCommand, value); }
        }

        private bool CanExecuteLogin()
        {
            return !this.IsLoginInProgress;
        }

        private async void ExecuteLogin()
        {
            if (this.IsLoginInProgress)
            {
                return;
            }

            this.IsLoginInProgress = true;

            try
            {
                this.ErrorMessage = string.Empty;
                this.DisplayErrorMessage = false;

                if (this._loginCallback == null)
                {
                    this.LoginAttemptResult = LoginAttemptResult.LoginSucceeded;
                    this.OnRequestClose(true);
                    return;
                }

                (bool success, string error) = await this._loginCallback(this);

                if (!success)
                {
                    this.ErrorMessage = error;
                    this.DisplayErrorMessage = true;
                    this.LoginAttemptResult = LoginAttemptResult.LoginFailed;
                    return;
                }

                this.LoginAttemptResult = LoginAttemptResult.LoginSucceeded;
                this.OnRequestClose(true);
            }
            finally
            {
                this.IsLoginInProgress = false;
            }
        }

        private void ExecuteCancel()
        {
            this.LoginAttemptResult = LoginAttemptResult.Cancelled;
            this.OnRequestClose(false);
        }

        protected virtual void OnRequestClose(bool? dialogResult)
        {
            this.RequestClose?.Invoke(this, dialogResult);
        }
    }

    public class LoginWindowServerViewModel : ViewModelBase
    {
        private string _serverId;
        public string ServerId
        {
            get { return this._serverId; }
            set { this.SetProperty(ref this._serverId, value); }
        }

        private string _name;
        public string Name
        {
            get { return this._name; }
            set { this.SetProperty(ref this._name, value); }
        }

        private string _description;
        public string Description
        {
            get { return this._description; }
            set { this.SetProperty(ref this._description, value); }
        }

        private string _connectionAddress;
        public string ConnectionAddress
        {
            get { return this._connectionAddress; }
            set { this.SetProperty(ref this._connectionAddress, value); }
        }

        private string _ipOrHostname;
        public string IpOrHostname
        {
            get { return this._ipOrHostname; }
            set { this.SetProperty(ref this._ipOrHostname, value); }
        }

        private bool _isLoginRequired;
        public bool IsLoginRequired
        {
            get { return this._isLoginRequired; }
            set { this.SetProperty(ref this._isLoginRequired, value); }
        }

        private bool _isDomainRequired;
        public bool IsDomainRequired
        {
            get { return this._isDomainRequired; }
            set { this.SetProperty(ref this._isDomainRequired, value); }
        }

        private ObservableCollection<string> _availableDomains;
        public ObservableCollection<string> AvailableDomains
        {
            get { return this._availableDomains; }
            set { this.SetProperty(ref this._availableDomains, value); }
        }

        private string _selectedDomainID;
        public string SelectedDomainID
        {
            get { return this._selectedDomainID; }
            set { this.SetProperty(ref this._selectedDomainID, value); }
        }
    }
}
