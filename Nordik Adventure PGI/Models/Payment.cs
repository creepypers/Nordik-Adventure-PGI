using System;

namespace Nordik_Adventure_PGI.Models
{
    /// <summary>
    /// Represents a payment transaction
    /// </summary>
    public class Payment
    {
        public int PaymentId { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; } = string.Empty;
        public string Reference { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string InvoiceNumber { get; set; } = string.Empty;
        public string Status { get; set; } = "Complété";
        public string Notes { get; set; } = string.Empty;
        public string TransactionId { get; set; } = string.Empty;

        [System.ComponentModel.DataAnnotations.Schema.NotMapped]
        public DateTime PaymentDate
        {
            get => Date;
            set => Date = value;
        }
    }
}
