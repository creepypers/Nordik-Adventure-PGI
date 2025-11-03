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
            
            // Utiliser les collections optimisées
            Sales = PerformanceOptimizationService.CreateOptimizedCollection<Sale>();
            _allSales = PerformanceOptimizationService.CreateOptimizedCollection<Sale>();
            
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
                // Utiliser le cache pour améliorer les performances
                var salesFromService = PerformanceOptimizationService.CacheManager.GetOrSet(
                    "AllSales",
                    () => SaleService.GetAllSales().OrderByDescending(s => s.Date).ToList());
                
                // Mettre à jour les collections de manière optimisée
                PerformanceOptimizationService.UpdateCollectionOptimized(_allSales, salesFromService);
                PerformanceOptimizationService.UpdateCollectionOptimized(Sales, salesFromService);

                // Debug: Afficher le nombre de ventes chargées
                System.Diagnostics.Debug.WriteLine($"SalesPage: {salesFromService.Count} ventes chargées depuis SaleService (optimisé)");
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
                
                // Mettre à jour les cartes (nous devrons accéder aux contrôles par leur nom)
                // Pour l'instant, nous utiliserons les valeurs par défaut et les mettrons à jour via le code-behind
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
            // Pour l'instant, nous ne pouvons pas accéder directement aux contrôles nommés
            // Cette fonctionnalité sera implémentée dans une version future
            // Les statistiques sont calculées et disponibles pour utilisation
        }

        private async void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            var searchText = SearchTextBox.Text?.Trim() ?? string.Empty;
            
            // Éviter les recherches redondantes
            if (searchText == _lastSearchText)
                return;
                
            _lastSearchText = searchText;
            
            try
            {
                // Utiliser la recherche avec debouncing pour optimiser les performances
                var filteredSales = await PerformanceOptimizationService.DebouncedSearch(
                    "SalesPage_Search",
                    searchText,
                    _allSales,
                    (sale, search) => 
                        sale.SaleId.ToLower().Contains(search) ||
                        sale.CustomerName.ToLower().Contains(search) ||
                        sale.PaymentStatus.ToLower().Contains(search));

                // Mettre à jour la collection de manière optimisée sur le thread UI
                PerformanceOptimizationService.ExecuteOnUIThread(() =>
                {
                    PerformanceOptimizationService.UpdateCollectionOptimized(Sales, filteredSales);
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erreur lors de la recherche: {ex.Message}");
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
                    // Invalider le cache pour forcer le rechargement
                    PerformanceOptimizationService.CacheManager.InvalidateCache("AllSales");
                    
                    // Ajouter la nouvelle vente aux collections de manière optimisée
                    PerformanceOptimizationService.ExecuteOnUIThread(() =>
                    {
                        _allSales.Insert(0, dialog.CreatedSale); // Insérer au début pour l'ordre chronologique
                        
                        // Vérifier si la vente correspond au filtre actuel
                        if (string.IsNullOrEmpty(_lastSearchText) || 
                            dialog.CreatedSale.SaleId.ToLower().Contains(_lastSearchText.ToLower()) ||
                            dialog.CreatedSale.CustomerName.ToLower().Contains(_lastSearchText.ToLower()) ||
                            dialog.CreatedSale.PaymentStatus.ToLower().Contains(_lastSearchText.ToLower()))
                        {
                            Sales.Insert(0, dialog.CreatedSale);
                        }
                    });
                    
                    // Mettre à jour les statistiques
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

                        // Invalider le cache
                        PerformanceOptimizationService.CacheManager.InvalidateCache("AllSales");

                        // Retirer de la collection locale de manière optimisée
                        PerformanceOptimizationService.ExecuteOnUIThread(() =>
                        {
                            _allSales.Remove(selectedSale);
                            Sales.Remove(selectedSale);
                        });

                        // Mettre à jour les statistiques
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
            // Invalider le cache pour forcer le rechargement
            PerformanceOptimizationService.CacheManager.InvalidateCache("AllSales");
            LoadSalesData();
            UpdateStatistics();
        }
    }
}