using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.ViewModels;

namespace Nordik_Adventure_PGI.Views.Pages
{
    public partial class PurchasesPage : UserControl
    {
        private FinancialDashboardViewModel? _viewModel;

        public PurchasesPage()
        {
            InitializeComponent();
            Loaded += PurchasesPage_Loaded;
        }

        private void PurchasesPage_Loaded(object sender, RoutedEventArgs e)
        {
            // Récupérer le ViewModel du parent (FinancialDashboardView)
            var window = Window.GetWindow(this);
            if (window?.DataContext is FinancialDashboardViewModel viewModel)
            {
                _viewModel = viewModel;
                DataContext = _viewModel;
            }
            
            // Gérer la sélection
            PurchaseOrdersDataGrid.SelectionChanged += PurchaseOrdersDataGrid_SelectionChanged;
        }

        private void PurchaseOrdersDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var hasSelection = PurchaseOrdersDataGrid.SelectedItem != null;
            ViewSelectedButton.IsEnabled = hasSelection;
            
            if (PurchaseOrdersDataGrid.SelectedItem is PurchaseOrder order)
            {
                // Activer le bouton Confirmer seulement si le statut est "En attente"
                ConfirmSelectedButton.IsEnabled = order.Status == "En attente";
                SelectionInfo.Text = $"Commande sélectionnée: {order.OrderId} - {order.SupplierName}";
            }
            else
            {
                ConfirmSelectedButton.IsEnabled = false;
                SelectionInfo.Text = "Sélectionnez une commande pour voir les actions disponibles";
            }
        }

        private void ConfirmSelected_Click(object sender, RoutedEventArgs e)
        {
            if (PurchaseOrdersDataGrid.SelectedItem is PurchaseOrder order)
            {
                var result = MessageBox.Show(
                    $"Confirmer la commande?\n\n" +
                    $"N°: {order.OrderId}\n" +
                    $"Fournisseur: {order.SupplierName}\n" +
                    $"Montant: {order.Total:C}\n\n" +
                    $"Cette action validera la commande pour traitement.",
                    "Confirmation de commande",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    order.Status = "Confirmée";
                    PurchaseOrdersDataGrid.Items.Refresh();
                    ConfirmSelectedButton.IsEnabled = false;
                    
                    MessageBox.Show(
                        $"Commande {order.OrderId} confirmée avec succès!\n\n" +
                        $"La commande a été envoyée au fournisseur.",
                        "Succès",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
            }
        }

        private void ViewSelected_Click(object sender, RoutedEventArgs e)
        {
            if (PurchaseOrdersDataGrid.SelectedItem is PurchaseOrder order)
            {
                var itemsList = string.Join("\n", order.Items.Select(i => 
                    $"  • {i.ProductName} - Qté: {i.Quantity} x {i.UnitCost:C} = {i.Total:C}"));

                MessageBox.Show(
                    $"Détails de la commande:\n\n" +
                    $"N°: {order.OrderId}\n" +
                    $"Date: {order.OrderDate:dd/MM/yyyy}\n" +
                    $"Fournisseur: {order.SupplierName}\n" +
                    $"Contact: {order.SupplierContact}\n" +
                    $"Livraison prévue: {order.ExpectedDeliveryDate:dd/MM/yyyy}\n" +
                    $"Statut: {order.Status}\n\n" +
                    $"Articles:\n{itemsList}\n\n" +
                    $"Sous-total: {order.Subtotal:C}\n" +
                    $"TPS (5%): {order.TPS:C}\n" +
                    $"TVQ (9.975%): {order.TVQ:C}\n" +
                    $"Total TTC: {order.Total:C}",
                    "Détails de la commande",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_viewModel == null) return;

            var searchText = SearchBox.Text.ToLower();
            var filtered = _viewModel.PurchaseOrders.Where(po =>
                po.OrderId.ToLower().Contains(searchText) ||
                po.SupplierName.ToLower().Contains(searchText)
            ).ToList();

            PurchaseOrdersDataGrid.ItemsSource = filtered;
        }

        private void StatusFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_viewModel == null || StatusFilter.SelectedItem == null) return;

            var selectedStatus = (StatusFilter.SelectedItem as ComboBoxItem)?.Content.ToString();
            
            if (selectedStatus == "Tous les statuts")
            {
                PurchaseOrdersDataGrid.ItemsSource = _viewModel.PurchaseOrders;
            }
            else
            {
                var filtered = _viewModel.PurchaseOrders.Where(po => po.Status == selectedStatus).ToList();
                PurchaseOrdersDataGrid.ItemsSource = filtered;
            }
        }
    }
}
