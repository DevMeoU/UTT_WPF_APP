using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using SalesManagerApp.Helpers;
using SalesManagerApp.Services;

namespace SalesManagerApp.ViewModels
{
    public class SettingsViewModel : BaseViewModel
    {
        private readonly SettingsService _settings;
        public string ApiKey { get; set; } = string.Empty;
        public bool ShowApiKey { get; set; }
        public string SelectedModel { get; set; }
        public ObservableCollection<string> Models { get; } = new();
    public ObservableCollection<string> Providers { get; } = new();
    public string SelectedProvider { get; set; }
    public string Endpoint { get; set; }
        public double Temperature { get; set; }
        public int MaxTokens { get; set; }
    public bool IsDarkTheme { get; set; }
    public ObservableCollection<string> Accents { get; } = new();
    public string SelectedAccent { get; set; }

        public ICommand SaveCommand { get; }

        public SettingsViewModel()
        {
            _settings = ServiceLocator.Resolve<SettingsService>();
            Models.Add("gpt-4o-mini");
            Models.Add("llama3");
            Models.Add("claude-3");
            SelectedModel = _settings.Settings.Model;
            Providers.Add("OpenRouter"); Providers.Add("OpenAI"); Providers.Add("Azure");
            SelectedProvider = _settings.Settings.Provider;
            Endpoint = _settings.Settings.Endpoint;
            Temperature = _settings.Settings.Temperature;
            MaxTokens = _settings.Settings.MaxTokens;
            ApiKey = _settings.GetApiKeyPlain();

            // theme defaults
            IsDarkTheme = false;
            Accents.Add("Blue"); Accents.Add("Lime"); Accents.Add("DeepPurple");
            SelectedAccent = "Blue";

            SaveCommand = new RelayCommand(_ => Save());
        }

        private void Save()
        {
            _settings.Settings.Model = SelectedModel;
            _settings.Settings.Provider = SelectedProvider;
            _settings.Settings.Endpoint = Endpoint;
            _settings.Settings.Temperature = Temperature;
            _settings.Settings.MaxTokens = MaxTokens;
            _settings.SetApiKeyPlain(ApiKey);
            _settings.Save();
            MessageBox.Show("Settings saved", "Settings", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
