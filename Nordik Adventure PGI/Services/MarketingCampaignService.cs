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
    }
}
