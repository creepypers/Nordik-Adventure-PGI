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
    }
}
