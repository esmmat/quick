using System.Windows;
using System.Windows.Controls;
using QuickZeit.User.ViewModels;

namespace QuickZeit.User.Views
{
    public partial class ProfileSettingsView : UserControl
    {
        public ProfileSettingsView()
        {
            InitializeComponent();
            this.DataContext = new ProfileSettingsViewModel(this);
        }

        public string GetCurrentPassword()
        {
            return CurrentPasswordBox.Password;
        }

        public string GetNewPassword()
        {
            return NewPasswordBox.Password;
        }

        public string GetConfirmPassword()
        {
            return ConfirmPasswordBox.Password;
        }

        public void ClearPasswords()
        {
            CurrentPasswordBox.Password = string.Empty;
            NewPasswordBox.Password = string.Empty;
            ConfirmPasswordBox.Password = string.Empty;
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (this.DataContext != null)
            {
                ((ProfileSettingsViewModel)this.DataContext).ValidatePasswords();
            }
        }
    }
}