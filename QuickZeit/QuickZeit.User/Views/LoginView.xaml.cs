using System;
using System.Windows.Controls;
using QuickZeit.User.ViewModels;

namespace QuickZeit.User.Views
{
    public partial class LoginView : UserControl
    {
        public LoginView(Action onAdminLogin = null)
        {
            InitializeComponent();
            DataContext = new LoginViewModel { OnAdminLogin = onAdminLogin };
        }
    }
}