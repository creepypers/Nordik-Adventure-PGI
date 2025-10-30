using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Views.Pages
{
    public partial class SalesPage : UserControl
    {
        public ObservableCollection<Sale> Sales { get; set; }

        public SalesPage()
        {
            InitializeComponent();
            Sales = new ObservableCollection<Sale>();
            SalesDataGrid.ItemsSource = Sales;
            
            // Charger les données de test
            LoadTestData();
        }

        private void LoadTestData()
        {
            var sale1 = new Sale
            {
                SaleId = "V-2025-001",
                Date = System.DateTime.Now.AddDays(-5),
                CustomerName = "Jean Tremblay",
                PaymentStatus = "Payé",
                PaymentMethod = "Carte de crédit"
            };
            sale1.Items = new System.Collections.Generic.List<SaleItem>
            {
                new SaleItem { ProductSku = "TENT-001", ProductName = "Tente 4 saisons", Quantity = 2, UnitPrice = 450.00m },
                new SaleItem { ProductSku = "BAG-001", ProductName = "Sac de couchage", Quantity = 2, UnitPrice = 120.00m }
            };
            sale1.CalculateTotals();
            Sales.Add(sale1);

            var sale2 = new Sale
            {
                SaleId = "V-2025-002",
                Date = System.DateTime.Now.AddDays(-3),
                CustomerName = "Marie Dubois",
                PaymentStatus = "En attente",
                PaymentMethod = "Virement"
            };
            sale2.Items = new System.Collections.Generic.List<SaleItem>
            {
                new SaleItem { ProductSku = "BOOT-001", ProductName = "Bottes de randonnée", Quantity = 1, UnitPrice = 180.00m }
            };
            sale2.CalculateTotals();
            Sales.Add(sale2);
        }

        private void AddSale_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new AddSaleWindow();
            if (dialog.ShowDialog() == true && dialog.CreatedSale != null)
            {
                Sales.Add(dialog.CreatedSale);
                
                MessageBox.Show(
                    $"Vente {dialog.CreatedSale.SaleId} créée avec succès!\n\n" +
                    $"Client: {dialog.CreatedSale.CustomerName}\n" +
                    $"Total: {dialog.CreatedSale.Total:C}\n" +
                    $"Statut: {dialog.CreatedSale.PaymentStatus}",
                    "Succès",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }
    }
}
