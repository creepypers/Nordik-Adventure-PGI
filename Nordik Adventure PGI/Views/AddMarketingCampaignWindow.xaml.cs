using System;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Nordik_Adventure_PGI.Views
{
    public partial class AddMarketingCampaignWindow : Window
    {
        public AddMarketingCampaignWindow()
        {
            InitializeComponent();
        }

        private void CreateCampaign_Click(object sender, RoutedEventArgs e)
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
                MessageBox.Show("Veuillez saisir une durée valide.", "Validation", 
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                DurationTextBox.Focus();
                return;
            }

            // Vérifier qu'au moins une plateforme est sélectionnée
            var platforms = GetSelectedPlatforms();
            if (!platforms.Any())
            {
                MessageBox.Show("Veuillez sélectionner au moins une plateforme.", "Validation", 
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Créer la campagne
            var campaignType = (CampaignTypeComboBox.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Réseaux Sociaux";
            var status = (StatusComboBox.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Brouillon";
            var targetAudience = (TargetAudienceComboBox.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Aventuriers 25-45 ans";
            
            int.TryParse(ConversionsTargetTextBox.Text, out int conversionsTarget);

            var message = $"Campagne créée avec succès !\n\n" +
                         $"Nom : {CampaignNameTextBox.Text}\n" +
                         $"Type : {campaignType}\n" +
                         $"Statut : {status}\n" +
                         $"Budget : {budget:C}\n" +
                         $"Durée : {duration} jours\n" +
                         $"Public cible : {targetAudience}\n" +
                         $"Objectif conversions : {conversionsTarget}\n" +
                         $"Plateformes : {string.Join(", ", platforms)}";

            MessageBox.Show(message, "Campagne Créée", 
                          MessageBoxButton.OK, MessageBoxImage.Information);

            DialogResult = true;
            Close();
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