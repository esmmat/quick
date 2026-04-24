using System;
using System.Windows;
using System.Windows.Input;
using QuickZeit.User.ViewModels;

namespace QuickZeit.User.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow(Action onAdminLogin = null)
        {
            InitializeComponent();
            DataContext = new MainViewModel(onAdminLogin);



        }



        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                DragMove();
            }
        }

        private void MinimizeButton_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        private void MaximizeButton_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

    }
}