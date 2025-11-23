using System.Collections.ObjectModel;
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

        private void LoadTaxConfigurations()
        {
            // TODO: Load from TaxConfigurationService when implemented
            // For now, add default tax configurations
            TaxConfigurations.Clear();
            
            TaxConfigurations.Add(new TaxConfiguration
            {
                TaxId = 1,
                Name = "TVA Standard",
                Rate = 20m,
                Type = "VAT",
                IsActive = true,
                IsDefault = true
            });

            TaxConfigurations.Add(new TaxConfiguration
            {
                TaxId = 2,
                Name = "TVA Réduite",
                Rate = 5.5m,
                Type = "VAT",
                IsActive = true
            });
        }
    }
}
