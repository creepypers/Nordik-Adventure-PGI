using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Services;
using Nordik_Adventure_PGI.Views;

namespace Nordik_Adventure_PGI.ViewModels
{
    public class RestockingPageViewModel : ViewModelBase
    {
        private ObservableCollection<Product> _lowStockProductsList;
        private ObservableCollection<PurchaseOrder> _supplierOrders;
        private int _lowStockProducts;

        public RestockingPageViewModel()
        {
            _lowStockProductsList = new ObservableCollection<Product>();
            _supplierOrders = new ObservableCollection<PurchaseOrder>();
            
            CreateSupplierOrderCommand = new RelayCommand(ExecuteCreateSupplierOrder);
            RefreshDataCommand = new RelayCommand(ExecuteRefreshData);
            
            LoadData();
        }

        public ObservableCollection<Product> LowStockProductsList
        {
            get => _lowStockProductsList;
            set => SetProperty(ref _lowStockProductsList, value);
        }

        public ObservableCollection<PurchaseOrder> SupplierOrders
        {
            get => _supplierOrders;
            set => SetProperty(ref _supplierOrders, value);
        }

        public int LowStockProducts
        {
            get => _lowStockProducts;
            set => SetProperty(ref _lowStockProducts, value);
        }

        public ICommand CreateSupplierOrderCommand { get; }
        public ICommand RefreshDataCommand { get; }

        private void LoadData()
        {
            // Load Low Stock Products
            LowStockProductsList.Clear();
            var allProducts = ProductService.GetAllProducts();
            var lowStock = allProducts.Where(p => p.IsLowStock).ToList();
            
            foreach (var p in lowStock)
            {
                LowStockProductsList.Add(p);
            }
            
            LowStockProducts = LowStockProductsList.Count;

            // Load Supplier Orders (Mock or Service)
            SupplierOrders.Clear();
            var orders = PurchaseOrderService.GetAllPurchaseOrders();
            foreach (var order in orders.OrderByDescending(o => o.OrderDate))
            {
                SupplierOrders.Add(order);
            }
        }

        private void ExecuteCreateSupplierOrder(object? parameter)
        {
            var window = new RestockWindow(LowStockProductsList);
            if (window.ShowDialog() == true)
            {
                LoadData(); // Refresh after creating order
            }
        }

        private void ExecuteRefreshData(object? parameter)
        {
            LoadData();
        }
    }
}
