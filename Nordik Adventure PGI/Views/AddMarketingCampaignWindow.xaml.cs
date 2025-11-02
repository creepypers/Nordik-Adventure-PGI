using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Services;

namespace Nordik_Adventure_PGI.Views
{
    public partial class AddMarketingCampaignWindow : Window
    {
        public MarketingCampaign? Campaign { get; private set; }
        private bool _isEditMode = false;

        public AddMarketingCampaignWindow()
        {
            InitializeComponent();
            LoadCustomers();
        }

        public AddMarketingCampaignWindow(MarketingCampaign campaignToEdit) : this()
        {
            _isEditMode = true;
            Campaign = campaignToEdit;
            LoadCampaignData();
            Title = "Modifier la Campagne Marketing";
            CreateCampaignButton.Content = "Modifier la Campagne";
        }

        private void LoadCustomers()
        {
            try
            {
                var customers = CustomerService.GetAllCustomers();
                // This would be used if we had customer selection UI
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erreur lors du chargement des clients: {ex.Message}");
            }
        }

        private void LoadCampaignData()
        {
            if (Campaign == null) return;

            CampaignNameTextBox.Text = Campaign.Name;
            DescriptionTextBox.Text = Campaign.Description;
            BudgetTextBox.Text = Campaign.Budget.ToString("F2");
            DurationTextBox.Text = Campaign.DurationInDays.ToString();

            // Set campaign type
            var uiType = MapServiceTypeToUIType(Campaign.Type);
            foreach (ComboBoxItem item in CampaignTypeComboBox.Items)
            {
                if (item.Content.ToString() == uiType)
                {
                    CampaignTypeComboBox.SelectedItem = item;
                    break;
                }
            }

            // Set status
            var uiStatus = MapServiceStatusToUIStatus(Campaign.Status);
            foreach (ComboBoxItem item in StatusComboBox.Items)
            {
                if (item.Content.ToString() == uiStatus)
                {
                    StatusComboBox.SelectedItem = item;
                    break;
                }
            }
        }

        private string MapUITypeToServiceType(string uiType)
        {
            return uiType switch
            {
                "Réseaux Sociaux" => "Réseaux sociaux",
                "Google Ads" => "Publicité",
                "Email Marketing" => "Email",
                "Affichage Web" => "Publicité",
                "Influenceurs" => "Réseaux sociaux",
                "Presse/Médias" => "Publicité",
                _ => "Email"
            };
        }

        private string MapServiceTypeToUIType(string serviceType)
        {
            return serviceType switch
            {
                "Réseaux sociaux" => "Réseaux Sociaux",
                "Publicité" => "Google Ads",
                "Email" => "Email Marketing",
                "Événement" => "Presse/Médias",
                _ => "Réseaux Sociaux"
            };
        }

        private string MapUIStatusToServiceStatus(string uiStatus)
        {
            return uiStatus switch
            {
                "Brouillon" => "Planifiée",
                "Active" => "Active",
                "En pause" => "En pause",
                _ => "Planifiée"
            };
        }

        private string MapServiceStatusToUIStatus(string serviceStatus)
        {
            return serviceStatus switch
            {
                "Planifiée" => "Brouillon",
                "Active" => "Active",
                "En pause" => "En pause",
                "Terminée" => "Active", // Map to closest available option
                "Annulée" => "En pause", // Map to closest available option
                _ => "Brouillon"
            };
        }

        private void CreateCampaign_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Validation
                if (string.IsNullOrWhiteSpace(CampaignNameTextBox.Text))
                {
                    MessageBox.Show("Veuillez saisir un nom de campagne.", "Validation", 
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    CampaignNameTextBox.Focus();
                    return;
                }

                if (!decimal.TryParse(BudgetTextBox.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal budget) || budget <= 0)
                {
                    MessageBox.Show("Veuillez saisir un budget valide.", "Validation", 
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    BudgetTextBox.Focus();
                    return;
                }

                if (!int.TryParse(DurationTextBox.Text, out int duration) || duration <= 0)
                {
                    MessageBox.Show("Veuillez saisir une durée valide en jours.", "Validation", 
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    DurationTextBox.Focus();
                    return;
                }

                // Create or update the campaign
                var campaignType = (CampaignTypeComboBox.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Email";
                var status = (StatusComboBox.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Planifiée";

                // Calculate dates based on duration
                var startDate = DateTime.Now.Date;
                var endDate = startDate.AddDays(duration);

                if (_isEditMode && Campaign != null)
                {
                    // Update existing campaign
                    Campaign.Name = CampaignNameTextBox.Text.Trim();
                    Campaign.Description = DescriptionTextBox.Text?.Trim() ?? "";
                    Campaign.Budget = budget;
                    Campaign.StartDate = startDate;
                    Campaign.EndDate = endDate;
                    Campaign.Type = MapUITypeToServiceType(campaignType);
                    Campaign.Status = MapUIStatusToServiceStatus(status);
                }
                else
                {
                    // Create new campaign
                    Campaign = new MarketingCampaign
                    {
                        Name = CampaignNameTextBox.Text.Trim(),
                        Description = DescriptionTextBox.Text?.Trim() ?? "",
                        Budget = budget,
                        StartDate = startDate,
                        EndDate = endDate,
                        Type = MapUITypeToServiceType(campaignType),
                        Status = MapUIStatusToServiceStatus(status),
                        CreatedBy = "admin", // This should come from current user context
                        TargetCustomers = new List<string>() // This could be populated from UI
                    };
                }

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la sauvegarde de la campagne: {ex.Message}", 
                              "Erreur", 
                              MessageBoxButton.OK, 
                              MessageBoxImage.Error);
            }
        }

        private string[] GetSelectedPlatforms()
        {
            var platforms = new System.Collections.Generic.List<string>();
            
            if (FacebookCheckBox.IsChecked == true) platforms.Add("Facebook");
            if (InstagramCheckBox.IsChecked == true) platforms.Add("Instagram");
            if (GoogleCheckBox.IsChecked == true) platforms.Add("Google Ads");
            if (YouTubeCheckBox.IsChecked == true) platforms.Add("YouTube");
            if (LinkedInCheckBox.IsChecked == true) platforms.Add("LinkedIn");
            if (EmailCheckBox.IsChecked == true) platforms.Add("Email");
            
            return platforms.ToArray();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Êtes-vous sûr de vouloir annuler ? Toutes les données saisies seront perdues.", 
                                       "Confirmation", 
                                       MessageBoxButton.YesNo, 
                                       MessageBoxImage.Question);
            
            if (result == MessageBoxResult.Yes)
            {
                DialogResult = false;
                Close();
            }
        }
    }
}