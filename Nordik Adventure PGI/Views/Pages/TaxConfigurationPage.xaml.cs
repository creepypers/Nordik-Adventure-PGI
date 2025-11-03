using System;
using System.Windows;
using System.Windows.Controls;
using Nordik_Adventure_PGI.ViewModels;

namespace Nordik_Adventure_PGI.Views.Pages
{
    /// <summary>
    /// Interaction logic for TaxConfigurationPage.xaml
    /// </summary>
    public partial class TaxConfigurationPage : UserControl
    {
        public TaxConfigurationPageViewModel ViewModel { get; private set; }

        public TaxConfigurationPage()
        {
            InitializeComponent();
            
            // Initialiser le ViewModel
            ViewModel = new TaxConfigurationPageViewModel();
            DataContext = ViewModel;
            
            // Set default effective date to today
            EffectiveDatePicker.SelectedDate = DateTime.Now;
        }

        private void AddTax_Click(object sender, RoutedEventArgs e)
        {
            // TODO: Implement add tax functionality
            MessageBox.Show("Fonctionnalité d'ajout de taxe à implémenter", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void RefreshTaxes_Click(object sender, RoutedEventArgs e)
        {
            // TODO: Implement refresh taxes functionality
            MessageBox.Show("Fonctionnalité d'actualisation des taxes à implémenter", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ViewHistory_Click(object sender, RoutedEventArgs e)
        {
            // TODO: Implement view history functionality
            MessageBox.Show("Fonctionnalité d'historique des taxes à implémenter", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ApplyQuickConfig_Click(object sender, RoutedEventArgs e)
        {
            // TODO: Implement apply quick config functionality
            MessageBox.Show("Fonctionnalité de configuration rapide à implémenter", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void EditTax_Click(object sender, RoutedEventArgs e)
        {
            // TODO: Implement edit tax functionality
            MessageBox.Show("Fonctionnalité de modification de taxe à implémenter", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void DeleteTax_Click(object sender, RoutedEventArgs e)
        {
            // TODO: Implement delete tax functionality
            MessageBox.Show("Fonctionnalité de suppression de taxe à implémenter", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}