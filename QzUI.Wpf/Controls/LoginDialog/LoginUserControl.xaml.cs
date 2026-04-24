using System.Windows;
using System.Windows.Controls;

namespace QzUI.LoginDialog
{
    /// <summary>
    /// Interaction logic for LoginUserControl.xaml
    /// </summary>
    public partial class LoginUserControl : UserControl
    {
        public LoginUserControl()
        {
            InitializeComponent();
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            LoginWindowViewModel vm = this.DataContext as LoginWindowViewModel;
            if (vm != null)
            {
                vm.EnteredPassword = this.PasswordBox.SecurePassword;
            }
        }
    }
}
