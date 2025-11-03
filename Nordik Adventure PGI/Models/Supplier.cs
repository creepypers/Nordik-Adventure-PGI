using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Nordik_Adventure_PGI.Models
{
    /// <summary>
    /// Modèle représentant un fournisseur
    /// </summary>
    public class Supplier : INotifyPropertyChanged
    {
        private string _supplierId = string.Empty;
        private string _name = string.Empty;
        private string _contactEmail = string.Empty;
        private string _contactPhone = string.Empty;
        private string _address = string.Empty;
        private string _city = string.Empty;
        private string _province = string.Empty;
        private string _postalCode = string.Empty;
        private string _country = "Canada";
        private bool _isActive = true;
        private string _notes = string.Empty;
        private DateTime _createdDate = DateTime.Now;
        private DateTime _lastUpdated = DateTime.Now;

        /// <summary>
        /// Identifiant unique du fournisseur
        /// </summary>
        public string SupplierId
        {
            get => _supplierId;
            set => SetProperty(ref _supplierId, value);
        }

        /// <summary>
        /// Nom du fournisseur
        /// </summary>
        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        /// <summary>
        /// Adresse courriel de contact
        /// </summary>
        public string ContactEmail
        {
            get => _contactEmail;
            set => SetProperty(ref _contactEmail, value);
        }

        /// <summary>
        /// Numéro de téléphone de contact
        /// </summary>
        public string ContactPhone
        {
            get => _contactPhone;
            set => SetProperty(ref _contactPhone, value);
        }

        /// <summary>
        /// Adresse du fournisseur
        /// </summary>
        public string Address
        {
            get => _address;
            set => SetProperty(ref _address, value);
        }

        /// <summary>
        /// Ville du fournisseur
        /// </summary>
        public string City
        {
            get => _city;
            set => SetProperty(ref _city, value);
        }

        /// <summary>
        /// Province du fournisseur
        /// </summary>
        public string Province
        {
            get => _province;
            set => SetProperty(ref _province, value);
        }

        /// <summary>
        /// Code postal du fournisseur
        /// </summary>
        public string PostalCode
        {
            get => _postalCode;
            set => SetProperty(ref _postalCode, value);
        }

        /// <summary>
        /// Pays du fournisseur
        /// </summary>
        public string Country
        {
            get => _country;
            set => SetProperty(ref _country, value);
        }

        /// <summary>
        /// Indique si le fournisseur est actif
        /// </summary>
        public bool IsActive
        {
            get => _isActive;
            set => SetProperty(ref _isActive, value);
        }

        /// <summary>
        /// Notes sur le fournisseur
        /// </summary>
        public string Notes
        {
            get => _notes;
            set => SetProperty(ref _notes, value);
        }

        /// <summary>
        /// Date de création du fournisseur
        /// </summary>
        public DateTime CreatedDate
        {
            get => _createdDate;
            set => SetProperty(ref _createdDate, value);
        }

        /// <summary>
        /// Date de dernière mise à jour
        /// </summary>
        public DateTime LastUpdated
        {
            get => _lastUpdated;
            set => SetProperty(ref _lastUpdated, value);
        }

        /// <summary>
        /// Adresse complète formatée
        /// </summary>
        public string FullAddress => $"{Address}, {City}, {Province} {PostalCode}, {Country}".Trim(' ', ',');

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