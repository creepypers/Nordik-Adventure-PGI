using System.Collections.ObjectModel;
using Nordik_Adventure_PGI.Models;
using System.Linq;

namespace Nordik_Adventure_PGI.ViewModels
{
    /// <summary>
    /// ViewModel for the Marketing Campaigns Page
    /// </summary>
    public class MarketingCampaignsPageViewModel : ViewModelBase
    {
        private ObservableCollection<MarketingCampaign> _campaigns;
        private ObservableCollection<MarketingAlert> _alerts;

        public MarketingCampaignsPageViewModel()
        {
            _campaigns = new ObservableCollection<MarketingCampaign>();
            _alerts = new ObservableCollection<MarketingAlert>();
            LoadCampaigns();
            LoadAlerts();
        }

        public ObservableCollection<MarketingCampaign> Campaigns
        {
            get => _campaigns;
            set => SetProperty(ref _campaigns, value);
        }

        public ObservableCollection<MarketingAlert> Alerts
        {
            get => _alerts;
            set => SetProperty(ref _alerts, value);
        }

        public void LoadCampaigns()
        {
            // TODO: Load from MarketingCampaignService when implemented
            // For now, just clear or load dummy data
            Campaigns.Clear();
            // Add dummy data for testing if needed
        }

        private void LoadAlerts()
        {
            Alerts.Clear();
            Alerts.Add(new MarketingAlert { Title = "Budget dépassé", Message = "La campagne 'Été 2024' a dépassé son budget.", Severity = "Warning" });
        }

        public void CreateCampaign(MarketingCampaign campaign)
        {
            // TODO: Call Service
            Campaigns.Add(campaign);
        }

        public void UpdateCampaign(MarketingCampaign campaign)
        {
            // TODO: Call Service
            var existing = Campaigns.FirstOrDefault(c => c.CampaignId == campaign.CampaignId);
            if (existing != null)
            {
                int index = Campaigns.IndexOf(existing);
                Campaigns[index] = campaign;
            }
        }

        public void DeleteCampaign(MarketingCampaign campaign)
        {
            // TODO: Call Service
            Campaigns.Remove(campaign);
        }

        public void FilterCampaignsByStatus(string filter)
        {
            // TODO: Implement filtering logic
            // This might require keeping a separate list of all campaigns
        }

        public void FilterCampaignsByType(string filter)
        {
            // TODO: Implement filtering logic
        }

        public void DismissAlert(MarketingAlert alert)
        {
            Alerts.Remove(alert);
        }
    }
}
