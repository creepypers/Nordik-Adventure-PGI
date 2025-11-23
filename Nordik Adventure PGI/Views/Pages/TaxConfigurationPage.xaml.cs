using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Services;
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
            var addWindow = new AddEditTaxWindow();
            if (addWindow.ShowDialog() == true)
            {
                ViewModel.LoadTaxConfigurations();
            }
        }

        private void RefreshTaxes_Click(object sender, RoutedEventArgs e)
        {
            ViewModel.LoadTaxConfigurations();
        }

        private void ViewHistory_Click(object sender, RoutedEventArgs e)
        {
            // TODO: Implement view history functionality
            MessageBox.Show("Fonctionnalité d'historique des taxes à implémenter", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ApplyQuickConfig_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (decimal.TryParse(TPSRateTextBox.Text, out decimal tpsRate) && 
                    decimal.TryParse(TVQRateTextBox.Text, out decimal tvqRate))
                {
                    var effectiveDate = EffectiveDatePicker.SelectedDate ?? DateTime.Now;

                    // Update or Create TPS
                    var tps = ViewModel.TaxConfigurations.FirstOrDefault(t => t.Name.Contains("TPS", StringComparison.OrdinalIgnoreCase));
                    if (tps != null)
                    {
                        tps.Rate = tpsRate;
                        tps.ApplicableFrom = effectiveDate;
                        TaxConfigurationService.UpdateTaxConfiguration(tps);
                    }
                    else
                    {
                        TaxConfigurationService.AddTaxConfiguration(new TaxConfiguration
                        {
                            Name = "TPS",
                            Rate = tpsRate,
                            Type = "VAT",
                            IsActive = true,
                            ApplicableFrom = effectiveDate,
                            Description = "Taxe sur les produits et services"
                        });
                    }

                    // Update or Create TVQ
                    var tvq = ViewModel.TaxConfigurations.FirstOrDefault(t => t.Name.Contains("TVQ", StringComparison.OrdinalIgnoreCase));
                    if (tvq != null)
                    {
                        tvq.Rate = tvqRate;
                        tvq.ApplicableFrom = effectiveDate;
                        TaxConfigurationService.UpdateTaxConfiguration(tvq);
                    }
                    else
                    {
                        TaxConfigurationService.AddTaxConfiguration(new TaxConfiguration
                        {
                            Name = "TVQ",
                            Rate = tvqRate,
                            Type = "VAT",
                            IsActive = true,
                            ApplicableFrom = effectiveDate,
                            Description = "Taxe de vente du Québec"
                        });
                    }

                    ViewModel.LoadTaxConfigurations();
                    MessageBox.Show("Configuration des taxes mise à jour avec succès.", "Succès", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show("Veuillez entrer des taux valides.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la mise à jour : {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void EditTax_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is TaxConfiguration tax)
            {
                var editWindow = new AddEditTaxWindow(tax);
                if (editWindow.ShowDialog() == true)
                {
                    ViewModel.LoadTaxConfigurations();
                }
            }
        }

        private void DeleteTax_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is TaxConfiguration tax)
            {
                if (MessageBox.Show($"Êtes-vous sûr de vouloir supprimer la taxe '{tax.Name}' ?", 
                    "Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    try
                    {
                        TaxConfigurationService.DeleteTaxConfiguration(tax.TaxId);
                        ViewModel.LoadTaxConfigurations();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Erreur lors de la suppression : {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }
    }
}