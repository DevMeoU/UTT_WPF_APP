using System.Windows.Controls;
using SalesManagerApp.ViewModels;

namespace SalesManagerApp.Views
{
    public partial class AuditLogView : UserControl
    {
        public AuditLogView()
        {
            InitializeComponent();
            DataContext = new AuditViewModel();
        }
    }
}
