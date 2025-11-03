using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;

namespace Nordik_Adventure_PGI.Models
{
    public class Customer : INotifyPropertyChanged
    {
        private string _customerId = string.Empty;
        private string _name = string.Empty;
        private string _company = string.Empty;
        private string _email = string.Empty;
        private string _phone = string.Empty;
        private string _address = string.Empty;
        private string _city = string.Empty;
        private string _province = string.Empty;
        private string _postalCode = string.Empty;
        private string _country = "Canada";
        private string _notes = string.Empty;
        private DateTime _createdDate = DateTime.Now;
        private ObservableCollection<CustomerInteraction> _interactions = new();
        private decimal _totalPurchases;
        private int _totalOrders;
        private CustomerType _type = CustomerType.Particulier;
        private CustomerStatus _status = CustomerStatus.Prospect;
        private DateTime _lastActivityDate = DateTime.Now;
        private decimal _totalSalesAmount;
        private int _totalOrderCount;

        public string CustomerId
        {
            get => _customerId;
            set { _customerId = value; OnPropertyChanged(nameof(CustomerId)); }
        }

        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(nameof(Name)); }
        }

        public string Company
        {
            get => _company;
            set { _company = value; OnPropertyChanged(nameof(Company)); }
        }

        public string Email
        {
            get => _email;
            set { _email = value; OnPropertyChanged(nameof(Email)); }
        }

        public string Phone
        {
            get => _phone;
            set { _phone = value; OnPropertyChanged(nameof(Phone)); }
        }

        public string Address
        {
            get => _address;
            set { _address = value; OnPropertyChanged(nameof(Address)); }
        }

        public string City
        {
            get => _city;
            set { _city = value; OnPropertyChanged(nameof(City)); }
        }

        public string Province
        {
            get => _province;
            set { _province = value; OnPropertyChanged(nameof(Province)); }
        }

        public string PostalCode
        {
            get => _postalCode;
            set { _postalCode = value; OnPropertyChanged(nameof(PostalCode)); }
        }

        public string Country
        {
            get => _country;
            set { _country = value; OnPropertyChanged(nameof(Country)); }
        }

        public string Notes
        {
            get => _notes;
            set { _notes = value; OnPropertyChanged(nameof(Notes)); }
        }

        public DateTime CreatedDate
        {
            get => _createdDate;
            set { _createdDate = value; OnPropertyChanged(nameof(CreatedDate)); }
        }

        public ObservableCollection<CustomerInteraction> Interactions
        {
            get => _interactions;
            set 
            { 
                _interactions = value; 
                OnPropertyChanged(nameof(Interactions));
                UpdateRatingProperties();
            }
        }

        public decimal TotalPurchases
        {
            get => _totalPurchases;
            set { _totalPurchases = value; OnPropertyChanged(nameof(TotalPurchases)); }
        }

        public int TotalOrders
        {
            get => _totalOrders;
            set { _totalOrders = value; OnPropertyChanged(nameof(TotalOrders)); }
        }

        /// <summary>
        /// Type de client (Particulier/Entreprise)
        /// </summary>
        public CustomerType Type
        {
            get => _type;
            set { _type = value; OnPropertyChanged(nameof(Type)); }
        }

        /// <summary>
        /// Statut du client (Actif/Inactif/Prospect/Fidèle)
        /// </summary>
        public CustomerStatus Status
        {
            get => _status;
            set { _status = value; OnPropertyChanged(nameof(Status)); }
        }

        /// <summary>
        /// Date de dernière activité du client
        /// </summary>
        public DateTime LastActivityDate
        {
            get => _lastActivityDate;
            set { _lastActivityDate = value; OnPropertyChanged(nameof(LastActivityDate)); }
        }

        /// <summary>
        /// Montant total des ventes pour ce client
        /// </summary>
        public decimal TotalSalesAmount
        {
            get => _totalSalesAmount;
            set 
            { 
                _totalSalesAmount = value; 
                OnPropertyChanged(nameof(TotalSalesAmount));
                OnPropertyChanged(nameof(AverageOrderValue));
                OnPropertyChanged(nameof(CustomerScore));
            }
        }

        /// <summary>
        /// Nombre total de commandes pour ce client
        /// </summary>
        public int TotalOrderCount
        {
            get => _totalOrderCount;
            set 
            { 
                _totalOrderCount = value; 
                OnPropertyChanged(nameof(TotalOrderCount));
                OnPropertyChanged(nameof(AverageOrderValue));
                OnPropertyChanged(nameof(CustomerScore));
            }
        }

        /// <summary>
        /// Panier moyen du client (Total ventes ÷ Nombre commandes)
        /// </summary>
        public decimal AverageOrderValue => TotalOrderCount > 0 ? Math.Round(TotalSalesAmount / TotalOrderCount, 2) : 0;

        /// <summary>
        /// Score client calculé selon la formule spécifiée
        /// </summary>
        public decimal CustomerScore
        {
            get
            {
                // Calcul simplifié du score client basé sur les données disponibles
                // Poids d'achat (sur 10) : TotalSalesAmount / 1000 (plafonné à 10)
                decimal purchaseWeight = Math.Min(TotalSalesAmount / 1000m, 10);
                
                // Fréquence d'achat (sur 10) : TotalOrderCount (plafonné à 10)
                decimal frequencyWeight = Math.Min(TotalOrderCount, 10);
                
                // Satisfaction moyenne (sur 10) : AverageRating * 2 (converti sur 10)
                decimal satisfactionWeight = AverageRating * 2;
                
                return Math.Round((purchaseWeight + frequencyWeight + satisfactionWeight) / 3, 2);
            }
        }

        // Propriétés calculées basées sur les interactions avec avis
        public decimal AverageRating
        {
            get
            {
                var ratingsInteractions = Interactions.Where(i => i.Rating.HasValue).ToList();
                return ratingsInteractions.Any() ? ratingsInteractions.Average(i => i.Rating!.Value) : 0m;
            }
        }

        public decimal? LowestRating
        {
            get
            {
                var ratingsInteractions = Interactions.Where(i => i.Rating.HasValue);
                return ratingsInteractions.Any() ? ratingsInteractions.Min(i => i.Rating!.Value) : (decimal?)null;
            }
        }

        public bool HasLowRating => LowestRating.HasValue && LowestRating.Value < 2.0m;

        public int TotalRatings => Interactions.Count(i => i.Rating.HasValue);

        public string FullAddress => $"{Address}, {City}, {Province} {PostalCode}, {Country}".Trim(' ', ',');

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public void UpdateRatingProperties()
        {
            OnPropertyChanged(nameof(AverageRating));
            OnPropertyChanged(nameof(LowestRating));
            OnPropertyChanged(nameof(HasLowRating));
            OnPropertyChanged(nameof(TotalRatings));
        }
    }
}
