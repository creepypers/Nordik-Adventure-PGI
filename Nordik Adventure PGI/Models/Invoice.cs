using System;

namespace Nordik_Adventure_PGI.Models
{
    /// <summary>
    /// Represents an invoice for a sale
    /// </summary>
    public class Invoice
    {
        public int InvoiceId { get; set; }
        public string InvoiceNumber { get; set; } = string.Empty;
        public DateTime InvoiceDate { get; set; } = DateTime.Now;
        public DateTime DueDate { get; set; } = DateTime.Now.AddDays(30);
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerPhone { get; set; } = string.Empty;
        public string CustomerEmail { get; set; } = string.Empty;
        public string CustomerAddress { get; set; } = string.Empty;
        public string? SaleId { get; set; }
        public Sale? Sale { get; set; }
        public string Status { get; set; } = "En attente";
        public string Notes { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public decimal TotalAmount { get; set; }
        public decimal AmountPaid { get; set; }

        // Calculated properties
        public bool IsOverdue => Status != "Payé" && DateTime.Now > DueDate;
        public int DaysUntilDue => (DueDate - DateTime.Now).Days;
    }
}
