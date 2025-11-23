using System;

namespace Nordik_Adventure_PGI.Models
{
    /// <summary>
    /// Report data for marketing campaign results
    /// </summary>
    public class CampaignResultsReport
    {
        public string CampaignName { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal Budget { get; set; }
        public decimal ActualCost { get; set; }
        public int LeadsGenerated { get; set; }
        public int ConversionsAchieved { get; set; }
        public decimal Revenue { get; set; }
        public decimal ROI { get; set; }
        public decimal ConversionRate => LeadsGenerated > 0 ? (decimal)ConversionsAchieved / LeadsGenerated * 100 : 0;
        public decimal CostPerLead => LeadsGenerated > 0 ? ActualCost / LeadsGenerated : 0;
        public decimal CostPerConversion => ConversionsAchieved > 0 ? ActualCost / ConversionsAchieved : 0;
    }
}
