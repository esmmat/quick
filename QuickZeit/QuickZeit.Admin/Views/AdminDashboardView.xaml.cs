using QuickZeit.Admin.ViewModels;

namespace QuickZeit.Admin.Views
{
    public partial class AdminDashboardView : System.Windows.Window
    {
        public AdminDashboardView()
        {
            InitializeComponent();
            var vm = new AdminDashboardViewModel();
            vm.RequestClose = () => this.Close();
            this.DataContext = vm;
        }
    }
}
