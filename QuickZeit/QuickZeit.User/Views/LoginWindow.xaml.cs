using System.Windows;
using System.Windows.Input;
using QuickZeit.User.Views;

namespace QuickZeit.User.Views
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        public void SetContent(object content)
        {
            MainContent.Content = content;
        }

        // Ermöglicht das Verschieben des Fensters durch Ziehen des Titelbereichs
        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
            {
                this.DragMove();
            }
        }

        // Schließt das Fenster beim Klick auf den Schließen-Button
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        // Minimiert das Fenster beim Klick auf den Minimieren-Button
        private void MinimizeButton_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }
    }
}