using System;
using System.Windows;
using System.Windows.Controls;

namespace Nordik_Adventure_PGI.Views.Pages
{
    /// <summary>
    /// Interaction logic for ReportsPage.xaml
    /// </summary>
    public partial class ReportsPage : UserControl
    {
        public ReportsPage()
        {
            InitializeComponent();
            
            // Set default date range (last 30 days)
            EndDatePicker.SelectedDate = DateTime.Now;
            StartDatePicker.SelectedDate = DateTime.Now.AddDays(-30);
        }

        private void GenerateReports_Click(object sender, RoutedEventArgs e)
        {
            // TODO: Implement generate reports functionality
            MessageBox.Show("Fonctionnalité de génération de rapports à implémenter", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ViewFinancialReport_Click(object sender, RoutedEventArgs e)
        {
            // TODO: Implement view financial report functionality
            MessageBox.Show("Fonctionnalité de rapport financier à implémenter", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ViewFinancialCharts_Click(object sender, RoutedEventArgs e)
        {
            // TODO: Implement view financial charts functionality
            MessageBox.Show("Fonctionnalité de graphiques financiers à implémenter", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ExportFinancialReport_Click(object sender, RoutedEventArgs e)
        {
            // TODO: Implement export financial report functionality
            MessageBox.Show("Fonctionnalité d'exportation de rapport financier à implémenter", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ViewInventoryReport_Click(object sender, RoutedEventArgs e)
        {
            // TODO: Implement view inventory report functionality
            MessageBox.Show("Fonctionnalité de rapport d'inventaire à implémenter", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ViewABCAnalysis_Click(object sender, RoutedEventArgs e)
        {
            // TODO: Implement view ABC analysis functionality
            MessageBox.Show("Fonctionnalité d'analyse ABC à implémenter", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ExportStockReport_Click(object sender, RoutedEventArgs e)
        {
            // TODO: Implement export stock report functionality
            MessageBox.Show("Fonctionnalité d'exportation de rapport de stock à implémenter", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ViewCustomerAnalysis_Click(object sender, RoutedEventArgs e)
        {
            // TODO: Implement view customer analysis functionality
            MessageBox.Show("Fonctionnalité d'analyse client à implémenter", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ViewCustomerSegmentation_Click(object sender, RoutedEventArgs e)
        {
            // TODO: Implement view customer segmentation functionality
            MessageBox.Show("Fonctionnalité de segmentation client à implémenter", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ExportCRMReport_Click(object sender, RoutedEventArgs e)
        {
            // TODO: Implement export CRM report functionality
            MessageBox.Show("Fonctionnalité d'exportation de rapport CRM à implémenter", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}