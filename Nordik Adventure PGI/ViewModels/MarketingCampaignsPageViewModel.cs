using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows.Media;

namespace Nordik_Adventure_PGI.ViewModels
{
    public class MarketingCampaignsPageViewModel : INotifyPropertyChanged
    {
        private ObservableCollection<MarketingCampaign> _campaigns;
        private ObservableCollection<MarketingCampaign> _allCampaigns;
        private ObservableCollection<MarketingAlert> _alerts;

        public ObservableCollection<MarketingCampaign> Campaigns
        {
            get => _campaigns;
            set
            {
                _campaigns = value;
                OnPropertyChanged(nameof(Campaigns));
            }
        }

        public ObservableCollection<MarketingAlert> Alerts
        {
            get => _alerts;
            set
            {
                _alerts = value;
                OnPropertyChanged(nameof(Alerts));
            }
        }

        // KPI Properties
        public string ActiveCampaigns => _allCampaigns?.Count(c => c.Status == "Active").ToString() ?? "0";
        public string TotalBudget => _allCampaigns?.Sum(c => c.Budget).ToString("C") ?? "0 €";
        public string AverageROI => _allCampaigns?.Any() == true ? _allCampaigns.Average(c => c.ROI).ToString("P1") : "0%";
        public string TotalConversions => _allCampaigns?.Sum(c => c.Conversions).ToString("N0") ?? "0";

        public MarketingCampaignsPageViewModel()
        {
            Campaigns = new ObservableCollection<MarketingCampaign>();
            _allCampaigns = new ObservableCollection<MarketingCampaign>();
            Alerts = new ObservableCollection<MarketingAlert>();
        }

        public void LoadSampleData()
        {
            _allCampaigns.Clear();
            
            var sampleCampaigns = new[]
            {
                new MarketingCampaign
                {
                    Id = 1,
                    Name = "Aventure Hivernale 2024",
                    Description = "Promotion des activités d'hiver",
                    Status = "Active",
                    Budget = 15000,
                    Spent = 8500,
                    Impressions = 125000,
                    Conversions = 342,
                    ROI = 0.28
                },
                new MarketingCampaign
                {
                    Id = 2,
                    Name = "Été Nordique",
                    Description = "Campagne estivale pour les activités outdoor",
                    Status = "Active",
                    Budget = 25000,
                    Spent = 18200,
                    Impressions = 198000,
                    Conversions = 567,
                    ROI = 0.45
                },
                new MarketingCampaign
                {
                    Id = 3,
                    Name = "Black Friday Adventures",
                    Description = "Offres spéciales Black Friday",
                    Status = "Terminée",
                    Budget = 8000,
                    Spent = 7800,
                    Impressions = 89000,
                    Conversions = 234,
                    ROI = 0.15
                },
                new MarketingCampaign
                {
                    Id = 4,
                    Name = "Familles Aventurières",
                    Description = "Ciblage des familles avec enfants",
                    Status = "En pause",
                    Budget = 12000,
                    Spent = 4500,
                    Impressions = 67000,
                    Conversions = 123,
                    ROI = 0.08
                },
                new MarketingCampaign
                {
                    Id = 5,
                    Name = "Expéditions Extrêmes",
                    Description = "Promotion des activités à sensations fortes",
                    Status = "Brouillon",
                    Budget = 20000,
                    Spent = 0,
                    Impressions = 0,
                    Conversions = 0,
                    ROI = 0
                }
            };

            foreach (var campaign in sampleCampaigns)
            {
                _allCampaigns.Add(campaign);
            }

            Campaigns = new ObservableCollection<MarketingCampaign>(_allCampaigns);
            
            LoadSampleAlerts();
            UpdateKPIs();
        }

        private void LoadSampleAlerts()
        {
            Alerts.Clear();
            
            var sampleAlerts = new[]
            {
                new MarketingAlert
                {
                    Id = 1,
                    Title = "Budget Presque Épuisé",
                    Message = "La campagne 'Été Nordique' a utilisé 73% de son budget",
                    Type = "Warning",
                    Icon = "⚠️"
                },
                new MarketingAlert
                {
                    Id = 2,
                    Title = "ROI Faible Détecté",
                    Message = "La campagne 'Familles Aventurières' a un ROI de seulement 8%",
                    Type = "Error",
                    Icon = "🔴"
                },
                new MarketingAlert
                {
                    Id = 3,
                    Title = "Opportunité d'Optimisation",
                    Message = "Augmentez le budget de 'Aventure Hivernale 2024' pour maximiser les conversions",
                    Type = "Info",
                    Icon = "💡"
                }
            };

            foreach (var alert in sampleAlerts)
            {
                Alerts.Add(alert);
            }
        }

        public void FilterCampaignsByStatus(string status)
        {
            if (status == "Toutes les campagnes")
            {
                Campaigns = new ObservableCollection<MarketingCampaign>(_allCampaigns);
            }
            else
            {
                var filtered = _allCampaigns.Where(c => c.Status == status).ToList();
                Campaigns = new ObservableCollection<MarketingCampaign>(filtered);
            }
        }

        public void DeleteCampaign(MarketingCampaign campaign)
        {
            _allCampaigns.Remove(campaign);
            Campaigns.Remove(campaign);
            UpdateKPIs();
        }

        public void DismissAlert(MarketingAlert alert)
        {
            Alerts.Remove(alert);
        }

        private void UpdateKPIs()
        {
            OnPropertyChanged(nameof(ActiveCampaigns));
            OnPropertyChanged(nameof(TotalBudget));
            OnPropertyChanged(nameof(AverageROI));
            OnPropertyChanged(nameof(TotalConversions));
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class MarketingCampaign : INotifyPropertyChanged
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
        public decimal Budget { get; set; }
        public decimal Spent { get; set; }
        public int Impressions { get; set; }
        public int Conversions { get; set; }
        public double ROI { get; set; }

        public double SpentPercentage => Budget > 0 ? (double)(Spent / Budget) : 0;

        public Brush StatusColor
        {
            get
            {
                return Status switch
                {
                    "Active" => new SolidColorBrush(Color.FromRgb(76, 175, 80)),
                    "En pause" => new SolidColorBrush(Color.FromRgb(255, 152, 0)),
                    "Terminée" => new SolidColorBrush(Color.FromRgb(96, 125, 139)),
                    "Brouillon" => new SolidColorBrush(Color.FromRgb(158, 158, 158)),
                    _ => new SolidColorBrush(Color.FromRgb(96, 125, 139))
                };
            }
        }

        public Brush ROIColor
        {
            get
            {
                if (ROI >= 0.3) return new SolidColorBrush(Color.FromRgb(76, 175, 80));
                if (ROI >= 0.15) return new SolidColorBrush(Color.FromRgb(255, 152, 0));
                return new SolidColorBrush(Color.FromRgb(244, 67, 54));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class MarketingAlert : INotifyPropertyChanged
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public string Type { get; set; }
        public string Icon { get; set; }

        public Brush AlertColor
        {
            get
            {
                return Type switch
                {
                    "Error" => new SolidColorBrush(Color.FromRgb(244, 67, 54)),
                    "Warning" => new SolidColorBrush(Color.FromRgb(255, 152, 0)),
                    "Info" => new SolidColorBrush(Color.FromRgb(33, 150, 243)),
                    _ => new SolidColorBrush(Color.FromRgb(96, 125, 139))
                };
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}