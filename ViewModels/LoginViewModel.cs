using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using SalesManagerApp.Helpers;
using SalesManagerApp.Services;

namespace SalesManagerApp.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private readonly AuthService _auth;
        public string Username { get; set; } = string.Empty;
        public string Password { private get; set; } = string.Empty;

        public ICommand LoginCommand { get; }

        public LoginViewModel()
        {
            _auth = ServiceLocator.Resolve<AuthService>();
            LoginCommand = new RelayCommand(async _ => await LoginAsync());
        }

        private async Task LoginAsync()
        {
            var (ok, msg) = await _auth.LoginAsync(Username, Password);
            if (!ok)
            {
                MessageBox.Show(msg, "Login failed", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var mw = new Views.MainWindow();
            mw.Show();

            foreach (Window w in Application.Current.Windows)
            {
                if (w.GetType().Name == "LoginWindow" || w is Views.LoginWindow)
                {
                    w.Close();
                    break;
                }
            }
        }
    }
}
