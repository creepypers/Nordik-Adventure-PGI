using System;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using System.IO;
using System.Text;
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
    /// Actualise les données
    /// </summary>
    private void RefreshData_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is FinancialDashboardViewModel viewModel)
        {
            viewModel.RefreshAllData();
            MessageBox.Show("Données actualisées avec succès!", "Actualisation", 
                           MessageBoxButton.OK, MessageBoxImage.Information);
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
    /// Génère un rapport détaillé
    /// </summary>
    private void GenerateReport(string filePath)
    {
        var reportContent = new StringBuilder();
        reportContent.AppendLine("RAPPORT FINANCIER GLOBAL - NORDIK ADVENTURES");
        reportContent.AppendLine($"Généré le: {DateTime.Now:dd/MM/yyyy HH:mm}");
        reportContent.AppendLine();
        reportContent.AppendLine("=== RÉSUMÉ EXÉCUTIF ===");
        reportContent.AppendLine("Vue d'ensemble des performances financières, stocks et CRM");
        
        File.WriteAllText(filePath, reportContent.ToString(), Encoding.UTF8);
    }

    /// <summary>
    /// Exporte les données du dashboard
    /// </summary>
    private void ExportDashboardData(string filePath)
    {
        var csvContent = new StringBuilder();
        csvContent.AppendLine("Métrique,Valeur,Date");
        
        if (DataContext is FinancialDashboardViewModel viewModel)
        {
            csvContent.AppendLine($"Chiffre d'Affaires,{viewModel.TotalRevenue},{DateTime.Now:yyyy-MM-dd}");
            csvContent.AppendLine($"Profit Net,{viewModel.NetProfit},{DateTime.Now:yyyy-MM-dd}");
            csvContent.AppendLine($"Valeur Stock,{viewModel.StockValue},{DateTime.Now:yyyy-MM-dd}");
            csvContent.AppendLine($"Clients Actifs,{viewModel.ActiveCustomers},{DateTime.Now:yyyy-MM-dd}");
        }
        
        File.WriteAllText(filePath, csvContent.ToString(), Encoding.UTF8);
    }

    #endregion
}