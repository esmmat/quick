using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using QuickZeit.Admin.ViewModels;

namespace QuickZeit.Admin.Views
{
    /// <summary>
    /// Interaction logic for SettingsView.xaml
    /// </summary>
    public partial class SettingsView : UserControl
    {
        public SettingsView()
        {
            InitializeComponent();

            // ViewModel als DataContext setzen
            DataContext = new SettingsViewModel();
        }

        // Leere Event-Handler, damit es keine Fehler gibt
        private void btnAddDepartment_Click(object sender, System.Windows.RoutedEventArgs e) { }
        private void btnEditDepartment_Click(object sender, System.Windows.RoutedEventArgs e) { }
        private void btnDeleteDepartment_Click(object sender, System.Windows.RoutedEventArgs e) { }
        private void btnAddProject_Click(object sender, System.Windows.RoutedEventArgs e) { }
        private void btnEditProject_Click(object sender, System.Windows.RoutedEventArgs e) { }
        private void btnDeleteProject_Click(object sender, System.Windows.RoutedEventArgs e) { }
        private void btnSaveSettings_Click(object sender, System.Windows.RoutedEventArgs e) { }
    }
}
