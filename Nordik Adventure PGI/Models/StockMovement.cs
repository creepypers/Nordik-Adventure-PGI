using System;
using System.ComponentModel.DataAnnotations;

namespace Nordik_Adventure_PGI.Models
{
    /// <summary>
    /// Represents a stock movement (in/out) for inventory tracking
    /// </summary>
    public class StockMovement
    {
        [Key]
        public int MovementId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public DateTime Date { get; set; } = DateTime.Now;
        public string Type { get; set; } = string.Empty; // In, Out, Adjustment, Return
        public int Quantity { get; set; }
        public string Reference { get; set; } = string.Empty; // Sale ID, Purchase Order ID, etc.
        public string Notes { get; set; } = string.Empty;
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public int StockBefore { get; set; }
        public int StockAfter { get; set; }
    }
}
