using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Nordik_Adventure_PGI.ViewModels;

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
                ViewModel.LoadSampleData();
            }
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (ViewModel == null) return;

            var searchText = SearchBox.Text.ToLower();
            var filtered = ViewModel.Campaigns.Where(camp =>
                camp.Name.ToLower().Contains(searchText) ||
                camp.Description.ToLower().Contains(searchText)
            ).ToList();

            CampaignsDataGrid.ItemsSource = filtered;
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
            var addCampaignWindow = new AddMarketingCampaignWindow();
            addCampaignWindow.Owner = Window.GetWindow(this);
            
            if (addCampaignWindow.ShowDialog() == true)
            {
                // Actualiser la liste des campagnes
                LoadCampaigns();
                MessageBox.Show("Campagne ajoutée avec succès !", 
                              "Succès", 
                              MessageBoxButton.OK, 
                              MessageBoxImage.Information);
            }
        }

        private void ViewCampaignDetails(MarketingCampaign campaign)
        {
            MessageBox.Show($"Détails de la campagne:\n\n" +
                          $"Nom: {campaign.Name}\n" +
                          $"Description: {campaign.Description}\n" +
                          $"Statut: {campaign.Status}\n" +
                          $"Budget: {campaign.Budget:C}\n" +
                          $"Dépensé: {campaign.Spent:C}\n" +
                          $"Impressions: {campaign.Impressions:N0}\n" +
                          $"Conversions: {campaign.Conversions:N0}\n" +
                          $"ROI: {campaign.ROI:P1}",
                          "Détails de la campagne",
                          MessageBoxButton.OK,
                          MessageBoxImage.Information);
        }

        private void StatusFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ViewModel == null) return;
            
            if (sender is ComboBox comboBox && comboBox.SelectedItem is ComboBoxItem selectedItem)
            {
                string filter = selectedItem.Content?.ToString() ?? "Toutes les campagnes";
                ViewModel.FilterCampaignsByStatus(filter);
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
                // TODO: Ouvrir la fenêtre d'édition de la campagne
                MessageBox.Show($"Édition de la campagne: {campaign.Name}", "Édition", 
                              MessageBoxButton.OK, MessageBoxImage.Information);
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
                    ViewModel.DeleteCampaign(campaign);
                    MessageBox.Show("Campagne supprimée avec succès", "Suppression", 
                                  MessageBoxButton.OK, MessageBoxImage.Information);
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

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}