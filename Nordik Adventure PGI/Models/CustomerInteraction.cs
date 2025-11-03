using System;
using System.ComponentModel;

namespace Nordik_Adventure_PGI.Models
{
    public class CustomerInteraction : INotifyPropertyChanged
    {
        private string _interactionId = string.Empty;
        private string _customerId = string.Empty;
        private DateTime _date = DateTime.Now;
        private string _type = "Appel"; // Appel, Courriel, Rencontre, Vente, Paiement, Autre
        private string _subject = string.Empty;
        private string _description = string.Empty;
        private string _documentPath = string.Empty;
        private string _createdBy = string.Empty;
        private decimal? _rating = null; // Avis client sur 5 (optionnel)
        private bool _isSystemGenerated = false; // Indique si l'interaction a été générée automatiquement par le système

        public string InteractionId
        {
            get => _interactionId;
            set { _interactionId = value; OnPropertyChanged(nameof(InteractionId)); }
        }

        public string CustomerId
        {
            get => _customerId;
            set { _customerId = value; OnPropertyChanged(nameof(CustomerId)); }
        }

        public DateTime Date
        {
            get => _date;
            set { _date = value; OnPropertyChanged(nameof(Date)); }
        }

        public string Type
        {
            get => _type;
            set { _type = value; OnPropertyChanged(nameof(Type)); }
        }

        public string Subject
        {
            get => _subject;
            set { _subject = value; OnPropertyChanged(nameof(Subject)); }
        }

        public string Description
        {
            get => _description;
            set { _description = value; OnPropertyChanged(nameof(Description)); }
        }

        public string DocumentPath
        {
            get => _documentPath;
            set { _documentPath = value; OnPropertyChanged(nameof(DocumentPath)); }
        }

        public string CreatedBy
        {
            get => _createdBy;
            set { _createdBy = value; OnPropertyChanged(nameof(CreatedBy)); }
        }

        public decimal? Rating
        {
            get => _rating;
            set { _rating = value; OnPropertyChanged(nameof(Rating)); OnPropertyChanged(nameof(HasRating)); }
        }

        public bool IsSystemGenerated
        {
            get => _isSystemGenerated;
            set { _isSystemGenerated = value; OnPropertyChanged(nameof(IsSystemGenerated)); }
        }

        public bool HasRating => _rating.HasValue;

        public string RatingDisplay => _rating.HasValue ? $"{_rating.Value:F1}/5" : "Non évalué";

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
