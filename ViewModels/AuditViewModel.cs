using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;
using SalesManagerApp.Helpers;
using SalesManagerApp.Models;
using SalesManagerApp.Services;

namespace SalesManagerApp.ViewModels
{
    public class AuditViewModel : BaseViewModel
    {
        private readonly AuditService _audit;
        public ObservableCollection<AuditLog> Logs { get; } = new();
        public string Filter { get; set; } = string.Empty;
        public ICommand RefreshCommand { get; }

        public AuditViewModel()
        {
            _audit = ServiceLocator.Resolve<AuditService>();
            RefreshCommand = new RelayCommand(async _ => await LoadAsync());
            _ = LoadAsync();
        }

        public async Task LoadAsync()
        {
            Logs.Clear();
            // simple loader: load last 500 logs and filter in-memory
            var items = await _audit.GetRecentAsync(500);
            foreach (var l in items)
            {
                if (string.IsNullOrWhiteSpace(Filter) || l.Details.Contains(Filter) || l.Action.Contains(Filter) || l.Entity.Contains(Filter))
                    Logs.Add(l);
            }
        }
    }
}
