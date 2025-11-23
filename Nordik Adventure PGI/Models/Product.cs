using System;

namespace Nordik_Adventure_PGI.Models
{
    /// <summary>
    /// Represents a product in the inventory system
    /// </summary>
    public class Product
    {
        public int ProductId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string SKU { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public decimal Cost { get; set; }
        public int StockQuantity { get; set; }
        public int MinimumStock { get; set; } = 10;
        public string Supplier { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime? LastModifiedDate { get; set; }

        // Additional properties for compatibility
        public int Quantity { get => StockQuantity; set => StockQuantity = value; }
        public int Threshold { get => MinimumStock; set => MinimumStock = value; }
        public decimal SalePrice { get => Price; set => Price = value; }
        public decimal CostPrice { get => Cost; set => Cost = value; }
        public ProductStatus Status { get; set; } = ProductStatus.Actif;

        // Calculated properties
        public bool IsLowStock => StockQuantity <= MinimumStock;
        public decimal ProfitMargin => Price > 0 ? ((Price - Cost) / Price) * 100 : 0;
    }

    /// <summary>
    /// Product status enumeration
    /// </summary>
    public enum ProductStatus
    {
        Actif,
        Inactif,
        EnRupture,
        Discontinue
    }
}
