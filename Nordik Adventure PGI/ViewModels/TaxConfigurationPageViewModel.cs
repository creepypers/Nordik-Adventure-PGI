using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Services;

namespace Nordik_Adventure_PGI.ViewModels
{
    /// <summary>
    /// ViewModel pour la page de configuration des taxes
    /// </summary>
    public class TaxConfigurationPageViewModel : INotifyPropertyChanged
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

        /// <summary>
        /// Collection des configurations de taxes
        /// </summary>
        public ObservableCollection<TaxConfiguration> TaxConfigurations
        {
            get => _taxConfigurations;
            set => SetProperty(ref _taxConfigurations, value);
        }

        /// <summary>
        /// Nombre de taxes actives
        /// </summary>
        public int ActiveTaxesCount
        {
            get => _activeTaxesCount;
            set => SetProperty(ref _activeTaxesCount, value);
        }

        /// <summary>
        /// Taux TPS actuel
        /// </summary>
        public decimal CurrentTPSRate
        {
            get => _currentTPSRate;
            set => SetProperty(ref _currentTPSRate, value);
        }

        /// <summary>
        /// Taux TVQ actuel
        /// </summary>
        public decimal CurrentTVQRate
        {
            get => _currentTVQRate;
            set => SetProperty(ref _currentTVQRate, value);
        }

        /// <summary>
        /// Date de dernière mise à jour
        /// </summary>
        public DateTime LastUpdateDate
        {
            get => _lastUpdateDate;
            set => SetProperty(ref _lastUpdateDate, value);
        }

        /// <summary>
        /// Charge les configurations de taxes
        /// </summary>
        private void LoadTaxConfigurations()
        {
            try
            {
                // Pour l'instant, créer des données d'exemple
                // TODO: Remplacer par un service réel de gestion des taxes
                var sampleTaxes = new[]
                {
                    new TaxConfiguration
                    {
                        TaxId = "TPS-001",
                        Name = "TPS",
                        Rate = 5.0m,
                        IsActive = true,
                        EffectiveDate = DateTime.Now.AddMonths(-6),
                        CreatedDate = DateTime.Now.AddMonths(-6),
                        Description = "Taxe sur les produits et services"
                    },
                    new TaxConfiguration
                    {
                        TaxId = "TVQ-001",
                        Name = "TVQ",
                        Rate = 9.975m,
                        IsActive = true,
                        EffectiveDate = DateTime.Now.AddMonths(-6),
                        CreatedDate = DateTime.Now.AddMonths(-6),
                        Description = "Taxe de vente du Québec"
                    }
                };

                TaxConfigurations.Clear();
                foreach (var tax in sampleTaxes)
                {
                    TaxConfigurations.Add(tax);
                }

                // Calculer les métriques
                UpdateMetrics();
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("TaxConfigurationPageViewModel", "LoadTaxConfigurations", 
                    "Erreur lors du chargement des taxes", ex);
            }
        }

        /// <summary>
        /// Met à jour les métriques affichées
        /// </summary>
        private void UpdateMetrics()
        {
            ActiveTaxesCount = TaxConfigurations.Count(t => t.IsActive);
            
            var tps = TaxConfigurations.FirstOrDefault(t => t.Name == "TPS" && t.IsActive);
            CurrentTPSRate = tps?.Rate ?? 0;
            
            var tvq = TaxConfigurations.FirstOrDefault(t => t.Name == "TVQ" && t.IsActive);
            CurrentTVQRate = tvq?.Rate ?? 0;
            
            LastUpdateDate = TaxConfigurations.Any() 
                ? TaxConfigurations.Max(t => t.CreatedDate) 
                : DateTime.Now;
        }

        /// <summary>
        /// Actualise les données
        /// </summary>
        public void RefreshData()
        {
            LoadTaxConfigurations();
        }

        #region INotifyPropertyChanged

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
        {
            if (Equals(field, value)) return false;
            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }

        #endregion
    }
}