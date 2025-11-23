using System.Collections.Generic;

namespace Nordik_Adventure_PGI.Models
{
    public class ProductPerformance
    {
        public decimal TotalRevenue { get; set; }
        public int TotalUnitsSold { get; set; }
        public double AverageMargin { get; set; }
        public List<ProductPerformanceItem> TopSellingProducts { get; set; } = new List<ProductPerformanceItem>();
    }

    public class ProductPerformanceItem
    {
        public string Name { get; set; } = string.Empty;
        public int UnitsSold { get; set; }
        public decimal Revenue { get; set; }
    }
}
