using System.Windows;
using System.Windows.Controls;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Services;
using Nordik_Adventure_PGI.ViewModels;
using Nordik_Adventure_PGI.Views;

namespace Nordik_Adventure_PGI.Controls
{
    /// <summary>
    /// Section du tableau des produits pour le tableau de bord des stocks
    /// Affiche la liste complète des produits avec toutes les informations essentielles
    /// </summary>
    public partial class ProductTableSection : UserControl
    {
        public ProductTableSection()
        {
            InitializeComponent();
        }

        private void AddProduct_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new AddEditProductWindow();
            if (dialog.ShowDialog() == true)
            {
                ProductService.AddProduct(dialog.Product);
                RefreshList();
            }
        }

        private void EditProduct_Click(object sender, RoutedEventArgs e)
        {
            if (ProductsDataGrid.SelectedItem is Product selectedProduct)
            {
                var dialog = new AddEditProductWindow(selectedProduct);
                if (dialog.ShowDialog() == true)
                {
                    ProductService.UpdateProduct(dialog.Product);
                    RefreshList();
                }
            }
        }

        private void DeleteProduct_Click(object sender, RoutedEventArgs e)
        {
            if (ProductsDataGrid.SelectedItem is Product selectedProduct)
            {
                var result = MessageBox.Show(
                    $"Êtes-vous sûr de vouloir supprimer le produit '{selectedProduct.Name}' ?\n\nCette action est irréversible.",
                    "Confirmation de suppression",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    ProductService.DeleteProduct(selectedProduct.ProductId);
                    RefreshList();
                }
            }
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (DataContext is StockDashboardViewModel viewModel)
            {
                var searchText = SearchTextBox.Text;
                var filtered = viewModel.FilterProducts(searchText);
                ProductsDataGrid.ItemsSource = filtered;
            }
        }

        private void ProductsDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var hasSelection = ProductsDataGrid.SelectedItem != null;
            EditProductButton.IsEnabled = hasSelection;
            DeleteProductButton.IsEnabled = hasSelection;
        }

        private void RefreshList()
        {
            if (DataContext is StockDashboardViewModel viewModel)
            {
                viewModel.LoadProducts();
                viewModel.UpdateStatistics();
                
                // Réappliquer le filtre si nécessaire
                if (!string.IsNullOrWhiteSpace(SearchTextBox.Text))
                {
                    var filtered = viewModel.FilterProducts(SearchTextBox.Text);
                    ProductsDataGrid.ItemsSource = filtered;
                }
                else
                {
                    ProductsDataGrid.ItemsSource = viewModel.Products;
                }
            }
        }
    }
}