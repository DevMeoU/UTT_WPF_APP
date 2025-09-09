using System.Collections.ObjectModel;
using System.Threading.Tasks;
using SalesManagerApp.Models;
using SalesManagerApp.Services;
using Microsoft.EntityFrameworkCore;

namespace SalesManagerApp.ViewModels
{
    public class KPIViewModel : BaseViewModel
    {
        private readonly ProductService _ps;
        private readonly Data.AppDbContext _db;
        public ObservableCollection<KPI> Kpis { get; } = new();

        public KPIViewModel()
        {
            _ps = ServiceLocator.Resolve<ProductService>();
            _db = ServiceLocator.Resolve<Data.AppDbContext>();
            _ = LoadAsync();
        }

        public async Task LoadAsync()
        {
            var items = await _db.Kpis.ToListAsync();
            Kpis.Clear();
            foreach (var k in items) Kpis.Add(k);
        }
    }
}
