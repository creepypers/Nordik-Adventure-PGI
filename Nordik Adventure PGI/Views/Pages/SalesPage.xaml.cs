using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Services;

namespace Nordik_Adventure_PGI.Views.Pages
{
    public partial class SalesPage : UserControl
    {
        public ObservableCollection<Sale> Sales { get; set; }
        private ObservableCollection<Sale> _allSales;
        private string _lastSearchText = string.Empty;

        public SalesPage()
        {
            InitializeComponent();
            
            Sales = new ObservableCollection<Sale>();
            _allSales = new ObservableCollection<Sale>();
            
            SalesDataGrid.ItemsSource = Sales;
            
            // Configurer les événements
            SearchTextBox.TextChanged += SearchTextBox_TextChanged;
            SalesDataGrid.SelectionChanged += SalesDataGrid_SelectionChanged;
            
            // Charger les données depuis le service
            LoadSalesData();
            UpdateStatistics();
        }

        private void LoadSalesData()
        {
            try
            {
                var salesFromService = SaleService.GetAllSales().OrderByDescending(s => s.Date).ToList();
                
                _allSales.Clear();
                Sales.Clear();
                foreach (var sale in salesFromService)
                {
                    _allSales.Add(sale);
                    Sales.Add(sale);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Erreur lors du chargement des ventes: {ex.Message}",
                    "Erreur",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void UpdateStatistics()
        {
            try
            {
                var today = DateTime.Today;
                var startOfMonth = new DateTime(today.Year, today.Month, 1);
                
                // Ventes aujourd'hui
                var todaySales = SaleService.GetSalesByDateRange(today, today);
                var todayCount = todaySales.Count;
                var todayRevenue = todaySales.Sum(s => s.Total);
                
                // Ventes ce mois
                var monthSales = SaleService.GetSalesByDateRange(startOfMonth, today);
                var monthCount = monthSales.Count;
                
                UpdateStatisticsCards(todayCount, todayRevenue, monthCount);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Erreur lors du calcul des statistiques: {ex.Message}",
                    "Erreur",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }

        private void UpdateStatisticsCards(int todayCount, decimal todayRevenue, int monthCount)
        {
            if (TodaySalesCard != null)
                TodaySalesCard.Value = todayCount.ToString();
            
            if (TodayRevenueCard != null)
                TodayRevenueCard.Value = todayRevenue.ToString("C");
            
            if (MonthSalesCard != null)
                MonthSalesCard.Value = monthCount.ToString();
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            FilterSales();
        }

        private void StatusFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            FilterSales();
        }

        private void FilterSales()
        {
            // Ensure controls are initialized before filtering
            if (SearchTextBox == null || StatusFilterComboBox == null)
                return;

            try
            {
                var searchText = SearchTextBox.Text?.Trim().ToLower() ?? string.Empty;
                var statusFilter = (StatusFilterComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString();

                var filtered = _allSales.Where(sale =>
                {
                    bool matchesSearch = string.IsNullOrEmpty(searchText) ||
                                         sale.SaleId.ToLower().Contains(searchText) ||
                                         sale.CustomerName.ToLower().Contains(searchText) ||
                                         sale.PaymentStatus.ToLower().Contains(searchText);

                    bool matchesStatus = statusFilter == "Tous les statuts" ||
                                         statusFilter == null ||
                                         sale.OrderStatus == statusFilter;

                    return matchesSearch && matchesStatus;
                }).ToList();

                Sales.Clear();
                foreach (var sale in filtered)
                {
                    Sales.Add(sale);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erreur lors du filtrage: {ex.Message}");
            }
        }

        private void SalesDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var hasSelection = SalesDataGrid.SelectedItem != null;
            ViewButton.IsEnabled = hasSelection;
            InvoiceButton.IsEnabled = hasSelection;
        }

        private void AddSale_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var dialog = new AddSaleWindow();
                if (dialog.ShowDialog() == true && dialog.CreatedSale != null)
                {
                    LoadSalesData();
                    UpdateStatistics();
                    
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
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Erreur lors de la création de la vente: {ex.Message}",
                    "Erreur",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void ViewButton_Click(object sender, RoutedEventArgs e)
        {
            if (SalesDataGrid.SelectedItem is Sale selectedSale)
            {
                try
                {
                    // Afficher les détails de la vente
                    var details = $"Détails de la vente {selectedSale.SaleId}\n\n" +
                                 $"Date: {selectedSale.Date:dd/MM/yyyy HH:mm}\n" +
                                 $"Client: {selectedSale.CustomerName}\n" +
                                 $"Méthode de paiement: {selectedSale.PaymentMethod}\n" +
                                 $"Statut: {selectedSale.PaymentStatus}\n\n" +
                                 "Articles:\n";

                    foreach (var item in selectedSale.Items)
                    {
                        details += $"• {item.ProductName} (SKU: {item.ProductSku})\n" +
                                  $"  Quantité: {item.Quantity} × {item.UnitPrice:C} = {item.Total:C}\n";
                    }

                    details += $"\nSous-total: {selectedSale.Subtotal:C}\n" +
                              $"TPS (5%): {selectedSale.TPS:C}\n" +
                              $"TVQ (9.975%): {selectedSale.TVQ:C}\n" +
                              $"Total: {selectedSale.Total:C}";

                    MessageBox.Show(details, "Détails de la vente", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erreur lors de l'affichage des détails: {ex.Message}", 
                        "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void InvoiceButton_Click(object sender, RoutedEventArgs e)
        {
            if (SalesDataGrid.SelectedItem is Sale selectedSale)
            {
                try
                {
                    // Vérifier si une facture existe déjà pour cette vente
                    var existingInvoices = InvoiceService.GetInvoicesByCustomer(selectedSale.CustomerName);
                    var existingInvoice = existingInvoices.FirstOrDefault(inv => 
                        inv.Sale?.SaleId == selectedSale.SaleId);

                    if (existingInvoice != null)
                    {
                        var result = MessageBox.Show(
                            $"Une facture similaire existe déjà (N° {existingInvoice.InvoiceNumber}).\n" +
                            "Voulez-vous créer une nouvelle facture quand même?",
                            "Facture existante",
                            MessageBoxButton.YesNo,
                            MessageBoxImage.Question);

                        if (result == MessageBoxResult.No)
                            return;
                    }

                    // Créer une nouvelle facture à partir de la vente
                    var invoice = InvoiceService.CreateInvoiceFromSale(selectedSale);

                    MessageBox.Show(
                        $"Facture {invoice.InvoiceNumber} créée avec succès!\n\n" +
                        $"Client: {invoice.CustomerName}\n" +
                        $"Montant: {invoice.Sale?.Total:C}\n" +
                        $"Échéance: {invoice.DueDate:dd/MM/yyyy}",
                        "Facture créée",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erreur lors de la création de la facture: {ex.Message}", 
                        "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void EditSale_Click(object sender, RoutedEventArgs e)
        {
            if (SalesDataGrid.SelectedItem is Sale selectedSale)
            {
                try
                {
                    // Pour l'instant, afficher un message indiquant que la fonctionnalité sera implémentée
                    MessageBox.Show(
                        "La modification des ventes sera implémentée dans une version future.\n\n" +
                        "Pour l'instant, vous pouvez supprimer la vente et en créer une nouvelle.",
                        "Fonctionnalité à venir",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erreur: {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void DeleteSale_Click(object sender, RoutedEventArgs e)
        {
            if (SalesDataGrid.SelectedItem is Sale selectedSale)
            {
                try
                {
                    var result = MessageBox.Show(
                        $"Êtes-vous sûr de vouloir supprimer la vente {selectedSale.SaleId}?\n\n" +
                        $"Client: {selectedSale.CustomerName}\n" +
                        $"Total: {selectedSale.Total:C}\n\n" +
                        "Cette action restaurera les stocks des produits et mettra à jour les statistiques client.",
                        "Confirmer la suppression",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Warning);

                    if (result == MessageBoxResult.Yes)
                    {
                        // Supprimer via le service
                        SaleService.DeleteSale(selectedSale.SaleId);

                        LoadSalesData();
                        UpdateStatistics();

                        MessageBox.Show(
                            $"Vente {selectedSale.SaleId} supprimée avec succès!",
                            "Suppression réussie",
                            MessageBoxButton.OK,
                            MessageBoxImage.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erreur lors de la suppression: {ex.Message}", 
                        "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        public void RefreshData()
        {
            LoadSalesData();
            UpdateStatistics();
        }
    }
}