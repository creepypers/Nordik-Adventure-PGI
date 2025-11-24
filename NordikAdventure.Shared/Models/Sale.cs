using System;
using System.Collections.Generic;
using System.Linq;

namespace Nordik_Adventure_PGI.Models
{
    /// <summary>
    /// Represents a sales transaction
    /// </summary>
    public class Sale
    {
        public string SaleId { get; set; } = string.Empty;
        public DateTime Date { get; set; } = DateTime.Now;
        public string CustomerName { get; set; } = string.Empty;
        public List<SaleItem> Items { get; set; } = new List<SaleItem>();
        public decimal Subtotal { get; set; }
        public decimal Tax { get; set; }
        public decimal Total { get; set; }
        public string PaymentStatus { get; set; } = "En attente";
        public string PaymentMethod { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public DateTime? DeliveryDate { get; set; }
        public string OrderStatus { get; set; } = "Nouveau"; // Nouveau, En cours, Prêt, Livré, Annulé
        
        public int? CustomerId { get; set; }
        public virtual Customer? Customer { get; set; }

        // Calculated properties
        public int ItemCount => Items?.Count ?? 0;
        public decimal CalculatedSubtotal => Items?.Sum(i => i.Total) ?? 0;
        public decimal TPS => Subtotal * 0.05m;
        public decimal TVQ => Subtotal * 0.09975m;

        public void CalculateTotals()
        {
            Subtotal = Items?.Sum(i => i.Total) ?? 0;
            Tax = Subtotal * 0.14975m; // TPS + TVQ
            Total = Subtotal + Tax;
        }
    }
}
