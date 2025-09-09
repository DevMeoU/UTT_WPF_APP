using System.Collections.ObjectModel;
using System.Windows.Input;
using SalesManagerApp.Helpers;

namespace SalesManagerApp.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        public ObservableCollection<object> MenuItems { get; } = new();
        public BaseViewModel? CurrentView { get; set; }

        public ICommand ShowProductsCommand { get; }
        public ICommand ShowAuditCommand { get; }
        public ICommand ShowChatCommand { get; }
        public ICommand ShowSettingsCommand { get; }
        public ICommand ShowKpiCommand { get; }
        public ICommand LogoutCommand { get; }

        private readonly Services.AuthService _auth;

        public MainViewModel()
        {
            _auth = ServiceLocator.Resolve<Services.AuthService>();
            ShowProductsCommand = new RelayCommand(_ => CurrentView = new ProductViewModel());
            ShowChatCommand = new RelayCommand(_ => CurrentView = new ChatViewModel());
            ShowSettingsCommand = new RelayCommand(_ => CurrentView = new SettingsViewModel());
            ShowAuditCommand = new RelayCommand(_ => CurrentView = new AuditViewModel());
            ShowKpiCommand = new RelayCommand(_ => CurrentView = new KPIViewModel());
            LogoutCommand = new RelayCommand(_ => Logout());
            CurrentView = new ProductViewModel();
        }

        private void Logout()
        {
            _auth.Logout();
            var login = new Views.LoginWindow();
            login.Show();
            foreach (System.Windows.Window w in System.Windows.Application.Current.Windows)
            {
                if (w is Views.MainWindow) { w.Close(); break; }
            }
        }
    }
}
