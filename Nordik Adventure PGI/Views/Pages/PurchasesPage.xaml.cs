using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Views.Pages
{
    public partial class PurchasesPage : UserControl
    {
        public ObservableCollection<PurchaseOrder> PurchaseOrders { get; set; }

        public PurchasesPage()
        {
            InitializeComponent();
            PurchaseOrders = new ObservableCollection<PurchaseOrder>();
            PurchaseOrdersDataGrid.ItemsSource = PurchaseOrders;
            PurchaseOrdersDataGrid.SelectionChanged += PurchaseOrdersDataGrid_SelectionChanged;
            
            LoadTestData();
            UpdateStatistics();
        }

        private void LoadTestData()
        {
            var order1 = new PurchaseOrder
            {
                OrderId = "CA-2025-001",
                OrderDate = DateTime.Now.AddDays(-10),
                ExpectedDeliveryDate = DateTime.Now.AddDays(-3),
                SupplierName = "Équipements Nordik",
                SupplierContact = "info@equipements-nordik.ca",
                Status = "Reçu"
            };
            order1.Items = new System.Collections.Generic.List<PurchaseOrderItem>
            {
                new PurchaseOrderItem { ProductSku = "TENT-001", ProductName = "Tente 4 saisons", Quantity = 10, UnitCost = 250.00m },
                new PurchaseOrderItem { ProductSku = "BAG-001", ProductName = "Sac de couchage", Quantity = 15, UnitCost = 65.00m }
            };
            order1.CalculateTotals();
            PurchaseOrders.Add(order1);

            var order2 = new PurchaseOrder
            {
                OrderId = "CA-2025-002",
                OrderDate = DateTime.Now.AddDays(-2),
                ExpectedDeliveryDate = DateTime.Now.AddDays(5),
                SupplierName = "Aventure Plus",
                SupplierContact = "commandes@aventureplus.com",
                Status = "En attente"
            };
            order2.Items = new System.Collections.Generic.List<PurchaseOrderItem>
            {
                new PurchaseOrderItem { ProductSku = "BOOT-001", ProductName = "Bottes de randonnée", Quantity = 20, UnitCost = 95.00m }
            };
            order2.CalculateTotals();
            PurchaseOrders.Add(order2);
        }

        private void UpdateStatistics()
        {
            int pendingCount = PurchaseOrders.Count(p => p.Status == "En attente" || p.Status == "En transit");
            decimal totalAmount = PurchaseOrders.Sum(p => p.Total);
            int awaitingDelivery = PurchaseOrders.Count(p => p.Status == "En attente" || p.Status == "En transit");

            PendingOrdersCard.Value = pendingCount.ToString();
            TotalAmountCard.Value = $"{totalAmount:C}";
            AwaitingDeliveryCard.Value = awaitingDelivery.ToString();
        }

        private void PurchaseOrdersDataGrid_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            bool hasSelection = PurchaseOrdersDataGrid.SelectedItem != null;
            ViewButton.IsEnabled = hasSelection;
            
            if (PurchaseOrdersDataGrid.SelectedItem is PurchaseOrder order)
            {
                ReceiveButton.IsEnabled = order.Status == "En attente" || order.Status == "En transit";
            }
            else
            {
                ReceiveButton.IsEnabled = false;
            }
        }

        private void AddPurchaseOrder_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new AddPurchaseOrderWindow();
            if (dialog.ShowDialog() == true && dialog.CreatedOrder != null)
            {
                PurchaseOrders.Add(dialog.CreatedOrder);
                UpdateStatistics();
                
                MessageBox.Show(
                    $"Commande {dialog.CreatedOrder.OrderId} créée avec succès!\n\n" +
                    $"Fournisseur: {dialog.CreatedOrder.SupplierName}\n" +
                    $"Total: {dialog.CreatedOrder.Total:C}\n" +
                    $"Livraison prévue: {dialog.CreatedOrder.ExpectedDeliveryDate:dd/MM/yyyy}",
                    "Succès",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }

        private void ReceiveOrder_Click(object sender, RoutedEventArgs e)
        {
            if (PurchaseOrdersDataGrid.SelectedItem is PurchaseOrder order)
            {
                var result = MessageBox.Show(
                    $"Confirmer la réception de la commande {order.OrderId}?\n\n" +
                    $"Fournisseur: {order.SupplierName}\n" +
                    $"Total: {order.Total:C}\n" +
                    $"Articles: {order.Items.Count}",
                    "Confirmer réception",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    order.Status = "Reçu";
                    PurchaseOrdersDataGrid.Items.Refresh();
                    UpdateStatistics();
                    
                    MessageBox.Show(
                        "Commande marquée comme reçue!\n\n" +
                        "Le stock sera mis à jour automatiquement.",
                        "Succès",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
            }
        }
    }
}
