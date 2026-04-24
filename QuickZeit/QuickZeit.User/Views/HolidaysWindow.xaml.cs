using System.Windows.Controls;
using QuickZeit.User.ViewModels;

namespace QuickZeit.User.Views
{
    public partial class HolidaysView : UserControl
    {
        public HolidaysView()
        {
            InitializeComponent();
            DataContext = new HolidaysViewModel();
        }
    }
}