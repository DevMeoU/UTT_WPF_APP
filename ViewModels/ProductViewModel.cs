using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using SalesManagerApp.Helpers;
using SalesManagerApp.Models;
using SalesManagerApp.Services;

namespace SalesManagerApp.ViewModels
{
    public class ProductViewModel : BaseViewModel
    {
        private readonly ProductService _ps;
        private readonly AuthService _auth;
        private readonly AuditService _audit;

        public ObservableCollection<Product> Products { get; } = new();
        public Product? SelectedProduct { get; set; }

        public string Search { get; set; } = string.Empty;
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 25;
        public int TotalItems { get; set; }

        public ICommand NewCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand RefreshCommand { get; }
        public ICommand SearchCommand { get; }
        public ICommand ExportCommand { get; }
        public ICommand ImportCommand { get; }

        public ProductViewModel()
        {
            _ps = ServiceLocator.Resolve<ProductService>();
            _auth = ServiceLocator.Resolve<AuthService>();
            _audit = ServiceLocator.Resolve<AuditService>();

            NewCommand = new RelayCommand(async _ => await CreateAsync());
            EditCommand = new RelayCommand(async _ => await EditAsync(), _ => SelectedProduct != null);
            DeleteCommand = new RelayCommand(async _ => await DeleteAsync(), _ => SelectedProduct != null && _auth.IsInRole(Models.Role.Admin));
            RefreshCommand = new RelayCommand(async _ => await LoadAsync());
            SearchCommand = new RelayCommand(async _ => { Page = 1; await LoadAsync(); });
            ExportCommand = new RelayCommand(async _ => await ExportAsync());
            ImportCommand = new RelayCommand(async _ => await ImportAsync());

            _ = LoadAsync();
        }

        public async Task LoadAsync()
        {
            var opts = new ProductQueryOptions { Search = Search, Page = Page, PageSize = PageSize };
            var (items, total) = await _ps.GetProductsPagedAsync(opts);
            Products.Clear();
            foreach (var p in items) Products.Add(p);
            TotalItems = total;
            RaisePropertyChanged(nameof(Products));
            RaisePropertyChanged(nameof(TotalItems));
        }

        private async Task CreateAsync()
        {
            var vm = new Views.ProductEditorWindowViewModel(new Product());
            var w = new Views.ProductEditorWindow { DataContext = vm };
            if (w.ShowDialog() == true)
            {
                await _ps.CreateAsync(vm.Product);
                await _audit.LogAsync("Create", "Product", vm.Product.Code, $"Created {vm.Product.Name}", _auth.CurrentUser?.Id);
                await LoadAsync();
            }
        }

        private async Task EditAsync()
        {
            if (SelectedProduct == null) return;
            if (!_auth.IsInRole(Models.Role.Admin) && !_auth.IsInRole(Models.Role.Staff))
            {
                MessageBox.Show("Không có quyền sửa", "Forbidden", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var clone = new Product
            {
                Id = SelectedProduct.Id,
                Code = SelectedProduct.Code,
                Name = SelectedProduct.Name,
                Brand = SelectedProduct.Brand,
                Category = SelectedProduct.Category,
                Price = SelectedProduct.Price,
                Stock = SelectedProduct.Stock,
                MinStock = SelectedProduct.MinStock
            };
            var vm = new Views.ProductEditorWindowViewModel(clone, isEdit: true);
            var w = new Views.ProductEditorWindow { DataContext = vm };
            if (w.ShowDialog() == true)
            {
                await _ps.UpdateAsync(clone);
                await _audit.LogAsync("Update", "Product", clone.Code, $"Updated {clone.Name}", _auth.CurrentUser?.Id);
                await LoadAsync();
            }
        }

        private async Task DeleteAsync()
        {
            if (SelectedProduct == null) return;
            var res = MessageBox.Show($"Xác nhận xóa sản phẩm {SelectedProduct.Name}?", "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (res != MessageBoxResult.Yes) return;
            await _ps.DeleteAsync(SelectedProduct.Id);
            await _audit.LogAsync("Delete", "Product", SelectedProduct.Code, $"Deleted {SelectedProduct.Name}", _auth.CurrentUser?.Id);
            await LoadAsync();
        }

        private async Task ExportAsync()
        {
            var exportSvc = ServiceLocator.Resolve<ImportExportService>();
            var csv = await exportSvc.ExportProductsCsvAsync();
            var dlg = new Microsoft.Win32.SaveFileDialog { Filter = "CSV file|*.csv", FileName = "products.csv" };
            if (dlg.ShowDialog() == true)
            {
                System.IO.File.WriteAllText(dlg.FileName, csv);
                MessageBox.Show("Export completed", "Export", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private async Task ImportAsync()
        {
            var dlg = new Microsoft.Win32.OpenFileDialog { Filter = "CSV file|*.csv" };
            if (dlg.ShowDialog() == true)
            {
                using var fs = System.IO.File.OpenRead(dlg.FileName);
                var importSvc = ServiceLocator.Resolve<ImportExportService>();
                await importSvc.ImportProductsCsvAsync(fs);
                await _audit.LogAsync("Import", "Product", "csv", $"Imported products from {dlg.FileName}", _auth.CurrentUser?.Id);
                await LoadAsync();
            }
        }
    }
}
