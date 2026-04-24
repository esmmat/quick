using System;
using System.Windows;
using System.Windows.Threading;
using System.Collections.Generic;

namespace QuickZeit.User.Views
{
    public partial class AppSplashScreen : Window
    {
        public Action OnAdminLogin { get; set; }

        private DispatcherTimer progressTimer;
        private int currentProgress = 0;
        private int currentMessageIndex = 0;
        private List<string> loadingMessages = new List<string>
        {
            "Komponenten werden geladen...",
            "Datenbank wird initialisiert...",
            "Benutzereinstellungen werden geladen...",
            "Module werden vorbereitet...",
            "Anwendung wird gestartet..."
        };

        public AppSplashScreen()
        {
            InitializeComponent();

            // Start progress timer
            progressTimer = new DispatcherTimer();
            progressTimer.Interval = TimeSpan.FromMilliseconds(40);
            progressTimer.Tick += ProgressTimer_Tick;
            progressTimer.Start();
        }

        private void ProgressTimer_Tick(object sender, EventArgs e)
        {
            // Update progress
            currentProgress += 1;
            LoadingProgress.Value = currentProgress;

            // Update status message at specific milestones
            if (currentProgress == 20 && currentMessageIndex < loadingMessages.Count - 1)
            {
                currentMessageIndex++;
                StatusMessage.Text = loadingMessages[currentMessageIndex];
            }
            else if (currentProgress == 40 && currentMessageIndex < loadingMessages.Count - 1)
            {
                currentMessageIndex++;
                StatusMessage.Text = loadingMessages[currentMessageIndex];
            }
            else if (currentProgress == 65 && currentMessageIndex < loadingMessages.Count - 1)
            {
                currentMessageIndex++;
                StatusMessage.Text = loadingMessages[currentMessageIndex];
            }
            else if (currentProgress == 85 && currentMessageIndex < loadingMessages.Count - 1)
            {
                currentMessageIndex++;
                StatusMessage.Text = loadingMessages[currentMessageIndex];
            }

            // When progress is complete
            if (currentProgress >= 100)
            {
                progressTimer.Stop();
                ShowLoginWindow();
            }
        }

        private void ShowLoginWindow()
        {
            var loginWindow = new LoginWindow();
            loginWindow.SetContent(new LoginView(OnAdminLogin));

            // Show the login window
            loginWindow.Show();

            // Update Application.Current.MainWindow before closing splash
            Application.Current.MainWindow = loginWindow;

            // Close splash screen
            this.Close();
        }
    }
}