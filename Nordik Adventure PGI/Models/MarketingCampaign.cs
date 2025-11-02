using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Nordik_Adventure_PGI.Models
{
    /// <summary>
    /// Modèle représentant une campagne marketing
    /// </summary>
    public class MarketingCampaign : INotifyPropertyChanged
    {
        private string _campaignId = string.Empty;
        private string _name = string.Empty;
        private string _description = string.Empty;
        private DateTime _startDate = DateTime.Now;
        private DateTime _endDate = DateTime.Now.AddDays(30);
        private decimal _budget = 0;
        private string _status = "Planifiée";
        private string _type = "Email";
        private List<string> _targetCustomers = new();
        private string _createdBy = string.Empty;

        public MarketingCampaign()
        {
            _targetCustomers = new List<string>();
        }

        /// <summary>
        /// Identifiant unique de la campagne
        /// </summary>
        public string CampaignId
        {
            get => _campaignId;
            set => SetProperty(ref _campaignId, value);
        }

        /// <summary>
        /// Nom de la campagne
        /// </summary>
        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        /// <summary>
        /// Description détaillée de la campagne
        /// </summary>
        public string Description
        {
            get => _description;
            set => SetProperty(ref _description, value);
        }

        /// <summary>
        /// Date de début de la campagne
        /// </summary>
        public DateTime StartDate
        {
            get => _startDate;
            set => SetProperty(ref _startDate, value);
        }

        /// <summary>
        /// Date de fin de la campagne
        /// </summary>
        public DateTime EndDate
        {
            get => _endDate;
            set => SetProperty(ref _endDate, value);
        }

        /// <summary>
        /// Budget alloué à la campagne
        /// </summary>
        public decimal Budget
        {
            get => _budget;
            set => SetProperty(ref _budget, value);
        }

        /// <summary>
        /// Statut de la campagne (Planifiée, Active, Terminée, Annulée)
        /// </summary>
        public string Status
        {
            get => _status;
            set => SetProperty(ref _status, value);
        }

        /// <summary>
        /// Type de campagne (Email, Réseaux sociaux, Publicité, Événement)
        /// </summary>
        public string Type
        {
            get => _type;
            set => SetProperty(ref _type, value);
        }

        /// <summary>
        /// Liste des identifiants des clients ciblés
        /// </summary>
        public List<string> TargetCustomers
        {
            get => _targetCustomers;
            set => SetProperty(ref _targetCustomers, value);
        }

        /// <summary>
        /// Identifiant de l'utilisateur qui a créé la campagne
        /// </summary>
        public string CreatedBy
        {
            get => _createdBy;
            set => SetProperty(ref _createdBy, value);
        }

        /// <summary>
        /// Budget formaté pour l'affichage
        /// </summary>
        public string FormattedBudget => Budget.ToString("C", System.Globalization.CultureInfo.GetCultureInfo("fr-CA"));

        /// <summary>
        /// Durée de la campagne en jours
        /// </summary>
        public int DurationInDays => (EndDate - StartDate).Days;

        /// <summary>
        /// Indique si la campagne est actuellement active
        /// </summary>
        public bool IsActive => Status == "Active" && DateTime.Now >= StartDate && DateTime.Now <= EndDate;

        /// <summary>
        /// Nombre de clients ciblés
        /// </summary>
        public int TargetCustomersCount => TargetCustomers?.Count ?? 0;

        /// <summary>
        /// Texte descriptif pour la période de la campagne
        /// </summary>
        public string PeriodText => $"Du {StartDate:dd/MM/yyyy} au {EndDate:dd/MM/yyyy}";

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
                return false;

            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }
    }
}