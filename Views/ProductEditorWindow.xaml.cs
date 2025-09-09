using System.Windows;
using SalesManagerApp.Models;

namespace SalesManagerApp.Views
{
    public partial class ProductEditorWindow : Window
    {
        public ProductEditorWindow()
        {
            InitializeComponent();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is ProductEditorWindowViewModel vm)
            {
                var p = vm.Product;
                if (string.IsNullOrWhiteSpace(p.Code) || string.IsNullOrWhiteSpace(p.Name))
                {
                    MessageBox.Show("Code và Name không được để trống", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                DialogResult = true;
                Close();
            }
        }
    }

    public class ProductEditorWindowViewModel
    {
        public Product Product { get; set; }
        public bool IsEdit { get; set; }

        public ProductEditorWindowViewModel(Product product, bool isEdit = false)
        {
            Product = product;
            IsEdit = isEdit;
        }
    }
}
