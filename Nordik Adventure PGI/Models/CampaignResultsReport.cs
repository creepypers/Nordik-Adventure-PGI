using System;

namespace Nordik_Adventure_PGI.Models
{
    /// <summary>
    /// Rapport détaillé des résultats d'une campagne marketing conclue
    /// </summary>
    public class CampaignResultsReport
    {
        /// <summary>
        /// Identifiant de la campagne
        /// </summary>
        public string CampaignId { get; set; } = string.Empty;

        /// <summary>
        /// Nom de la campagne
        /// </summary>
        public string CampaignName { get; set; } = string.Empty;

        /// <summary>
        /// Type de campagne
        /// </summary>
        public string CampaignType { get; set; } = string.Empty;

        /// <summary>
        /// Date de début de la campagne
        /// </summary>
        public DateTime StartDate { get; set; }

        /// <summary>
        /// Date de fin de la campagne
        /// </summary>
        public DateTime EndDate { get; set; }

        /// <summary>
        /// Date de conclusion de la campagne
        /// </summary>
        public DateTime ConcludedDate { get; set; }

        /// <summary>
        /// Budget planifié
        /// </summary>
        public decimal PlannedBudget { get; set; }

        /// <summary>
        /// Montant réellement dépensé
        /// </summary>
        public decimal ActualSpent { get; set; }

        /// <summary>
        /// Variance budgétaire (budget - dépensé)
        /// </summary>
        public decimal BudgetVariance { get; set; }

        /// <summary>
        /// Variance budgétaire en pourcentage
        /// </summary>
        public decimal BudgetVariancePercentage { get; set; }

        /// <summary>
        /// Nombre de clients ciblés
        /// </summary>
        public int TargetCustomersCount { get; set; }

        /// <summary>
        /// Nombre total d'envois
        /// </summary>
        public int TotalSent { get; set; }

        /// <summary>
        /// Nombre total de réponses
        /// </summary>
        public int TotalResponses { get; set; }

        /// <summary>
        /// Taux de réponse en pourcentage
        /// </summary>
        public decimal ResponseRate { get; set; }

        /// <summary>
        /// Nombre de prospects générés
        /// </summary>
        public int LeadsGenerated { get; set; }

        /// <summary>
        /// Revenus générés
        /// </summary>
        public decimal RevenueGenerated { get; set; }

        /// <summary>
        /// Retour sur investissement en pourcentage
        /// </summary>
        public decimal ROI { get; set; }

        /// <summary>
        /// Coût par prospect généré
        /// </summary>
        public decimal CostPerLead { get; set; }

        /// <summary>
        /// Coût par réponse
        /// </summary>
        public decimal CostPerResponse { get; set; }

        /// <summary>
        /// Revenus par prospect
        /// </summary>
        public decimal RevenuePerLead { get; set; }

        /// <summary>
        /// Statut d'efficacité de la campagne
        /// </summary>
        public string EfficiencyStatus { get; set; } = string.Empty;

        /// <summary>
        /// Résumé de conclusion
        /// </summary>
        public string ConclusionSummary { get; set; } = string.Empty;

        /// <summary>
        /// Insights clés
        /// </summary>
        public string KeyInsights { get; set; } = string.Empty;

        /// <summary>
        /// Recommandations pour le futur
        /// </summary>
        public string RecommendationsForFuture { get; set; } = string.Empty;

        /// <summary>
        /// Durée de la campagne en jours
        /// </summary>
        public int DurationInDays => (EndDate - StartDate).Days;

        /// <summary>
        /// Budget formaté pour l'affichage
        /// </summary>
        public string FormattedPlannedBudget => PlannedBudget.ToString("C", System.Globalization.CultureInfo.GetCultureInfo("fr-CA"));

        /// <summary>
        /// Montant dépensé formaté pour l'affichage
        /// </summary>
        public string FormattedActualSpent => ActualSpent.ToString("C", System.Globalization.CultureInfo.GetCultureInfo("fr-CA"));

        /// <summary>
        /// Variance budgétaire formatée pour l'affichage
        /// </summary>
        public string FormattedBudgetVariance => BudgetVariance.ToString("C", System.Globalization.CultureInfo.GetCultureInfo("fr-CA"));

        /// <summary>
        /// Revenus générés formatés pour l'affichage
        /// </summary>
        public string FormattedRevenueGenerated => RevenueGenerated.ToString("C", System.Globalization.CultureInfo.GetCultureInfo("fr-CA"));

        /// <summary>
        /// ROI formaté pour l'affichage
        /// </summary>
        public string FormattedROI => $"{ROI:F2}%";

        /// <summary>
        /// Coût par prospect formaté pour l'affichage
        /// </summary>
        public string FormattedCostPerLead => CostPerLead.ToString("C", System.Globalization.CultureInfo.GetCultureInfo("fr-CA"));

        /// <summary>
        /// Taux de réponse formaté pour l'affichage
        /// </summary>
        public string FormattedResponseRate => $"{ResponseRate:F2}%";

        /// <summary>
        /// Indique si la campagne a respecté le budget
        /// </summary>
        public bool IsWithinBudget => ActualSpent <= PlannedBudget;

        /// <summary>
        /// Indique si la campagne a été rentable
        /// </summary>
        public bool IsProfitable => ROI > 0;
    }
}