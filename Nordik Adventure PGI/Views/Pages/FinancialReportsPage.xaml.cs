using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Services;

namespace Nordik_Adventure_PGI.Views.Pages
{
    public partial class FinancialReportsPage : UserControl, INotifyPropertyChanged
    {
        private ObservableCollection<AccountingEntry> _filteredEntries = new();
        private DateTime _startDate = DateTime.Now.AddMonths(-1);
        private DateTime _endDate = DateTime.Now;
        private string _selectedType = "Tous";
        private string _totalSalesText = "0,00 €";
        private string _stockValueText = "0,00 €";
        private string _grossMarginText = "0,00 €";
        private string _netProfitText = "0,00 €";
        private string _totalRevenueText = "0,00 €";
        private string _totalExpensesText = "0,00 €";
        private string _balanceText = "0,00 €";
        private string _entriesCountText = "0 écritures";

        public FinancialReportsPage()
        {
            InitializeComponent();
            DataContext = this;
            InitializePage();
        }

        #region Properties

        public ObservableCollection<AccountingEntry> FilteredEntries
        {
            get => _filteredEntries;
            set { _filteredEntries = value; OnPropertyChanged(nameof(FilteredEntries)); }
        }

        public DateTime StartDate
        {
            get => _startDate;
            set { _startDate = value; OnPropertyChanged(nameof(StartDate)); }
        }

        public DateTime EndDate
        {
            get => _endDate;
            set { _endDate = value; OnPropertyChanged(nameof(EndDate)); }
        }

        public string SelectedType
        {
            get => _selectedType;
            set { _selectedType = value; OnPropertyChanged(nameof(SelectedType)); }
        }

        public string TotalSalesText
        {
            get => _totalSalesText;
            set { _totalSalesText = value; OnPropertyChanged(nameof(TotalSalesText)); }
        }

        public string StockValueText
        {
            get => _stockValueText;
            set { _stockValueText = value; OnPropertyChanged(nameof(StockValueText)); }
        }

        public string GrossMarginText
        {
            get => _grossMarginText;
            set { _grossMarginText = value; OnPropertyChanged(nameof(GrossMarginText)); }
        }

        public string NetProfitText
        {
            get => _netProfitText;
            set { _netProfitText = value; OnPropertyChanged(nameof(NetProfitText)); }
        }

        public string TotalRevenueText
        {
            get => _totalRevenueText;
            set { _totalRevenueText = value; OnPropertyChanged(nameof(TotalRevenueText)); }
        }

        public string TotalExpensesText
        {
            get => _totalExpensesText;
            set { _totalExpensesText = value; OnPropertyChanged(nameof(TotalExpensesText)); }
        }

        public string BalanceText
        {
            get => _balanceText;
            set { _balanceText = value; OnPropertyChanged(nameof(BalanceText)); }
        }

        public string EntriesCountText
        {
            get => _entriesCountText;
            set { _entriesCountText = value; OnPropertyChanged(nameof(EntriesCountText)); }
        }

        #endregion

        #region Initialization

        private void InitializePage()
        {
            try
            {
                // Initialiser les dates par défaut
                StartDatePicker.SelectedDate = StartDate;
                EndDatePicker.SelectedDate = EndDate;
                TypeFilterComboBox.SelectedIndex = 0; // "Tous"

                // Charger les données initiales
                LoadFinancialData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de l'initialisation de la page: {ex.Message}", 
                              "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        #endregion

        #region Data Loading

        private void LoadFinancialData()
        {
            try
            {
                // Charger les écritures comptables avec filtrage
                LoadAccountingEntries();

                // Calculer les métriques financières
                CalculateFinancialMetrics();

                // Calculer la valeur du stock
                CalculateStockValue();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des données: {ex.Message}", 
                              "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadAccountingEntries()
        {
            // Récupérer toutes les écritures
            var allEntries = AccountingService.GetAllEntries();

            // Filtrer par période
            var filteredByDate = allEntries.Where(e => 
                e.Date.Date >= StartDate.Date && e.Date.Date <= EndDate.Date).ToList();

            // Filtrer par type si nécessaire
            List<AccountingEntry> finalEntries;
            if (SelectedType == "Tous")
            {
                finalEntries = filteredByDate;
            }
            else
            {
                finalEntries = AccountingService.GetEntriesByType(SelectedType)
                    .Where(e => e.Date.Date >= StartDate.Date && e.Date.Date <= EndDate.Date)
                    .ToList();
            }

            // Trier par date décroissante
            finalEntries = finalEntries.OrderByDescending(e => e.Date).ToList();

            // Mettre à jour la collection
            FilteredEntries.Clear();
            foreach (var entry in finalEntries)
            {
                FilteredEntries.Add(entry);
            }

            // Calculer la balance des écritures filtrées
            var balance = finalEntries.Sum(e => e.Credit - e.Debit);
            BalanceText = balance.ToString("C");

            // Mettre à jour le compteur
            EntriesCountText = $"{finalEntries.Count} écriture{(finalEntries.Count > 1 ? "s" : "")}";
        }

        private void CalculateFinancialMetrics()
        {
            // Utiliser FinancialReportService pour obtenir les métriques
            var dashboardSummary = FinancialReportService.GetDashboardSummary();
            var profitLossReport = FinancialReportService.GetProfitLossReport(StartDate, EndDate);

            // Mettre à jour les indicateurs principaux
            TotalSalesText = dashboardSummary.TotalSales.ToString("C");

            // Calculer les revenus et dépenses pour la période
            var entries = AccountingService.GetEntriesByDateRange(StartDate, EndDate);
            
            var totalRevenue = entries
                .Where(e => e.Type.Equals("Vente", StringComparison.OrdinalIgnoreCase) || 
                           e.Type.Equals("Paiement", StringComparison.OrdinalIgnoreCase))
                .Sum(e => e.Credit);

            var totalExpenses = entries
                .Where(e => e.Type.Equals("Achat", StringComparison.OrdinalIgnoreCase) || 
                           e.Type.Equals("Salaire", StringComparison.OrdinalIgnoreCase) ||
                           e.Type.Equals("Autre", StringComparison.OrdinalIgnoreCase))
                .Sum(e => e.Debit);

            TotalRevenueText = totalRevenue.ToString("C");
            TotalExpensesText = totalExpenses.ToString("C");

            // Calculer la marge brute et le profit net
            var grossMargin = totalRevenue - totalExpenses;
            GrossMarginText = grossMargin.ToString("C");
            NetProfitText = grossMargin.ToString("C"); // Simplifié pour cet exemple
        }

        private void CalculateStockValue()
        {
            try
            {
                // Calculer la valeur totale du stock
                var allProducts = ProductService.GetAllProducts();
                var stockValue = allProducts.Sum(p => p.Quantity * p.CostPrice);
                StockValueText = stockValue.ToString("C");
            }
            catch (Exception ex)
            {
                StockValueText = "Erreur";
                System.Diagnostics.Debug.WriteLine($"Erreur calcul stock: {ex.Message}");
            }
        }

        #endregion

        #region Event Handlers

        private void RefreshData_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Mettre à jour les dates depuis les contrôles
                if (StartDatePicker.SelectedDate.HasValue)
                    StartDate = StartDatePicker.SelectedDate.Value;

                if (EndDatePicker.SelectedDate.HasValue)
                    EndDate = EndDatePicker.SelectedDate.Value;

                // Mettre à jour le type sélectionné
                if (TypeFilterComboBox.SelectedItem is ComboBoxItem selectedItem)
                    SelectedType = selectedItem.Content.ToString() ?? "Tous";

                // Valider les dates
                if (StartDate > EndDate)
                {
                    MessageBox.Show("La date de début doit être antérieure à la date de fin.", 
                                  "Dates invalides", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Recharger les données
                LoadFinancialData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de l'actualisation: {ex.Message}", 
                              "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void GenerateStockReport_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var products = ProductService.GetAllProducts();
                var report = "RAPPORT DE STOCK\n" +
                           "================\n\n";

                var categories = products.GroupBy(p => p.Category);
                foreach (var category in categories)
                {
                    report += $"{category.Key}:\n";
                    foreach (var product in category)
                    {
                        var status = product.IsLowStock ? " (STOCK FAIBLE)" : "";
                        report += $"  - {product.Name} (SKU: {product.SKU}): {product.Quantity} unités{status}\n";
                    }
                    report += "\n";
                }

                var totalValue = products.Sum(p => p.Quantity * p.CostPrice);
                report += $"Valeur totale du stock: {totalValue:C}";

                MessageBox.Show(report, "Rapport de Stock", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la génération du rapport: {ex.Message}", 
                              "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void GenerateMovementReport_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var entries = AccountingService.GetEntriesByDateRange(StartDate, EndDate);
                var stockMovements = entries.Where(e => 
                    e.Type.Equals("Vente", StringComparison.OrdinalIgnoreCase) ||
                    e.Type.Equals("Achat", StringComparison.OrdinalIgnoreCase)).ToList();

                var report = $"RAPPORT DE MOUVEMENTS DE STOCK\n" +
                           $"Du {StartDate:dd/MM/yyyy} au {EndDate:dd/MM/yyyy}\n" +
                           "==============================\n\n";

                foreach (var movement in stockMovements.OrderByDescending(m => m.Date))
                {
                    var type = movement.Type.Equals("Vente", StringComparison.OrdinalIgnoreCase) ? "SORTIE" : "ENTRÉE";
                    report += $"{movement.Date:dd/MM/yyyy} - {type}: {movement.Description} ({movement.Credit + movement.Debit:C})\n";
                }

                if (!stockMovements.Any())
                {
                    report += "Aucun mouvement de stock pour cette période.";
                }

                MessageBox.Show(report, "Rapport de Mouvements", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la génération du rapport: {ex.Message}", 
                              "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void GenerateValuationReport_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var products = ProductService.GetAllProducts();
                var report = "RAPPORT DE VALORISATION DU STOCK\n" +
                           "=================================\n\n";

                var categories = products.GroupBy(p => p.Category);
                decimal totalValue = 0;

                foreach (var category in categories)
                {
                    var categoryValue = category.Sum(p => p.Quantity * p.CostPrice);
                    totalValue += categoryValue;
                    
                    report += $"{category.Key}: {categoryValue:C}\n";
                    foreach (var product in category.OrderByDescending(p => p.Quantity * p.CostPrice))
                    {
                        var productValue = product.Quantity * product.CostPrice;
                        report += $"  - {product.Name}: {product.Quantity} × {product.CostPrice:C} = {productValue:C}\n";
                    }
                    report += "\n";
                }

                report += $"VALEUR TOTALE DU STOCK: {totalValue:C}";

                MessageBox.Show(report, "Rapport de Valorisation", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la génération du rapport: {ex.Message}", 
                              "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void GenerateSupplierReport_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var products = ProductService.GetAllProducts();
                var report = "RAPPORT FOURNISSEURS\n" +
                           "====================\n\n";

                var suppliers = products.GroupBy(p => p.Supplier?.Name ?? "Fournisseur non spécifié");
                
                foreach (var supplier in suppliers)
                {
                    var supplierValue = supplier.Sum(p => p.Quantity * p.CostPrice);
                    var productCount = supplier.Count();
                    
                    report += $"{supplier.Key}:\n";
                    report += $"  - Nombre de produits: {productCount}\n";
                    report += $"  - Valeur du stock: {supplierValue:C}\n";
                    report += $"  - Produits:\n";
                    
                    foreach (var product in supplier)
                    {
                        report += $"    • {product.Name} (SKU: {product.SKU}) - Stock: {product.Quantity}\n";
                    }
                    report += "\n";
                }

                MessageBox.Show(report, "Rapport Fournisseurs", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la génération du rapport: {ex.Message}", 
                              "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        #endregion

        #region INotifyPropertyChanged

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        #endregion
    }
}
