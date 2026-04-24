using SQLitePCL;
using System.Windows;
using QuickZeit.User.Views;

namespace QuickZeit.App
{
    public partial class App : Application
    {
        static App()
        {
            Batteries_V2.Init();
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
#if DEBUG
            // Skip login for testing — go straight to admin dashboard
            var debugUser = new QuickZeit.Core.Models.User
            {
                UserId = 1, Name = "Admin User", Email = "admin@debug.local",
                Role = "admin", Status = "Active", Position = "Administrator"
            };
            QuickZeit.Core.Services.UserSession.Login(debugUser);
            ShowAdminDashboard();
#else
            var splashScreen = new AppSplashScreen();
            splashScreen.OnAdminLogin = ShowAdminDashboard;
            this.MainWindow = splashScreen;
            splashScreen.Show();
#endif
        }

        public void ShowAdminDashboard()
        {
            var dashboard = new QuickZeit.Admin.Views.AdminDashboardView();
            dashboard.Closed += (s, a) =>
            {
                if (!QuickZeit.Core.Services.UserSession.IsLoggedIn)
                {
                    var loginWindow = new LoginWindow();
                    loginWindow.SetContent(new LoginView(ShowAdminDashboard));
                    Application.Current.MainWindow = loginWindow;
                    loginWindow.Show();
                }
            };
            dashboard.Show();
            Application.Current.MainWindow = dashboard;
        }
    }
}
