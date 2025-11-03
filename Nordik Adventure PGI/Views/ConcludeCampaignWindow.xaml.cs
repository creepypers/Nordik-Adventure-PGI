using System;
using System.Globalization;
using System.Windows;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Services;

namespace Nordik_Adventure_PGI.Views
{
    public partial class ConcludeCampaignWindow : Window
    {
        private MarketingCampaign _campaign;

        public ConcludeCampaignWindow(MarketingCampaign campaign)
        {
            InitializeComponent();
            _campaign = campaign ?? throw new ArgumentNullException(nameof(campaign));
            LoadCampaignInfo();
        }

        private void LoadCampaignInfo()
        {
            CampaignNameText.Text = _campaign.Name;
            CampaignTypeText.Text = _campaign.Type;
            CampaignStatusText.Text = _campaign.Status;
            PlannedBudgetText.Text = _campaign.FormattedBudget;
            PeriodText.Text = _campaign.PeriodText;
            DescriptionText.Text = _campaign.Description;

            // Pré-remplir avec les données existantes si disponibles
            if (_campaign.TotalSent > 0)
            {
                FinalTotalSentTextBox.Text = _campaign.TotalSent.ToString();
            }

            if (_campaign.TotalResponses > 0)
            {
                FinalTotalResponsesTextBox.Text = _campaign.TotalResponses.ToString();
            }
        }

        private void ConcludeCampaign_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Valider les champs obligatoires
                if (!ValidateRequiredFields())
                {
                    return;
                }

                // Créer les données de conclusion
                var conclusionData = new CampaignConclusionData
                {
                    ConclusionSummary = ConclusionSummaryTextBox.Text.Trim(),
                    ActualSpent = ParseDecimal(ActualSpentTextBox.Text),
                    LeadsGenerated = ParseInt(LeadsGeneratedTextBox.Text),
                    RevenueGenerated = ParseDecimal(RevenueGeneratedTextBox.Text),
                    KeyInsights = string.IsNullOrWhiteSpace(KeyInsightsTextBox.Text) ? null : KeyInsightsTextBox.Text.Trim(),
                    RecommendationsForFuture = string.IsNullOrWhiteSpace(RecommendationsTextBox.Text) ? null : RecommendationsTextBox.Text.Trim()
                };

                // Ajouter les données de performance si saisies
                if (!string.IsNullOrWhiteSpace(FinalTotalSentTextBox.Text))
                {
                    conclusionData.FinalTotalSent = ParseInt(FinalTotalSentTextBox.Text);
                }

                if (!string.IsNullOrWhiteSpace(FinalTotalResponsesTextBox.Text))
                {
                    conclusionData.FinalTotalResponses = ParseInt(FinalTotalResponsesTextBox.Text);
                }

                // Conclure la campagne via le service
                MarketingCampaignService.ConcludeCampaign(_campaign.CampaignId, conclusionData);

                DialogResult = true;
                Close();
            }
            catch (ServiceException ex)
            {
                MessageBox.Show($"Erreur de validation: {ex.Message}", 
                              "Erreur", 
                              MessageBoxButton.OK, 
                              MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la conclusion de la campagne: {ex.Message}", 
                              "Erreur", 
                              MessageBoxButton.OK, 
                              MessageBoxImage.Error);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private bool ValidateRequiredFields()
        {
            // Vérifier le résumé de conclusion
            if (string.IsNullOrWhiteSpace(ConclusionSummaryTextBox.Text))
            {
                MessageBox.Show("Le résumé de conclusion est obligatoire.", 
                              "Champ obligatoire", 
                              MessageBoxButton.OK, 
                              MessageBoxImage.Warning);
                ConclusionSummaryTextBox.Focus();
                return false;
            }

            // Vérifier le montant dépensé
            if (string.IsNullOrWhiteSpace(ActualSpentTextBox.Text) || !IsValidDecimal(ActualSpentTextBox.Text))
            {
                MessageBox.Show("Veuillez saisir un montant dépensé valide.", 
                              "Champ obligatoire", 
                              MessageBoxButton.OK, 
                              MessageBoxImage.Warning);
                ActualSpentTextBox.Focus();
                return false;
            }

            // Vérifier que le montant dépensé n'est pas négatif
            if (ParseDecimal(ActualSpentTextBox.Text) < 0)
            {
                MessageBox.Show("Le montant dépensé ne peut pas être négatif.", 
                              "Valeur invalide", 
                              MessageBoxButton.OK, 
                              MessageBoxImage.Warning);
                ActualSpentTextBox.Focus();
                return false;
            }

            // Vérifier les revenus générés
            if (string.IsNullOrWhiteSpace(RevenueGeneratedTextBox.Text) || !IsValidDecimal(RevenueGeneratedTextBox.Text))
            {
                MessageBox.Show("Veuillez saisir un montant de revenus générés valide.", 
                              "Champ obligatoire", 
                              MessageBoxButton.OK, 
                              MessageBoxImage.Warning);
                RevenueGeneratedTextBox.Focus();
                return false;
            }

            // Vérifier que les revenus ne sont pas négatifs
            if (ParseDecimal(RevenueGeneratedTextBox.Text) < 0)
            {
                MessageBox.Show("Les revenus générés ne peuvent pas être négatifs.", 
                              "Valeur invalide", 
                              MessageBoxButton.OK, 
                              MessageBoxImage.Warning);
                RevenueGeneratedTextBox.Focus();
                return false;
            }

            // Vérifier le nombre de prospects
            if (string.IsNullOrWhiteSpace(LeadsGeneratedTextBox.Text) || !IsValidInt(LeadsGeneratedTextBox.Text))
            {
                MessageBox.Show("Veuillez saisir un nombre de prospects générés valide.", 
                              "Champ obligatoire", 
                              MessageBoxButton.OK, 
                              MessageBoxImage.Warning);
                LeadsGeneratedTextBox.Focus();
                return false;
            }

            // Vérifier que le nombre de prospects n'est pas négatif
            if (ParseInt(LeadsGeneratedTextBox.Text) < 0)
            {
                MessageBox.Show("Le nombre de prospects générés ne peut pas être négatif.", 
                              "Valeur invalide", 
                              MessageBoxButton.OK, 
                              MessageBoxImage.Warning);
                LeadsGeneratedTextBox.Focus();
                return false;
            }

            // Valider les champs optionnels s'ils sont remplis
            if (!string.IsNullOrWhiteSpace(FinalTotalSentTextBox.Text) && !IsValidInt(FinalTotalSentTextBox.Text))
            {
                MessageBox.Show("Le nombre final d'envois doit être un nombre entier valide.", 
                              "Valeur invalide", 
                              MessageBoxButton.OK, 
                              MessageBoxImage.Warning);
                FinalTotalSentTextBox.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(FinalTotalResponsesTextBox.Text) && !IsValidInt(FinalTotalResponsesTextBox.Text))
            {
                MessageBox.Show("Le nombre final de réponses doit être un nombre entier valide.", 
                              "Valeur invalide", 
                              MessageBoxButton.OK, 
                              MessageBoxImage.Warning);
                FinalTotalResponsesTextBox.Focus();
                return false;
            }

            // Vérifier que les réponses ne dépassent pas les envois
            if (!string.IsNullOrWhiteSpace(FinalTotalSentTextBox.Text) && 
                !string.IsNullOrWhiteSpace(FinalTotalResponsesTextBox.Text))
            {
                int sent = ParseInt(FinalTotalSentTextBox.Text);
                int responses = ParseInt(FinalTotalResponsesTextBox.Text);

                if (responses > sent)
                {
                    MessageBox.Show("Le nombre de réponses ne peut pas dépasser le nombre d'envois.", 
                                  "Valeur invalide", 
                                  MessageBoxButton.OK, 
                                  MessageBoxImage.Warning);
                    FinalTotalResponsesTextBox.Focus();
                    return false;
                }
            }

            return true;
        }

        private bool IsValidDecimal(string value)
        {
            return decimal.TryParse(value, NumberStyles.Currency, CultureInfo.GetCultureInfo("fr-CA"), out _) ||
                   decimal.TryParse(value, out _);
        }

        private bool IsValidInt(string value)
        {
            return int.TryParse(value, out _);
        }

        private decimal ParseDecimal(string value)
        {
            if (decimal.TryParse(value, NumberStyles.Currency, CultureInfo.GetCultureInfo("fr-CA"), out decimal result))
                return result;
            
            if (decimal.TryParse(value, out result))
                return result;

            return 0;
        }

        private int ParseInt(string value)
        {
            return int.TryParse(value, out int result) ? result : 0;
        }
    }
}