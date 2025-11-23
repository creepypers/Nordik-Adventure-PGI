using System;
using System.ComponentModel.DataAnnotations;

namespace Nordik_Adventure_PGI.Models
{
    /// <summary>
    /// Represents a marketing campaign
    /// </summary>
    public class MarketingCampaign
    {
        [Key]
        public int CampaignId { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime StartDate { get; set; } = DateTime.Now;
        public DateTime? EndDate { get; set; }
        public decimal Budget { get; set; }
        public decimal ActualCost { get; set; }
        public string TargetAudience { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public decimal ExpectedRevenue { get; set; }
        public decimal ActualRevenue { get; set; }
        public string Channel { get; set; } = string.Empty; // Email, Social Media, Print, etc.
        public string Status { get; set; } = "Planifiée";
        public string Results { get; set; } = string.Empty;
        public decimal ROI { get; set; } // Return on Investment
        public int LeadsGenerated { get; set; }
        public int ConversionsAchieved { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public string TargetCustomers { get; set; } = string.Empty;
        public int TotalSent { get; set; }
        public int TotalResponses { get; set; }

        // Calculated properties
        public bool IsActive => Status == "En cours" && (!EndDate.HasValue || EndDate.Value >= DateTime.Now);
        public decimal ConversionRate => LeadsGenerated > 0 ? (decimal)ConversionsAchieved / LeadsGenerated * 100 : 0;
        public bool CanBeConcluded => Status != "Terminée" && Status != "Annulée";
        public string FormattedBudget => Budget.ToString("C");
        public int DurationInDays => EndDate.HasValue ? (EndDate.Value - StartDate).Days : 0;
        public string PeriodText => $"{StartDate:dd/MM/yyyy} - {(EndDate.HasValue ? EndDate.Value.ToString("dd/MM/yyyy") : "En cours")}";
        public int TargetCustomersCount => !string.IsNullOrEmpty(TargetCustomers) ? TargetCustomers.Split(',').Length : 0;
    }
}
