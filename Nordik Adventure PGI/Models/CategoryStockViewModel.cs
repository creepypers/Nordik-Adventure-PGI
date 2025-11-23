namespace Nordik_Adventure_PGI.Models
{
    /// <summary>
    /// ViewModel for category stock data in charts
    /// </summary>
    public class CategoryStockViewModel
    {
        public string CategoryName { get; set; } = string.Empty;
        public int StockQuantity { get; set; }
        public decimal StockValue { get; set; }
        public int ProductCount { get; set; }
        public string Color { get; set; } = "#4CAF50";
    }
}
