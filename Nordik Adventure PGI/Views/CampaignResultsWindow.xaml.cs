using System;
using System.Windows;
using System.Windows.Media;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Services;

namespace Nordik_Adventure_PGI.Views
{
    public partial class CampaignResultsWindow : Window
    {
        private CampaignResultsReport _report;

        public CampaignResultsWindow(string campaignId)
        {
            InitializeComponent();
            LoadCampaignResults(campaignId);
        }

        private void LoadCampaignResults(string campaignId)
        {
            try
            {
                _report = MarketingCampaignService.GetCampaignResults(campaignId);
                DisplayResults();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des résultats: {ex.Message}", 
                              "Erreur", 
                              MessageBoxButton.OK, 
                              MessageBoxImage.Error);
                Close();
            }
        }

        private void DisplayResults()
        {
            if (_report == null) return;

            // En-tête
            CampaignNameText.Text = _report.CampaignName;
            ConcludedDateText.Text = $"Conclue le: {_report.ConcludedDate:dd/MM/yyyy}";

            // Cartes KPI
            ROICard.Value = _report.FormattedROI;
            RevenueCard.Value = _report.FormattedRevenueGenerated;
            LeadsCard.Value = _report.LeadsGenerated.ToString();
            EfficiencyCard.Value = _report.EfficiencyStatus;

            // Définir les couleurs des cartes selon la performance
            SetCardColors();

            // Informations générales
            CampaignTypeText.Text = _report.CampaignType;
            DurationText.Text = $"{_report.DurationInDays} jours";
            TargetCustomersText.Text = _report.TargetCustomersCount.ToString();
            PeriodText.Text = $"{_report.StartDate:dd/MM/yyyy} - {_report.EndDate:dd/MM/yyyy}";
            ResponseRateText.Text = _report.FormattedResponseRate;
            CostPerLeadText.Text = _report.FormattedCostPerLead;

            // Analyse budgétaire
            PlannedBudgetText.Text = _report.FormattedPlannedBudget;
            ActualSpentText.Text = _report.FormattedActualSpent;
            BudgetVarianceText.Text = _report.FormattedBudgetVariance;
            BudgetVariancePercentText.Text = $"{_report.BudgetVariancePercentage:F1}%";

            // Colorer la variance selon si c'est positif ou négatif
            if (_report.BudgetVariance >= 0)
            {
                BudgetVarianceText.Foreground = new SolidColorBrush(Colors.Green);
                BudgetVariancePercentText.Foreground = new SolidColorBrush(Colors.Green);
            }
            else
            {
                BudgetVarianceText.Foreground = new SolidColorBrush(Colors.Red);
                BudgetVariancePercentText.Foreground = new SolidColorBrush(Colors.Red);
            }

            // Performance détaillée
            TotalSentText.Text = _report.TotalSent.ToString("N0");
            TotalResponsesText.Text = _report.TotalResponses.ToString("N0");
            CostPerResponseText.Text = _report.CostPerResponse.ToString("C", System.Globalization.CultureInfo.GetCultureInfo("fr-CA"));
            RevenuePerLeadText.Text = _report.RevenuePerLead.ToString("C", System.Globalization.CultureInfo.GetCultureInfo("fr-CA"));

            // Résumé et insights
            ConclusionSummaryText.Text = string.IsNullOrEmpty(_report.ConclusionSummary) ? "Aucun résumé disponible" : _report.ConclusionSummary;
            KeyInsightsText.Text = string.IsNullOrEmpty(_report.KeyInsights) ? "Aucun insight disponible" : _report.KeyInsights;
            RecommendationsText.Text = string.IsNullOrEmpty(_report.RecommendationsForFuture) ? "Aucune recommandation disponible" : _report.RecommendationsForFuture;
        }

        private void SetCardColors()
        {
            if (_report == null) return;

            // Couleur pour le ROI
            if (_report.ROI >= 100)
            {
                ROICard.Background = new SolidColorBrush(Color.FromRgb(232, 245, 233)); // Vert clair
            }
            else if (_report.ROI >= 50)
            {
                ROICard.Background = new SolidColorBrush(Color.FromRgb(255, 248, 225)); // Jaune clair
            }
            else if (_report.ROI >= 0)
            {
                ROICard.Background = new SolidColorBrush(Color.FromRgb(255, 243, 224)); // Orange clair
            }
            else
            {
                ROICard.Background = new SolidColorBrush(Color.FromRgb(255, 235, 238)); // Rouge clair
            }

            // Couleur pour l'efficacité
            switch (_report.EfficiencyStatus)
            {
                case "Excellente":
                    EfficiencyCard.Background = new SolidColorBrush(Color.FromRgb(232, 245, 233));
                    break;
                case "Très bonne":
                    EfficiencyCard.Background = new SolidColorBrush(Color.FromRgb(240, 248, 255));
                    break;
                case "Bonne":
                    EfficiencyCard.Background = new SolidColorBrush(Color.FromRgb(255, 248, 225));
                    break;
                case "Acceptable":
                    EfficiencyCard.Background = new SolidColorBrush(Color.FromRgb(255, 243, 224));
                    break;
                case "À améliorer":
                    EfficiencyCard.Background = new SolidColorBrush(Color.FromRgb(255, 235, 238));
                    break;
            }

            // Couleur pour les revenus (basée sur la rentabilité)
            if (_report.IsProfitable)
            {
                RevenueCard.Background = new SolidColorBrush(Color.FromRgb(232, 245, 233));
            }
            else
            {
                RevenueCard.Background = new SolidColorBrush(Color.FromRgb(255, 235, 238));
            }

            // Couleur pour les prospects (basée sur le coût par prospect)
            if (_report.CostPerLead <= 50) // Coût faible
            {
                LeadsCard.Background = new SolidColorBrush(Color.FromRgb(232, 245, 233));
            }
            else if (_report.CostPerLead <= 100) // Coût moyen
            {
                LeadsCard.Background = new SolidColorBrush(Color.FromRgb(255, 248, 225));
            }
            else // Coût élevé
            {
                LeadsCard.Background = new SolidColorBrush(Color.FromRgb(255, 243, 224));
            }
        }

        private void ExportResults_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // TODO: Implémenter l'export des résultats (PDF, Excel, etc.)
                MessageBox.Show("Fonctionnalité d'export en cours de développement.\n\n" +
                              "Les résultats seront exportés vers un fichier PDF ou Excel.", 
                              "Export", 
                              MessageBoxButton.OK, 
                              MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de l'export: {ex.Message}", 
                              "Erreur", 
                              MessageBoxButton.OK, 
                              MessageBoxImage.Error);
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}