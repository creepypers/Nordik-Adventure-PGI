using System;

namespace Nordik_Adventure_PGI.Models
{
    /// <summary>
    /// Data model for stock trend charts
    /// </summary>
    public class StockTrendData
    {
        public DateTime Date { get; set; }
        public int StockLevel { get; set; }
        public decimal Value { get; set; }
        public string Label { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
    }
}
