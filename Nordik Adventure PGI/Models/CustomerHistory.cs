using System.Collections.Generic;

namespace Nordik_Adventure_PGI.Models
{
    /// <summary>
    /// Historique complet d'un client
    /// </summary>
    public class CustomerHistory
    {
        public Customer? Customer { get; set; }
        public List<Sale> Sales { get; set; } = new();
        public List<Payment> Payments { get; set; } = new();
        public List<CustomerInteraction> Interactions { get; set; } = new();
        public CustomerStatistics? Statistics { get; set; }

        /// <summary>
        /// Nombre total d'événements dans l'historique
        /// </summary>
        public int TotalEvents => Sales.Count + Payments.Count + Interactions.Count;

        /// <summary>
        /// Indique si le client a un historique
        /// </summary>
        public bool HasHistory => TotalEvents > 0;
    }
}