using System;

namespace Nordik_Adventure_PGI.Models
{
    /// <summary>
    /// Represents a business expense
    /// </summary>
    public class Expense
    {
        public string ExpenseId { get; set; } = string.Empty;
        public DateTime Date { get; set; } = DateTime.Now;
        public string Category { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; } = string.Empty;
        public string Supplier { get; set; } = string.Empty;
        public string Status { get; set; } = "En attente";
        public string Notes { get; set; } = string.Empty;
        public string ReceiptNumber { get; set; } = string.Empty;
        public string Reference { get; set; } = string.Empty;
        public bool IsRecurring { get; set; } = false;
        
        [System.ComponentModel.DataAnnotations.Schema.NotMapped]
        public string Vendor 
        { 
            get => Supplier; 
            set => Supplier = value; 
        }
    }
}
