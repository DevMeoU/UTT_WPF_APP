using System.Windows;
using MahApps.Metro.Controls;
using SalesManagerApp.ViewModels;

namespace SalesManagerApp.Views
{
    public partial class MainWindow : MetroWindow
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();

            var newCmd = new System.Windows.Input.KeyGesture(System.Windows.Input.Key.N, System.Windows.Input.ModifierKeys.Control);
            var findCmd = new System.Windows.Input.KeyGesture(System.Windows.Input.Key.F, System.Windows.Input.ModifierKeys.Control);
            var newBinding = new System.Windows.Input.KeyBinding(((MainViewModel)DataContext).ShowProductsCommand, newCmd);
            InputBindings.Add(newBinding);

            // Wire toast host to ToastService
            try
            {
                var toastSvc = ServiceLocator.Resolve<Services.ToastService>();
                ToastHost.ItemsSource = toastSvc.Messages;
            }
            catch { }
        }
    }
}
