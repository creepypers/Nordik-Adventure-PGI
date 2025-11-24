using System;
using System.ComponentModel.DataAnnotations;

namespace Nordik_Adventure_PGI.Models
{
    /// <summary>
    /// Represents tax configuration for sales and purchases
    /// </summary>
    public class TaxConfiguration
    {
        [Key]
        public int TaxId { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Rate { get; set; } // Percentage (e.g., 20 for 20%)
        public string Type { get; set; } = "VAT"; // VAT, Sales Tax, etc.
        public bool IsActive { get; set; } = true;
        public DateTime? ApplicableFrom { get; set; }
        public DateTime? ApplicableTo { get; set; }
        public string Description { get; set; } = string.Empty;
        public bool IsDefault { get; set; } = false;
    }
}
