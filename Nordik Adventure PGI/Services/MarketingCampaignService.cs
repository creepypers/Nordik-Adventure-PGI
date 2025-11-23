using System;
using System.Collections.Generic;
using System.Linq;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Data;

namespace Nordik_Adventure_PGI.Services
{
    public static class MarketingCampaignService
    {
        public static List<MarketingCampaign> GetAllCampaigns()
        {
            using var context = new NordikContext();
            return context.MarketingCampaigns.ToList();
        }

        public static MarketingCampaign? GetCampaignById(int campaignId)
        {
            using var context = new NordikContext();
            return context.MarketingCampaigns.FirstOrDefault(c => c.CampaignId == campaignId);
        }

        public static void AddCampaign(MarketingCampaign campaign)
        {
            using var context = new NordikContext();
            campaign.CampaignId = 0;
            context.MarketingCampaigns.Add(campaign);
            context.SaveChanges();
        }

        public static void UpdateCampaign(MarketingCampaign campaign)
        {
            using var context = new NordikContext();
            var existing = context.MarketingCampaigns.FirstOrDefault(c => c.CampaignId == campaign.CampaignId);
            if (existing != null)
            {
                existing.Name = campaign.Name;
                existing.Description = campaign.Description;
                existing.StartDate = campaign.StartDate;
                existing.EndDate = campaign.EndDate;
                existing.Budget = campaign.Budget;
                existing.Status = campaign.Status;
                existing.Type = campaign.Type;
                existing.TargetAudience = campaign.TargetAudience;
                existing.ExpectedRevenue = campaign.ExpectedRevenue;
                existing.ActualCost = campaign.ActualCost;
                existing.ActualRevenue = campaign.ActualRevenue;
                existing.ROI = campaign.ROI;
                
                context.SaveChanges();
            }
        }

        public static void DeleteCampaign(int campaignId)
        {
            using var context = new NordikContext();
            var campaign = context.MarketingCampaigns.FirstOrDefault(c => c.CampaignId == campaignId);
            if (campaign != null)
            {
                context.MarketingCampaigns.Remove(campaign);
                context.SaveChanges();
            }
        }

        public static CampaignResultsReport GetCampaignResults(int campaignId)
        {
            using var context = new NordikContext();
            var campaign = context.MarketingCampaigns.FirstOrDefault(c => c.CampaignId == campaignId);
            if (campaign == null) return new CampaignResultsReport();

            return new CampaignResultsReport
            {
                CampaignName = campaign.Name,
                CampaignType = campaign.Type,
                StartDate = campaign.StartDate,
                EndDate = campaign.EndDate,
                Budget = campaign.Budget,
                ActualCost = campaign.ActualCost,
                Revenue = campaign.ActualRevenue,
                ROI = campaign.ROI,
                LeadsGenerated = campaign.LeadsGenerated,
                ConversionsAchieved = campaign.ConversionsAchieved,
                TotalSent = campaign.TotalSent,
                TotalResponses = campaign.TotalResponses,
                // TargetCustomersCount = int.Parse(campaign.TargetCustomers) // Assuming it stores count or parse logic needed
            };
        }

        public static void ConcludeCampaign(CampaignConclusionData data)
        {
            using var context = new NordikContext();
            var campaign = context.MarketingCampaigns.FirstOrDefault(c => c.CampaignId == data.CampaignId);
            if (campaign != null)
            {
                campaign.Status = "Terminée";
                campaign.EndDate = data.ConclusionDate;
                campaign.ActualCost = data.ActualCost;
                campaign.ActualRevenue = data.RevenueGenerated;
                campaign.LeadsGenerated = data.LeadsGenerated;
                campaign.ConversionsAchieved = data.ConversionsAchieved;
                
                // Update ROI
                if (data.ActualCost > 0)
                    campaign.ROI = (data.RevenueGenerated - data.ActualCost) / data.ActualCost * 100;
                else
                    campaign.ROI = 0;
                
                context.SaveChanges();

                // Create Accounting Entries for Campaign Cost
                if (campaign.ActualCost > 0)
                {
                    AccountingService.AddEntry(new AccountingEntry
                    {
                        Date = data.ConclusionDate,
                        Type = "Charge",
                        Category = "Marketing",
                        Description = $"Coût Campagne - {campaign.Name}",
                        Debit = campaign.ActualCost,
                        Credit = 0,
                        Account = "Publicité et promotion",
                        Reference = $"CAMP-{campaign.CampaignId}"
                    });

                    AccountingService.AddEntry(new AccountingEntry
                    {
                        Date = data.ConclusionDate,
                        Type = "Passif",
                        Category = "Dettes",
                        Description = $"Dette Fournisseur (Marketing) - {campaign.Name}",
                        Debit = 0,
                        Credit = campaign.ActualCost,
                        Account = "Comptes Fournisseurs",
                        Reference = $"CAMP-{campaign.CampaignId}"
                    });
                }
            }
        }
    }
}
