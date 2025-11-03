using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Nordik_Adventure_PGI.Models
{
    /// <summary>
    /// Classe de base pour tous les événements système
    /// </summary>
    public abstract class SystemEventBase : INotifyPropertyChanged
    {
        private string _eventId = Guid.NewGuid().ToString();
        private DateTime _timestamp = DateTime.Now;
        private string _source = string.Empty;
        private string _userId = string.Empty;

        /// <summary>
        /// Identifiant unique de l'événement
        /// </summary>
        public string EventId
        {
            get => _eventId;
            set => SetProperty(ref _eventId, value);
        }

        /// <summary>
        /// Horodatage de l'événement
        /// </summary>
        public DateTime Timestamp
        {
            get => _timestamp;
            set => SetProperty(ref _timestamp, value);
        }

        /// <summary>
        /// Source de l'événement (module ou service)
        /// </summary>
        public string Source
        {
            get => _source;
            set => SetProperty(ref _source, value);
        }

        /// <summary>
        /// Identifiant de l'utilisateur qui a déclenché l'événement
        /// </summary>
        public string UserId
        {
            get => _userId;
            set => SetProperty(ref _userId, value);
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

    /// <summary>
    /// Événement déclenché lors du traitement d'une vente
    /// </summary>
    public class SaleProcessedEvent : SystemEventBase
    {
        private string _saleId = string.Empty;
        private string _customerId = string.Empty;
        private string _invoiceNumber = string.Empty;
        private decimal _totalAmount;
        private List<SaleItem> _items = new();

        /// <summary>
        /// Identifiant de la vente
        /// </summary>
        public string SaleId
        {
            get => _saleId;
            set => SetProperty(ref _saleId, value);
        }

        /// <summary>
        /// Identifiant du client
        /// </summary>
        public string CustomerId
        {
            get => _customerId;
            set => SetProperty(ref _customerId, value);
        }

        /// <summary>
        /// Numéro de facture générée
        /// </summary>
        public string InvoiceNumber
        {
            get => _invoiceNumber;
            set => SetProperty(ref _invoiceNumber, value);
        }

        /// <summary>
        /// Montant total de la vente
        /// </summary>
        public decimal TotalAmount
        {
            get => _totalAmount;
            set => SetProperty(ref _totalAmount, value);
        }

        /// <summary>
        /// Articles vendus
        /// </summary>
        public List<SaleItem> Items
        {
            get => _items;
            set => SetProperty(ref _items, value);
        }
    }

    /// <summary>
    /// Événement déclenché lors d'une mise à jour de stock
    /// </summary>
    public class StockUpdatedEvent : SystemEventBase
    {
        private string _productSKU = string.Empty;
        private int _previousQuantity;
        private int _newQuantity;
        private MovementType _movementType;
        private string _reason = string.Empty;
        private string _referenceDocument = string.Empty;

        /// <summary>
        /// SKU du produit
        /// </summary>
        public string ProductSKU
        {
            get => _productSKU;
            set => SetProperty(ref _productSKU, value);
        }

        /// <summary>
        /// Quantité précédente
        /// </summary>
        public int PreviousQuantity
        {
            get => _previousQuantity;
            set => SetProperty(ref _previousQuantity, value);
        }

        /// <summary>
        /// Nouvelle quantité
        /// </summary>
        public int NewQuantity
        {
            get => _newQuantity;
            set => SetProperty(ref _newQuantity, value);
        }

        /// <summary>
        /// Type de mouvement
        /// </summary>
        public MovementType MovementType
        {
            get => _movementType;
            set => SetProperty(ref _movementType, value);
        }

        /// <summary>
        /// Raison du mouvement
        /// </summary>
        public string Reason
        {
            get => _reason;
            set => SetProperty(ref _reason, value);
        }

        /// <summary>
        /// Document de référence
        /// </summary>
        public string ReferenceDocument
        {
            get => _referenceDocument;
            set => SetProperty(ref _referenceDocument, value);
        }

        /// <summary>
        /// Quantité du mouvement (différence)
        /// </summary>
        public int MovementQuantity => NewQuantity - PreviousQuantity;
    }

    /// <summary>
    /// Événement déclenché lors d'un changement de statut client
    /// </summary>
    public class CustomerStatusChangedEvent : SystemEventBase
    {
        private string _customerId = string.Empty;
        private CustomerStatus _previousStatus;
        private CustomerStatus _newStatus;
        private string _reason = string.Empty;
        private bool _isAutomatic;

        /// <summary>
        /// Identifiant du client
        /// </summary>
        public string CustomerId
        {
            get => _customerId;
            set => SetProperty(ref _customerId, value);
        }

        /// <summary>
        /// Statut précédent
        /// </summary>
        public CustomerStatus PreviousStatus
        {
            get => _previousStatus;
            set => SetProperty(ref _previousStatus, value);
        }

        /// <summary>
        /// Nouveau statut
        /// </summary>
        public CustomerStatus NewStatus
        {
            get => _newStatus;
            set => SetProperty(ref _newStatus, value);
        }

        /// <summary>
        /// Raison du changement
        /// </summary>
        public string Reason
        {
            get => _reason;
            set => SetProperty(ref _reason, value);
        }

        /// <summary>
        /// Indique si le changement est automatique
        /// </summary>
        public bool IsAutomatic
        {
            get => _isAutomatic;
            set => SetProperty(ref _isAutomatic, value);
        }
    }

    /// <summary>
    /// Événement déclenché lors d'une alerte de stock faible
    /// </summary>
    public class LowStockAlertEvent : SystemEventBase
    {
        private string _productSKU = string.Empty;
        private string _productName = string.Empty;
        private int _currentStock;
        private int _threshold;
        private StockAlertSeverity _severity;
        private string _alertId = string.Empty;

        /// <summary>
        /// SKU du produit
        /// </summary>
        public string ProductSKU
        {
            get => _productSKU;
            set => SetProperty(ref _productSKU, value);
        }

        /// <summary>
        /// Nom du produit
        /// </summary>
        public string ProductName
        {
            get => _productName;
            set => SetProperty(ref _productName, value);
        }

        /// <summary>
        /// Stock actuel
        /// </summary>
        public int CurrentStock
        {
            get => _currentStock;
            set => SetProperty(ref _currentStock, value);
        }

        /// <summary>
        /// Seuil de réapprovisionnement
        /// </summary>
        public int Threshold
        {
            get => _threshold;
            set => SetProperty(ref _threshold, value);
        }

        /// <summary>
        /// Niveau de sévérité
        /// </summary>
        public StockAlertSeverity Severity
        {
            get => _severity;
            set => SetProperty(ref _severity, value);
        }

        /// <summary>
        /// Identifiant de l'alerte créée
        /// </summary>
        public string AlertId
        {
            get => _alertId;
            set => SetProperty(ref _alertId, value);
        }
    }

    /// <summary>
    /// Événement déclenché lors d'un paiement
    /// </summary>
    public class PaymentProcessedEvent : SystemEventBase
    {
        private string _paymentId = string.Empty;
        private string _invoiceNumber = string.Empty;
        private decimal _amount;
        private string _paymentMethod = string.Empty;
        private string _reference = string.Empty;
        private bool _isFullPayment;

        /// <summary>
        /// Identifiant du paiement
        /// </summary>
        public string PaymentId
        {
            get => _paymentId;
            set => SetProperty(ref _paymentId, value);
        }

        /// <summary>
        /// Numéro de facture
        /// </summary>
        public string InvoiceNumber
        {
            get => _invoiceNumber;
            set => SetProperty(ref _invoiceNumber, value);
        }

        /// <summary>
        /// Montant du paiement
        /// </summary>
        public decimal Amount
        {
            get => _amount;
            set => SetProperty(ref _amount, value);
        }

        /// <summary>
        /// Méthode de paiement
        /// </summary>
        public string PaymentMethod
        {
            get => _paymentMethod;
            set => SetProperty(ref _paymentMethod, value);
        }

        /// <summary>
        /// Référence du paiement
        /// </summary>
        public string Reference
        {
            get => _reference;
            set => SetProperty(ref _reference, value);
        }

        /// <summary>
        /// Indique si c'est un paiement complet
        /// </summary>
        public bool IsFullPayment
        {
            get => _isFullPayment;
            set => SetProperty(ref _isFullPayment, value);
        }
    }

    /// <summary>
    /// Événement déclenché lors d'une évaluation client faible
    /// </summary>
    public class LowCustomerRatingEvent : SystemEventBase
    {
        private string _customerId = string.Empty;
        private string _customerName = string.Empty;
        private string _interactionId = string.Empty;
        private decimal _rating;
        private string _notes = string.Empty;

        /// <summary>
        /// Identifiant du client
        /// </summary>
        public string CustomerId
        {
            get => _customerId;
            set => SetProperty(ref _customerId, value);
        }

        /// <summary>
        /// Nom du client
        /// </summary>
        public string CustomerName
        {
            get => _customerName;
            set => SetProperty(ref _customerName, value);
        }

        /// <summary>
        /// Identifiant de l'interaction
        /// </summary>
        public string InteractionId
        {
            get => _interactionId;
            set => SetProperty(ref _interactionId, value);
        }

        /// <summary>
        /// Note attribuée (≤ 2)
        /// </summary>
        public decimal Rating
        {
            get => _rating;
            set => SetProperty(ref _rating, value);
        }

        /// <summary>
        /// Notes de l'interaction
        /// </summary>
        public string Notes
        {
            get => _notes;
            set => SetProperty(ref _notes, value);
        }
    }


 /// <summary>
    /// Interface pour la gestion des événements système
    /// </summary>
    public interface ISystemEventManager
    {
        /// <summary>
        /// Publie un événement système
        /// </summary>
        /// <param name="systemEvent">Événement à publier</param>
        void PublishEvent(SystemEventBase systemEvent);

        /// <summary>
        /// S'abonne aux événements d'un type spécifique
        /// </summary>
        /// <typeparam name="T">Type d'événement</typeparam>
        /// <param name="handler">Gestionnaire d'événement</param>
        void Subscribe<T>(Action<T> handler) where T : SystemEventBase;

        /// <summary>
        /// Se désabonne des événements d'un type spécifique
        /// </summary>
        /// <typeparam name="T">Type d'événement</typeparam>
        /// <param name="handler">Gestionnaire d'événement</param>
        void Unsubscribe<T>(Action<T> handler) where T : SystemEventBase;
    }

    /// <summary>
    /// Interface pour le service de notifications
    /// </summary>
    public interface INotificationService
    {
        /// <summary>
        /// Collection des notifications
        /// </summary>
        System.Collections.ObjectModel.ObservableCollection<SystemNotification> Notifications { get; }

        /// <summary>
        /// Nombre de notifications non lues
        /// </summary>
        int UnreadCount { get; }

        /// <summary>
        /// Indique s'il y a des notifications non lues
        /// </summary>
        bool HasUnreadNotifications { get; }

        /// <summary>
        /// Ajoute une notification
        /// </summary>
        /// <param name="notification">Notification à ajouter</param>
        void AddNotification(SystemNotification notification);

        /// <summary>
        /// Marque une notification comme lue
        /// </summary>
        /// <param name="notificationId">ID de la notification</param>
        void MarkAsRead(string notificationId);

        /// <summary>
        /// Supprime une notification
        /// </summary>
        /// <param name="notificationId">ID de la notification</param>
        void RemoveNotification(string notificationId);

        /// <summary>
        /// Efface toutes les notifications
        /// </summary>
        void ClearAll();
    }}
