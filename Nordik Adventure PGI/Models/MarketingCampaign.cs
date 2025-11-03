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
        private decimal _responseRate = 0;
        private bool _isArchived = false;
        private DateTime? _archivedDate = null;
        private int _totalResponses = 0;
        private int _totalSent = 0;
        private bool _isConcluded = false;
        private DateTime? _concludedDate = null;
        private string _conclusionSummary = string.Empty;
        private decimal _actualSpent = 0;
        private int _leadsGenerated = 0;
        private decimal _revenueGenerated = 0;
        private string _keyInsights = string.Empty;
        private string _recommendationsForFuture = string.Empty;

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
        /// Taux de réponse de la campagne (en pourcentage)
        /// </summary>
        public decimal ResponseRate
        {
            get => _responseRate;
            set => SetProperty(ref _responseRate, value);
        }

        /// <summary>
        /// Indique si la campagne est archivée
        /// </summary>
        public bool IsArchived
        {
            get => _isArchived;
            set => SetProperty(ref _isArchived, value);
        }

        /// <summary>
        /// Date d'archivage de la campagne
        /// </summary>
        public DateTime? ArchivedDate
        {
            get => _archivedDate;
            set => SetProperty(ref _archivedDate, value);
        }

        /// <summary>
        /// Nombre total de réponses reçues
        /// </summary>
        public int TotalResponses
        {
            get => _totalResponses;
            set => SetProperty(ref _totalResponses, value);
        }

        /// <summary>
        /// Nombre total de messages/invitations envoyés
        /// </summary>
        public int TotalSent
        {
            get => _totalSent;
            set => SetProperty(ref _totalSent, value);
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

        /// <summary>
        /// Indique si la campagne peut être modifiée (pas terminée et pas archivée)
        /// </summary>
        public bool CanBeModified => Status != "Terminée" && !IsArchived;

        /// <summary>
        /// Taux de réponse formaté pour l'affichage
        /// </summary>
        public string FormattedResponseRate => $"{ResponseRate:F2}%";

        /// <summary>
        /// Indique si la campagne peut être archivée (terminée et pas déjà archivée)
        /// </summary>
        public bool CanBeArchived => Status == "Terminée" && !IsArchived;

        /// <summary>
        /// Indique si la campagne est conclue avec des résultats finalisés
        /// </summary>
        public bool IsConcluded
        {
            get => _isConcluded;
            set => SetProperty(ref _isConcluded, value);
        }

        /// <summary>
        /// Date de conclusion de la campagne
        /// </summary>
        public DateTime? ConcludedDate
        {
            get => _concludedDate;
            set => SetProperty(ref _concludedDate, value);
        }

        /// <summary>
        /// Résumé de conclusion de la campagne
        /// </summary>
        public string ConclusionSummary
        {
            get => _conclusionSummary;
            set => SetProperty(ref _conclusionSummary, value);
        }

        /// <summary>
        /// Montant réellement dépensé pour la campagne
        /// </summary>
        public decimal ActualSpent
        {
            get => _actualSpent;
            set => SetProperty(ref _actualSpent, value);
        }

        /// <summary>
        /// Nombre de prospects générés par la campagne
        /// </summary>
        public int LeadsGenerated
        {
            get => _leadsGenerated;
            set => SetProperty(ref _leadsGenerated, value);
        }

        /// <summary>
        /// Revenus générés par la campagne
        /// </summary>
        public decimal RevenueGenerated
        {
            get => _revenueGenerated;
            set => SetProperty(ref _revenueGenerated, value);
        }

        /// <summary>
        /// Insights clés tirés de la campagne
        /// </summary>
        public string KeyInsights
        {
            get => _keyInsights;
            set => SetProperty(ref _keyInsights, value);
        }

        /// <summary>
        /// Recommandations pour les futures campagnes
        /// </summary>
        public string RecommendationsForFuture
        {
            get => _recommendationsForFuture;
            set => SetProperty(ref _recommendationsForFuture, value);
        }

        /// <summary>
        /// Montant réellement dépensé formaté pour l'affichage
        /// </summary>
        public string FormattedActualSpent => ActualSpent.ToString("C", System.Globalization.CultureInfo.GetCultureInfo("fr-CA"));

        /// <summary>
        /// Revenus générés formatés pour l'affichage
        /// </summary>
        public string FormattedRevenueGenerated => RevenueGenerated.ToString("C", System.Globalization.CultureInfo.GetCultureInfo("fr-CA"));

        /// <summary>
        /// Retour sur investissement (ROI) en pourcentage
        /// </summary>
        public decimal ROI => ActualSpent > 0 ? ((RevenueGenerated - ActualSpent) / ActualSpent) * 100 : 0;

        /// <summary>
        /// ROI formaté pour l'affichage
        /// </summary>
        public string FormattedROI => $"{ROI:F2}%";

        /// <summary>
        /// Coût par prospect généré
        /// </summary>
        public decimal CostPerLead => LeadsGenerated > 0 ? ActualSpent / LeadsGenerated : 0;

        /// <summary>
        /// Coût par prospect formaté pour l'affichage
        /// </summary>
        public string FormattedCostPerLead => CostPerLead.ToString("C", System.Globalization.CultureInfo.GetCultureInfo("fr-CA"));

        /// <summary>
        /// Indique si la campagne peut être conclue (terminée et pas encore conclue)
        /// </summary>
        public bool CanBeConcluded => Status == "Terminée" && !IsConcluded;

        /// <summary>
        /// Statut d'efficacité de la campagne basé sur le ROI
        /// </summary>
        public string EfficiencyStatus
        {
            get
            {
                if (!IsConcluded) return "Non évaluée";
                if (ROI >= 200) return "Excellente";
                if (ROI >= 100) return "Très bonne";
                if (ROI >= 50) return "Bonne";
                if (ROI >= 0) return "Acceptable";
                return "À améliorer";
            }
        }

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