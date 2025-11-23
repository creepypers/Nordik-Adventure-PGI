namespace Nordik_Adventure_PGI.Models
{
    /// <summary>
    /// Represents a line item in a sale
    /// </summary>
    public class SaleItem
    {
        public int SaleItemId { get; set; }
        public string SaleId { get; set; } = string.Empty;
        public string ProductSku { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Discount { get; set; } = 0;
        
        // Calculated property
        public decimal Total => (UnitPrice * Quantity) - Discount;
    }
}
