using System;

namespace Nordik_Adventure_PGI.Models
{
    public class CampaignConclusionData
    {
        public int CampaignId { get; set; }
        public DateTime ConclusionDate { get; set; }
        public decimal ActualCost { get; set; }
        public int LeadsGenerated { get; set; }
        public int ConversionsAchieved { get; set; }
        public decimal RevenueGenerated { get; set; }
        public string Summary { get; set; } = string.Empty;
        public string KeyInsights { get; set; } = string.Empty;
        public string Recommendations { get; set; } = string.Empty;

        // Mapped properties for compatibility
        public string ConclusionSummary { get => Summary; set => Summary = value; }
        public decimal ActualSpent { get => ActualCost; set => ActualCost = value; }
        public string RecommendationsForFuture { get => Recommendations; set => Recommendations = value; }
        public int FinalTotalSent { get; set; }
        public int FinalTotalResponses { get; set; }
    }
}
