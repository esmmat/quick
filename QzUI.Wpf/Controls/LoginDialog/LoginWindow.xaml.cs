using System;
using System.Windows;

namespace QzUI.LoginDialog
{
    /// <summary>
    /// Interaction logic for LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        private bool _isDialog;

        public bool IsDialog
        {
            get { return this._isDialog; }
        }

        public LoginWindow(LoginWindowViewModel dataContext)
        {
            InitializeComponent();
            this.DataContext = dataContext;

            LoginWindowViewModel loginWindowViewModel = dataContext;
            if (loginWindowViewModel != null)
            {
                loginWindowViewModel.RequestClose += this.ViewModel_RequestClose;
            }
        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);
            this._isDialog = this.ShowActivated;
        }

        private void ViewModel_RequestClose(object sender, bool? dialogResult)
        {
            LoginWindowViewModel vm = this.DataContext as LoginWindowViewModel;
            if (vm != null)
            {
                vm.RequestClose -= this.ViewModel_RequestClose;
            }

            if (this._isDialog)
            {
                this.DialogResult = dialogResult;
            }

            this.Close();
        }
    }
}
