using System;
using System.Collections.ObjectModel;
using System.Linq;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Services;

namespace Nordik_Adventure_PGI.ViewModels
{
    /// <summary>
    /// ViewModel for the Stock/Inventory Dashboard
    /// </summary>
    public class StockDashboardViewModel : ViewModelBase
    {
        private ObservableCollection<Product> _products;
        private ObservableCollection<Product> _lowStockProductsList;
        private int _totalProducts;
        private int _lowStockProducts;
        private decimal _totalStockValue;
        private int _activeProductsCount;
        private int _categoryCount;

        public StockDashboardViewModel()
        {
            _products = new ObservableCollection<Product>();
            _lowStockProductsList = new ObservableCollection<Product>();
            LoadProducts();
            UpdateStatistics();
        }

        public ObservableCollection<Product> Products
        {
            get => _products;
            set => SetProperty(ref _products, value);
        }

        public ObservableCollection<Product> LowStockProductsList
        {
            get => _lowStockProductsList;
            set => SetProperty(ref _lowStockProductsList, value);
        }

        public int TotalProducts
        {
            get => _totalProducts;
            set => SetProperty(ref _totalProducts, value);
        }

        public int LowStockProducts
        {
            get => _lowStockProducts;
            set => SetProperty(ref _lowStockProducts, value);
        }

        public decimal TotalStockValue
        {
            get => _totalStockValue;
            set => SetProperty(ref _totalStockValue, value);
        }

        public int ActiveProductsCount
        {
            get => _activeProductsCount;
            set => SetProperty(ref _activeProductsCount, value);
        }

        public int CategoryCount
        {
            get => _categoryCount;
            set => SetProperty(ref _categoryCount, value);
        }

        /// <summary>
        /// Loads products from the service
        /// </summary>
        public void LoadProducts()
        {
            Products.Clear();
            var products = ProductService.GetAllProducts();
            foreach (var product in products)
            {
                Products.Add(product);
            }
        }

        /// <summary>
        /// Updates dashboard statistics
        /// </summary>
        public void UpdateStatistics()
        {
            TotalProducts = Products.Count;
            LowStockProducts = Products.Count(p => p.IsLowStock);
            
            LowStockProductsList.Clear();
            foreach (var product in Products.Where(p => p.IsLowStock))
            {
                LowStockProductsList.Add(product);
            }

            TotalStockValue = Products.Sum(p => p.Price * p.StockQuantity);
            ActiveProductsCount = Products.Count(p => p.IsActive);
            CategoryCount = Products.Select(p => p.CategoryId).Distinct().Count();
        }

        /// <summary>
        /// Filters products based on search criteria
        /// </summary>
        /// <param name="searchText">Search text</param>
        /// <returns>Filtered products</returns>
        public ObservableCollection<Product> FilterProducts(string searchText)
        {
            if (string.IsNullOrWhiteSpace(searchText))
                return Products;

            var filtered = Products.Where(p =>
                p.Name.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                p.SKU.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                (p.Category != null && p.Category.Name.Contains(searchText, StringComparison.OrdinalIgnoreCase)) ||
                p.Description.Contains(searchText, StringComparison.OrdinalIgnoreCase)
            );

            return new ObservableCollection<Product>(filtered);
        }

        /// <summary>
        /// Gets products that are low in stock
        /// </summary>
        /// <returns>Low stock products</returns>
        public ObservableCollection<Product> GetLowStockProducts()
        {
            var lowStock = Products.Where(p => p.IsLowStock);
            return new ObservableCollection<Product>(lowStock);
        }
    }
}
