using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Nordik_Adventure_PGI.ViewModels;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Views;

namespace Nordik_Adventure_PGI.Views.Pages
{
    public partial class MarketingCampaignsPage : Page, INotifyPropertyChanged
    {
        public MarketingCampaignsPageViewModel ViewModel { get; private set; }

        public MarketingCampaignsPage()
        {
            InitializeComponent();
            ViewModel = new MarketingCampaignsPageViewModel();
            DataContext = ViewModel;
            Loaded += MarketingCampaignsPage_Loaded;
        }

        private void MarketingCampaignsPage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadCampaigns();
            // Gérer la sélection
            CampaignsDataGrid.SelectionChanged += CampaignsDataGrid_SelectionChanged;
        }

        private void CampaignsDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var hasSelection = CampaignsDataGrid.SelectedItem != null;
            
            // Activer/désactiver le bouton de clôture selon la sélection
            ConcludeCampaignButton.IsEnabled = hasSelection && 
                CampaignsDataGrid.SelectedItem is MarketingCampaign selectedCampaign && 
                selectedCampaign.CanBeConcluded;
            
            if (CampaignsDataGrid.SelectedItem is MarketingCampaign campaign)
            {
                SelectionInfo.Text = $"Campagne sélectionnée: {campaign.Name}";
            }
            else
            {
                SelectionInfo.Text = "Sélectionnez une campagne pour voir les détails";
            }
        }

        private void LoadCampaigns()
        {
            if (ViewModel != null)
            {
                ViewModel.LoadCampaigns();
            }
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (ViewModel == null) return;

            var searchText = SearchBox.Text.ToLower();
            
            if (string.IsNullOrEmpty(searchText))
            {
                // Reset to show all campaigns
                CampaignsDataGrid.ItemsSource = ViewModel.Campaigns;
            }
            else
            {
                var filtered = ViewModel.Campaigns.Where(camp =>
                    camp.Name.ToLower().Contains(searchText) ||
                    camp.Description.ToLower().Contains(searchText)
                ).ToList();

                CampaignsDataGrid.ItemsSource = filtered;
            }
        }

        private void ViewSelected_Click(object sender, RoutedEventArgs e)
        {
            if (CampaignsDataGrid.SelectedItem is MarketingCampaign campaign)
            {
                ViewCampaignDetails(campaign);
            }
        }

        private void AddCampaign_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var addCampaignWindow = new AddMarketingCampaignWindow();
                addCampaignWindow.Owner = Window.GetWindow(this);
                
                if (addCampaignWindow.ShowDialog() == true && addCampaignWindow.Campaign != null)
                {
                    // Add the campaign using the service
                    ViewModel.CreateCampaign(addCampaignWindow.Campaign);
                    
                    MessageBox.Show("Campagne ajoutée avec succès !", 
                                  "Succès", 
                                  MessageBoxButton.OK, 
                                  MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de l'ajout de la campagne: {ex.Message}", 
                              "Erreur", 
                              MessageBoxButton.OK, 
                              MessageBoxImage.Error);
            }
        }

        private void ViewCampaignDetails(MarketingCampaign campaign)
        {
            MessageBox.Show($"Détails de la campagne:\n\n" +
                          $"ID: {campaign.CampaignId}\n" +
                          $"Nom: {campaign.Name}\n" +
                          $"Description: {campaign.Description}\n" +
                          $"Type: {campaign.Type}\n" +
                          $"Statut: {campaign.Status}\n" +
                          $"Budget: {campaign.FormattedBudget}\n" +
                          $"Période: {campaign.PeriodText}\n" +
                          $"Clients ciblés: {campaign.TargetCustomersCount}\n" +
                          $"Créé par: {campaign.CreatedBy}",
                          "Détails de la campagne",
                          MessageBoxButton.OK,
                          MessageBoxImage.Information);
        }

        private void StatusFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ViewModel == null) return;
            
            if (sender is ComboBox comboBox && comboBox.SelectedItem is ComboBoxItem selectedItem)
            {
                string filter = selectedItem.Content?.ToString() ?? "Tous les statuts";
                ViewModel.FilterCampaignsByStatus(filter);
            }
        }

        private void TypeFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ViewModel == null) return;
            
            if (sender is ComboBox comboBox && comboBox.SelectedItem is ComboBoxItem selectedItem)
            {
                string filter = selectedItem.Content?.ToString() ?? "Tous les types";
                ViewModel.FilterCampaignsByType(filter);
            }
        }

        private void ExportCampaigns_Click(object sender, RoutedEventArgs e)
        {
            // TODO: Implémenter l'export des campagnes
            MessageBox.Show("Export des campagnes en cours...", "Export", 
                          MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void RefreshCampaigns_Click(object sender, RoutedEventArgs e)
        {
            LoadCampaigns();
            MessageBox.Show("Données actualisées", "Actualisation", 
                          MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ViewCampaign_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is MarketingCampaign campaign)
            {
                ViewCampaignDetails(campaign);
            }
        }

        private void EditCampaign_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is MarketingCampaign campaign)
            {
                try
                {
                    var editCampaignWindow = new AddMarketingCampaignWindow(campaign);
                    editCampaignWindow.Owner = Window.GetWindow(this);
                    
                    if (editCampaignWindow.ShowDialog() == true && editCampaignWindow.Campaign != null)
                    {
                        // Update the campaign using the service
                        ViewModel.UpdateCampaign(editCampaignWindow.Campaign);
                        
                        MessageBox.Show("Campagne modifiée avec succès !", 
                                      "Succès", 
                                      MessageBoxButton.OK, 
                                      MessageBoxImage.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erreur lors de la modification de la campagne: {ex.Message}", 
                                  "Erreur", 
                                  MessageBoxButton.OK, 
                                  MessageBoxImage.Error);
                }
            }
        }

        private void DeleteCampaign_Click(object sender, RoutedEventArgs e)
        {
            if (ViewModel == null) return;
            
            if (sender is Button button && button.Tag is MarketingCampaign campaign)
            {
                var result = MessageBox.Show($"Êtes-vous sûr de vouloir supprimer la campagne '{campaign.Name}' ?", 
                                           "Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Question);
                
                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        ViewModel.DeleteCampaign(campaign);
                        MessageBox.Show("Campagne supprimée avec succès", "Suppression", 
                                      MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Erreur lors de la suppression de la campagne: {ex.Message}", 
                                      "Erreur", 
                                      MessageBoxButton.OK, 
                                      MessageBoxImage.Error);
                    }
                }
            }
        }

        private void ConcludeCampaign_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is MarketingCampaign campaign)
            {
                ConcludeCampaignInternal(campaign);
            }
        }

        private void ConcludeCampaignFromToolbar_Click(object sender, RoutedEventArgs e)
        {
            if (CampaignsDataGrid.SelectedItem is MarketingCampaign selectedCampaign)
            {
                ConcludeCampaignInternal(selectedCampaign);
            }
            else
            {
                MessageBox.Show("Veuillez sélectionner une campagne à clôturer.", 
                              "Aucune sélection", 
                              MessageBoxButton.OK, 
                              MessageBoxImage.Warning);
            }
        }

        private void ConcludeCampaignInternal(MarketingCampaign campaign)
        {
            try
            {
                // Vérifier si la campagne peut être conclue
                if (!campaign.CanBeConcluded)
                {
                    MessageBox.Show($"La campagne '{campaign.Name}' ne peut pas être conclue dans son état actuel.\n" +
                                  "Seules les campagnes terminées ou en pause peuvent être conclues.", 
                                  "Impossible de conclure", 
                                  MessageBoxButton.OK, 
                                  MessageBoxImage.Warning);
                    return;
                }

                var concludeWindow = new ConcludeCampaignWindow(campaign);
                concludeWindow.Owner = Window.GetWindow(this);
                
                if (concludeWindow.ShowDialog() == true)
                {
                    // Recharger les campagnes pour refléter les changements
                    LoadCampaigns();
                    
                    MessageBox.Show("Campagne conclue avec succès !", 
                                  "Succès", 
                                  MessageBoxButton.OK, 
                                  MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la conclusion de la campagne: {ex.Message}", 
                              "Erreur", 
                              MessageBoxButton.OK, 
                              MessageBoxImage.Error);
            }
        }

        private void ViewResults_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is MarketingCampaign campaign)
            {
                try
                {
                    var resultsWindow = new CampaignResultsWindow(campaign.CampaignId);
                    resultsWindow.Owner = Window.GetWindow(this);
                    resultsWindow.ShowDialog();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erreur lors de l'affichage des résultats: {ex.Message}", 
                                  "Erreur", 
                                  MessageBoxButton.OK, 
                                  MessageBoxImage.Error);
                }
            }
        }

        private void DismissAlert_Click(object sender, RoutedEventArgs e)
        {
            if (ViewModel == null) return;
            
            if (sender is Button button && button.Tag is MarketingAlert alert)
            {
                ViewModel.DismissAlert(alert);
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}