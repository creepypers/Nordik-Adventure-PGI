using System;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using System.IO;
using System.Text;
using System.Linq;
using Nordik_Adventure_PGI.ViewModels;

namespace Nordik_Adventure_PGI.Views.Pages;

/// <summary>
/// Page de vue d'ensemble financière - Dashboard global
/// </summary>
public partial class FinancialOverviewPage : UserControl
{
    public FinancialOverviewPage()
    {
        InitializeComponent();
        DataContext = new FinancialDashboardViewModel();
    }

    /// <summary>
    /// Génère un rapport détaillé
    /// </summary>
    private void GenerateDetailedReport_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var saveDialog = new SaveFileDialog
            {
                Filter = "Fichiers PDF (*.pdf)|*.pdf|Fichiers Excel (*.xlsx)|*.xlsx",
                DefaultExt = "pdf",
                FileName = $"Rapport_Financier_Global_{DateTime.Now:yyyy-MM-dd}"
            };

            if (saveDialog.ShowDialog() == true)
            {
                GenerateReport(saveDialog.FileName);
                MessageBox.Show($"Rapport généré avec succès:\n{saveDialog.FileName}", 
                               "Rapport généré", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur lors de la génération du rapport:\n{ex.Message}", 
                           "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    /// <summary>
    /// Exporte les données du dashboard
    /// </summary>
    private void ExportData_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var saveDialog = new SaveFileDialog
            {
                Filter = "Fichiers CSV (*.csv)|*.csv|Fichiers Excel (*.xlsx)|*.xlsx",
                DefaultExt = "csv",
                FileName = $"Donnees_Dashboard_{DateTime.Now:yyyy-MM-dd}"
            };

            if (saveDialog.ShowDialog() == true)
            {
                ExportDashboardData(saveDialog.FileName);
                MessageBox.Show($"Données exportées avec succès:\n{saveDialog.FileName}", 
                               "Export réussi", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur lors de l'export:\n{ex.Message}", 
                           "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    /// <summary>
    /// Actualise les données en temps réel
    /// </summary>
    private void RefreshData_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (DataContext is FinancialDashboardViewModel viewModel)
            {
                viewModel.RefreshAllData();
                MessageBox.Show("Données actualisées avec succès depuis les services!", "Actualisation", 
                               MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur lors de l'actualisation des données:\n{ex.Message}", 
                           "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    /// <summary>
    /// Ouvre les paramètres
    /// </summary>
    private void OpenSettings_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Fonctionnalité de paramètres à implémenter", 
                       "Paramètres", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    #region Méthodes privées

    /// <summary>
    /// Génère un rapport détaillé avec données en temps réel
    /// </summary>
    private void GenerateReport(string filePath)
    {
        try
        {
            var reportContent = new StringBuilder();
            reportContent.AppendLine("RAPPORT FINANCIER GLOBAL - NORDIK ADVENTURES");
            reportContent.AppendLine($"Généré le: {DateTime.Now:dd/MM/yyyy HH:mm}");
            reportContent.AppendLine();
            
            // Obtenir les données en temps réel
            var dashboardSummary = Nordik_Adventure_PGI.Services.FinancialReportService.GetDashboardSummary();
            var customerAnalytics = Nordik_Adventure_PGI.Services.FinancialReportService.GetCustomerAnalytics();
            var productPerformance = Nordik_Adventure_PGI.Services.FinancialReportService.GetProductPerformance();
            
            reportContent.AppendLine("=== RÉSUMÉ EXÉCUTIF ===");
            reportContent.AppendLine($"Total des ventes: {dashboardSummary.TotalSales:C}");
            reportContent.AppendLine($"Total des paiements reçus: {dashboardSummary.TotalPayments:C}");
            reportContent.AppendLine($"Factures impayées: {dashboardSummary.OutstandingInvoices:C}");
            reportContent.AppendLine($"Nombre de clients: {dashboardSummary.TotalCustomers}");
            reportContent.AppendLine($"Produits actifs: {dashboardSummary.ActiveProducts}");
            reportContent.AppendLine($"Produits en rupture: {dashboardSummary.LowStockProducts}");
            reportContent.AppendLine();
            
            reportContent.AppendLine("=== TOP CLIENTS ===");
            foreach (var customer in customerAnalytics.TopCustomers.Take(10))
            {
                reportContent.AppendLine($"- {customer.CustomerName}: {customer.TotalPurchases:C} ({customer.TotalOrders} commandes)");
            }
            reportContent.AppendLine();
            
            reportContent.AppendLine("=== PERFORMANCE PRODUITS ===");
            reportContent.AppendLine($"Revenus totaux produits: {productPerformance.TotalRevenue:C}");
            reportContent.AppendLine($"Unités vendues: {productPerformance.TotalUnitsSold}");
            reportContent.AppendLine($"Marge moyenne: {productPerformance.AverageMargin:F1}%");
            reportContent.AppendLine();
            
            reportContent.AppendLine("=== PRODUITS LES PLUS VENDUS ===");
            foreach (var product in productPerformance.TopSellingProducts.Take(10))
            {
                reportContent.AppendLine($"- {product.Name}: {product.UnitsSold} unités, {product.Revenue:C}");
            }
            
            File.WriteAllText(filePath, reportContent.ToString(), Encoding.UTF8);
        }
        catch (Exception ex)
        {
            // En cas d'erreur, générer un rapport basique
            var reportContent = new StringBuilder();
            reportContent.AppendLine("RAPPORT FINANCIER GLOBAL - NORDIK ADVENTURES");
            reportContent.AppendLine($"Généré le: {DateTime.Now:dd/MM/yyyy HH:mm}");
            reportContent.AppendLine();
            reportContent.AppendLine("=== ERREUR ===");
            reportContent.AppendLine($"Impossible de générer le rapport complet: {ex.Message}");
            reportContent.AppendLine("Veuillez vérifier les services et réessayer.");
            
            File.WriteAllText(filePath, reportContent.ToString(), Encoding.UTF8);
        }
    }

    /// <summary>
    /// Exporte les données du dashboard avec données en temps réel
    /// </summary>
    private void ExportDashboardData(string filePath)
    {
        try
        {
            var csvContent = new StringBuilder();
            csvContent.AppendLine("Métrique,Valeur,Date,Source");
            
            // Obtenir les données en temps réel
            var dashboardSummary = Nordik_Adventure_PGI.Services.FinancialReportService.GetDashboardSummary();
            var customerAnalytics = Nordik_Adventure_PGI.Services.FinancialReportService.GetCustomerAnalytics();
            
            // Exporter les métriques principales
            csvContent.AppendLine($"Total Ventes,{dashboardSummary.TotalSales},{DateTime.Now:yyyy-MM-dd},FinancialReportService");
            csvContent.AppendLine($"Total Paiements,{dashboardSummary.TotalPayments},{DateTime.Now:yyyy-MM-dd},FinancialReportService");
            csvContent.AppendLine($"Factures Impayées,{dashboardSummary.OutstandingInvoices},{DateTime.Now:yyyy-MM-dd},FinancialReportService");
            csvContent.AppendLine($"Nombre Clients,{dashboardSummary.TotalCustomers},{DateTime.Now:yyyy-MM-dd},CustomerService");
            csvContent.AppendLine($"Produits Actifs,{dashboardSummary.ActiveProducts},{DateTime.Now:yyyy-MM-dd},ProductService");
            csvContent.AppendLine($"Produits Stock Faible,{dashboardSummary.LowStockProducts},{DateTime.Now:yyyy-MM-dd},ProductService");
            csvContent.AppendLine($"Valeur Moyenne Commande,{customerAnalytics.AverageOrderValue},{DateTime.Now:yyyy-MM-dd},CustomerAnalytics");
            csvContent.AppendLine($"Taux Rétention Client,{customerAnalytics.CustomerRetentionRate},{DateTime.Now:yyyy-MM-dd},CustomerAnalytics");
            
            // Ajouter les données du ViewModel si disponibles
            if (DataContext is FinancialDashboardViewModel viewModel)
            {
                csvContent.AppendLine($"Valeur Stock Calculée,{viewModel.StockValue},{DateTime.Now:yyyy-MM-dd},ProductService");
                csvContent.AppendLine($"Croissance Revenus,{viewModel.RevenueChange}%,{DateTime.Now:yyyy-MM-dd},Calculé");
                csvContent.AppendLine($"Rotation Stock,{viewModel.StockTurnover},{DateTime.Now:yyyy-MM-dd},Calculé");
            }
            
            File.WriteAllText(filePath, csvContent.ToString(), Encoding.UTF8);
        }
        catch (Exception ex)
        {
            // En cas d'erreur, exporter les données du ViewModel seulement
            var csvContent = new StringBuilder();
            csvContent.AppendLine("Métrique,Valeur,Date,Statut");
            csvContent.AppendLine($"Erreur Export,{ex.Message},{DateTime.Now:yyyy-MM-dd},Erreur");
            
            if (DataContext is FinancialDashboardViewModel viewModel)
            {
                csvContent.AppendLine($"Chiffre d'Affaires (Cache),{viewModel.TotalRevenue},{DateTime.Now:yyyy-MM-dd},Cache");
                csvContent.AppendLine($"Profit Net (Cache),{viewModel.NetProfit},{DateTime.Now:yyyy-MM-dd},Cache");
                csvContent.AppendLine($"Valeur Stock (Cache),{viewModel.StockValue},{DateTime.Now:yyyy-MM-dd},Cache");
                csvContent.AppendLine($"Clients Actifs (Cache),{viewModel.ActiveCustomers},{DateTime.Now:yyyy-MM-dd},Cache");
            }
            
            File.WriteAllText(filePath, csvContent.ToString(), Encoding.UTF8);
        }
    }

    #endregion
}