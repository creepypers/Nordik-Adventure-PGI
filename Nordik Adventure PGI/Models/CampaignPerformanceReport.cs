using System;
using System.Collections.Generic;

namespace Nordik_Adventure_PGI.Models
{
    /// <summary>
    /// Rapport de performance global pour toutes les campagnes marketing
    /// </summary>
    public class CampaignPerformanceReport
    {
        /// <summary>
        /// Date de génération du rapport
        /// </summary>
        public DateTime ReportGeneratedDate { get; set; }

        /// <summary>
        /// Date de début de la période analysée
        /// </summary>
        public DateTime? PeriodStart { get; set; }

        /// <summary>
        /// Date de fin de la période analysée
        /// </summary>
        public DateTime? PeriodEnd { get; set; }

        /// <summary>
        /// Nombre total de campagnes analysées
        /// </summary>
        public int TotalCampaigns { get; set; }

        /// <summary>
        /// Budget total planifié
        /// </summary>
        public decimal TotalPlannedBudget { get; set; }

        /// <summary>
        /// Montant total réellement dépensé
        /// </summary>
        public decimal TotalActualSpent { get; set; }

        /// <summary>
        /// Revenus totaux générés
        /// </summary>
        public decimal TotalRevenueGenerated { get; set; }

        /// <summary>
        /// Nombre total de prospects générés
        /// </summary>
        public int TotalLeadsGenerated { get; set; }

        /// <summary>
        /// Nombre total d'envois
        /// </summary>
        public int TotalResponsesSent { get; set; }

        /// <summary>
        /// Nombre total de réponses reçues
        /// </summary>
        public int TotalResponsesReceived { get; set; }

        /// <summary>
        /// ROI moyen de toutes les campagnes
        /// </summary>
        public decimal AverageROI { get; set; }

        /// <summary>
        /// Taux de réponse moyen
        /// </summary>
        public decimal AverageResponseRate { get; set; }

        /// <summary>
        /// Coût moyen par prospect
        /// </summary>
        public decimal AverageCostPerLead { get; set; }

        /// <summary>
        /// Nom de la campagne la plus performante
        /// </summary>
        public string BestPerformingCampaign { get; set; } = string.Empty;

        /// <summary>
        /// Nom de la campagne la moins performante
        /// </summary>
        public string WorstPerformingCampaign { get; set; } = string.Empty;

        /// <summary>
        /// Répartition des campagnes par type
        /// </summary>
        public Dictionary<string, int> CampaignsByType { get; set; } = new();

        /// <summary>
        /// Répartition des campagnes par niveau d'efficacité
        /// </summary>
        public Dictionary<string, int> CampaignsByEfficiency { get; set; } = new();

        /// <summary>
        /// ROI global de toutes les campagnes
        /// </summary>
        public decimal OverallROI => TotalActualSpent > 0 ? ((TotalRevenueGenerated - TotalActualSpent) / TotalActualSpent) * 100 : 0;

        /// <summary>
        /// Taux de réponse global
        /// </summary>
        public decimal OverallResponseRate => TotalResponsesSent > 0 ? ((decimal)TotalResponsesReceived / TotalResponsesSent) * 100 : 0;

        /// <summary>
        /// Variance budgétaire totale
        /// </summary>
        public decimal TotalBudgetVariance => TotalPlannedBudget - TotalActualSpent;

        /// <summary>
        /// Variance budgétaire en pourcentage
        /// </summary>
        public decimal TotalBudgetVariancePercentage => TotalPlannedBudget > 0 ? (TotalBudgetVariance / TotalPlannedBudget) * 100 : 0;

        /// <summary>
        /// Coût global par prospect
        /// </summary>
        public decimal OverallCostPerLead => TotalLeadsGenerated > 0 ? TotalActualSpent / TotalLeadsGenerated : 0;

        /// <summary>
        /// Revenus moyens par campagne
        /// </summary>
        public decimal AverageRevenuePerCampaign => TotalCampaigns > 0 ? TotalRevenueGenerated / TotalCampaigns : 0;

        /// <summary>
        /// Budget formaté pour l'affichage
        /// </summary>
        public string FormattedTotalPlannedBudget => TotalPlannedBudget.ToString("C", System.Globalization.CultureInfo.GetCultureInfo("fr-CA"));

        /// <summary>
        /// Montant dépensé formaté pour l'affichage
        /// </summary>
        public string FormattedTotalActualSpent => TotalActualSpent.ToString("C", System.Globalization.CultureInfo.GetCultureInfo("fr-CA"));

        /// <summary>
        /// Revenus formatés pour l'affichage
        /// </summary>
        public string FormattedTotalRevenueGenerated => TotalRevenueGenerated.ToString("C", System.Globalization.CultureInfo.GetCultureInfo("fr-CA"));

        /// <summary>
        /// ROI global formaté pour l'affichage
        /// </summary>
        public string FormattedOverallROI => $"{OverallROI:F2}%";

        /// <summary>
        /// Taux de réponse global formaté pour l'affichage
        /// </summary>
        public string FormattedOverallResponseRate => $"{OverallResponseRate:F2}%";

        /// <summary>
        /// Période analysée formatée pour l'affichage
        /// </summary>
        public string FormattedPeriod
        {
            get
            {
                if (PeriodStart.HasValue && PeriodEnd.HasValue)
                    return $"Du {PeriodStart.Value:dd/MM/yyyy} au {PeriodEnd.Value:dd/MM/yyyy}";
                if (PeriodStart.HasValue)
                    return $"Depuis le {PeriodStart.Value:dd/MM/yyyy}";
                if (PeriodEnd.HasValue)
                    return $"Jusqu'au {PeriodEnd.Value:dd/MM/yyyy}";
                return "Toutes les périodes";
            }
        }
    }
}