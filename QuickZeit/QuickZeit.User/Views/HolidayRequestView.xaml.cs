using System.Windows.Controls;
using QuickZeit.User.ViewModels;

namespace QuickZeit.User.Views
{
    public partial class HolidayRequestView : UserControl
    {
        public HolidayRequestView()
        {
            InitializeComponent();
            DataContext = new HolidayRequestViewModel();
        }
    }
}