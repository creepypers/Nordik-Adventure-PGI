using System;

namespace Nordik_Adventure_PGI.Models
{
    /// <summary>
    /// Données nécessaires pour conclure une campagne marketing
    /// </summary>
    public class CampaignConclusionData
    {
        /// <summary>
        /// Résumé de conclusion de la campagne
        /// </summary>
        public string ConclusionSummary { get; set; } = string.Empty;

        /// <summary>
        /// Montant réellement dépensé pour la campagne
        /// </summary>
        public decimal ActualSpent { get; set; }

        /// <summary>
        /// Nombre de prospects générés par la campagne
        /// </summary>
        public int LeadsGenerated { get; set; }

        /// <summary>
        /// Revenus générés par la campagne
        /// </summary>
        public decimal RevenueGenerated { get; set; }

        /// <summary>
        /// Insights clés tirés de la campagne (optionnel)
        /// </summary>
        public string? KeyInsights { get; set; }

        /// <summary>
        /// Recommandations pour les futures campagnes (optionnel)
        /// </summary>
        public string? RecommendationsForFuture { get; set; }

        /// <summary>
        /// Nombre final total d'envois (optionnel, pour mise à jour)
        /// </summary>
        public int? FinalTotalSent { get; set; }

        /// <summary>
        /// Nombre final total de réponses (optionnel, pour mise à jour)
        /// </summary>
        public int? FinalTotalResponses { get; set; }
    }
}