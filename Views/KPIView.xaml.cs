using System.Windows.Controls;
using SalesManagerApp.ViewModels;

namespace SalesManagerApp.Views
{
    public partial class KPIView : UserControl
    {
        public KPIView()
        {
            InitializeComponent();
            DataContext = new KPIViewModel();
        }
    }
}
