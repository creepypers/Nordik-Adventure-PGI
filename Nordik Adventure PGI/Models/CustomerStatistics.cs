using System;

namespace Nordik_Adventure_PGI.Models
{
    /// <summary>
    /// Statistiques détaillées d'un client
    /// </summary>
    public class CustomerStatistics
    {
        public string CustomerName { get; set; } = string.Empty;
        public int TotalOrders { get; set; }
        public decimal TotalPurchases { get; set; }
        public decimal TotalPayments { get; set; }
        public decimal OutstandingBalance { get; set; }
        public DateTime? LastOrderDate { get; set; }
        public DateTime? LastPaymentDate { get; set; }
        public decimal AverageOrderValue { get; set; }
        public int PaidOrders { get; set; }
        public int PendingOrders { get; set; }

        /// <summary>
        /// Pourcentage de commandes payées
        /// </summary>
        public double PaymentRate => TotalOrders > 0 ? (double)PaidOrders / TotalOrders * 100 : 0;

        /// <summary>
        /// Nombre de jours depuis la dernière commande
        /// </summary>
        public int? DaysSinceLastOrder => LastOrderDate?.Date != null 
            ? (int)(DateTime.Now.Date - LastOrderDate.Value.Date).TotalDays 
            : null;

        /// <summary>
        /// Nombre de jours depuis le dernier paiement
        /// </summary>
        public int? DaysSinceLastPayment => LastPaymentDate?.Date != null 
            ? (int)(DateTime.Now.Date - LastPaymentDate.Value.Date).TotalDays 
            : null;

        /// <summary>
        /// Indique si le client est actif (commande dans les 90 derniers jours)
        /// </summary>
        public bool IsActive => DaysSinceLastOrder.HasValue && DaysSinceLastOrder.Value <= 90;

        /// <summary>
        /// Catégorie du client basée sur le montant total d'achats
        /// </summary>
        public string CustomerCategory
        {
            get
            {
                if (TotalPurchases >= 5000) return "Premium";
                if (TotalPurchases >= 2000) return "Gold";
                if (TotalPurchases >= 500) return "Silver";
                if (TotalPurchases > 0) return "Bronze";
                return "Nouveau";
            }
        }
    }
}