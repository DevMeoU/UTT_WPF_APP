using System.Windows.Controls;
using SalesManagerApp.ViewModels;

namespace SalesManagerApp.Views
{
    public partial class SettingsView : UserControl
    {
        public SettingsView()
        {
            InitializeComponent();
            DataContext = new SettingsViewModel();
        }
    }
}
