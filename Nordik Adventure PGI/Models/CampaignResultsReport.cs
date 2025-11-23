using System;

namespace Nordik_Adventure_PGI.Models
{
    /// <summary>
    /// Report data for marketing campaign results
    /// </summary>
    public class CampaignResultsReport
    {
        public string CampaignName { get; set; } = string.Empty;
        public string CampaignType { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime ConcludedDate { get; set; } = DateTime.Now;
        public decimal Budget { get; set; }
        public decimal ActualCost { get; set; }
        public int LeadsGenerated { get; set; }
        public int ConversionsAchieved { get; set; }
        public decimal Revenue { get; set; }
        public decimal ROI { get; set; }
        public int TargetCustomersCount { get; set; }
        public int TotalSent { get; set; }
        public int TotalResponses { get; set; }
        public string ConclusionSummary { get; set; } = string.Empty;
        public string KeyInsights { get; set; } = string.Empty;
        public string RecommendationsForFuture { get; set; } = string.Empty;

        // Calculated properties
        public int DurationInDays => (EndDate.HasValue ? (EndDate.Value - StartDate).Days : (DateTime.Now - StartDate).Days);
        public decimal ConversionRate => LeadsGenerated > 0 ? (decimal)ConversionsAchieved / LeadsGenerated * 100 : 0;
        public decimal CostPerLead => LeadsGenerated > 0 ? ActualCost / LeadsGenerated : 0;
        public decimal CostPerConversion => ConversionsAchieved > 0 ? ActualCost / ConversionsAchieved : 0;
        public decimal CostPerResponse => TotalResponses > 0 ? ActualCost / TotalResponses : 0;
        public decimal RevenuePerLead => LeadsGenerated > 0 ? Revenue / LeadsGenerated : 0;
        public decimal BudgetVariance => Budget - ActualCost;
        public decimal BudgetVariancePercentage => Budget > 0 ? (BudgetVariance / Budget) * 100 : 0;
        public bool IsProfitable => ROI > 0;
        public string EfficiencyStatus => ROI > 0 ? "Efficient" : "Inefficient";

        // Formatted properties
        public string FormattedROI => $"{ROI:P2}";
        public string FormattedRevenueGenerated => $"{Revenue:C}";
        public string FormattedResponseRate => TotalSent > 0 ? $"{(double)TotalResponses / TotalSent:P2}" : "0%";
        public string FormattedCostPerLead => $"{CostPerLead:C}";
        public string FormattedPlannedBudget => $"{Budget:C}";
        public string FormattedActualSpent => $"{ActualCost:C}";
        public string FormattedBudgetVariance => $"{BudgetVariance:C}";
        public string PeriodText => $"{StartDate:d} - {EndDate:d}";
    }
}
