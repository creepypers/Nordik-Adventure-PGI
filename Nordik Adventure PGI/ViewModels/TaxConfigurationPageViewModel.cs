using System;
using System.Collections.ObjectModel;
using System.Linq;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Services;

namespace Nordik_Adventure_PGI.ViewModels
{
    /// <summary>
    /// ViewModel for the Tax Configuration Page
    /// </summary>
    public class TaxConfigurationPageViewModel : ViewModelBase
    {
        private ObservableCollection<TaxConfiguration> _taxConfigurations;
        private int _activeTaxesCount;
        private decimal _currentTPSRate;
        private decimal _currentTVQRate;
        private DateTime _lastUpdateDate;

        public TaxConfigurationPageViewModel()
        {
            _taxConfigurations = new ObservableCollection<TaxConfiguration>();
            LoadTaxConfigurations();
        }

        public ObservableCollection<TaxConfiguration> TaxConfigurations
        {
            get => _taxConfigurations;
            set => SetProperty(ref _taxConfigurations, value);
        }

        public int ActiveTaxesCount
        {
            get => _activeTaxesCount;
            set => SetProperty(ref _activeTaxesCount, value);
        }

        public decimal CurrentTPSRate
        {
            get => _currentTPSRate;
            set => SetProperty(ref _currentTPSRate, value);
        }

        public decimal CurrentTVQRate
        {
            get => _currentTVQRate;
            set => SetProperty(ref _currentTVQRate, value);
        }

        public DateTime LastUpdateDate
        {
            get => _lastUpdateDate;
            set => SetProperty(ref _lastUpdateDate, value);
        }

        public void LoadTaxConfigurations()
        {
            TaxConfigurations.Clear();
            var taxes = TaxConfigurationService.GetAllTaxConfigurations();
            
            foreach (var tax in taxes)
            {
                TaxConfigurations.Add(tax);
            }

            UpdateStatistics();
        }

        private void UpdateStatistics()
        {
            if (TaxConfigurations != null)
            {
                ActiveTaxesCount = TaxConfigurations.Count(t => t.IsActive);
                
                var tps = TaxConfigurations.FirstOrDefault(t => t.Name.Contains("TPS", StringComparison.OrdinalIgnoreCase) && t.IsActive);
                CurrentTPSRate = tps?.Rate ?? 0;

                var tvq = TaxConfigurations.FirstOrDefault(t => t.Name.Contains("TVQ", StringComparison.OrdinalIgnoreCase) && t.IsActive);
                CurrentTVQRate = tvq?.Rate ?? 0;

                var lastUpdate = TaxConfigurations.OrderByDescending(t => t.ApplicableFrom).FirstOrDefault();
                LastUpdateDate = lastUpdate?.ApplicableFrom ?? DateTime.Now;
            }
        }
    }
}
